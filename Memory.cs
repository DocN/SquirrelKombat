using System;
using System.IO;
public partial class Game {
 public byte[] mem=new byte[32<<20];
 public int[] r=new int[32]; double[] f=new double[32]; int cmp,ctr,carry;
 public Game(){File.ReadAllBytes("globals.bin").CopyTo(mem,0x100000);r[1]=0x1ff0000;r[2]=0x108000;}
 public int B(int p){return mem[p];}
 public int H(int p){return (short)((mem[p]<<8)|mem[p+1]);}
 public int I(int p){return H(p)<<16|(ushort)H(p+2);}
 public void Put(int p,int x){mem[p]=(byte)x;}
 public void S(int p,int x){Put(p,x>>8);Put(p+1,x);}
 public void W(int p,int x){S(p,x>>16);S(p+2,x);}
 double Double(int p){return BitConverter.Int64BitsToDouble(((long)I(p)<<32)|(uint)I(p+4));}
 void WriteDouble(int p,double v){long x=BitConverter.DoubleToInt64Bits(v);W(p,(int)(x>>32));W(p+4,(int)x);}
 int Divide(int x,int y){return y==0||(x==int.MinValue&&y==-1)?0:x/y;}
 int Rotate(int v,int n,int l,int h){uint x=(uint)v;uint a=uint.MaxValue>>l,b=uint.MaxValue<<(31-h);return (int)(((x<<n)|(x>>(32-n)))&(l<=h?a&b:a|b));}
 void Host(string name){W(r[1]+20,r[2]);Service(name);}
}

