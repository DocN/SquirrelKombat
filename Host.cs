using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows.Forms;
using System.Threading;
public partial class Game {
 int heap=0x900000,port,screen,back,px,py,frames;
 public int Alloc(int n){int p=heap;heap+=(n+7)&~3;if(n<0||heap>=0x1e00000)throw new Exception("allocation "+n);return p;}
 Dictionary<int,int> sizes=new Dictionary<int,int>();
 int Handle(int n){int p=Alloc(4);W(p,Alloc(n));sizes[p]=n;return p;}
 Dictionary<string,int> res=new Dictionary<string,int>();
 Dictionary<int,Bitmap> art=new Dictionary<int,Bitmap>();
 Dictionary<int,Graphics> ports=new Dictionary<int,Graphics>();
 public Action<Bitmap> Present;
 public Action<Color,bool> Fade;
 public Func<int> NextKey;
 public Action ClearKeys;
 public Action<string> Caption;
 int width=1;
 bool faded;
 public Func<int,bool> Down=k=>false;
 public Func<Point> Mouse=()=>Point.Empty;
 public bool test;int ticks;
 public Action<string> Trace;
 int Tick(){return test?ticks: (int)(clock.ElapsedMilliseconds*60/1000);}
 Stopwatch clock=Stopwatch.StartNew();
 public void Save(){if(!test){var data=new byte[840];Array.Copy(mem,0x108000-0x49c0,data,0,840);File.WriteAllBytes("Preferences.bin",data);}}
 int[] regionPool=new int[32];int regionIndex;
 public void Init(){for(int i=0;i<32;i++)regionPool[i]=Handle(16);
 using(var br=new BinaryReader(File.OpenRead("Assets.dat"))){
 while(br.BaseStream.Position<br.BaseStream.Length){
 string t=System.Text.Encoding.ASCII.GetString(br.ReadBytes(4));int id=br.ReadInt32(),n=br.ReadInt32(),z=br.ReadInt32();
 int h=Handle(n);res[t+id]=h;if(t=="snd ")sounds[h]=id;br.ReadBytes(n).CopyTo(mem,I(h));
 if(z>0)using(var ms=new MemoryStream(br.ReadBytes(z)))using(var img=new Bitmap(ms))art[h]=new Bitmap(img);
 }}
 if(!test&&File.Exists("Preferences.bin")){var prefs=File.ReadAllBytes("Preferences.bin");if(prefs.Length==840){int h=Handle(840);prefs.CopyTo(mem,I(h));res["Pref0"]=h;}}
 port=screen=World(640,480);back=World(640,480);
 }
 int World(int w,int h){
 int p=Alloc(256),pix=Handle(64),q=I(pix);W(p+2,pix);W(p+28,Handle(8));Rect(I(I(p+28)),new Rectangle(0,0,w,h));W(q+42,Handle(16));S(q+4,0x8000|w);
 Rect(p+16,new Rectangle(0,0,w,h));Rect(q+6,Rect(p+16));
 Bitmap img=new Bitmap(w,h);art[p]=art[p+2]=art[q]=art[pix]=img;
 var g=Graphics.FromImage(img);ports[p]=g;g.InterpolationMode=InterpolationMode.NearestNeighbor;g.PixelOffsetMode=PixelOffsetMode.Half;g.Clear(Color.White);return p;
 }
 Rectangle Rect(int p){return Rectangle.FromLTRB(H(p+2),H(p),H(p+6),H(p+4));}
 void Rect(int p,Rectangle x){S(p,x.Top);S(p+2,x.Left);S(p+4,x.Bottom);S(p+6,x.Right);}
 int Resource(string t,int id){int h;res.TryGetValue(t+(ushort)id,out h);return h;}
 Color ink=Color.Black;
 Font font=new Font("Arial",12,GraphicsUnit.Pixel);
 string Str(int p){return System.Text.Encoding.GetEncoding(10000).GetString(mem,p+1,B(p));}
 void Text(int p,string text){var bytes=System.Text.Encoding.GetEncoding(10000).GetBytes(text);Put(p,bytes.Length);bytes.CopyTo(mem,p+1);}
 long seed=1;
 public Action Pump=()=>{};
 void Service(string name){
 int a=r[3],b=r[4],c=r[5],d=r[6],e=r[7];r[3]=0;
 if(Trace!=null)Trace(name);
 Graphics g=ports[port];Bitmap img;
 switch(name){
 case "SetWTitle":if(Caption!=null)Caption(Str(b));break;
 case "DSpContext_FadeGammaOut":case "DSpContext_FadeGammaIn":
 if(!test&&Fade!=null){bool hide=name.EndsWith("Out");if(hide!=faded){Fade(b==0?Color.Black:Color.FromArgb(B(b),B(b+2),B(b+4)),hide);faded=hide;}}break;
 case "PenNormal":width=1;break;
 case "PenSize":width=Math.Max(1,Math.Min(a,32));break;
 case "FlushEvents":if(ClearKeys!=null)ClearKeys();break;
 case "InitGraf":for(int k=0;k<8;k++)Put(a-16+k,255);break;
 case "SndPlay":Audio(a,b);break;
 case "SndDoImmediate":if(H(b)==3||H(b)==4)Audio(a,0);break;
 case "SetRect":Rect(a,Rectangle.FromLTRB((short)b,(short)c,(short)d,(short)e));break;
 case "OffsetRect":case "InsetRect":var rect=Rect(a);if(name=="OffsetRect")rect.Offset((short)b,(short)c);else rect.Inflate(-(short)b,-(short)c);Rect(a,rect);break;
 case "PtInRect":r[3]=Rect(b).Contains((short)a,a>>16)?1:0;break;
 case "SectRect":var sect=Rectangle.Intersect(Rect(a),Rect(b));Rect(c,sect);r[3]=sect.Width>0&&sect.Height>0?1:0;break;
 case "SetPt":S(a,c);S(a+2,b);break;
 case "NewPtrClear":r[3]=Alloc(a);break;
 case "AddResource":if(b==0x50726566)res["Pref0"]=a;break;
 case "NewHandle":r[3]=Handle(a);break;
 case "GetHandleSize":r[3]=sizes.ContainsKey(a)?sizes[a]:0;break;
 case "SetHandleSize":if(!sizes.ContainsKey(a)||b>sizes[a]){int np=Alloc(b);if(sizes.ContainsKey(a))Array.Copy(mem,I(a),mem,np,sizes[a]);W(a,np);}sizes[a]=b;break;
 case "GetPicture":r[3]=Resource("PICT",a);break;
 case "GetCIcon":r[3]=Resource("cicn",a);break;
 case "GetResource":case "Get1Resource":r[3]=Resource(new string(new[]{(char)(byte)(a>>24),(char)(byte)(a>>16),(char)(byte)(a>>8),(char)(byte)a}),b);break;
 case "GetIndString":int p=I(Resource("STR#",b))+2;for(int j=1;j<c;j++)p+=B(p)+1;Array.Copy(mem,p,mem,a,B(p)+1);break;
 case "GetNewCWindow":r[3]=screen;break;
 case "DSpFindBestContext":W(b,back);break;
 case "DSpContext_GetBackBuffer":W(c,back);break;
 case "GetGWorld":W(a,port);W(b,0);break;
 case "NewGWorld":W(a,World(Rect(c).Width,Rect(c).Height));break;
 case "SetGWorld":case "SetPort":if(ports.ContainsKey(a))port=a;break;
 case "GetGWorldPixMap":r[3]=I(a+2);break;
 case "LockPixels":r[3]=1;break;
 case "EraseRect":case "FillRect":using(var fill=new SolidBrush(name=="EraseRect"||B(b)==0?Color.White:ink))g.FillRectangle(fill,Rect(a));break;
 case "DrawPicture":case "PlotCIcon":
 if(art.TryGetValue(name=="PlotCIcon"?b:a,out img))g.DrawImage(img,Rect(name=="PlotCIcon"?a:b));break;
 case "CopyBits":
 var src=art[a];var dst=art[b];var sr=Rect(c);var dr=Rect(d);
 if(sr.Width>0&&sr.Height>0&&dr.Width>0&&dr.Height>0){
 using(var gg=Graphics.FromImage(dst)){
 if(dst==art[port])gg.SetClip(g.ClipBounds);gg.InterpolationMode=InterpolationMode.NearestNeighbor;gg.PixelOffsetMode=PixelOffsetMode.Half;
 if(e==36){using(var ia=new ImageAttributes()){ia.SetColorKey(Color.White,Color.White);gg.DrawImage(src,dr,sr.X,sr.Y,sr.Width,sr.Height,GraphicsUnit.Pixel,ia);}}
 else gg.DrawImage(src,dr,sr,GraphicsUnit.Pixel);
 }}
 if(dst==art[screen]){frames++;if(test)ticks++;if(Present!=null)Present(dst);Pump();}
 break;
 case "RGBForeColor":ink=Color.FromArgb(B(a),B(a+2),B(a+4));break;
 case "ForeColor":ink=a==30?Color.White:a==205?Color.Red:a==341?Color.Green:a==409?Color.Blue:a==69?Color.Yellow:a==137?Color.Magenta:a==273?Color.Cyan:Color.Black;break;
 case "MoveTo":px=(short)a;py=(short)b;break;
 case "Move":px+=(short)a;py+=(short)b;break;
 case "GetPen":S(a,py);S(a+2,px);break;
 case "LineTo":using(var pen=new Pen(ink,width))g.DrawLine(pen,px,py,(short)a,(short)b);px=(short)a;py=(short)b;break;
 case "TextSize":font.Dispose();font=new Font("Arial",Math.Max(1,a),GraphicsUnit.Pixel);break;
 case "DrawString":using(var brush=new SolidBrush(ink))g.DrawString(Str(a),font,brush,px,py-font.Size);px+=(int)g.MeasureString(Str(a),font).Width;break;
 case "StringWidth":r[3]=(int)g.MeasureString(Str(a),font).Width;break;
 case "NumToString":Text(b,a.ToString());break;
 case "NewRgn":r[3]=regionPool[regionIndex++%32];break;
 case "RectRgn":Rect(I(a),Rect(b));break;
 case "CopyRgn":Rect(I(b),Rect(I(a)));break;
 case "Random":seed=seed*16807%2147483647;r[3]=(short)seed;break;
 case "TickCount":Pump();LoopMusic();if(test)ticks++;else Thread.Sleep(1);r[3]=Tick();break;
 case "Delay":if(test)ticks+=a;else Thread.Sleep(Math.Min(1000,a*1000/60));if(b!=0)W(b,Tick());break;
 case "GetMouse":var pt=Mouse();S(a,pt.Y);S(a+2,pt.X);break;
 case "Button":Pump();r[3]=Down(1)?1:0;break;
 case "GetKeys":Pump();KeysAt(a);break;
 case "GetNextEvent":case "WaitNextEvent":Pump();if(!test)Thread.Sleep(1);Array.Clear(mem,b,16);W(b+6,Tick());S(b+10,Mouse().Y);S(b+12,Mouse().X);
 int vk=NextKey==null?0:NextKey();
 if(vk==1)S(b,1);
 if(vk>1){int code=Array.IndexOf(keys,vk);if(vk>=96&&vk<=105)code=new[]{82,83,84,85,86,87,88,89,91,92}[vk-96];
 if(code>=0){S(b,3);W(b+2,code<<8|vk);}}
 break;
 case "FindFolder":S(d,1);W(e,1);break;
 case "FSpOpenResFile":r[3]=2;break;
 case "SndNewChannel":W(a,Alloc(256));break;
 case "SndChannelStatus":Array.Clear(mem,c,b);if(busy.ContainsKey(a)&&busy[a]>Tick())Put(c+12,1);break;
 case "IsMovieDone":r[3]=1;break;
 case "SetClip":g.SetClip(Rect(I(a)));Rect(I(I(port+28)),Rect(I(a)));break;
 case "FrameRoundRect":using(var pen=new Pen(ink,width))g.DrawRectangle(pen,Rect(a));break;
 default:DialogService(name,a,b,c,d,e);break;
 case "ExitToShell":throw new OperationCanceledException();
 }
 }
 static int[] keys={65,83,68,70,72,71,90,88,67,86,0,66,81,87,69,82,89,84,49,50,51,52,54,53,187,57,55,189,56,48,221,79,85,219,73,80,13,76,74,222,75,186,220,188,191,78,77,190,9,32,192,8,0,27};
 public Func<int,int> Controller=id=>Core.Read((uint)id);
 void KeysAt(int a){
 Array.Clear(mem,a,16);
 for(int i=0;i<keys.Length;i++)if(keys[i]!=0&&Down(keys[i]))Key(a,i);
 for(int j=0;j<10;j++)if(Down(96+j))Key(a,new[]{82,83,84,85,86,87,88,89,91,92}[j]);
 for(int j=0;j<4;j++)if(Down(37+j))Key(a,new[]{123,126,124,125}[j]);
 if(Down(17))Key(a,55);if(Down(16))Key(a,56);if(Down(18))Key(a,58);
 for(int j=0;j<2;j++){int pad=Controller(j);for(int k=0;k<7;k++)if((pad&(1<<k))!=0)Key(a,B(0x108000-0x49c0+0x32d+j*14+k*2)&127);}
 }
 void Key(int a,int k){mem[a+k/8]|=(byte)(1<<(k%8));}
}

