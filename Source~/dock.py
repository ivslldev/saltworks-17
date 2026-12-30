# Port No 17 / lattice lifting plant, coaster, power and roadside detail.
def derrick():
 new('Derrick',(-24.5,0,8.5),(120,105,34),.19,49)
 rust=c(IRON,'c75c27');brace=c(LEG,'cf6427');lime=c(IRON,'e7a427')
 for x in (26,51):
  for z in (3,26):
   b(x-1,0,z-1,7,5,7,steel);b(x,5,z,5,44,5,brace)
   for y in (5,11,21,35):b(x,y,z,5,2,5,c(LEG,'ffcf68'))
   for j in range(4):b(x,6+j,z,5,1,5,c(LEG,'202329') if j%2 else brace)
 for y in (18,35,47):
  for x in [26,51]:b(x,y,3,5,2,28,steel)
  for z in [3,26]:b(26,y,z,30,2,5,steel)
 for z in (4,28):
  hline(30,7,z,22,28,0,2,rust);hline(30,35,z,22,-28,0,2,rust)
  hline(29,35,z,11,13,0,2,lime);hline(40,48,z,11,-13,0,2,lime)
 for x in [27,53]:
  hline(x,7,7,0,28,20,2,rust);hline(x,35,7,0,-28,20,2,rust)
 b(23,49,1,37,4,32,steel)
 b(26,53,3,30,2,28,lime)
 for i in range(23,58,4):b(i,53,1,1,5,1,coal)
 b(23,58,1,37,1,1,coal)
 # engine and asymmetric cab overhang
 b(28,55,6,18,9,19,red)
 for y in range(57,63,2):b(30,y,5,11,1,1,coal)
 b(45,55,3,13,12,12,lime);b(46,59,3,12,6,12,glass)
 for x in (45,51,57):b(x,59,3,1,6,1,coal);b(x,59,14,1,6,1,coal)
 for z in (3,8,14):b(57,59,z,1,6,1,coal)
 b(44,66,2,15,2,14,coal);b(56,65,2,2,1,1,light)
 b(45,55,2,13,3,1,red)
 for z in [11,21]:
  for y in (68,76):
   b(0,y,z,120,2,2,lime)
   for i in (0,6,108,114):b(i,y,z,3,2,2,white)
  for k in range(0,119,8):hline(k,68 if k%16==0 else 76,z,8,8 if k%16==0 else -8,0,2,rust)
  hline(26,68,z,14,30,0,2,lime);hline(40,98,z,15,-30,0,2,lime)
  hline(1,76,z,39,23,0,1,coal);hline(40,99,z,74,-22,0,1,coal)
 for x in (2,28,40,55,76,92,116):
  b(x,68,11,2,2,11,coal);b(x,76,11,2,2,11,rust)
 b(40,98,11,2,2,11,coal);b(39,100,15,4,2,3,c(GLOW,'ff4b22'))
 b(2,58,9,13,11,16,zinc)
 for x in range(2,15,4):b(x,58,8,1,11,18,coal)
 b(15,67,9,20,10,2,red);letters('17',21,69,8,bone)
 for x in [87,91]:b(x,30,16,1,39,1,coal)
 b(86,28,15,7,4,3,lime);b(89,24,16,1,4,1,black);b(89,24,16,4,1,1,black);b(92,25,16,1,2,1,black)
 for x in [29,34]:b(x,3,2,1,50,1,coal)
 for y in range(4,53,3):b(29,y,2,6,1,1,zinc)
derrick()
def lighter():
 new('Coaster',(-13,-3.25,17.6),(36,51,89),.15)
 hull=c(IRON,'1b4852')
 for z in range(89):
  gap=max(1,round(1+max(0,z-70)*.69),round(1+max(0,6-z)*.44))
  b(gap,0,z,36-2*gap,11,1,hull)
  for x in [gap,34-gap]:
   b(x,9,z,2,5,1,red);b(x,14,z,2,4,1,hull);b(x,18,z,2,1,1,bone)
  b(gap+2,11,z,max(1,32-2*gap),1,1,shade(timber,random.uniform(.83,1.1)))
 for z in (3,19,42,62):
  for x in [0,34]:
   b(x,10,z,2,7,6,coal);b(x,10,z,2,2,6,black)
   b(x,12,z,2,3,6,hull);b(x,13,z,2,1,2,coal)
 b(3,13,1,30,4,2,hull)
 # wheelhouse
 b(6,12,8,24,16,22,ivory)
 b(8,20,8,20,6,22,glass)
 for x in [6,12,18,24,29]:b(x,20,8,1,6,22,coal)
 b(5,27,7,26,2,24,red)
 b(14,29,11,5,8,6,coal);b(14,34,11,5,2,6,red)
 b(16,29,24,2,21,2,coal);b(8,42,24,17,1,1,coal)
 b(15,49,23,4,2,4,light)
 hline(16,42,24,0,-27,46,1,coal)
 for i in range(12):b(18+i,44-round(i*.23),24,1,5,1,red if i%12<7 else bone)
 for z in (35,50):
  for x in (7,19):crate(x,12,z,10,rng(7,13),12)
 for x in (10,18,26):barrel(x,12,67,3,8,blue,white)
 for z in [35,72]:
  for x in (4,29):b(x,12,z,3,9,3,coal)
 # visible work lights & liferings
 for x in [8,25]:
  b(x,25,30,3,1,1,light)
  b(x,13,6,5,5,2,red);b(x+1,14,6,3,3,2,ivory)
