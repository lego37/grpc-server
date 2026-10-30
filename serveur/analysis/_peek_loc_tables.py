import re,os
base=r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets\RGame\Localization\MenuLocalization"
for f in ['Menu Shared Data.asset','Menu_en-US.asset','Menu_fr-FR.asset']:
    p=os.path.join(base,f)
    t=open(p,encoding='utf-8',errors='replace').read()
    print('='*70); print(f, len(t))
    print('\n'.join(t.splitlines()[:30]))
    if f.endswith('Shared Data.asset'):
        print('m_Entries count:', t.count('m_Id:'))
    else:
        print('m_TableData count:', t.count('m_Id:'))
