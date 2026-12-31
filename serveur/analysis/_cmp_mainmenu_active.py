import re
for base in [r"E:\Battle Aces (Beta)\unity\ripped_2022_3_40f1\ExportedProject\Assets", r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets"]:
    p=base+r"\MainMenu.prefab"
    try: t=open(p,encoding='utf-8',errors='replace').read()
    except Exception as e: print(base,'ERR',e); continue
    print('='*60); print(p, len(t))
    for nm in ['PlayButtonContainer','ABTest_1vAIBigButtonContainer','2vAIButtonContainer','2v2ButtonParent','1v1ButtonContainer','ShopButtonContainer','BattlepassButton','RegionDropdown']:
        # find GO by name then its m_IsActive
        m=re.search(r'^--- !u!1 &\d+\n(.*?m_Name: '+re.escape(nm)+r'\n.*?m_IsActive: (\d))',t,re.M|re.S)
        if m: print(f'  {nm}: active={m.group(2)}')
        else: print(f'  {nm}: NOT FOUND')