lighter()
def wire():
 # Thin paired feeder wires sag over the road. Each pair is part of a single destructible volume.
 new('Line',(-21,0,-13.875),(339,58,8),.125)
 for x in [2,106,214,332]:
  b(x-1,0,2,3,55,3,dark);b(x-2,0,1,5,5,5,zinc)
  b(x-2,48,0,5,2,8,coal);b(x-2,38,0,5,8,8,blue)
  for j in [0,6]:b(x,50,j,1,4,1,ivory)
  b(x,14,2,3,2,3,white)
 for start,end in ((2,106),(106,214),(214,332)):
  for z in (0,6):
   for x in range(start,end+1):
    f=(x-start)/(end-start);sag=round((7+z*.25)*4*f*(1-f))
    b(x,52-sag,z,1,2,1,coal)
wire()
def stop(x,z):
 new('Guide',(x,0,z),(18,4,5),.1)
 b(0,0,0,18,3,5,c(ROCK,'7d7d70'))
 for i in range(18):b(i,2,0,1,2,5,black if i%6<3 else gold)
for x,z in [(-9,-5.1),(-6,-5.2),(3.6,-5.12),(12,4),(16,4)]:stop(x,z)
def sign():
 new('Prices',(20.3,0,-5.57),(32,61,7),.095)
 for x in [2,26]:b(x,0,2,3,57,4,coal);b(x-2,0,0,6,3,7,zinc)
 b(0,15,0,32,43,6,red)
 b(0,15,0,32,27,1,coal)
 letters('АЗС',5,45,0,bone,2)
 for i,s in enumerate(['95','98','D ']):
  letters(s,2,34-8*i,0,gold)
  letters(['127','132','115'][i],17,34-8*i,0,light)
 b(0,59,0,32,1,5,light);b(0,58,0,32,1,1,coal)
sign()
def patio(x,z):
 new('Garden',(x,0,z),(45,18,28),.075)
 for i in range(4):b(9,10,6+i*4,26,2,3,warm)
 for x in [11,30]:
  hline(x,0,3,0,9,14,2,dark);hline(x,0,19,0,9,-14,2,dark);b(x,4,1,2,1,25,coal);b(x,9,6,2,1,16,coal)
 for z in (1,21):b(7,5,z,30,2,4,timber)
 b(16,12,10,2,4,2,red);b(20,12,11,2,3,2,ivory)
patio(10,3.5);patio(17,3.55)
def reeds(x,z):
 new('Dune',(x,0,z),(45,9,19),.093)
 for i in range(74):
  ix=rng(1,43);iz=rng(1,17)
  h=rng(1,5)
  leaf=c(LEAF,random.choice(['68863e','778632','be9f49','8a9d36']))
  b(ix,0,iz,1,h,1,leaf);b(ix+1,h//2,iz,1,h//2+1,1,shade(leaf,1.19))
  if i%11==0:b(ix,h,iz,1,1,1,ivory)
for x,z in [(-10,-3),(-11,12),(4,13),(-22,-22),(-14,-17),(10,-20),(19,-16),(-6,14),(6,37),(-10,35),(21,10),(4.8,10)]:
 reeds(x,z)
def pump_cart(x,z):
 new('Fire cart',(x,0,z),(17,27,15),.066)
 for X in [1,13]:b(X,0,5,3,7,7,black);b(X,2,6,3,3,4,zinc)
 barrel(8,3,7,5,18,red,coal)
 barrel(8,21,7,2,3,coal,zinc)
 b(6,24,5,5,2,10,red)
 b(4,8,2,8,8,2,ivory)
 b(7,9,1,2,6,1,red);b(5,11,1,6,2,1,red)
 b(12,9,3,1,15,2,coal);b(8,23,3,5,1,2,black)
pump_cart(-4.92,-1.38);pump_cart(10.25,-2.7)
# Interior electrics and an overhead chain hoist. All belong to the structure.
a=blocks[0][4]
for x in (38,58):
 b(x,20,52,1,5,1,zinc);b(x,20,48,1,2,6,coal)
b(31,20,48,38,2,2,gold)
for x in range(32,68,4):b(x,20,48,2,2,1,coal)
b(60,17,47,4,3,4,red);b(61,11,48,1,6,1,zinc);b(61,10,48,3,1,1,gold)
for x in (25,32,39,46,53):
 b(x,18,56,4,2,2,bone)
 b(x,19,56,2,1,1,coal)
for x in (7,50,94):
 for z in (7,62):b(x,14,z,2,1,2,c(LEG,'ffcf4a'))
b(8,9,24,1,10,6,red)
b(9,11,25,1,6,4,ivory)
b(10,14,25,1,1,4,red)
# Storefront sconces, eave brackets, industrial service cables
for x in [12,32,64,88]:
 b(x,48,3,2,3,3,bone)
for j in range(88):
 b(j+8,24-round(1.75*math.sin(j*.071)),1,1,2,1,coal)
for x in (8,52,94):b(x,24,1,1,1,3,coal)
