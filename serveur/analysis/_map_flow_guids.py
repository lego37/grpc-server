import os,re,json
root=r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0_level2_u6\Assets"
guids=["cd270e7b7eb5b7444981226265739306","b17b00eb6ae336b4bb9e26e28fa3aef9","8dc7e8f93d8a335428b2930c8d34d82b","15cff0d301a2ce643b2ddda8b8ee779d","7b3b36d1e1525f148ae3222817567caf","70b1b57d6e3914541a24b827e3564f4e","d2dd1e1dd9a12b943a0334f47361e87a","4525a5f9c3000974d8b7845e5187c2b5","fffb4671e83f9ec4088406f327723a5a","d2a57a841379c4e429268f3c3aba8c54","72926418fde239541b02f6eadf55feae","968dedfa259845041934fad0dc1b4ccd","f8fa642f09a8d9146999a8f429b4e325","7a2d19d4fa6185845ba6ca9535c76cbc","e208f2b0d587e3f479f037de8762646d","87c8e3d9e2e5bc048a553824542bdcce","ddf5b19feba522a4c95851be28e1fc62","138a1d9d5d5f0d74ea4df0e11a9376be","19942015fe4d9fa489822a072cd8c15f","22002b749015d264b86739d4c6e86295","ed7967da011342b489f3a040a6dc9ad4","72feb40bdbe8b104f80c8cd68c171442","3a5a40b5c7ad8a64794140940ff93260","ee7cd2f28ef2676488bba3ae2ff31107","6062acc370602e141b55b2e724c8a9d9","66be86d638de617469ce43ce40182f3a","29fc0f1ebc0f6d743aecd80a53015d5b","8a103ca7600b27f4290d9454d1d5d61e","36c367f10ea9ab74e9bfd1530a1797e2","5087ceb5a69f07748a04cf5661f0d627","6c34b545942f2bb4f83d721c7a112252"]
idx={}
for dp,dn,fn in os.walk(root):
    for f in fn:
        if f.endswith('.meta'):
            p=os.path.join(dp,f)
            try:
                head=open(p,encoding='utf-8',errors='replace').read(300)
            except: continue
            m=re.search(r'guid:\s*([0-9a-f]{32})',head)
            if m and m.group(1) in guids:
                idx[m.group(1)]=p[:-5]
for i,g in enumerate(guids):
    print(i+1, g, idx.get(g,'MISSING'))
json.dump(idx,open('_flow_node_guid_map.json','w'),indent=1)
