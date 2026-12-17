using System;
using System.IO;
using System.Security.Cryptography;
public partial class Game {
 void Service(string n){r[3]=0;}
 static void Main(){
 var g=new Game();var data=File.ReadAllBytes("globals.bin");
 int checks=0,fail=0;
 using(var log=new StreamReader("Expected.txt"))
 using(var sha=SHA256.Create()){
 foreach(var row in File.ReadAllLines("Moves.tsv")){
 var cols=row.Split('\t');int p=int.Parse(cols[1])-1;var seq=Array.ConvertAll(cols[3].Split(','),int.Parse);
 int addr=0x108000-0x4678+10*p;
 for(int start=0;start<5;start++)for(int mismatch=0;mismatch<=1;mismatch++){
 for(int j=0;j<5;j++){int v=j<seq.Length?seq[j]:-1;g.r[3+j]=v;g.S(addr+2*((start+j)%5),j==0&&mismatch==1?-1:v);}
 g.r[8]=seq.Length;
 if(p==0)g.F4f80_CheckPattern1();else g.F505c_CheckPattern2();
 if(g.r[3]!=int.Parse(log.ReadLine()))throw new Exception(row);checks++;
 }
 data.CopyTo(g.mem,0x100000);
 var meta=log.ReadLine().Split(' ');if(meta[0]!=cols[0])throw new Exception(row);
 for(int j=0;j<5;j++)g.S(addr+2*j,j<seq.Length?seq[j]:-1);
 g.S(0x10e270+2*p,int.Parse(meta[1]));
 if(p==0)g.F62f0_CheckMoves1();else g.F85e4_CheckMoves2();
 string digest=BitConverter.ToString(sha.ComputeHash(g.mem,0x100000,data.Length)).Replace("-","").ToLowerInvariant();
 if(digest!=log.ReadLine()){Console.WriteLine("Mismatch "+row);fail++;}
 }}
 Console.WriteLine(checks+" pattern returns, "+(186-fail)+" matching state hashes");Environment.ExitCode=fail;
 }}
