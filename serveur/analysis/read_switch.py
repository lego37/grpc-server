import struct
DLL=r"E:\Battle Aces (Beta)\Battle Aces (Beta)\GameAssembly.dll"
BASE=0x180000000
data=open(DLL,"rb").read()
e=struct.unpack_from("<I",data,0x3C)[0]
nsec=struct.unpack_from("<H",data,e+6)[0]
so=struct.unpack_from("<H",data,e+20)[0]
sb=e+24+so
secs=[]
for i in range(nsec):
    b=data[sb+i*40:sb+(i+1)*40]
    nm=b[:8].rstrip(b"\0").decode()
    vsize=struct.unpack_from("<I",b,8)[0]
    va=struct.unpack_from("<I",b,12)[0]
    rawsz=struct.unpack_from("<I",b,16)[0]
    praw=struct.unpack_from("<I",b,20)[0]
    secs.append((nm,va,vsize,rawsz,praw))
print("sections:", [(n,hex(v),hex(s),hex(r)) for n,v,s,z,r in secs if n in ("il2cpp",".text")])
def va2pa(va):
    for nm,v,vs,z,r in secs:
        if BASE+v<=va<BASE+v+vs: return r+(va-(BASE+v))
    return None
TABVA=0x183E3ADB4
pa=va2pa(TABVA); print("table PA",hex(pa))
names={1:"message_context",2:"error",10:"version_response",11:"filtered_environments_response",12:"login_response",13:"debug_info_update",14:"matchmaking_queue_update",15:"create_game_response",16:"matchmaking_game_found_notification",17:"profile_response",18:"save_decks_response",19:"get_game_versions_response",20:"save_profile_notification",21:"invite_player_to_party_response",22:"cancel_invite_to_party_response",23:"party_invite_update_notification",24:"party_invite_request_notification",25:"party_invite_reply_response",26:"party_disbanded_notification",27:"save_deck_response",28:"custom_game_created_notification",29:"create_lobby_response",30:"update_lobby_state_response",31:"lobby_state_notification",32:"lobby_closed_notification",33:"service_event_notification",34:"reconcile_progression_response",35:"free_unit_rotation_changed_notification",36:"save_cosmetic_loadout_request",37:"clear_last_game_conn_info_response",38:"validate_judge_login_response",39:"judge_pay_response",40:"judge_timing_notification",41:"disconnect_notification"}
for i in range(42):
    rel=struct.unpack_from("<i",data,pa+i*4)[0]
    tgt=BASE+rel
    tag=" <== DEFAULT/unsupported" if 0x183e3ad80<=tgt<=0x183e3adb4 else ""
    print("case %2d %-42s -> %s%s"%(i,names.get(i,"(none)"),hex(tgt),tag))
