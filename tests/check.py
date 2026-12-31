"""Offline checks and reproducible skill packaging. No access to host configuration."""
import hashlib
import io
import json
from pathlib import Path
import re
import sys
from tempfile import TemporaryDirectory
from zipfile import ZipFile, ZipInfo, ZIP_DEFLATED

from scenarios import check, exercise

ROOT = Path(__file__).resolve().parents[1]
DOCS = {'README.md', 'docs/install.md', 'docs/recovery.md', 'examples/public-demo.md',
        'tests/README.md', 'tests/scenarios.py', 'tests/check.py', 'setup/README.md',
        'setup/windows/Connection.cs','setup/windows/Package.cs','setup/windows/Assistant.cs',
        'setup/windows/Build.ps1','setup/windows/Checks.cs'}
DOCS.add('setup/windows/Guide.cs')
GUIDE = {f'setup/guide/step{i}.png' for i in range(1, 13)}
GUIDE.add('docs/workbuddy-first-reply.png')
DOCS.update(GUIDE)
REFS = {'catalog.json', 'index.md', 'connection.md', 'clients.md', 'decisions.md',
        'execute.md', 'upload.md', 'prompt.md', 'workbuddy.md', 'diagnostics.md'}
SECRET = re.compile(
    r'(?i)(?:\b(?:api[_-]?key|authorization|refresh_token|password|cookie|client_secret|'
    r'access_token)\s*[:=]\s*["\x27]?[^\s]{6,}|Bearer\s+[\w.\-]{10,}|sk-[\w\-]{16,}|'
    r'-----BEGIN [A-Z ]*PRIVATE KEY|eyJ[\w\-]{12,}\.[\w\-]{8,}\.|'
    r'gh[pousr]_[0-9A-Za-z]{15,}|[?&](?:code|signature|x-amz-signature)=|'
    r'\b[a-z]:[\\/]|/(?:home|Users|mnt|private|tmp)/[^/\s]+/)')
LINK = re.compile(r'\[[^\]\n]*\]\(([^)\n]+)\)')
URL = re.compile(r'https://[A-Za-z0-9./_-]+')
DOMAINS = {'studio.oneshot.ac.cn', 'www.codebuddy.cn', 'developers.openai.com',
           'code.claude.com', 'code.visualstudio.com', 'agentskills.io', 'github.com'}


def inventory(root):
    result = {}
    for item in root.rglob('*'):
        rel = item.relative_to(root)
        if rel.parts[0] == '.git':
            continue
        check(not item.is_symlink() and not getattr(item, 'is_junction', lambda: False)(),
              'linked path found')
        if item.is_file():
            result[rel.as_posix()] = item.read_bytes()
    return result


def validate_examples(files, refs):
    """Parse the shipped examples. Never open a client settings file."""
    def unique(pairs):
        check(len(dict(pairs)) == len(pairs), 'duplicate JSON member')
        return dict(pairs)

    def parse(text):
        return json.loads(text, object_pairs_hook=unique)

    guide = files[refs + 'workbuddy.md'].decode()
    prompt = files[refs + 'prompt.md'].decode()
    for document in (guide, prompt):
        check(all(word in document for word in ('明文', 'tools:read', '其他服务', '保持原样',
              'https://studio.oneshot.ac.cn/settings/api', '401', '403')), 'setup reminder')
    whole, fragment = re.findall(r'```(?:json|text)\n(.*?)\n```', guide, re.S)
    standalone, = [line for line in prompt.splitlines() if line.startswith('{')]
    example = {'type': 'streamable-http', 'url': 'https://studio.oneshot.ac.cn/mcp',
               'headers': {'Authorization': 'Bearer <YOUR_ONESHOT_API_KEY>'},
               'timeout': 60000}
    servers = {'oneshot-studio': example}
    for snippet in (whole, standalone):
        check(parse(snippet) == {'mcpServers': servers}, 'unexpected setup example')
    check(parse('{' + fragment + '}') == servers, 'entry mismatch')
    merged = parse('{"mcpServers":{"other":{"enabled":true},' + fragment + '}}')
    check(merged == {'mcpServers': {'other': {'enabled': True}, **servers}},
          'other service changed')
    try:
        parse('{' + fragment + ',' + fragment + '}')
    except ValueError as error:
        check(str(error) == 'duplicate JSON member', 'incorrect collision check')
    else:
        raise ValueError('duplicate service accepted')
    print('WorkBuddy examples: full, fragment, standalone, merge, duplicate check OK')


