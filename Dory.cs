using System;
using System.IO;
using System.Diagnostics;
using System.Drawing;
using System.Net;
using System.Windows.Forms;
class Dory : Form {
 TextBox model=new TextBox(),host=new TextBox(),port=new TextBox(),key=new TextBox(),url=new TextBox(),log=new TextBox();
 Button start=new Button(),stop=new Button(),pick=new Button();
 Process p; string addr,token; bool busy;
 T Put<T>(T c,string s,int x,int y,int w,int h) where T:Control {
 c.Text=s;c.SetBounds(x,y,w,h);Controls.Add(c);return c;
 }
 static string file=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"DoryAPI","key.bin");
 static void Save(string value){
 Directory.CreateDirectory(Path.GetDirectoryName(file));
 var data=System.Security.Cryptography.ProtectedData.Protect(System.Text.Encoding.UTF8.GetBytes(value),null,System.Security.Cryptography.DataProtectionScope.CurrentUser);
 string temp=file+"."+Guid.NewGuid().ToString("N");
 File.WriteAllBytes(temp,data);
 if(File.Exists(file))File.Replace(temp,file,null);else File.Move(temp,file);
 }
 static string LoadKey(){
 if(!File.Exists(file))Save(Guid.NewGuid().ToString("N"));
 return System.Text.Encoding.UTF8.GetString(System.Security.Cryptography.ProtectedData.Unprotect(File.ReadAllBytes(file),null,System.Security.Cryptography.DataProtectionScope.CurrentUser));
 }
 ComboBox context=new ComboBox();
 int[] sizes={4096,8192,16384,32768,65536,131072,262144,524288,786432,1048576};
 bool IsDory(){return Path.GetFileName(model.Text).ToLowerInvariant().Contains("dory");}
 string pref {get{
 using(var h=System.Security.Cryptography.SHA256.Create()){
 return Path.ChangeExtension(file,BitConverter.ToString(h.ComputeHash(System.Text.Encoding.UTF8.GetBytes(model.Text.ToUpperInvariant()))).Replace("-","")+".ctx");
 }}}
 void RestoreSize(){
 int saved;
 context.SelectedIndex=File.Exists(pref)&&int.TryParse(File.ReadAllText(pref),out saved)&&Array.IndexOf(sizes,saved)>=0?Array.IndexOf(sizes,saved):(IsDory()?5:0);
 } public Dory(){ Icon=System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);
 Text="Dory API • Yerel sunucu";Font=new Font("Segoe UI",10);ClientSize=new Size(710,480);BackColor=Color.FromArgb(21,32,48);ForeColor=Color.White;FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;StartPosition=FormStartPosition.CenterScreen;
 Put(new Label(),"DORY  /  Model sunucusu",22,16,310,36).Font=new Font("Segoe UI",16,FontStyle.Bold);
 Put(new Label(),"Bağlam",337,24,67,25);
 Put(context,"",406,20,282,30);
 context.DropDownStyle=ComboBoxStyle.DropDownList;
 context.MaxDropDownItems=10;
 context.Items.AddRange(new object[]{"4K","8K","16K","32K","64K","128K","256K • Q8","512K • Q8","768K • Q8","1M • Q8"});
 model.TextChanged+=delegate{RestoreSize();};
 Put(new Label(),"GGUF modeli",22,62,300,23);
 string local=Path.Combine(Application.StartupPath,"model.txt");string initial=Environment.GetEnvironmentVariable("AIMODEL_GGUF")??(File.Exists(local)?File.ReadAllText(local).Trim():"");Put(model,File.Exists(initial)?initial:"",22,88,555,28);model.ReadOnly=true;
 Put(pick,"Model seç",588,85,100,32).Click+=delegate{using(var d=new OpenFileDialog{Filter="GGUF|*.gguf",InitialDirectory=Path.GetDirectoryName(model.Text)})if(d.ShowDialog()==DialogResult.OK)model.Text=d.FileName;};
 Put(new Label(),"Dinleme IP adresi",22,131,175,24);Put(host,"127.0.0.1",22,156,170,28);
 Put(new Label(),"Port",204,131,75,24);Put(port,"8092",204,156,78,28);
 Put(new Label(),"API anahtarı • ağda zorunlu",296,131,390,24); Put(key,LoadKey(),296,156,280,28);key.Font=new Font("Consolas",9.5f);
 var copy=Put(new Button(),"Kopyala",584,153,104,32);
 var feedback=new Timer{Interval=1700};
 feedback.Tick+=delegate{feedback.Stop();copy.Text="Kopyala";};
 copy.Click+=delegate{try{if(key.Text.Length==0)return;Clipboard.SetText(key.Text);copy.Text="Kopyalandı";feedback.Stop();feedback.Start();}catch{MessageBox.Show("Panoya erişilemedi. Tekrar deneyin.");}};
 Put(start,"Başlat",22,202,132,38).Click+=delegate{Run();};
 Put(stop,"Durdur",165,202,118,38).Click+=delegate{End();};stop.Enabled=false;
 Put(url,"",296,208,392,28).ReadOnly=true;
 Put(new Label(),"Durum   /   OpenAI uyumlu API   •   Model adı  dory2   •   CPU",22,260,660,24);
 log.Multiline=true;log.ReadOnly=true;log.ScrollBars=ScrollBars.Vertical;Put(log,"Modeli seçip Başlat düğmesine basın.",22,289,666,170);log.BackColor=Color.FromArgb(10,19,31);log.ForeColor=Color.LightGreen;
 foreach(Button b in new[]{pick,start,stop,copy}){b.FlatStyle=FlatStyle.Flat;b.BackColor=Color.Teal;}
 FormClosing+=delegate{End();};
 var timer=new Timer{Interval=1500};timer.Tick+=async delegate{
 if(p==null||busy)return;if(p.HasExited){End();return;}
 var current=p;busy=true;try{using(var wc=new WebClient()){wc.Proxy=null;if(token!="")wc.Headers["Authorization"]="Bearer "+token;await wc.DownloadStringTaskAsync(addr+"/health");if(current==p)Text="Dory API • Hazır";}}catch{}finally{busy=false;}
 };timer.Start(); if(Array.IndexOf(Environment.GetCommandLineArgs(),"--start")>=0)Shown+=delegate{Run();};
 }
 void End(){if(p!=null){try{if(!p.HasExited)p.Kill();}catch(Exception e){MessageBox.Show(e.Message);return;}p.Dispose();p=null;}start.Enabled=pick.Enabled=host.Enabled=port.Enabled=true;context.Enabled=true;key.ReadOnly=false;stop.Enabled=false;Text="Dory API • Durduruldu";}
 void Run(){
 IPAddress ip;int n;token=key.Text.Trim();
 if(!File.Exists(model.Text)||!IPAddress.TryParse(host.Text,out ip)||ip.AddressFamily!=System.Net.Sockets.AddressFamily.InterNetwork||!int.TryParse(port.Text,out n)||n<1||n>65535||!System.Text.RegularExpressions.Regex.IsMatch(token,"^[A-Za-z0-9_-]*$")||(!IPAddress.IsLoopback(ip)&&token.Length<16)){MessageBox.Show("GGUF, IPv4 ve portu kontrol edin. Ağ için en az 16 karakterlik anahtar girin (harf, rakam, _ veya -).");return;}
 addr="http://"+(ip.Equals(IPAddress.Any)?"127.0.0.1":ip.ToString())+":"+n;url.Text=addr+"/v1";log.Clear();
 int ctx=sizes[context.SelectedIndex];
 if(IsDory() && ctx>262144 && MessageBox.Show("Dory 2.0 için doğal sınır 256K. Bu seçimde yalnızca KV önbelleği yaklaşık "+(ctx/262144.0*7.96875).ToString("F1")+" GiB RAM kullanır. Bellek yetersiz kalabilir ve yanıt kalitesi düşebilir. Yine de başlatılsın mı?","Deneysel bağlam",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
 if(!IsDory() && ctx>=524288 && MessageBox.Show("Modelin desteklediği bağlamı ve boş RAM miktarını kontrol edin. Büyük bağlamlar belleği tüketebilir. Başlatılsın mı?","Büyük bağlam",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return; string cache=ctx>=262144?" -ctk q8_0 -ctv q8_0 -fa on":"";
 var si=new ProcessStartInfo(Path.Combine(Application.StartupPath,"llama-server.exe"),"-m \""+model.Text+"\" --host "+ip+" --port "+n+" -a dory2 -c "+ctx+cache+" -np 1 -ngl 0"){UseShellExecute=false,CreateNoWindow=true,RedirectStandardError=true,RedirectStandardOutput=true};
 si.EnvironmentVariables["LLAMA_API_KEY"]=token;
 try{Save(token);File.WriteAllText(pref,ctx.ToString());key.Text=token;p=new Process{StartInfo=si,SynchronizingObject=this};DataReceivedEventHandler show=(s,e)=>{if(s==p&&e.Data!=null){if(log.TextLength>24000)log.Clear();log.AppendText(e.Data+Environment.NewLine);}};p.ErrorDataReceived+=show;p.OutputDataReceived+=show;p.Start();p.BeginErrorReadLine();p.BeginOutputReadLine();start.Enabled=pick.Enabled=host.Enabled=port.Enabled=false;context.Enabled=false;key.ReadOnly=true;stop.Enabled=true;Text="Dory API • Yükleniyor";}catch(Exception e){log.Text=e.Message;p=null;}
 }
 [STAThread]static void Main(){Application.EnableVisualStyles();try{Application.Run(new Dory());}catch(Exception e){MessageBox.Show(e.Message,"Dory API");}}
}







