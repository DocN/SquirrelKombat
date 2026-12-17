using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.IO;
public partial class Game {
 [DllImport("winmm.dll",CharSet=CharSet.Unicode)] static extern int mciSendString(string cmd,System.Text.StringBuilder result,int size,IntPtr window);
 Dictionary<int,int> sounds=new Dictionary<int,int>();
 Dictionary<int,int> busy=new Dictionary<int,int>();
 int music,period;
 void LoopMusic(){if(music!=0&&busy.ContainsKey(music)&&Tick()>=busy[music]){
 mciSendString("play sk"+music+" from 0",null,0,IntPtr.Zero);busy[music]=Tick()+period;}}
 void Audio(int channel,int handle){
 if(test)return;if(channel==music)music=0;
 string alias="sk"+channel;
 if(busy.ContainsKey(channel)){mciSendString("close "+alias,null,0,IntPtr.Zero);busy.Remove(channel);}
 int id;if(!sounds.TryGetValue(handle,out id))return;
 string file=Path.GetFullPath("Sound/"+id+".wav");
 if(mciSendString("open \""+file+"\" type waveaudio alias "+alias,null,0,IntPtr.Zero)!=0)return;
 var s=new System.Text.StringBuilder(32);int ms;
 mciSendString("status "+alias+" length",s,32,IntPtr.Zero);
 int.TryParse(s.ToString(),out ms);
 busy[channel]=Tick()+ms*60/1000;
 if(id==1000){music=channel;period=Math.Max(1,ms*60/1000);}mciSendString("play "+alias,null,0,IntPtr.Zero);
 }
}
