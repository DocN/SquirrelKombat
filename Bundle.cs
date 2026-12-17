using System;
using System.IO;
using System.Reflection;

partial class Game {
 public static void PrepareFiles(bool check){
  var assembly=Assembly.GetExecutingAssembly();
  if(assembly.GetManifestResourceInfo("assets.globals.bin")==null)return;
  string folder=check?Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"CheckData"):
   Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"SquirrelKombat","1.0.0");
  Directory.CreateDirectory(Path.Combine(folder,"Sound"));
  foreach(string key in assembly.GetManifestResourceNames()){
   if(!key.StartsWith("assets."))continue;
   string name=key.Substring(7);
   string target=Path.Combine(folder,name.EndsWith(".wav")?"Sound":"",name);
   using(var input=assembly.GetManifestResourceStream(key)){
    if(File.Exists(target)&&new FileInfo(target).Length==input.Length)continue;
    using(var output=File.Create(target))input.CopyTo(output);
   }
  }
  Directory.SetCurrentDirectory(folder);
 }
}
