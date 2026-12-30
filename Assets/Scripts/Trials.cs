using UnityEngine;
using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
public partial class Pier {
    Vector2 steer;bool runTest,hop,lowTest;
    string tests;
    List<float> timings=new List<float>(12000);
    bool timing;
    float startTrace;
    string trace;
    void Measure(){
        if(timing)timings.Add(Time.unscaledDeltaTime*1000);
    }
    void EndTrace(){
        if(!timing||timings.Count==0)return;
        timing=false;
        float period=Time.realtimeSinceStartup-startTrace;
        var path=Path.Combine(tests,trace+".csv");
        using(var file=new StreamWriter(path)){
            file.WriteLine("frame,ms");
            for(int i=0;i<timings.Count;i++)file.WriteLine(i+","+timings[i].ToString("F3",CultureInfo.InvariantCulture));
        }
        timings.Sort();
        string line=$"{DateTime.UtcNow:O} {trace} {Screen.width}x{Screen.height} {timings.Count} frames / {period:F2}s FPS {timings.Count/period:F1} median {timings[timings.Count/2]:F2}ms p95 {timings[(int)(timings.Count*.95f)]:F2}ms p99 {timings[(int)(timings.Count*.99f)]:F2}ms max {timings[timings.Count-1]:F1}ms";
        Debug.Log(line);File.AppendAllText(Path.Combine(tests,"samples.txt"),line+Environment.NewLine);
    }
    IEnumerator Drive(){
        tests=Path.GetFullPath(Path.Combine(Application.dataPath,"../../Tests~"));
        Directory.CreateDirectory(tests);
        string fname=Path.Combine(tests,"control");
        yield return new WaitForSecondsRealtime(.5f);
        Debug.Log($"DISPLAY {Screen.fullScreenMode} {Screen.width}x{Screen.height} desktop {Display.main.systemWidth}x{Display.main.systemHeight}");
        while(true){
            if(File.Exists(fname)){
                string[] lines=File.ReadAllLines(fname);File.Delete(fname);
                foreach(string line in lines){
                    if(string.IsNullOrWhiteSpace(line))continue;
                    var w=line.Trim().Split(' ');
                    float F(int i)=>float.Parse(w[i],CultureInfo.InvariantCulture);
                    Vector3 V(int i)=>new Vector3(F(i),F(i+1),F(i+2));
                    switch(w[0]){
                        case "reset":ResetMap();break;
                        case "begin":timing=true;trace=w[1];timings.Clear();startTrace=Time.realtimeSinceStartup;break;
                        case "end":EndTrace();break;
                        case "take":Interact();break;
                        case "speed":ToggleSpeed();break;
                        case "show":testTab=F(1)>0;break;
                        case "pause":Pause(F(1)>0);break;
                        case "hand":handCamera.enabled=F(1)>0;break;
                        case "pieces":
                            foreach(var item in pieces)if(item&&item.body&&item.body.mass>50)Debug.Log($"Piece {item.body.worldCenterOfMass:F2} {item.body.mass:F1} kg {item.transform.eulerAngles:F1}");
                            break;
                        case "gps":for(int j=0;j<2;j++)Debug.Log($"Target {j} {recorders[j].worldCenterOfMass:F3} done {secured[j]} near {near}");break;
                        case "at":Place(V(1),F(4),F(5));break;
                        case "look":yaw=F(1);pitch=F(2);break;
                        case "aim":
                            var e=Quaternion.LookRotation(V(1)-cam.transform.position).eulerAngles;
                            yaw=e.y;pitch=Mathf.DeltaAngle(0,e.x);break;
                        case "walk":steer=new Vector2(F(1),F(2));runTest=w.Length>4;yield return new WaitForSeconds(F(3));steer=Vector2.zero;runTest=false;break;
                        case "go":{
                            float limit=Time.time+(w.Length>3?F(3):3);
                            Vector2 dst=new Vector2(F(1),F(2));
                            while(Time.time<limit){
                                var step=dst-new Vector2(pawn.position.x,pawn.position.z);
                                if(step.magnitude<.045f)break;
                                yaw=Mathf.Atan2(step.x,step.y)*Mathf.Rad2Deg;
                                steer=Vector2.up*Mathf.Clamp01(step.magnitude*5);
                                yield return null;
                            }
                            steer=Vector2.zero;yield return new WaitForSeconds(.08f);break;
                        }
                        case "jump":hop=true;yield return null;hop=false;break;
                        case "low":lowTest=F(1)>0;break;
                        case "use":Use();break;
                        case "det":Detonate();break;
                        case "release":Release();break;
                        case "light":SetHour((int)F(1));break;
                        case "torch":torch=F(1)>0;break;
                        case "tool":tool=(int)F(1);break;
                        case "hud":hidden=F(1)==0;break;
                        case "wait":yield return new WaitForSecondsRealtime(F(1));break;
                        case "shot":
                            string file=Path.Combine(tests,"../Shots/"+w[1]+".png");
                            ScreenCapture.CaptureScreenshot(file);yield return new WaitForEndOfFrame();break;
                        case "quit":Application.Quit();yield break;
                    }
                    yield return null;
                    string aim=Aim(100,out var hit)?hit.point.ToString("F2")+" "+hit.collider.name:"-";
                    Debug.Log($"TRIAL {line} | {pawn.position:F3} {yaw:F1} {pitch:F1} | aim {aim} | legs {atlas.LegStrength(out _)} damage {damage} chunks {pieces.Count}");
                }
                Debug.Log("TRIAL END");
            }
            yield return new WaitForSecondsRealtime(.1f);
        }
    }
}
