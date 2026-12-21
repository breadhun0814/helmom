"""Sample body depth along the headlamp glass to fit the LED guide."""
import io,struct
import numpy as np
from PIL import Image
with open('Assets/StreamingAssets/FamilySedan.bytes','rb') as f:
    def mesh():
        n,m=struct.unpack('<II',f.read(8))
        v=np.frombuffer(f.read(n*32),'<f4').reshape(-1,8)
        return v[np.frombuffer(f.read(m*4),'<i4')].reshape(-1,3,8)
    car=mesh()
    mesh()
    img=np.asarray(Image.open(io.BytesIO(f.read(struct.unpack('<I',f.read(4))[0]))).convert("RGB"))
def sample(x,y):
    m=car[(car[:,:,0].max(1)>x)&(car[:,:,0].min(1)<x)&(car[:,:,1].max(1)>y)&(car[:,:,1].min(1)<y)]
    out=[]
    for face in m:
        a,b,c=face
        try:
            p,q=np.linalg.solve(np.array([b[:2]-a[:2],c[:2]-a[:2]]).T,[x-a[0],y-a[1]])
        except np.linalg.LinAlgError: continue
        if p>=0 and q>=0 and p+q<=1:
            at=a+p*(b-a)+q*(c-a)
            out.append((at[2],img[int((1-at[7])*len(img)),int(at[6]*img.shape[1])].mean()))
    return max(out,default=(0,0))
for x in np.arange(.4,.841,.04):
    values=[(round(float(y),3),*sample(x,y)) for y in np.arange(.52,.871,.01)]
    print(round(x,2),[(y,round(float(z),3),int(l)) for y,z,l in values if l>69][::3])