from pathlib import Path
import json,struct,shutil
import numpy as np
base=Path(__file__).resolve().parents[1]
data=(base.parent/'Mother360/Seojin-v4.glb').read_bytes()
size=struct.unpack_from('<I',data,12)[0]
g=json.loads(data[20:20+size])
def buf(k):
 v=g['bufferViews'][k];o=v.get('byteOffset',0)+28+size
 return data[o:o+v['byteLength']]
def array(k):
 a=g['accessors'][k]
 return np.frombuffer(buf(a['bufferView']),dtype='<f4' if a['componentType']==5126 else '<u2').reshape(a['count'],-1)
p=g['meshes'][0]['primitives'][0]
v,n,uv,j,w=[array(p['attributes'][k]).copy() for k in ['POSITION','NORMAL','TEXCOORD_0','JOINTS_0','WEIGHTS_0']]
v[:,0]*=-1;n[:,0]*=-1;uv[:,1]=1-uv[:,1]
f=array(p['indices']).reshape(-1,3)[:,::-1].copy()
bones=g['nodes'][:-1]
tracks=[array(s['output']).copy() for s in g['animations'][0]['samplers']]
times=array(g['animations'][0]['samplers'][0]['input'])
dest=base/'Assets/StreamingAssets/Seojin4.bytes'
with dest.open('wb') as out:
 out.write(struct.pack('<4i',len(v),f.size,len(bones),len(times)))
 np.column_stack((v,n,uv,w)).astype('<f4').tofile(out)
 j.astype('uint8').tofile(out);f.tofile(out)
 for i,b in enumerate(bones):
  parent=next((k for k,t in enumerate(bones) if i in t.get('children',[])),-1)
  x,y,z=b['translation']
  out.write(struct.pack('<i3f',parent,-x,y,z))
  tracks[i][:,1:3]*=-1
  tracks[i].tofile(out)
 times.tofile(out)
 tracks[-1][:,1].copy().tofile(out)
 out.write(buf(g['images'][0]['bufferView']))
print(len(v),len(bones),times[-1],dest.stat().st_size)
shutil.copy2(dest,base.parent/'Helmom-Play/Sightline_Data/StreamingAssets')
