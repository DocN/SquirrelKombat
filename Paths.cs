using System;
using System.Drawing;
using System.IO;
class Paths {
 static void Main(){
 for(int m=0;m<6;m++){
 int press=0,n=0,count=0;var g=new Game();g.test=true;g.Init();
 g.Mouse=()=>n<200?new Point(81,410):n<244&&m>=4?(n<227?new Point(115,42):new Point(560,m==4?32:178)):n<250?(m==0?new Point(115,42):new Point(560,m==1?80:m==2?130:32)):n<400?new Point(560,425):new Point(320,235);
 g.Down=k=>k==1&&((n>=160&&n<166)||(n>=215&&n<219)||(m>=4&&n>=232&&n<235)||(n>=268&&n<275)||(n==440&&press++<1));
 g.Controller=i=>n==240?4:n>480?new[]{0,1,4,8,2,0,32,16,64}[(n/8+i)%9]:0;
 g.Trace=name=>{if(++count>800000)throw new Exception(name);};
 g.Present=img=>{n++;if(n==255||n==420||n==750){Console.WriteLine(m+" "+n+" Players="+g.H(0x10e278)+" Mode="+g.H(0x108000-0x59ca)+" Char="+g.H(0x10e270));if(n==750&&(g.H(0x10e278)!=(m==0||m>=4?2:1)||g.H(0x108000-0x59ca)!=new[]{2,1,2,0,0,3}[m]||g.H(0x10e270)!=1))throw new Exception("Wrong game state");}if(n>750)throw new OperationCanceledException();};
 try{g.F1c_main();}catch(OperationCanceledException){}if(n!=751)throw new Exception("Early exit");
 }
 }}


