# Saltworks | Blender authoring and volume export
from pathlib import Path
import bpy, numpy as np, struct, random, math, time
from mathutils import Vector
root=Path(__file__).resolve().parent
begin=time.time()
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.context.scene.name="Соляная пристань • 17"
bpy.context.preferences.filepaths.save_version=0
random.seed(714)
rng=random.randint
blocks=[]
BR,WOOD,IRON,GLASS,GLOW,LEG,BEAM,LEAF,FUEL,ROCK,TILE,RUBBER,HOT=range(1,14)
def c(m,color):return (m<<24)+int(color,16)
brick=c(BR,'b05338'); ivory=c(BR,'e5d5ac'); jade=c(WOOD,'287770'); coal=c(IRON,'243438')
zinc=c(IRON,'708680'); glass=c(GLASS,'75b2bc'); light=c(GLOW,'ffdd93'); timber=c(WOOD,'a1673d')
warm=c(WOOD,'d79a57'); dark=c(WOOD,'563729'); bone=c(WOOD,'eeddb2'); red=c(IRON,'ce4526')
pole=c(LEG,'efa62a'); steel=c(BEAM,'38464a'); blue=c(IRON,'287486'); stone=c(ROCK,'827c70')
gold=c(IRON,'f2ad2a'); black=c(RUBBER,'231f20'); green=c(LEAF,'6c9534'); white=c(IRON,'eadfbf')
def shade(v,f):
 return (v&0xff000000)+sum(min(255,max(0,int(((v>>s)&255)*f)))<<s for s in (0,8,16))
def new(name,pos,size,s=.125,cut=0):
 global a,X,Y,Z
 X,Y,Z=size
 a=np.zeros((Z,Y,X),dtype='<u4')
 blocks.append((name,pos,s,cut,a))
def b(x,y,z,w,h,d,v):
 a[max(0,z):max(0,z+d),max(0,y):max(0,y+h),max(0,x):max(0,x+w)]=v
def hline(x,y,z,dx,dy,dz,size,v):
 n=max(abs(dx),abs(dy),abs(dz),1)
 for i in range(n+1):b(round(x+dx*i/n),round(y+dy*i/n),round(z+dz*i/n),size,size,size,v)
