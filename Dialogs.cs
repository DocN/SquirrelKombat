using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
public partial class Game {
 class Item {public int type,handle;public Rectangle rect;public string text;public Bitmap picture;public bool enabled=true;}
 class Dialog {public int id,handle;public List<Item> items=new List<Item>();}
 Dictionary<int,Item> controls=new Dictionary<int,Item>();
 List<Dialog> dialogs=new List<Dialog>();
 int CreateDialog(int id){
 var dlg=new Dialog{id=id,handle=Alloc(256)};dialogs.Add(dlg);
 int addr=I(Resource("DITL",id)),n=H(addr)+1;addr+=2;
 for(int j=0;j<n;j++){
 var item=new Item{type=B(addr+12)&127,handle=Alloc(16),rect=Rect(addr+4)};
 int len=B(addr+13);
 if(item.type==64)art.TryGetValue(Resource("PICT",H(addr+14)),out item.picture);
 else item.text=Str(addr+13);
 dlg.items.Add(item);controls[item.handle]=item;addr+=14+((len+1)&~1);
 }
 return dlg.handle;
 }
 int ShowDialog(){
 if(test||dialogs.Count==0)return 1;
 var dlg=dialogs[dialogs.Count-1];int info=I(Resource("DLOG",dlg.id)),answer=1;
 using(var form=new Form()){
 form.Text=Str(info+20);form.ClientSize=Rect(info).Size;form.StartPosition=FormStartPosition.CenterScreen;
 form.FormBorderStyle=FormBorderStyle.FixedDialog;form.MinimizeBox=form.MaximizeBox=false;
 for(int j=0;j<dlg.items.Count;j++){
 int index=j+1;var item=dlg.items[j];Control control;
 if(item.type==4){
 var button=new Button();button.Click+=(s,e)=>{answer=index;form.Close();};
 if(index==1)form.AcceptButton=button;
 if(item.text=="Cancel")answer=index;
 control=button;
 }else if(item.type==16){var box=new TextBox{MaxLength=120};box.TextChanged+=(s,e)=>item.text=box.Text;control=box;}
 else if(item.type==64)control=new PictureBox{Image=item.picture,SizeMode=PictureBoxSizeMode.StretchImage};
 else control=new Label();
 control.Bounds=item.rect;control.Text=item.text;control.Enabled=item.enabled;form.Controls.Add(control);
 }
 form.ShowDialog();return answer;
 }}
 bool DialogService(string name,int a,int b,int c,int d,int e){
 switch(name){
 case "GetNewDialog":r[3]=CreateDialog(a);break;
 case "GetDialogItem":var dlg=dialogs.Find(x=>x.handle==a);if(dlg!=null&&b>0&&b<=dlg.items.Count){var item=dlg.items[b-1];S(c,item.type);W(d,item.handle);Rect(e,item.rect);}break;
 case "GetDialogItemText":Text(b,controls.ContainsKey(a)?controls[a].text??"":"");break;
 case "SetDialogItemText":if(controls.ContainsKey(a))controls[a].text=Str(b);break;
 case "HiliteControl":if(controls.ContainsKey(a))controls[a].enabled=b!=255;break;
 case "ModalDialog":S(b,ShowDialog());break;
 case "DisposeDialog":dialogs.RemoveAll(x=>x.handle==a);break;
 default:return false;
 }return true;
 }
}
