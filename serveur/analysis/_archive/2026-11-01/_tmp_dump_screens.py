import json

r = json.load(open('_tmp_animator_records.json', encoding='utf-8'))
lines = []
for p in ['LoadingScreen', 'MainMenu']:
    lines.append('##### ' + p)
    for x in r:
        if x['prefab'] != p:
            continue
        k = x['key']
        lines.append(
            '%-6s dur=%-6s ease=%-3s pm=%s loops=%-3s ld=%-5s delay=%-5s from=%s to=%s | %s'
            % (x['category'], k[0], k[1], k[3], k[13], k[14], k[12], k[6], k[7], x['path'])
        )
open('_tmp_loading_main.txt', 'w', encoding='utf-8').write('\n'.join(lines))
print(len(lines))
