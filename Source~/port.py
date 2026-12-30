# Extra Blender volume models at the mouth of the channel.
import math
random.seed(5907)
symbols={
'1':'26227','7':'71122','0':'75557','2':'71747','3':'71717','4':'55711','5':'74717','6':'74757','8':'75757','9':'75717',
'A':'25755','F':'74644','B':'65656','G':'74557','O':'75557','T':'72222','L':'44447','I':'72227','D':'65556','E':'74647',
'P':'75744','R':'75765','S':'74717','U':'55557','C':'74447','H':'55755','Y':'55222','-':'00700','+':'02720',' ':'00000',
'Б':'74656','А':'25755','З':'61616','С':'74447','П':'75555','О':'75557','Р':'75744','Т':'72222','Ф':'27572','М':'57755','К':'55655','В':'65656','Н':'55755','Ь':'44656','Ы':'55575'}
def letters(label,x,y,z,v,scale=1,side=0):
 for ii,ch in enumerate(label):
  for j,row in enumerate(symbols[ch]):
   for i in range(3):
    if int(row)&(4>>i):
     t=(ii*4+i)*scale
     if side:b(x,y+(4-j)*scale,z+t,1,scale,scale,v)
     else:b(x+t,y+(4-j)*scale,z,scale,scale,1,v)
def barrel(x,y,z,rad,h,color,band=coal):
 for j in range(h):
  for dx in range(-rad,rad):
   for dz in range(-rad,rad):
    if (dx+.5)**2+(dz+.5)**2<=(rad+.27)**2:
     b(x+dx,y+j,z+dz,1,1,1,band if j in (1,h-2) else color)