def inspect(files, project=False):
    refs = 'oneshot/references/'
    catalog = json.loads(files[refs + 'catalog.json'])
    tools = catalog['tools']
    expected = {'oneshot/SKILL.md'} | {refs + x for x in REFS}
    names = set()
    pairs = set()
    index = files[refs + 'index.md'].decode()
    for tool in tools:
        tid = tool['tool']
        check(tid not in names, 'repeated tool')
        names.add(tid)
        leaf = 'tool-' + tool['slug'] + '.md'
        check(re.fullmatch(r'tool-[a-z0-9-]+\.md', leaf), 'invalid card path')
        expected.add(refs + leaf)
        card = files[refs + leaf].decode()
        check(tid in card and tool['url'] in card, 'card mismatch: ' + leaf)
        lines = [line for line in index.splitlines() if '(' + leaf + ')' in line]
        check(len(lines) == 1 and tid in lines[0] and tool['url'] in lines[0]
              and f"| {len(tool['modes'])} |" in lines[0], 'index mismatch: ' + leaf)
        for mode in tool['modes']:
            key = (tid, mode['id'])
            check(key not in pairs and ('\x60' + mode['id'] + '\x60') in card,
                  'mode mismatch: ' + leaf)
            check(re.fullmatch('[0-9a-f]{64}', mode['schema_hash']), 'invalid digest')
            pairs.add(key)
    check(len(names) == 48 and len(pairs) == 162 and len(expected) == 59, 'snapshot drift')
    if project:
        expected |= DOCS
    check(set(files) == expected, 'unexpected or missing file; check allowlist')
    validate_examples(files, refs)
    sign_in = 'https://studio.oneshot.ac.cn/sign-in'
    installer = 'https://github.com/yhn277/oneshot-skill/releases/download/v0.2.6/One-Shot-MCPs-Pass.exe'
    for path in ['oneshot/SKILL.md', refs+'workbuddy.md', refs+'decisions.md', refs+'prompt.md']:
        text = files[path].decode('utf-8')
        first = [line for line in text.splitlines() if sign_in in line or installer in line]
        check(len(first) >= 2 and first[0].startswith('1. [') and '('+sign_in+')' in first[0]
              and first[1].startswith('2. [') and '('+installer+')' in first[1]
              and '已安装，检查并继续' in first[1], 'first reply links: '+path)
    if project:
        home = files['README.md'].decode('utf-8')
        check('](docs/workbuddy-first-reply.png)' in home and installer in home, 'missing demo or download')
        for button in ['市场已安装，只配连接', '已安装，检查并继续']:
            check(all(button in files[path].decode('utf-8') for path in
                      ('README.md', 'setup/README.md', 'setup/windows/Assistant.cs', 'oneshot/SKILL.md')),
                  'missing channel button')
    entry = files['oneshot/SKILL.md'].decode().splitlines()
    check(entry[:2] == ['---', 'name: oneshot'] and entry[3] == '---', 'invalid name')
    desc = json.loads(entry[2].removeprefix('description: '))
    check(0 < len(desc) <= 1024 and 'One-Shot' in desc, 'description')
    links, urls = 0, set()
    for filename, data in files.items():
        if filename in GUIDE:
            check(data.startswith(b'\x89PNG\r\n\x1a\n') and data.endswith(b'IEND\xaeB\x60\x82'), 'bad image')
            check(not any(k in data for k in (b'tEXt', b'iTXt', b'eXIf', b'zTXt')), 'unexpected metadata')
            continue
        body = data.decode('utf-8')
        check(not SECRET.search(body), 'sensitive marker: ' + filename)
        check('\x00' not in body, 'binary file')
        if filename.endswith(('.py', '.ps1', '.cs')):
            continue
        check(r'\n' not in body and '|n|' not in body, 'malformed newline: ' + filename)
        check('http://' not in body and 'scripts/' not in body, 'insecure or stale reference')
        for url in URL.findall(body):
            check(url.split('/')[2] in DOMAINS, 'unexpected domain')
            urls.add(url)
        for dest in LINK.findall(body):
            if dest.startswith('https://'):
                continue
            target = (ROOT / filename).parent / dest
            rel = target.resolve().relative_to(ROOT).as_posix()
            check(rel in files, 'missing relative link: ' + rel)
            links += 1
    print('project' if project else 'skill', len(files), 'files', len(names), 'cards',
          len(pairs), 'modes', links, 'internal links', len(urls), 'URL prefixes')


def pack(files):
    output = io.BytesIO()
    with ZipFile(output, 'w') as z:
        for name, data in sorted(files.items()):
            info = ZipInfo(name)
            info.external_attr = 0o100644 << 16
            z.writestr(info, data, compress_type=ZIP_DEFLATED, compresslevel=9)
    return output.getvalue()


def verify_zip(blob, skill):
    with ZipFile(io.BytesIO(blob)) as z:
        check(len(z.namelist()) == len(skill) and set(z.namelist()) == set(skill),
              'archive paths or duplicate entries')
        check(z.testzip() is None and all(z.read(k) == v for k, v in skill.items()),
              'corrupted or modified archive')
        inspect({k: z.read(k) for k in z.namelist()})
        with TemporaryDirectory(prefix='首装 测试 ') as folder:
            root = Path(folder)
            for path in ['bundle', '.agents/skills', '.claude/skills', '.github/skills']:
                dest = root / path
                z.extractall(dest)
                check(inventory(dest) == skill, 'extracted files')
                if path == 'bundle':
                    exercise(dest / 'oneshot')
            home = root / 'bundle'
            sibling = home / 'other-skill'
            sibling.mkdir()
            (sibling / 'marker').write_bytes(b'unchanged')
            installed = home / 'oneshot'
            saved = root / 'previous'
            installed.rename(saved)
            z.extractall(home)
            (installed / 'SKILL.md').write_bytes(b'simulated update')
            installed.rename(root / 'test-update')
            saved.rename(installed)
            check(inventory(home) == {**skill, 'other-skill/marker': b'unchanged'}, 'rollback')
            installed.rename(root / 'uninstalled')
            check(inventory(home) == {'other-skill/marker': b'unchanged'}, 'uninstall')
            z.extractall(home)
            check(inventory(home) == {**skill, 'other-skill/marker': b'unchanged'}, 'reinstall')
            print('clean layouts, simulated upgrade/rollback, uninstall and reinstall: OK')


def main():
    args = sys.argv[1:]
    check(args in ([], ['--build'], ['--verify']), 'use --build or --verify')
    files = inventory(ROOT)
    inspect(files, True)
    skill = {k: v for k, v in files.items() if k.startswith('oneshot/')}
    blob = pack(skill)
    target = ROOT.parent / 'oneshot-skill.zip'
    if args == ['--verify']:
        blob = target.read_bytes()
    verify_zip(blob, skill)
    if args == ['--build']:
        with target.open('xb') as out:
            out.write(blob)
    print('ZIP SHA256', hashlib.sha256(blob).hexdigest())


if __name__ == '__main__':
    main()
