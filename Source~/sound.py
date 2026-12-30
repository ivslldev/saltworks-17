# Original foley: filtered noise impulses, damped physical resonances & Doppler sweeps.
import numpy as np
from scipy.signal import butter,sosfilt
from scipy.io import wavfile
from pathlib import Path
root=Path(__file__).resolve().parents[1]/'Assets'/'Resources'/'FX'
root.mkdir(parents=True,exist_ok=True)
random=np.random.default_rng(825)
R=44100
def begin(length):
 global t,y
 t=np.arange(int(R*length))/R
 y=np.zeros_like(t)
def noise(lo=40,hi=1000):
 q=random.standard_normal(len(t))
 q=sosfilt(butter(2,[lo,hi],fs=R,btype='band',output='sos'),q)
 return q/max(.001,q.std())
def add(w,dt=0):
 n=int(R*dt)
 if len(t)>n:y[n:]+=w[:len(t)-n]
def bump(d,a=.002):return np.exp(-t/d)*(1-np.exp(-t/a))
def ring(f,d,g,dt=0,drop=0):
 add(np.sin(2*np.pi*(f*t+drop*.055*(1-np.exp(-t/.055))))*bump(d,.0007)*g,dt)
def hiss(lo,hi,decay,g,dt=0,attack=.0004):
 add(noise(lo,hi)*bump(decay,attack)*g,dt)
def save(key,drive=1.4,echoes=False):
 x=y.copy()
 if echoes:
  for delay,amp in [(.037,.28),(.053,.19),(.086,.16),(.174,.11),(.219,.09),(.295,.058),(.416,.03),(.49,.023)]:
   ix=int(delay*R)
   if ix<len(t):x[ix:]+=y[:-ix]*amp
 x=np.tanh(x*drive/np.max(abs(x)))
 x*=np.minimum(1,(t[-1]-t)*120)
 wavfile.write(str(root/(key+'.wav')),R,(x*30000).astype('<i2'))
begin(.27)
hiss(145,870,.057,1,0,.073);hiss(700,2100,.047,.46,.063,.022)
ring(110,.074,.07,.05,82)
save('swing')
for name,base in [('brick',118),('timber',220),('iron',420)]:
 begin(1.16)
 ring(67,.081,.51,0,112)
 hiss(135,1100,.045,.91);hiss(1050,8600,.023,.58)
 for f,g,d in [(base,.65,.065),(base*1.67,.32,.105),(base*3.41,.19,.084),(base*5.83,.14,.066)]:
  ring(f,d*(2.9 if name=='iron' else .82),g)
 if name=='iron':ring(2374,.37,.16);ring(1515,.18,.18)
 q=noise(700 if name=='timber' else 400,4700)
 for i in range(24 if name!='iron' else 6):
  moment=random.uniform(0,.52)**1.28
  gain=random.uniform(.1,.44)*np.exp(-3*moment)
  add(np.roll(q,i*300)*bump(random.uniform(.004,.035))*gain,moment)
  ring(random.uniform(240,1700),.033,gain*.72,moment)
 if name=='timber':
  for i in range(12):ring(random.uniform(340,740),.026,.35,.015*i,140)
 save(name,2.23,True)
begin(1.7)
hiss(330,5000,.091,.82);ring(192,.078,.48,0,280)
for k in range(57):
 f=random.uniform(1740,11000)
 dt=random.uniform(0,.81)**1.4
 ring(f,random.uniform(.016,.116),random.uniform(.045,.31),dt)
 ring(f*.784,.043,.116,dt+.068)
save('glass',1.9,True)
begin(3.6)
hiss(80,390,.24,1.22);hiss(365,6000,.095,1.45)
hiss(34,86,.57,1.81,.025,.04);hiss(60,500,.45,1.28,.06,.074)
ring(32,.286,1.54,0,130)
for j in range(8):hiss(52,500,.154,.59,random.uniform(.115,.645),.035)
for j in range(28):
 dt=random.uniform(.2,1.73)
 ring(random.uniform(280,870),.04,random.uniform(.05,.34),dt,125)
save('boom',2.53,True)
begin(2.76)
hiss(38,153,.65,.78,0,.071);hiss(110,1000,.43,.58,0,.09)
ring(101,.27,.31,.02,-27)
for i in range(19):
 dt=random.uniform(0,1.69)
 hiss(120,rng:=random.uniform(1000,5000),random.uniform(.014,.101),.30,dt)
 ring(rng*.19,.046,.24,dt)
save('fall',1.67,True)
begin(.32)
hiss(500,3500,.01,.43);ring(880,.047,.53,.05);ring(1750,.035,.13,.05)
save('arm')
begin(.54)
ring(1120,.116,.42);ring(1740,.087,.31,.085);hiss(4100,11000,.045,.036)
save('signal')
for k in range(3):
 begin(.49)
 hiss(62,254,.036,.64);hiss(230,990,.036,.6,.063)
 hiss(900,4800,.033,.12,.034,.014);ring(random.uniform(105,164),.034,.2)
 save('step'+str(k),1.35)
begin(.82)
hiss(72,420,.17,.45);hiss(600,7300,.104,.56,.095,.013)
for i in range(20):ring(random.uniform(623,1250),.036,.25,random.uniform(.07,.27),-300)
save('splash')
begin(1.07)
hiss(1200,6600,.041,.64);hiss(540,770,.074,.22,.024)
ring(237,.061,.67,.03,177)
ring(107,.067,.32,.18)
save('launch',1.48,True)
begin(12)
for j in range(65):
 time=random.uniform(0,11.3)
 hiss(800,4900,random.uniform(.002,.035),random.uniform(.05,.41),time)
add((noise(75,950)*.093+noise(70,290)*.064)*(.8+.25*np.sin(t*3.6)+.16*np.sin(t*6.14)))
save('burn',1.22)
begin(24)
add(noise(40,186)*.14*(.9+.12*np.sin(t*1.57)+.16*np.sin(t*.524)))
add(noise(476,4621)*(.047+.028*np.sin(t*2.094)+.017*np.sin(t*1.047)))
add(noise(125,540)*(.116+.049*np.sin(t*2.1)+.05*np.cos(t*1.047)))
for dt in [4,4.82,14.22,15.13,15.94]:
 f=random.uniform(850,1300)
 dur=random.uniform(.32,.59)
 n=int(dur*R);r=t[:n]/dur
 wave=2*np.pi*(f*t[:n]+.019*f*np.sin(r*3.14))
 y[int(dt*R):int(dt*R)+n]+=(np.sin(wave)*.18+np.sin(wave*2)*.043)*np.sin(r*np.pi)**2
for dt in (1.7,9.2,19.4):
 for f in (320,565,766):ring(f,1.28,.056,dt)
save('coast',1.19)
# Stress groan of loaded beams. Short stresses excite decreasing resonances.
begin(1.86)
hiss(50,160,.47,.38,.014,.038)
for j in range(42):
 dt=.043+.97*(j/42)**1.6+random.uniform(0,.016)
 amp=(1-j/43)*.5
 f=119+41*np.cos(j*.135)+random.uniform(-8,8)
 hiss(370,1800,.014,amp*.6,dt)
 ring(f,.086,amp,dt,44)
 ring(f*2.82,.055,amp*.39,dt,99)
for j in range(3):
 dt=(.22,.47,.9)[j]
 hiss(120,720,.034,.61,dt)
 ring(97,.11,.43,dt,72)
save('strain',1.63,True)
print(len(list(root.glob('*.wav'))),'rendered effects')