def crate(x,y,z,w=8,h=7,d=7):
 b(x,y,z,w,h,d,timber)
 for i in range(x+1,x+w-1,2):b(i,y+1,z,1,h-2,d,shade(timber,.76))
 for yy in [y,y+h-1]:b(x,yy,z,w,1,d,warm)
 for xx in [x,x+w-1]:b(xx,y,z,1,h,d,warm)
 hline(x,y,z,w-1,h-1,0,1,warm)
 b(x+2,y+h//2,z,2,2,1,bone)
def kit():
 # single shot pneumatic shot projector, numbered chamber & capacitor rails
 new('@Bore',(-.085,-.135,-.16),(18,27,64),.01)
 b(5,0,7,8,19,9,black);b(4,0,6,10,3,11,coal)
 b(4,7,3,10,13,33,coal);b(2,9,2,14,11,29,blue)
 for z in range(3,62):
  for x in range(1,17):
   for y in range(7,24):
    r=math.hypot(x-8.5,y-15)
    if r<7.1:
     v=coal if z<5 or z>49 else c(IRON,'c77126')
     if z in (8,9,28,29,45,46,54,56):v=zinc
     if r<4.9 and z>48:v=black
     b(x,y,z,1,1,1,v)
 b(0,10,9,3,11,20,coal);b(0,15,11,2,3,16,jade)
 for i in range(4):b(0,15,12+i*4,1,3,2,c(GLOW,'43efa1'))
 b(4,22,4,10,2,26,coal);b(4,24,6,10,2,4,zinc);b(7,24,6,4,3,4,black)
 for x in (4,12):b(x,26,6,2,1,4,light)
 b(8,22,55,2,5,2,red);b(8,26,55,2,1,2,light)
 b(3,5,28,12,5,15,dark)
 for j in range(29,42,3):b(3,4,j,12,5,2,timber)
 new('@Fuse',(-.09,-.15,-.08),(19,36,18),.01)
 b(1,1,1,17,27,15,black);b(2,2,0,15,24,17,red)
 b(0,4,1,19,4,16,coal);b(0,19,1,19,4,16,coal)
 b(2,25,1,15,4,14,gold);b(4,28,8,4,8,3,coal);b(4,35,8,4,1,3,light)
 b(10,28,4,6,3,8,c(IRON,'b72519'));b(4,10,0,12,8,1,black)
 letters('03',7,12,0,c(GLOW,'65edae'))
 for i in (2,5,8,11,14):b(i,5,0,1,2,1,zinc)
kit()
def detail_atlas():
 global a
 a=blocks[0][4]
 # company sign under the clock, red copper gutter piping, facade bands
 b(28,31,1,23,11,3,coal);b(29,32,0,21,9,2,red)
 letters('ПОРТ',32,34,0,bone)
 b(30,40,0,19,1,1,gold);b(30,32,0,19,1,1,gold)
 b(74,43,0,8,8,4,coal);letters('17',74,45,0,light)
 for x in (30,49):b(x,32,0,1,8,1,zinc)
 # painted office walls, sample cabinets, framed charts & wall of breakers
 b(8,28,47,69,15,1,c(WOOD,'5f7e77'))
 for x in (8,22,38,62,76):
  b(x,28,46,1,23,2,bone)
 b(8,50,46,69,2,2,bone)
 for x in (10,24,40,64):
  b(x,43,47,12,7,1,glass)
  b(x,46,46,12,1,1,coal)
 b(42,28,46,10,18,2,0)
 b(13,35,46,20,10,1,dark);b(14,36,45,18,8,1,bone)
 for j in range(14):b(16+j,37+int(2+2*math.sin(j*.5)),45,1,1,1,blue)
 b(31,27,23,8,1,15,timber)
 for y in [28,35,42]:b(65,y,11,9,1,18,timber)
 for z in [11,27]:b(65,28,z,1,15,1,steel);b(73,28,z,1,15,1,steel)
 for i in range(4):b(66,36,12+i*4,5,4,3,[blue,gold,ivory,jade][i])
 # lower repair shop & break area
 b(11,10,34,2,10,18,blue)
 for z in range(35,50,3):
  b(13,13,z,1,5,1,zinc);b(13,12,z,1,2,2,red)
 b(7,8,32,7,5,6,coal);b(10,9,31,6,2,2,zinc)
 for x in [64,72]:
  b(x,0,57,7,16,7,blue);b(x+1,1,56,5,14,1,shade(blue,.8))
  for y in range(10,14,2):b(x+1,y,56,5,1,1,coal)
  b(x+1,6,55,1,2,1,white)
 for z in [19,32,51]:
  b(5,20,z,74,1,1,c(IRON,'975331'))
  for x in range(7,78,18):b(x,20,z,1,6,1,zinc)
 # overhead fixtures no free-floating trim
 for x in [20,47,69]:b(x,22,31,1,3,1,coal)
 crate(59,0,10,9,8,8);crate(69,0,12);crate(62,8,11)
 for yy in range(2):crate(9,yy*7,51)
 barrel(19,0,52,3,9,blue,white)
 for y in (28,35):crate(26,y,55)
 # upper landing railing and drafting lamps
 b(79,28,23,1,9,1,bone);b(79,36,23,1,1,31,coal)
 for z in range(25,54,4):b(79,28,z,1,8,1,white)
 b(30,36,28,1,5,1,coal);b(30,41,24,1,1,5,coal);b(29,40,23,3,1,3,light)
 for x in [36,60,80]:
  b(x,47,30,1,6,1,coal);b(x-6,52,30,7,1,1,timber);b(x-3,46,27,7,1,7,coal);b(x-2,45,28,5,1,5,light)
 # useful targets visible on reinforced columns
 for x in (6,50,94):
  for z in (6,62):
   for i in range(4):
    for y in (3,16):
     b(x+i,y+i%3,z,1,1,4,c(LEG,'35343a'))
 for z in range(11,60,3):b(4,28,z,2,1,1,bone)
detail_atlas()
def station():
 new('Fuel', (9.5,0,-5),(96,44,68),.125,32)
 # striped steel canopy over the south forecourt
 for x in [14,76]:
  for z in [14,48]:
   b(x,0,z,5,32,5,c(LEG,'d34326'))
   b(x,0,z,5,4,5,steel)
   b(x,12,z,5,6,5,c(LEG,'efddb4'))
   b(x,29,z,5,3,5,steel)
   b(x-4,30,z-3,13,2,11,steel)
  b(x,32,0,5,2,68,steel)
 for z in [14,48]:b(0,32,z,96,2,5,steel)
 b(1,34,1,94,2,66,zinc)
 for z in (0,66):
  b(0,32,z,96,6,2,red);b(0,36,z,96,1,2,white)
 for x in (0,94):
  b(x,32,0,2,6,68,red);b(x,36,0,2,1,68,white)
 for x in [10,44,78]:
  for z in [8,26,47]:
   b(x,32,z,10,2,3,coal);b(x,32,z,10,1,3,light)
 b(32,32,0,30,12,3,red);letters('АЗС',36,33,0,bone,2)
 b(0,30,28,2,10,17,coal);letters('АЗС',0,33,31,light,1,1)
 for x in (12,44,76):
  b(x-4,0,20,16,1,24,stone)
  for z in (19,42):
   for h in (x-3,x+8):
    b(h,0,z,2,7,2,gold);b(h,3,z,2,2,2,coal)
  b(x-1,1,27,11,14,9,c(FUEL,'d63a22'))
  b(x-2,12,26,13,8,11,white);b(x-1,13,25,11,6,1,coal)
  letters('95',x+1,14,25,c(GLOW,'83fcbe'))
  b(x,5,26,9,4,1,c(FUEL,'f4dabb'))
  b(x-2,20,26,13,1,11,red)
  for side in (-4,11):
   b(x+side,4,29,1,12,2,black)
   b(x+side,16,29,4 if side<0 else 1,1,2,black)
   b(x+min(side,8),4,29,4,1,2,black)
   if side>0:b(x+8,16,29,4,1,2,black)
   b(x+side,11,28,1,4,1,gold)
 # rear fuel drums
 for x in (30,37,44,51,58):barrel(x,0,57,3,9,c(FUEL,'d53d21'),white)
station()
def kiosk():
 new('Relay',(11,0,6),(72,36,42))
 for x in [0,70]:wall(x,0,0,2,26,42,ivory);window(x,8,13,16,12,1)
 for z in (2,40):wall(0,0,z,72,26,2,ivory)
 for x in [5,22,51]:window(x,6,2,16,14)
 b(39,0,0,11,20,5,0);b(39,0,2,11,20,1,jade);b(40,7,2,9,11,1,glass)
 for z in (0,39):b(0,21,z,72,2,3,red)
 b(0,26,0,72,2,42,coal);b(0,28,0,72,1,42,zinc)
 b(27,23,0,21,9,2,coal);letters('БАР',32,25,0,light)
 b(50,29,14,16,7,14,white)
 for y in [30,32,34]:b(52,y,14,12,1,1,zinc)
 for x in [22,56]:b(x,24,20,10,2,1,light)
 b(8,0,17,29,8,7,timber);b(7,8,16,31,1,9,bone);b(12,9,19,5,3,4,coal)
 for x in range(11,58,15):
  b(x,0,35,12,19,4,jade)
  for y in (2,7,12):
   b(x,y,33,12,1,6,dark)
   for i in range(5):b(x+1+i*2,y+1,33,1,3,2,random.choice([gold,blue,white,red]))
 for z in [8,27]:crate(57,0,z,8,8,8)
kiosk()
def viaduct():
 new('Viaduct',(-3,-4.5,17),(48,51,120),.125,31)
 for z in [2,39,77,113]:
  for x in [3,40]:
   b(x,0,z,5,31,5,c(LEG,'b94729'));b(x,0,z,5,5,5,steel)
   b(x,21,z,5,3,5,c(LEG,'ebdaaa'));b(x,26,z,5,3,5,c(LEG,'e4a331'))
  b(2,29,z,44,2,5,steel)
  hline(7,12,z+1,32,16,0,2,coal)
  hline(7,28,z+2,32,-16,0,2,coal)
 for x in [3,22,40]:
  b(x,31,0,5,3,120,steel)
  b(x,33,0,5,1,120,red)
 for z in range(0,120,2):
  b(1,34,z,46,2,2,shade(timber,random.uniform(.78,1.21)))
  for x in (7,40):b(x,35,z,1,1,2,white)
  if z%10<4:b(23,35,z,2,1,2,gold)
 for x in [2,44]:
  for z in range(0,119,12):b(x,36,z,2,9,2,red);b(x,39,z,2,2,2,bone)
  for y in (40,44):b(x,y,0,2,1,120,red)
  for z in (2,39,77,113):
   b(x,36,z,2,14,2,coal);b(x-1,48,z-1,4,2,4,light);b(x-1,50,z-1,4,1,4,coal)
viaduct()
def beacon():
 new('Pharos',(-3.75,0,38),(50,114,50),.15,16)
 for y in range(91):
  r=19.3-y*.078
  if y<6:r+=2.5
  for x in range(50):
   for z in range(50):
    rad=math.hypot(x-24.5,z-24.5)
    if rad<=r and rad>r-2.5:
     b(x,y,z,1,1,1,ivory if y//15%2==0 else c(BR,'cc4229'))
  if y%22==4:b(23,y,0,4,7,16,0);b(23,y,int(25-r),4,7,1,glass)
 for i in range(16):
  th=math.pi*2*i/16
  x=round(24+17.4*math.cos(th));z=round(24+17.4*math.sin(th))
  b(x,0,z,2,16,2,c(LEG,'d5c09c'))
  b(x,16,z,2,1,2,red)
 b(20,0,0,10,17,12,0)
 b(20,0,7,10,17,1,jade);b(22,9,7,6,6,1,glass);b(22,16,6,6,1,1,light)
 for x in [14,33]:b(x,0,7,2,8,2,coal);b(x-1,8,6,4,2,4,light)
 for y in range(89,113):
  r=17 if y<92 else 11 if y<105 else 14-(y-105)*1.6
  for x in range(50):
   for z in range(50):
    rad=math.hypot(x-24.5,z-24.5)
    if rad<=r and (rad>r-1.3 or y<92 or y>=105):b(x,y,z,1,1,1,coal if y<92 else glass if y<105 else red)
    if 91<=y<105 and 15.6<rad<17 and (y==97 or (x%5==0 and z%2==0)):b(x,y,z,1,1,1,coal)
 for k in range(0,360,45):
  x=round(24+10*math.sin(math.radians(k)));z=round(24+10*math.cos(math.radians(k)))
  b(x,91,z,2,16,2,coal)
 b(22,92,22,6,12,6,light);b(24,107,24,2,7,2,coal)
 for k in range(91):
  angle=k*.33
  for j in range(12):
   b(round(24+j*math.sin(angle)),k,round(24+j*math.cos(angle)),3,1,3,timber)
beacon()
def island(x0,z0,w,d):
 new('Quay' if z0<0 else 'Reef',(x0,-1.5,z0),(w*4,6,d*4),.25)
 asphalt=c(15,'514f4a');soil=c(14,'998259');pasture=c(16,'7f863c')
 concrete=c(11,'ad9f88');sand=c(14,'b29763');curb=c(11,'c4bdae')
 b(0,0,0,w*4,5,d*4,stone)
 for j in range(d*4):
  for i in range(w*4):
   x=x0+i/4;z=z0+j/4
   edge=min(x-x0,x0+w-x,z-z0,z0+d-z)
   v=soil if z0>0 else concrete
   if z0>0:
    if abs(x)>3 or z>40:v=pasture
    if abs(x)<2.5 and z<=40:v=gravel
    if abs(x)<4.5 and abs(z-42)<4.5:v=concrete
   else:
    if x< -8 or z>10 or x>21 or z< -14:v=pasture
    if ((x< -9 and -13<z<9 and x> -23) or (abs(x)<8 and z<=-15)):v=soil
    if abs(x)<6 and -.25<z<8:v=c(11,'847768')
    if abs(x)<2.6 and z>8:v=gravel
    if -12.5<=z<=-5.75 or (6.75<=x<=10.5 and -10<=z<10) or (x>=10 and x<=22 and -10<=z<=5):v=asphalt
    if -23<x<22 and z in (-12.25,-6) and (x<6.75 or z<-8):v=c(18,'d6cbaa')
    if z==-9.25 and i%17<8 and abs(x)<23:v=c(17,'d1a746')
    if x in (10,14.25,18.25,21.5) and -5.5<z<5:v=c(18,'c7b998')
    if -5.75<=z< -5.25 and -10.5<x<6:v=curb
    if abs(x)>24 and rng(0,8)<3:v=sand
   if edge<=.5:v=shade(curb,random.uniform(.7,1))
   b(i,5,j,1,1,1,v)
   if edge<=.25:
    h=rng(1,6);b(i,0,j,1,h,1,shade(stone,random.uniform(.58,1.12)))
gravel=c(14,'b2a27a')
island(-26,-24,52,41)
island(-15,32,30,24)
def make_tree(x,z,h,pine=False):
 s=.176 if pine else .163
 n=36
 new('Cedar' if pine else 'Olive',(x-n*s/2,0,z-n*s/2),(n,h+10,n),s)
 bark=c(WOOD,'65422b');leaf=c(LEAF,'416634') if pine else c(LEAF,random.choice(['728930','789637','66823b','829140','b88222']))
 lean=rng(-3,3)
 for i in range(h):
  w=4 if i<6 else 3 if i<h*.56 else 2
  b(16+round(lean*i/h),i,16,w,1,w,shade(bark,random.uniform(.75,1.04)))
 if pine:
  for k in range(8):
   level=int(h*(.32+.094*k))
   radius=13-k*1.3
   for j in range(7):
    angle=j*math.pi*2/7+k*.9
    dx=round(radius*math.cos(angle));dz=round(radius*math.sin(angle))
    x0=17+round(lean*level/h)
    hline(x0,level,17,dx,-2,dz,1,shade(leaf,.7))
    for t in range(3):
     x1=round(x0+dx*(t+1)/3);z1=round(17+dz*(t+1)/3)
     b(x1-2,level-t,z1-2,4,rng(2,4),4,shade(leaf,random.uniform(.84,1.15)))
  b(16+lean,h-5,16,3,9,3,leaf)
 else:
  for k in range(11):
   a0=k*2.39
   radius=rng(6,11) if k<8 else rng(1,6)
   dx=round(radius*math.cos(a0));dz=round(radius*math.sin(a0));y=h-13+rng(-5,3) if k<8 else h-6
   x0=16+round(lean*.5)
   hline(x0,y-12,16,dx,12,dz,2,bark)
   center=(x0+dx,y,16+dz)
   for dy in range(-5,6,2):
    r=int(8-abs(dy)*.8)
    for j in range(-r,r,2):
     extent=round(math.sqrt(max(0,r*r-j*j)))
     ox=center[0]+rng(-1,1)
     b(ox-extent,y+dy,center[2]+j,2*extent+1,2,2,shade(leaf,random.uniform(.86,1.10)*(1+.048*dy)))
   for _ in range(12):
    j=rng(-5,5);m=rng(-5,5)
    b(center[0]+j,y+5,center[2]+m,rng(1,3),rng(1,3),rng(1,3),shade(leaf,1.18))
def shrub(x,z,h=7):
 new('Salvia',(x-.9,0,z-.9),(15,h+5,15),.12)
 for k in range(15):
  dx=rng(2,10);dz=rng(2,10);dy=rng(3,h)
  v=c(LEAF,random.choice(['4c7327','598232','7a9137','838c2c']))
  b(dx,0,dz,1,dy,1,shade(v,.66));b(dx-1,dy//2,dz-1,4,dy//2+1,4,v)
  b(dx,dy,dz,rng(1,3),rng(1,3),2,shade(v,1.17))
  if k%3==0:b(dx+1,dy+2,dz,1,1,1,random.choice([ivory,gold,red]))
for x,z,h,p in [(-8.8,1.1,51,0),(-11,10,64,1),(-8,13,53,0),(8,13,68,1),(20,13,57,0),(23,-2,55,1),(15,-17,52,0),(-13,-16,56,1),(-20,-17,49,0),(-22,6,57,1),(-11,38,67,1),(7,36,56,0),(10,45,60,1),(-6,49,51,0)]:
 make_tree(x,z,h,p)
for x,z in [(-7,-1),(-8,-2),(-7,4),(5,-.8),(-5.2,-.7),(-9.5,-3.3),(6.9,6),(7,4.8),(11.3,5.3),(4.5,10.4),(5.7,11.2),(-4,13.4),(-5,13.7),(-7,14),(-4,34.4),(4.3,38.4),(6,39),(8,41),(-8.7,-14),(21,-14),(23,5)]:
 shrub(x,z,rng(5,9))
def van(x,z):
 new('Tug',(x,0,z),(32,32,58),.08)
 for X in [2,25]:
  for Z in [11,44]:
   for r in range(5):
    for k in range(-5,6):
     for j in range(-5,6):
      d=math.hypot(k,j)
      if d<5.4:b(X+r,5+k,Z+j,1,1,1,black if d>3 else zinc if d>1 else coal)
 b(6,5,4,20,4,50,coal)
 b(3,8,3,26,5,51,gold);b(2,8,2,28,2,2,zinc)
 b(4,11,3,24,5,12,gold);b(3,10,3,26,2,1,coal)
 for i in range(7,24,3):b(i,10,3,1,4,1,zinc)
 for i in [4,24]:b(i,12,2,4,3,2,light);b(i,8,54,4,2,1,red)
 b(3,10,14,26,6,17,gold)
 b(4,16,14,24,10,1,glass);b(4,16,30,24,10,1,glass)
 for i in [3,27]:
  b(i,16,14,2,10,17,glass)
  for j in [14,25,30]:b(i,16,j,2,10,2,gold)
  b(i,11,16,2,2,14,bone);b(i,14,23,2,1,4,coal)
  b(i,18,15,2,1,4,black)
  b(i-2 if i==3 else i+2,18,14,3,4,2,coal)
  b(i,14,34,2,6,21,red)
 b(2,26,13,28,2,20,bone)
 b(4,14,24,24,8,4,dark)
 b(3,12,32,26,2,23,dark);b(3,14,53,26,5,2,red)
 b(13,28,19,6,1,6,coal);b(14,29,20,4,2,4,c(GLOW,'f88825'))
 crate(7,14,39,12,10,10);barrel(22,14,39,4,12,blue,white)
 for i in range(5,28):b(i,11,54,1,1,2,black if i%5<2 else gold)
van(7.2,-3.6)
def freight(x,z,color):
 new('Freight',(x,0,z),(24,24,49))
 for x in [0,22]:
  b(x,0,0,1,24,49,color)
  for z in range(0,49,3):b(x,0,z,2,24,1,shade(color,.85))
 for y in (0,22):b(0,y,0,24,2,49,color)
 b(0,0,0,24,24,1,color);b(0,0,48,24,24,1,color)
 for x in (2,10,13,21):
  b(x,1,0,1,22,1,zinc);b(x,8,0,2,1,1,coal)
 letters('17',3,14,0,bone)
 for z in (2,14,34):crate(6,2,z,10,9,10)
freight(-17,0,c(IRON,'ba4930'))
freight(-21,1,c(IRON,'246166'))
def pile(name,x,z):
 new(name,(x,0,z),(28,22,14))
 crate(0,0,2);crate(9,0,2,9,9,8);crate(7,9,2)
 barrel(23,0,5,4,10,blue,white)
pile('Cargo',-11,-4.7);pile('Cargo',-14,6);pile('Cargo',-6,9);pile('Cargo',8,34);pile('Cargo',14,-17)
def fence(x,z,length):
 new('Fence',(x,0,z),(length,12,4))
 for i in range(0,length-1,11):b(i,0,0,2,11,2,coal);b(i,8,0,2,2,2,gold)
 b(0,8,1,length,2,2,timber);b(0,4,1,length,1,1,timber)
for x,z,l in [(-24,16,86),(-13,16,71),(3.3,16,82),(14,16,80),(-13,32,78),(3.5,32,73),(-22,-14,85),(-10,-14,80),(6,-14,70)]:fence(x,z,l)
def lamp(x,z):
 new('Mast',(x,0,z),(7,54,20))
 b(2,0,14,3,53,3,coal);b(1,0,13,5,8,5,zinc);b(1,4,13,5,2,5,gold)
 hline(2,41,15,0,10,-9,2,zinc)
 b(2,51,2,3,2,13,coal);b(1,50,1,5,3,7,coal);b(1,49,1,5,1,7,light)
for x,z in [(-10,11),(5,13),(22,-8),(-14,-7),(-6,34),(-12,47)]:lamp(x,z)

# Beacon data recorder, high visibility corner guards, rubberized shell
def recorder(label,pos):
 new(label,pos,(16,12,11),.04)
 resin=c(IRON,'e8871a')
 b(0,0,0,16,10,11,resin);b(0,6,0,16,1,11,black)
 for x in [0,14]:
  for z in [0,9]:
   b(x,0,z,2,10,2,coal);b(x,8,z,2,2,2,zinc)
 b(3,1,0,10,4,1,coal);b(4,2,0,8,2,1,c(GLOW,'5effc1'))
 b(4,10,4,2,2,3,coal);b(10,10,4,2,2,3,coal);b(4,11,4,8,1,3,coal)
 b(5,9,7,6,1,2,light)
 for x in (1,13):b(x,4,0,2,4,1,zinc)
recorder('LogA',(-3.55,4.56,2.22))
recorder('LogB',(13.84,1.18,8.12))
new('@Puck',(-.125,-.125,0),(10,10,5),.025)
b(0,0,1,10,10,3,coal);b(1,1,0,8,8,5,red)
for x in (2,6):b(x,1,0,2,8,5,black)
b(2,3,0,6,4,1,zinc);b(3,4,0,4,2,1,light)


def implements():
 global a
 a=blocks[1][4]
 # worn metal cheeks and rivets; leather collar
 for side in [0,11]:
  for y in [72,82]:
   for z in [13,23]:b(side,y,z,1,1,1,white)
  for z in [4,30]:
   for y in range(73,82,3):b(1+int(side>0)*9,y,z,1,1,2,shade(zinc,.53))
 for z in (0,35):
  b(3,73,z,6,1,1,c(IRON,'c3c6b7'));b(2,79,z,5,1,1,c(IRON,'858d89'))
 for j in range(12):
  b(rng(3,9),rng(46,57),15,1,rng(1,3),1,c(IRON,'d27c37'))
 b(3,44,15,7,2,8,coal)
 cyan=c(GLOW,'30e6ef')
 new('@Crab',(-.105,-.18,-.16),(23,32,53),.01)
 b(7,1,9,9,16,8,black)
 b(3,12,4,16,13,26,blue);b(2,13,3,18,11,9,coal)
 b(4,15,2,14,7,2,zinc);b(5,16,1,12,5,2,black)
 b(6,17,1,10,1,1,cyan)
 for j in (6,8,10,14):b(j,19,1,1,1,1,light)
 for x in [1,18]:
  b(x,14,12,4,10,18,coal)
  for j in range(14,30,4):b(x,16,j,4,5,2,cyan)
 b(5,10,20,12,3,32,black)
 for x in [1,18]:
  b(x,11,28,4,9,21,gold)
  b(x,11,48,4,15,4,zinc)
  b(x,24,48,4,4,4,cyan)
  for j in [31,37,43]:b(x,16,j,4,5,3,coal)
 b(5,25,14,13,2,12,coal)
 for x in [6,14]:b(x,27,16,3,4,9,red);b(x,30,17,3,1,7,cyan)
 new('@Cascade',(-.12,-.14,-.14),(24,31,54),.01)
 b(2,2,3,20,19,44,coal)
 for j in (5,20,41):b(1,1,j,22,21,4,gold)
 for x in (0,20):
  b(x,6,4,4,11,44,c(IRON,'9b4235'))
  for j in range(12,39,4):b(x,8,j,4,7,2,black)
 b(4,19,8,16,5,31,red);b(4,23,13,16,3,5,zinc)
 b(3,4,2,18,15,1,zinc);b(4,5,1,16,13,1,black)
 for i in range(3):
  for j in range(3):
   b(6+i*5,7+j*4,1,3,2,1,c(GLOW,'ff602d') if j<2 else light)
 b(7,22,38,10,8,2,black);b(8,22,38,8,7,2,glass);b(11,24,38,2,2,1,light)
 b(4,5,46,16,15,8,zinc)
 for x in [5,13]:
  for y in [6,13]:b(x,y,50,6,6,4,black)
implements()
