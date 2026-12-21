// Run with Node 22+ from the project root, just-add-z checked out beside the game.
import fs from 'node:fs'
const studio=new URL('../../just-add-z/studio/',import.meta.url)
const lib=new URL('vendor/three/build/three.module.js',studio).href
const T=await import(lib)
const source=fs.readFileSync(new URL('js/retarget.js',studio),'utf8').replace("'three'","'"+lib+"'")
const {retargetClip,captureRest}=await import("data:text/javascript;base64,"+Buffer.from(source).toString('base64'))
function rig(h){
 const root=new T.Group()
 function add(p,name,x,y,z=0){
  const b=new T.Bone();b.name=name;b.position.set(x,y,z);p.add(b);return b
 }
 const hips=add(root,'Hips',0,h), spine=add(hips,'Spine',0,.21),chest=add(spine,'Chest',0,.18)
 add(chest,'Head',0,.22)
 for(const s of [-1,1]){
  const k=s<0?'Left':'Right'
  const a=add(chest,k+'Arm',.21*s,0)
  add(add(a,k+'ForeArm',.06*s,-.26),k+'Hand',0,-.24)
  add(add(add(hips,k+'UpLeg',.10*s,0),k+'Leg',0,-.42),k+'Foot',0,-.40)
 }
 captureRest(root);return root
}
const times=Array.from({length:49},(_,i)=>i/48)
function motion(name,angles){
 return new T.QuaternionKeyframeTrack(name+'.quaternion',times,times.flatMap(t=>new T.Quaternion().setFromEuler(new T.Euler(...angles(t*Math.PI*2).map(d=>d*Math.PI/180))).toArray()))
}
const tracks=[motion('Spine',t=>[8-1.5*Math.cos(2*t),7*Math.sin(t),2*Math.sin(t)]),motion('Head',t=>[-5,-5*Math.sin(t),-1.5*Math.sin(t)])]
for(const [side,s] of [['Left',-1],['Right',1]]){
 tracks.push(motion(side+'Arm',t=>[7+38*s*Math.sin(t-.28),0,s*4]), motion(side+'ForeArm',t=>[-72+12*s*Math.sin(t-.28),0,0]))
}
const {clip,matched}=retargetClip(rig(.905),rig(.94),new T.AnimationClip('Chase',1,tracks),{fps:48,restFix:false})
if(matched<16)throw Error('missing bones')
let cs='// Generated with Just Add Z retargetClip. Regenerate using Validation/Motion.mjs.\nusing UnityEngine;\nnamespace Sightline { internal static class ChaseClip {\n'
for(const track of tracks){
 const name=track.name.split('.')[0], q=clip.tracks.find(k=>k.name===track.name)
 if(!q)throw Error(clip.tracks.map(t=>t.name))
 cs+='internal static readonly Quaternion[] '+name+'={\n'
 for(let i=0;i<48;i++)cs+='new Quaternion('+Array.from(q.values.slice(i*4,i*4+4)).map(v=>v.toFixed(6)+'f').join(',')+'),\n'
 cs+='};\n'
}
fs.writeFileSync('Assets/ChaseClip.cs',cs+'}}\n')
console.log(matched,'matched bones, 48 samples/cycle')
