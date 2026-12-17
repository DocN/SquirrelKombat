using System;
using System.Runtime.InteropServices;
using System.IO;
public partial class Core {
 public short[][] history={new short[]{-1,-1,-1,-1,-1},new short[]{-1,-1,-1,-1,-1}};
 public Func<int,int[],byte[],int> External;
 static int Load(byte[] b,int i){return b[i]<<24|b[i+1]<<16|b[i+2]<<8|b[i+3];}
 static void Store(byte[] b,int i,int v){b[i]=(byte)(v>>8);b[i+1]=(byte)v;}
 public static bool Match(short[] h,int[] r){
 for(int start=0;start<5;start++){
 int i=0;while(i<r[8]&&h[(start+i)%5]==(short)r[3+i])i++;
 if(i==r[8])return true;
 }return false;
 }
 int Call(int addr,int[] r,byte[] frame){
 if(addr==0x4f80||addr==0x505c)return Match(history[addr==0x4f80?0:1],r)?1:0;
 if(External==null)throw new NotImplementedException(addr.ToString("X"));
 return External(addr,r,frame);
 }
 public static readonly byte[] Defaults={65,0,87,13,68,2,83,1,69,14,32,49,81,12,52,86,56,91,54,88,53,87,57,92,48,82,55,89};
 [StructLayout(LayoutKind.Sequential)] public struct Pad {public uint packet;public ushort buttons;public byte lt,rt;public short x,y,rx,ry;}
 [DllImport("xinput1_4.dll")] static extern uint XInputGetState(uint id,out Pad state);
 public static bool TryPoll(int id,out Pad s){return XInputGetState((uint)id,out s)==0;}
 public static int Read(uint id){Pad s;return XInputGetState(id,out s)==0?Map(s):0;}
 // Each bit corresponds to one preference slot, in original order.
 public static int Map(Pad s){
 int b=s.buttons;
 return ((b&4)!=0||s.x < -16000?1:0)|((b&1)!=0||s.y>16000?2:0)|((b&8)!=0||s.x>16000?4:0)|
 ((b&16384)!=0?8:0)|((b&4096)!=0?16:0)|((b&8192)!=0?32:0)|((b&32768)!=0?64:0);
 }
}

