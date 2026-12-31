import collections
import json

r = json.load(open('_tmp_animator_records.json', encoding='utf-8'))
by = collections.defaultdict(list)
for x in r:
    by[x['prefab']].append(x)

screens = [
    'OptionsMenu', 'Common_SimpleDialog', 'Shop_PurchaseItemDialog',
    'PostGame_MatchResultScreen', 'PostGame_BattlepassRewardsScreen',
    'PlayerProfileScreen', 'UncappedTVMainScreen', 'PlayerAnchoredIntelligenceBar',
    'CollectionScreen', 'EditDeckScreen', 'SelectCosmeticScreen',
    'CustomGameMainScreen', 'BattlepassMainScreen', 'FTUERewardsScreen',
    'LoadSaveDeckPopup', 'Common_RejoinGameDialog', 'Menu_TwitchRewardDialog',
    'PlayMainScreen',
]
for p in screens:
    xs = by.get(p, [])
    if not xs:
        continue
    print('#####', p, len(xs), dict(collections.Counter(x['category'] for x in xs)))
    for c in ('Fade', 'Scale', 'Move', 'Rotate'):
        ys = [x for x in xs if x['category'] == c]
        if not ys:
            continue
        def tup(v):
            return tuple(v) if isinstance(v, list) else v
        keys = collections.Counter(
            (x['key'][0], x['key'][1], x['key'][3], x['key'][13], x['key'][14], tup(x['key'][6]), tup(x['key'][7]))
            for x in ys
        )
        print('  --', c)
        for k, n in keys.most_common(8):
            print('     %4d dur=%s ease=%s pm=%s loops=%s ld=%s from=%s to=%s' % (n, k[0], k[1], k[2], k[3], k[4], k[5], k[6]))
        delays = dict(sorted(collections.Counter(x['key'][12] for x in ys).items(), key=lambda kv: float(kv[0])))
        print('     delays', delays)
