import re,json
d=json.load(open('_uiprefab_table.json',encoding='utf-8'))
for k in ['1','3','4','6','7','8','9','12','13','15','16','19','34','40','42','48','50','51','53','54','97','121','129','143','145','154','157']:
    if k in d: print(k,d[k]['type'],d[k]['addr'])
