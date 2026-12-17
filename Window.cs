using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Windows.Forms;
class Window:Form {
 Game game;
 Bitmap picture;
 bool[] down=new bool[256];
 long[] nextProbe=new long[2];
 Core.Pad[] pads=new Core.Pad[2];
 Stopwatch watch=Stopwatch.StartNew();
 long last=-100;
 bool closed,full;
 bool checking;
 int alpha;
 Color tint;
 System.Collections.Generic.Queue<int> events=new System.Collections.Generic.Queue<int>();
 void Push(int code){if(events.Count>=32)events.Dequeue();events.Enqueue(code);}
 void Fade(Color color,bool hide){
 tint=color;
 for(int j=0;j<=8;j++){alpha=(hide?j:8-j)*255/8;Refresh();Poll();Thread.Sleep(12);}
 }
 Rectangle previous;
 Rectangle View{get{int w=Math.Min(ClientSize.Width,ClientSize.Height*4/3);return new Rectangle((ClientSize.Width-w)/2,(ClientSize.Height-w*3/4)/2,w,w*3/4);}}
 Window(){
 Text="Squirrel Kombat";BackColor=Color.Black;DoubleBuffered=true;KeyPreview=true;
 StartPosition=FormStartPosition.CenterScreen;ClientSize=new Size(960,720);MinimumSize=new Size(320,240);
 ResizeRedraw=true;
 KeyDown+=(s,e)=>{if(e.KeyCode==Keys.F11&&!down[122]){
 if(!full){previous=Bounds;FormBorderStyle=FormBorderStyle.None;Bounds=Screen.FromControl(this).Bounds;}
 else{FormBorderStyle=FormBorderStyle.Sizable;Bounds=previous;}full=!full;}
 if(!down[(int)e.KeyCode&255])Push((int)e.KeyCode);down[(int)e.KeyCode&255]=true;};
 KeyUp+=(s,e)=>down[(int)e.KeyCode&255]=false;
 Deactivate+=(s,e)=>{Array.Clear(down,0,256);Array.Clear(pads,0,2);};
 MouseDown+=(s,e)=>{if(e.Button==MouseButtons.Left){down[1]=true;Push(1);}};
 MouseUp+=(s,e)=>down[1]=false;
 FormClosing+=(s,e)=>closed=true;
 }
 protected override bool IsInputKey(Keys key){return true;}
 protected override void OnPaint(PaintEventArgs e){
 if(picture==null)return;
 e.Graphics.InterpolationMode=InterpolationMode.NearestNeighbor;e.Graphics.PixelOffsetMode=PixelOffsetMode.Half;
 e.Graphics.DrawImage(picture,View);if(alpha>0)using(var fill=new SolidBrush(Color.FromArgb(alpha,tint)))e.Graphics.FillRectangle(fill,View);
 }
 Point LocationInGame(){Point pt=PointToClient(Cursor.Position);var v=View;return new Point((pt.X-v.X)*640/Math.Max(v.Width,1),(pt.Y-v.Y)*480/Math.Max(v.Height,1));}
 void Poll(){
 if(closed)throw new OperationCanceledException();
 long t=watch.ElapsedMilliseconds;if(t-last<4)return;
 Application.DoEvents();if(closed)throw new OperationCanceledException();
 int dt=(int)Math.Min(32,t-last);last=t;
 if(!ContainsFocus||checking)return;
 var old=pads[0];
 for(int i=0;i<2;i++)if(t>=nextProbe[i]){if(!Core.TryPoll(i,out pads[i])){pads[i]=new Core.Pad();nextProbe[i]=t+750;}}
 var pad=pads[0];
 if(pad.rt>90&&old.rt<=90)Push(1);
 if((pad.buttons&256)!=0&&(old.buttons&256)==0)Push(80);
 if((pad.buttons&16)!=0&&(old.buttons&16)==0)Push(13);
 if((pad.buttons&32)!=0&&(old.buttons&32)==0)Push(27);
 if(Math.Abs((int)pad.rx)>9000||Math.Abs((int)pad.ry)>9000){
 var v=View;Point pt=PointToClient(Cursor.Position);
 pt.X=Math.Max(v.Left,Math.Min(v.Right-1,pt.X+pad.rx*dt/55000));
 pt.Y=Math.Max(v.Top,Math.Min(v.Bottom-1,pt.Y-pad.ry*dt/55000));Cursor.Position=PointToScreen(pt);}
 }
 bool Down(int k){
 int b=pads[0].buttons;
 return down[k]||(k==1&&pads[0].rt>90)||(k==13&&(b&16)!=0)||(k==27&&(b&32)!=0)||(k==80&&(b&256)!=0);
 }
 void RunGame(bool check){
 checking=check;game=new Game();game.NextKey=()=>events.Count>0?events.Dequeue():0;game.ClearKeys=()=>events.Clear();
 game.Fade=Fade;game.Caption=s=>Text=s;game.test=check;game.Init();game.Mouse=LocationInGame;game.Down=Down;
 game.Controller=i=>Core.Map(pads[i]);game.Pump=Poll;
 game.Present=img=>{picture=img;Refresh();};
 int n=0;
 if(check){
 game.Mouse=()=>new Point(n<240?81:560,n<240?410:425);
 game.Down=k=>k==1&&((n>=160&&n<166)||(n>=260&&n<266));
 game.Controller=i=>i==0&&n>350?Core.Map(new Core.Pad{buttons=(ushort)(new[]{1,4,8,4096,8192,16384,32768,0}[n/9%8])}):0;
 game.Present=img=>{picture=img;Refresh();if(++n==600){img.Save("check.png");throw new OperationCanceledException();}};
 }
 try{game.F1c_main();}catch(OperationCanceledException){}finally{game.Save();}if(check&&n!=600)throw new Exception("Test stopped at frame "+n);
 }
 [STAThread] static void Main(string[] args){bool check=args.Length==1&&args[0]=="--check";
 Directory.SetCurrentDirectory(AppDomain.CurrentDomain.BaseDirectory);
 Game.PrepareFiles(check);Application.OleRequired();Application.EnableVisualStyles();
 try{using(var w=new Window()){if(check){w.Opacity=0;w.ShowInTaskbar=false;}w.Show();w.RunGame(check);}}
 catch(Exception ex){File.WriteAllText("error.log",ex.ToString());Environment.ExitCode=1;if(!check)MessageBox.Show(ex.Message+"\nSee error.log for details.","Squirrel Kombat");}
 }
}

