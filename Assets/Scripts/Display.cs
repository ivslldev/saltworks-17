using UnityEngine;
using System;
using System.Collections.Generic;
public partial class Pier {
    // All panel shapes, instrument marks and pictograms are drawn at the display resolution.
    Font typeface,heavy;
    Dictionary<int,GUIStyle> styles=new Dictionary<int,GUIStyle>();
    static readonly Color ink=new Color(.046f,.074f,.084f,.91f),muted=new Color(.74f,.79f,.77f),paper=new Color(.98f,.969f,.90f),amber=new Color(1,.73f,.204f),safe=new Color(.36f,1,.79f);
    Texture2D fade;
    float sw,sh,ui;
    bool testTab;
    readonly string[] itemTitles={"Кувалда","Шквал","Радиозаряд","Захват","Каскад"};
    readonly string[] details={"Разбивает материал в точке удара","Ударная волна • без перезарядки","ЛКМ закрепить   /   ПКМ подорвать","Держите ЛКМ   /   ПКМ бросить","ЛКМ   /   залп из девяти зарядов"};
    readonly string[] controls={"W A S D","Shift  /  Ctrl","Пробел","ЛКМ","ПКМ","1  –  5","E","Tab","T","H   /   F2","F5   /   F3","Backspace","R  /  M","L  /  F"};
    readonly string[] actions={"Движение","Бег  /  пригнуться","Прыгнуть или выйти из воды","Удар, выстрел, установка","Подорвать заряды или бросить","Смена инструмента","Забрать или подключить","Цели и расстояния","Замедление времени","Скрыть интерфейс  /  инструмент","Снимок  /  частота кадров","Вернуться ко входу","Начать заново  /  звук","Время суток  /  фонарь"};
    partial void InitHud(){
        typeface=Font.CreateDynamicFontFromOSFont(new[]{"Segoe UI","Arial"},28);
        heavy=typeface;
        fade=new Texture2D(128,1,TextureFormat.RGBA32,false);
        for(int x=0;x<128;x++)fade.SetPixel(x,0,new Color(1,1,1,Mathf.SmoothStep(1,0,x/128f)));
        fade.Apply();fade.wrapMode=TextureWrapMode.Clamp;
    }
    void Fill(float x,float y,float w,float h,Color color,bool grad=false){
        GUI.color=color;GUI.DrawTexture(new Rect(x,y,w,h),grad?fade:Texture2D.whiteTexture);GUI.color=Color.white;
    }
    void Line(float x,float y,float x2,float y2,float width,Color col){
        Matrix4x4 mat=GUI.matrix;
        var pivot=new Vector3(x,y,0);
        GUI.matrix=mat*Matrix4x4.TRS(pivot,Quaternion.Euler(0,0,Mathf.Atan2(y2-y,x2-x)*Mathf.Rad2Deg),Vector3.one)*Matrix4x4.Translate(-pivot);
        Fill(x,y-width*.5f,Mathf.Sqrt(Mathf.Pow(x2-x,2)+Mathf.Pow(y2-y,2)),width,col);
        GUI.matrix=mat;
    }
    void Label(string text,float x,float y,float w,int size,Color color,bool bold=false,TextAnchor anchor=TextAnchor.MiddleLeft,bool shadow=false){
        int key=size+(bold?100:0)+((int)anchor)*1000;
        if(!styles.TryGetValue(key,out var style)){
            style=new GUIStyle(GUI.skin.label);
            style.alignment=anchor;style.padding=new RectOffset(0,0,0,0);style.margin=new RectOffset();
            style.font=bold?heavy:typeface;style.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;style.fontSize=size;style.wordWrap=false;
            style.normal.textColor=Color.white;style.clipping=TextClipping.Overflow;
            styles.Add(key,style);
        }
        Rect r=new Rect(x,y,w,Mathf.Ceil(size*1.45f));
        if(shadow){
            r.y+=2;GUI.color=ink;GUI.Label(r,text,style);r.y-=2;
        }
        GUI.color=color;GUI.Label(r,text,style);GUI.color=Color.white;
    }
    void Glyph(float x,float y,int i,Color c){
        if(i==0){
            Line(x-9,y+11,x+4,y-6,4,c);
            Line(x-3,y-12,x+13,y,9,c);
        }else if(i==1){
            Fill(x-15,y-6,23,10,c);Fill(x+9,y-7,4,12,c);Fill(x-10,y+5,6,7,c);
            Fill(x+1,y+5,4,4,c);Fill(x-7,y-9,8,2,c);
        }else if(i==3){
            Fill(x-13,y-10,6,18,c);Fill(x+7,y-10,6,18,c);Fill(x-10,y+5,20,7,c);
            Fill(x-13,y-5,6,2,amber);Fill(x+7,y-5,6,2,amber);
        }else if(i==4){
            for(int k=-1;k<=1;k++)for(int j=-1;j<=1;j++)Fill(x+8*k-3,y+8*j-3,6,6,c);
        }else{
            Fill(x-9,y-8,18,20,c);Fill(x-5,y-11,10,2,c);
            Fill(x-5,y-4,10,4,amber);Line(x+5,y-8,x+10,y-15,3,c);
        }
    }
    void Target(Vector3 world,string name,Color col,bool full){
        Vector3 p=cam.WorldToScreenPoint(world);
        float dist=Vector3.Distance(world,cam.transform.position);
        if(!full&&dist>6)return;
        float x=p.x/ui,y=(Screen.height-p.y)/ui;
        if(p.z<=0){if(!full)return;x=Vector3.Dot(cam.transform.right,world-cam.transform.position)>0?sw-85:85;y=sh/2;}
        x=Mathf.Clamp(x,85,sw-85);y=Mathf.Clamp(y,104,sh-128);
        var m=GUI.matrix;var pivot=new Vector3(x,y,0);
        GUI.matrix=m*Matrix4x4.TRS(pivot,Quaternion.Euler(0,0,45),Vector3.one)*Matrix4x4.Translate(-pivot);
        Fill(x-9,y-9,18,18,ink);Fill(x-7,y-7,14,14,col);Fill(x-4,y-4,8,8,ink);
        GUI.matrix=m;
        if(full){
            Fill(x-83,y-46,166,24,ink);
            Label(name+"   "+Mathf.CeilToInt(dist)+" м",x-82,y-44,164,14,col,true,TextAnchor.MiddleCenter);
        }
    }
    bool Button(string caption,float x,float y,float width,bool highlight=false){
        var rect=new Rect(x,y,width,44);
        bool hover=rect.Contains(Event.current.mousePosition);
        Fill(x,y,width,44,highlight?(hover?paper:amber):(hover?new Color(1,1,1,.19f):new Color(1,1,1,.08f)));
        Label(caption,x,y+9,width,17,highlight?ink:paper,true,TextAnchor.MiddleCenter);
        return GUI.Button(rect,GUIContent.none,GUIStyle.none);
    }
    void PauseMenu(){
        Fill(0,0,sw,sh,new Color(.015f,.03f,.045f,.68f));
        float x=sw*.5f-433,y=sh*.5f-312;
        Fill(x,y,866,624,new Color(.055f,.098f,.112f,.98f));Fill(x,y,866,4,amber);
        Label("СОЛЯНАЯ ПРИСТАНЬ    /    17",x+35,y+27,378,16,amber,true);
        Label("Пауза",x+33,y+52,330,45,paper,true);
        Label("Маршрут",x+36,y+138,342,20,paper,true);
        Label("Достаньте самописцы из мастерской",x+36,y+172,347,16,muted);
        Label("и бара за АЗС. Верните сигнал маяка.",x+36,y+196,347,16,muted);
        Label("Жёлтые стойки держат перекрытия.",x+36,y+220,347,16,muted);
        Label("Чувствительность мыши",x+36,y+267,285,16,paper,true);
        Label((sensitivity/1.82f).ToString("0.0")+"×",x+310,y+267,48,16,amber,true,TextAnchor.MiddleRight);
        sensitivity=GUI.HorizontalSlider(new Rect(x+36,y+302,322,20),sensitivity,.45f,4.3f);
        Label("Громкость",x+36,y+334,285,16,paper,true);
        float level=GUI.HorizontalSlider(new Rect(x+36,y+367,322,20),rangeLevel,0,1);
        if(level!=rangeLevel){mute=false;rangeLevel=level;AudioListener.volume=level;}
        if(Button("Продолжить",x+36,y+416,322,true))Pause(false);
        if(Button("Восстановить карту",x+36,y+473,322)){Pause(false);ResetMap();}
        if(Button("Выйти",x+36,y+530,322)){
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying=false;
#else
            Application.Quit();
#endif
        }
        Fill(x+394,y+38,1,546,new Color(1,1,1,.14f));
        Label("Управление",x+426,y+33,340,24,paper,true);
        for(int j=0;j<controls.Length;j++){
            float sy=y+86+j*35;
            Label(controls[j],x+427,sy,112,15,amber,true);
            Label(actions[j],x+552,sy,301,15,paper);
        }
    }
    partial void Overlay(){
        if(!cam||!game)return;
        ui=Mathf.Clamp(Mathf.Min(Screen.height/850f,Screen.width/1250f),.58f,2.3f);
        sw=Screen.width/ui;sh=Screen.height/ui;
        Matrix4x4 old=GUI.matrix;GUI.matrix=Matrix4x4.Scale(new Vector3(ui,ui,1));
        if(paused){PauseMenu();GUI.matrix=old;return;}
        if(Event.current.type!=EventType.Repaint){GUI.matrix=old;return;}
        bool full=testTab||Input.GetKey(KeyCode.Tab);
        float mid=sw*.5f,cy=sh*.5f;
        Color accent=powered?safe:amber;
        Fill(28,27,256,65,ink);Fill(284,27,93,65,ink,true);
        Fill(28,27,4,65,accent);
        Label("ПРИСТАНЬ   /   17",47,32,205,13,accent,true);
        Label(powered?"Маяк в эфире":recovered<2?"Самописцы   "+recovered+" / 2":"К маяку",46,52,221,21,paper,true);
        Fill(247,49,42,20,new Color(1,1,1,.125f));
        Label("TAB",247,50,42,12,muted,true,TextAnchor.MiddleCenter);
        if(full){
            Fill(28,101,352,183,ink);Fill(380,101,92,183,ink,true);
            Label("ВОССТАНОВИТЬ СИГНАЛ",46,114,285,14,amber,true);
            string[] steps={"Мастерская  /  второй этаж","Бар за АЗС  /  стойка","Подключить передатчик у маяка"};
            for(int i=0;i<3;i++){
                bool done=i<2?secured[i]:powered;
                float ry=145+29*i;
                Fill(47,ry+7,10,10,done?safe:muted);
                if(!done)Fill(49,ry+9,6,6,ink);
                Label(steps[i],71,ry,309,16,done?safe:paper);
            }
            Label("Из воды на берег — удерживайте Пробел",46,242,337,15,muted);
            Fill(28,295,352,108,ink);Fill(380,295,92,108,ink,true);
            Label("ИСПЫТАНИЯ",46,307,280,14,amber,true);
            Label("Фасад",46,345,98,16,roofLost?safe:paper,true);
            Label("АЗС",162,345,92,16,fuelLost?safe:paper,true);
            Label("Мост",265,345,112,16,viaductLost?safe:paper,true);
            for(int j=0;j<3;j++)Fill(46+j*109,378,88,4,(j==0?roofLost:j==1?fuelLost:viaductLost)?safe:new Color(1,1,1,.15f));
        }
        if(!powered){
            for(int j=0;j<2;j++)if(!secured[j]&&near!=j)Target(recorders[j].worldCenterOfMass+Vector3.up*.42f,j==0?"ПОРТ":"БАР",safe,full);
            if(recovered==2||full)Target(terminal,"МАЯК",amber,full||recovered==2);
        }
        for(int j=0;j<charges.Count;j++)if(charges[j])Target(charges[j].position,"ЗАРЯД",amber,full);
        Fill(28,sh-84,55,55,amber);
        Glyph(55,sh-56,tool,ink);
        Fill(83,sh-84,168,55,ink);Fill(251,sh-84,114,55,ink,true);
        Label(itemTitles[tool]+(tool==2?"   "+charges.Count:""),99,sh-82,200,20,paper,true);
        for(int j=0;j<5;j++)Fill(101+23*j,sh-45,19,3,j==tool?amber:new Color(1,1,1,.3f));
        if(full||tool>=2){
            Fill(28,sh-121,294,31,ink);Label(details[tool],40,sh-117,279,15,paper);
        }
        if(near>=0){
            string message=near==2?"Включить маяк":"Забрать самописец";
            Fill(mid-124,sh*.69f,248,46,ink);Fill(mid-116,sh*.69f+7,32,32,amber);
            Label("E",mid-116,sh*.69f+9,32,18,ink,true,TextAnchor.MiddleCenter);
            Label(message,mid-72,sh*.69f+9,197,18,paper,true);
        }
        if(powered&&Time.time-started-wonTime<8){
            Fill(mid-228,80,456,95,ink);Fill(mid-228,80,456,3,safe);
            Label("СИГНАЛ ВОССТАНОВЛЕН",mid-214,92,428,24,safe,true,TextAnchor.MiddleCenter);
            Label($"Время  {Mathf.FloorToInt(wonTime/60):00}:{Mathf.FloorToInt(wonTime%60):00}     /     Свободная игра",mid-208,135,416,17,paper,false,TextAnchor.MiddleCenter);
        }else if(toastEnd>Time.unscaledTime){
            Fill(mid-226,79,452,42,ink);
            Label(toast,mid-225,88,450,16,safe,true,TextAnchor.MiddleCenter);
        }
        if(stats){
            Fill(sw-207,27,178,73,ink);
            Label(Mathf.RoundToInt(fps)+" FPS",sw-194,33,148,21,safe,true);
            Label($"{damage:N0}   вокселей",sw-194,67,148,14,paper);
        }
        if(slow)Label("× 0.28",sw-167,sh-72,132,24,amber,true,TextAnchor.MiddleRight,true);
        if(Time.time-started<13||full){
            Fill(sw-293,sh-64,265,35,new Color(.02f,.04f,.05f,.68f));
            Label("1 – 5   Инструменты    /    Esc   Меню",sw-290,sh-58,260,15,paper,true,TextAnchor.MiddleCenter);
        }
        if(ThrowReady)Label(Mathf.RoundToInt(claw.body.mass)+" кг",mid-100,cy+39,200,17,safe,true,TextAnchor.MiddleCenter,true);
        if(tool==4&&(pending.Count>0||Time.time<delay)){
            Fill(mid-52,cy+28,104,6,ink);Fill(mid-50,cy+30,100*Mathf.Clamp01((Time.time-lastSalvo)/2.6f),2,amber);
        }
        Fill(mid-3,cy-3,6,6,ink);Fill(mid-2,cy-2,4,4,paper);
        GUI.matrix=old;
    }
}
