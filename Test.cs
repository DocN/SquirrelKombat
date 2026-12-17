using System;
using System.IO;
class Test{
 static void Main(){
 int count=0;
 foreach(string line in File.ReadAllLines("Moves.tsv")){
 var cols=line.Split('\t');var seq=cols[3].Split(',');
 int[] r=new int[9];r[8]=seq.Length;
 for(int j=0;j<seq.Length;j++)r[3+j]=int.Parse(seq[j]);
 for(int start=0;start<5;start++){
 short[] h={-1,-1,-1,-1,-1};
 for(int i=0;i<seq.Length;i++)h[(start+i)%5]=(short)r[3+i];
 if(!Core.Match(h,r))throw new Exception();
 h[start]=-1;if(Core.Match(h,r))throw new Exception();count+=2;
 }}
 for(int p=0;p<2;p++){
 var c=new Core();c.history[p]=new short[]{3,4,3,5,-1};bool seen=false;
 c.External=(addr,r,f)=>{if(addr==0xbe84&&r[3]==p&&r[4]==13)seen=true;return 0;};
 if(p==0)c.CheckMoves1();else c.CheckMoves2();
 if(!seen)throw new Exception("dispatch "+p);
 }
 if(Core.Map(new Core.Pad{x=-20000,buttons=4096})!=17)throw new Exception();
 Console.WriteLine(count+" matcher checks, both Ed teleport paths and synthetic pad passed");
 }}