def wall(x,y,z,w,h,d,v):
 for i in range(h//2+1):
  for j in range(-3 if i%2 else 0,max(w,d),6):
   t=max(0,j);l=min(max(w,d),j+6)-t
   if w>d:b(x+t,y+i*2,z,l,min(2,h-i*2),d,shade(v,random.uniform(.87,1.08)))
   else:b(x,y+i*2,z+t,w,min(2,h-i*2),l,shade(v,random.uniform(.87,1.08)))
def window(x,y,z,w,h,side=0):
 def frame(t,k,n,p,q,r,v):
  if side:b(x+n,y+k,z+t,r,q,p,v)
  else:b(x+t,y+k,z+n,p,q,r,v)
 frame(0,0,-1,w,h,5,0);frame(0,0,0,w,h,1,glass)
 for i in [0,w-1,*range(5,w-2,5)]:frame(i,0,-1,1,h,3,coal)
 for i in [0,h-1,h-4]:frame(0,i,-1,w,1,3,coal)
 frame(-1,-1,-2,w+2,1,6,bone);frame(-1,h,-1,w+2,1,4,ivory)
def workshop():
 new('Atlas',(-6.5,0,-.5),(104,70,72),.125,24)
 for z in [4,66]:
  wall(4,0,z,96,24,2,brick)
  b(4,0,z,96,3,2,stone);b(4,20,z,96,3,2,ivory)
  for x in ([10,56,83] if z==4 else [12,34,56,79]):window(x,8,z,16,11)
 for x in (4,98):
  wall(x,0,6,2,24,60,brick)
  b(x,0,6,2,3,60,stone)
  for z in (14,39):window(x,8,z,16,11,1)
 b(69,0,3,12,19,4,0)
 for x in range(69,81):b(x,0,4,1,19,1,shade(jade,1-.10*(x%2)))
 for x in [68,81]:b(x,0,3,1,20,4,ivory)
 b(70,9,4,10,8,1,glass);b(69,8,3,12,1,1,white);b(74,9,3,1,8,1,coal);b(78,7,2,2,1,2,gold)
 for x in [6,50,94]:
  for z in [6,62]:
   b(x,0,z,4,24,4,pole)
   for y in (0,2,5,19,22):b(x,y,z,4,1,4,c(LEG,'3b3831'))
   b(x-1,0,z-1,6,2,6,steel);b(x-1,22,z-1,6,2,6,steel)
  b(x,24,4,4,2,64,steel)
 for z in [4,34,64]:b(4,24,z,96,2,4,steel)
 for x in range(4,100,3):b(x,26,4,3,2,64,shade(timber,random.uniform(.8,1.2)))
 b(81,24,24,13,5,32,0)
 for i in range(14):
  b(81,2*i,24+i*2,13,2,2,warm)
  b(81,0,24+i*2,1,2*i,2,dark);b(93,0,24+i*2,1,2*i,2,dark)
 for y in range(28,52,2):
  v=shade(jade,random.uniform(.87,1.15))
  for z in [4,66]:
   b(4,y,z,96,2,2,v)
  for x in [4,98]:b(x,y,6,2,2,60,v)
 for z in [4,66]:
  b(2,25,z-2,100,2,6,bone)
  for x in (11,34,56,78):window(x,33,z,16,14)
  for x in [4,28,51,74,98]:b(x,28,z-1,2,24,4,bone)
 for x in [4,98]:
  for z in [11,35,51]:window(x,34,z,11,13,1)
  for z in range(4,68):
   h=int(min(z-3,68-z)*.42)
   b(x,52,z,2,h,1,jade)
  b(x-1,53,31,4,4,10,coal)
  for y in range(53,57,2):b(x-2,y,31,6,1,10,zinc)
 for x in range(6,100,12):
  b(x,51,3,2,2,66,dark)
  for z in [3,67]:hline(x,51,z,0,13,33 if z==3 else -32,2,warm)
 for z in range(72):
  yy=51+round(min(z,71-z)*.42)
  b(0,yy,z,104,2,1,c(IRON,'304c50'))
  for x in range(0,104,6):b(x,yy+2,z,1,1,1,c(IRON,'486766'))
  for x in (0,102):b(x,yy-1,z,2,3,1,bone)
 for z in [1,69]:b(0,50,z,104,2,2,bone)
 b(84,45,41,6,24,6,brick);b(83,67,40,8,2,8,ivory);b(85,68,42,4,2,4,coal)
 # workbench and tool wall
 for z in [20,39]:b(8,0,z,2,7,2,dark);b(14,0,z,2,7,2,dark)
 b(7,7,19,10,1,24,warm);b(8,8,22,6,4,5,blue);b(9,12,22,2,1,5,zinc)
 for x in (18,44,66):
  b(x,23,31,13,1,4,coal);b(x,22,32,13,1,2,light)
 for y in (1,6,11,16):
  b(24,y,56,32,1,6,timber)
  for x in range(25,53,6):b(x,y+1,57,5,rng(2,4),5,random.choice([jade,gold,red,blue,dark]))
 for x in [24,39,55]:b(x,0,56,1,21,1,steel);b(x,0,61,1,21,1,steel)
 # drafting table
 for x in (17,34):
  for z in (22,29):b(x,28,z,1,7,1,dark)
 b(16,35,21,20,1,10,bone);b(17,36,24,6,2,4,coal);b(17,38,24,6,1,1,light)
 for x in [8,53,96]:
  b(x,0,2,2,50,1,coal)
  for y in range(3,49,8):b(x-1,y,2,4,1,2,zinc)
 for x in [15,63,87]:
  b(x,21,2,4,2,2,coal);b(x,20,2,4,1,2,light)
workshop()

def hammer():
 new('@Swell',(-.06,-.26,-.18),(12,88,36),.01)
 b(4,0,16,5,80,6,warm)
 for y in range(5,38,2):b(3,y,15,7,2,8,shade(black,1.25 if y%4 else .75))
 for y in (3,37,42,60,69):b(3,y,15,7,2,8,gold)
 b(3,44,15,7,17,8,c(IRON,'ae3a1d'))
 b(3,62,15,7,9,8,black)
 b(1,72,2,10,11,32,coal);b(0,71,12,12,13,13,c(IRON,'b34a20'))
 for z in (0,32):
  b(0,71,z,12,13,4,zinc)
  b(1,72,z,10,11,4,c(IRON,'a8ac9f'))
 b(2,83,15,8,2,7,black);b(4,84,16,5,2,5,zinc)
 for x in [0,11]:
  b(x,73,14,1,9,9,gold);b(x,74,15,1,7,7,coal)
  b(x,75,16,1,5,1,white);b(x,79,16,1,1,5,white)
hammer()
exec(compile((root/'port.py').read_text(encoding='utf-8-sig'),'port.py','exec'),globals())

exec(compile((root/'dock.py').read_text(encoding='utf-8-sig'),'dock.py','exec'),globals())
def finish():
 out=(root.parent/'Assets'/'Resources'/'Pier.bytes').open('wb')
 out.write(struct.pack('<i',len(blocks)))
 def preview(name,pos,s,vol):
  # Extract each exposed face directly from the authored voxel matrix.
  verts=[]; cols=[]
  for axis in range(3):
   u=(axis+1)%3;v=(axis+2)%3
   for sign in [-1,1]:
    occ=vol!=0
    other=np.roll(occ,-sign,axis=2-axis)
    sl=[slice(None)]*3;sl[2-axis]=-1 if sign>0 else 0
    other[tuple(sl)]=False
    mask=occ&~other
    coords=np.array(np.nonzero(mask)[::-1]).T.astype('f')
    if len(coords)==0:continue
    coords[:,axis]+=int(sign>0)
    quad=np.zeros((4,3),'f');quad[[1,2],u]=1;quad[[2,3],v]=1
    if sign>0:quad=quad[::-1]
    verts.append((coords[:,None,:]+quad[None,:,:]).reshape(-1,3)[:,[0,2,1]]*s)
    cols.append(vol[mask])
  if not verts:return
  verts=np.ascontiguousarray(np.concatenate(verts),dtype='f');cols=np.concatenate(cols)
  mesh=bpy.data.meshes.new(name)
  mesh.vertices.add(len(verts));mesh.vertices.foreach_set('co',verts.ravel())
  mesh.loops.add(len(verts));mesh.loops.foreach_set('vertex_index',np.arange(len(verts),dtype='i'))
  mesh.polygons.add(len(cols));mesh.polygons.foreach_set('loop_start',np.arange(0,len(verts),4,dtype='i'))
  mesh.update()
  color=mesh.color_attributes.new(name='Salt',type='BYTE_COLOR',domain='POINT')
  rgb=np.stack([(cols>>i)&255 for i in (16,8,0)]+[np.full(len(cols),255)],axis=-1).astype('f')/255
  color.data.foreach_set('color_srgb',np.repeat(rgb,4,axis=0).ravel())
  obj=bpy.data.objects.new(name,mesh)
  bpy.context.scene.collection.objects.link(obj)
  obj.location=(pos[0],pos[2],pos[1])
  if name.startswith('@'):obj.location.x+=10
 for name,pos,s,cut,vol in blocks:
  Z,Y,X=vol.shape
  out.write(struct.pack('<B',len(name))+name.encode('ascii')+struct.pack('<ffffiiii',*pos,s,cut,X,Y,Z))
  out.write(vol.tobytes())
  preview(name,pos,s,vol)
 out.close()
 for area in bpy.context.window_manager.windows[0].screen.areas:
  if area.type=='VIEW_3D':
   area.spaces.active.shading.color_type='VERTEX'
   area.spaces.active.region_3d.view_location=Vector((0,3,3))
   area.spaces.active.region_3d.view_distance=23
 bpy.ops.wm.save_as_mainfile(filepath=str(root/'Saltworks.blend'),compress=True)
 return dict(models=len(blocks),seconds=time.time()-begin,faces=sum(len(o.data.polygons) for o in bpy.context.scene.objects if o.type=='MESH'))
result=finish()
