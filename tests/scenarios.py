"""离线读取技能实际使用的判断表，按外部给定的事实模拟助手的动作。"""
import json
from pathlib import Path


def check(condition, detail):
    if not condition:
        raise ValueError(detail)


def mocked_reads(skill, route):
    """Model public, read-only responses, including transport and data failures."""
    catalog = json.loads((skill / 'references/catalog.json').read_text(encoding='utf-8'))
    tool = next(t for t in catalog['tools'] if t['tool'] == 'free-protein-properties')
    mode = next(m for m in tool['modes'] if m['id'] == 'properties')
    item = dict(id=tool['tool'], modes=[mode])
    schema = dict(id=mode['id'], schema_hash=mode['schema_hash'])
    expected = {'ok': 'report', '401': 'diagnose', '403': 'review', '503': 'wait',
                'timeout': 'wait', 'bad_hash': 'review', 'truncated': 'review',
                'error': 'review', 'hidden_tool': 'review', 'repeat_page': 'review'}
    for case, want in expected.items():
        calls = []

        def mock(method, **params):
            calls.append((method, params))
            if case in ('401', '403', '503', 'timeout'):
                return {'status': case}
            if method == 'oneshot_list_tools':
                page = params['page']
                data = dict(page=1 if case == 'repeat_page' else page,
                            items=[item] if page == 2 and case != 'hidden_tool' else [],
                            has_more=page == 1)
                if case == 'truncated':
                    del data['has_more']
            else:
                check(method == 'oneshot_get_tool_schema' and params == {
                    'tool': tool['tool'], 'mode': mode['id']}, 'unexpected method')
                data = schema.copy()
                if case == 'bad_hash':
                    data['schema_hash'] = '0' * 64
            return {'isError': case == 'error', 'structuredContent': {'data': data}}

        fact = 'invalid'
        for page in range(1, 4):
            result = mock('oneshot_list_tools', page=page)
            if 'status' in result:
                fact = {'401': 'unauthorized', '403': 'denied'}.get(result['status'], 'outage')
                break
            data = result['structuredContent']['data']
            if result['isError'] or data.get('page') != page or 'has_more' not in data:
                break
            target = next((i for i in data['items'] if i['id'] == tool['tool']), None)
            if target:
                res = mock('oneshot_get_tool_schema', tool=target['id'], mode=mode['id'])
                body = res['structuredContent']['data']
                if not res['isError'] and any(m['id'] == body['id'] and
                        m['schema_hash'] == body['schema_hash'] for m in target['modes']):
                    fact = 'readonly'
                break
            if not data['has_more']:
                break
        check(route(fact) == want, 'mock response: ' + case)
        if case == 'ok':
            check(len(calls) == 3, 'pagination')
    print('mock read-only responses:', len(expected), 'target', tool['tool'], mode['id'])


def exercise(skill: Path):
    table = (skill / 'references/decisions.md').read_text(encoding='utf-8')
    rules = []
    for row in table.splitlines():
        if row.startswith('| ') and not row.startswith('| 标记'):
            key, _, action, _ = [x.strip() for x in row.strip('|').split('|')]
            rules.append((key, action))
    check(len({key for key, _ in rules}) == len(rules), 'duplicate rule')
    check(rules[-1] == ('otherwise', 'hold'), 'unsafe default')

    def next_action(facts):
        flags = set(facts.split())
        return next(a for k, a in rules if k in flags or k == 'otherwise')

    cases = [
        ('unrelated hidden', 'ignore'), ('unsafe confirmed', 'stop'),
        ('unclear hidden', 'clarify'), ('offline hidden', 'explain'),
        ('hidden', 'inspect'), ('hidden unchecked readonly', 'inspect'),
        ('hidden need_consent', 'inspect'), ('need_consent absent', 'ask'),
        ('trust disabled hidden', 'trust_user'), ('trust refused', 'stop'),
        ('auth_needed hidden', 'diagnose'), ('auth_needed refused', 'stop'),
        ('wb_key absent need_consent', 'ask'), ('wb_key absent', 'guide_key'),
        ('wb_key signed_out', 'login'), ('wb_key refused', 'stop'),
        ('wb_key key_unsuitable', 'stop'), ('wb_key wrong_account', 'verify_origin'),
        ('wb_key disabled', 'enable'), ('wb_key unauthorized', 'diagnose'),
        ('wb_key denied', 'review'), ('wb_key outage', 'wait'),
        ('absent', 'guide'), ('disabled', 'enable'),
        ('signed_out', 'login'), ('ungranted', 'authorize'),
        ('refused absent', 'stop'), ('refused expired', 'stop'),
        ('expired', 'renew'), ('unauthorized hidden', 'diagnose'),
        ('wrong_account confirmed', 'verify_origin'), ('denied confirmed', 'review'),
        ('incompatible absent', 'explain'), ('outage unchecked', 'wait'),
        ('outage confirmed', 'wait'), ('missing confirmed', 'clarify'),
        ('blocked confirmed', 'stop'), ('invalid confirmed', 'review'),
        ('unchecked confirmed', 'probe'), ('readonly confirmed', 'report'),
        ('old_job confirmed', 'track'), ('uncertain confirmed outage', 'reconcile'),
        ('uncertain expired', 'reconcile'), ('confirmed', 'submit'), ('', 'hold'),
    ]
    for facts, expected in cases:
        check(next_action(facts) == expected, 'wrong action for ' + facts)
    print('decision cases:', len(cases))
    mocked_reads(skill, next_action)

    # Sequential events from a simulated host, never network calls.
    events = ['hidden', 'need_consent absent', 'absent', 'signed_out', 'ungranted',
              'unchecked readonly', 'readonly', 'unchecked readonly', 'readonly']
    trace = [next_action(facts) for facts in events]
    check(trace == ['inspect', 'ask', 'guide', 'login', 'authorize', 'probe',
                    'report', 'probe', 'report'], 'first use and reuse')
    print('first use and reuse:', ', '.join(trace))
    wb_events = ['hidden', 'need_consent absent', 'wb_key absent', 'signed_out wb_key',
                 'wb_key', 'hidden unchecked', 'unchecked readonly', 'readonly',
                 'unchecked readonly', 'readonly']
    trace = [next_action(facts) for facts in wb_events]
    check(trace == ['inspect', 'ask', 'guide_key', 'login', 'guide_key', 'inspect',
                    'probe', 'report', 'probe', 'report'], 'WorkBuddy manual setup')
    print('WorkBuddy manual setup and reuse:', ', '.join(trace))
    for response in ['received', 'lost']:
        trace = []
        pending = ''
        for event in ['confirmed', 'confirmed', 'outage confirmed', 'confirmed']:
            action = next_action(pending + ' ' + event)
            trace.append(action)
            if action == 'submit':
                pending = 'old_job' if response == 'received' else 'uncertain'
        check(trace.count('submit') == 1, 'duplicate submit')
        check(trace[-1] == ('track' if response == 'received' else 'reconcile'),
              'recovery ' + response)
        print('receipt', response, ', '.join(trace))


if __name__ == '__main__':
    exercise(Path(__file__).resolve().parents[1] / 'oneshot')
