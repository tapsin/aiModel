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
NumericUpDown loops=new NumericUpDown(); Label loopLabel=new Label(); ComboBox mode=new ComboBox();
 NumericUpDown layers=new NumericUpDown();
 Label gpuStatus=new Label(),speed=new Label(),vram=new Label();
 string gpuFile { get { return pref+".gpu"; } }
 string Binary(string engine){return Path.Combine(Application.StartupPath,engine,"llama-server.exe");}
 string selected="";
 bool measuring;
 async void Measure(){
 if(measuring)return;
 measuring=true;
 try{
 string result=await System.Threading.Tasks.Task.Run(delegate{
 string exe=Path.Combine(Environment.SystemDirectory,"nvidia-smi.exe");
 if(!File.Exists(exe))return "VRAM • NVIDIA ölçümü yok";
 var info=new ProcessStartInfo(exe,"--query-gpu=memory.used,memory.total --format=csv,noheader,nounits -i 0"){UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true};
 using(var proc=Process.Start(info)){
 if(!proc.WaitForExit(2500)){proc.Kill();return "VRAM • ölçülemedi";}
 return "VRAM  "+proc.StandardOutput.ReadToEnd().Trim().Replace(", "," / ")+" MiB";
 }});
 if(!IsDisposed)vram.Text=result;
 }catch{}finally{measuring=false;}
 }
 void SetupGpu(){
 Put(new Label(),"Çalışma modu",22,253,220,22);
 Put(mode,"",22,277,244,28);mode.DropDownStyle=ComboBoxStyle.DropDownList;
 mode.Items.AddRange(new object[]{"Otomatik","NVIDIA CUDA","Vulkan","Hibrit • elle katman seç","CPU"});
 Put(new Label(),"GPU katmanı",283,253,122,22);
 layers.Minimum=1;layers.Maximum=999;layers.Value=24;layers.SetBounds(283,277,110,28);Controls.Add(layers);
 mode.SelectedIndexChanged+=delegate{layers.Enabled=mode.SelectedIndex==3 && p==null;};
 mode.SelectedIndex=0;layers.Enabled=false;loops.Visible=loopLabel.Visible=false;
 Put(loopLabel,"Döngü",409,253,70,22);loops.Minimum=1;loops.Maximum=4;loops.Value=4;loops.SetBounds(410,277,58,28);Controls.Add(loops); Put(vram,"VRAM • ölçülüyor",474,279,230,25);vram.Font=new Font("Segoe UI",9);
 Put(gpuStatus,"Başlatıldığında motor ve GPU katmanları burada görünür.",22,319,485,25);
 Put(speed,"Üretim  —",515,319,175,25);speed.ForeColor=Color.Aquamarine;
 var monitor=new Timer{Interval=6000};monitor.Tick+=delegate{if(p!=null)Measure();};monitor.Start();Measure();
 }
 void RestoreGpu(){
 mode.SelectedIndex=0;layers.Value=24;loops.Value=4;loops.Visible=loopLabel.Visible=IsDory();
 if(!File.Exists(gpuFile))return;
 var parts=File.ReadAllText(gpuFile).Split(',');
 int i,j;
 int k;if(parts.Length==3 && int.TryParse(parts[2],out k)&&k>=1&&k<=4)loops.Value=k; if(parts.Length>=2 && int.TryParse(parts[0],out i)&&i>=0&&i<5&&int.TryParse(parts[1],out j)&&j>0&&j<=999){mode.SelectedIndex=i;layers.Value=j;}
 }
 void ParseLog(string line){
 var m=System.Text.RegularExpressions.Regex.Match(line,@"offloaded (\d+/\d+) layers");
 if(m.Success)gpuStatus.Text=selected+"  •  GPU katmanları  "+m.Groups[1].Value;
 if(line.Contains("prompt eval"))return;
 m=System.Text.RegularExpressions.Regex.Match(line,@"eval time.*?([0-9.]+) tokens per second");
 if(m.Success)speed.Text=m.Groups[1].Value+" token/sn";
 }

 int fallback; bool ready; ComboBox context=new ComboBox();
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
 Text="Dory API • Yerel sunucu";Font=new Font("Segoe UI",10);ClientSize=new Size(710,545);BackColor=Color.FromArgb(21,32,48);ForeColor=Color.White;FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;StartPosition=FormStartPosition.CenterScreen;
 Put(new Label(),"aiModel  /  v1.1.0",22,16,310,36).Font=new Font("Segoe UI",16,FontStyle.Bold);
 Put(new Label(),"Bağlam",337,24,67,25);
 Put(context,"",406,20,282,30);
 context.DropDownStyle=ComboBoxStyle.DropDownList;
 context.MaxDropDownItems=10;
 context.Items.AddRange(new object[]{"4K","8K","16K","32K","64K","128K","256K • Q8","512K • Q8","768K • Q8","1M • Q8"});
 SetupGpu(); model.TextChanged+=delegate{RestoreSize();RestoreGpu();};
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

 log.Multiline=true;log.ReadOnly=true;log.ScrollBars=ScrollBars.Vertical;Put(log,"Modeli seçip Başlat düğmesine basın.",22,350,666,173);log.BackColor=Color.FromArgb(10,19,31);log.ForeColor=Color.LightGreen;
 foreach(Button b in new[]{pick,start,stop,copy}){b.FlatStyle=FlatStyle.Flat;b.BackColor=Color.Teal;}
 FormClosing+=delegate{End();};
 var timer=new Timer{Interval=1500};timer.Tick+=async delegate{
 if(p==null||busy)return;if(p.HasExited){bool retry=!ready && mode.SelectedIndex==0 && selected!="CPU";End();if(retry){fallback=selected=="CUDA"?1:2;Run();}return;}
 var current=p;busy=true;try{using(var wc=new WebClient()){wc.Proxy=null;if(token!="")wc.Headers["Authorization"]="Bearer "+token;await wc.DownloadStringTaskAsync(addr+"/health");if(current==p){ready=true;Text="Dory API • Hazır • "+selected;}}}catch{}finally{busy=false;}
 };timer.Start(); if(Array.IndexOf(Environment.GetCommandLineArgs(),"--fast16")>=0)context.SelectedIndex=2; if(Array.IndexOf(Environment.GetCommandLineArgs(),"--start")>=0)Shown+=delegate{Run();};
 }
 void End(){if(p!=null){try{if(!p.HasExited)p.Kill();}catch(Exception e){MessageBox.Show(e.Message);return;}p.Dispose();p=null;}start.Enabled=pick.Enabled=host.Enabled=port.Enabled=true;loops.Enabled=context.Enabled=mode.Enabled=true;layers.Enabled=mode.SelectedIndex==3;gpuStatus.Text="Durduruldu";key.ReadOnly=false;stop.Enabled=false;Text="Dory API • Durduruldu";}
 void Run(){
 IPAddress ip;int n;token=key.Text.Trim();
 if(!File.Exists(model.Text)||!IPAddress.TryParse(host.Text,out ip)||ip.AddressFamily!=System.Net.Sockets.AddressFamily.InterNetwork||!int.TryParse(port.Text,out n)||n<1||n>65535||!System.Text.RegularExpressions.Regex.IsMatch(token,"^[A-Za-z0-9_-]*$")||(!IPAddress.IsLoopback(ip)&&token.Length<16)){MessageBox.Show("GGUF, IPv4 ve portu kontrol edin. Ağ için en az 16 karakterlik anahtar girin (harf, rakam, _ veya -).");return;}
 addr="http://"+(ip.Equals(IPAddress.Any)?"127.0.0.1":ip.ToString())+":"+n;url.Text=addr+"/v1";log.Clear();
 int ctx=sizes[context.SelectedIndex];
 if(IsDory() && ctx>262144 && MessageBox.Show("Dory 2.0 için doğal sınır 256K. Bu seçimde yalnızca KV önbelleği yaklaşık "+(ctx/262144.0*7.96875).ToString("F1")+" GiB RAM kullanır. Bellek yetersiz kalabilir ve yanıt kalitesi düşebilir. Yine de başlatılsın mı?","Deneysel bağlam",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
 if(!IsDory() && ctx>=524288 && MessageBox.Show("Modelin desteklediği bağlamı ve boş RAM miktarını kontrol edin. Büyük bağlamlar belleği tüketebilir. Başlatılsın mı?","Büyük bağlam",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return; string cache=ctx>=262144?" -ctk q8_0 -ctv q8_0 -fa on":"";
 int choice=mode.SelectedIndex;
 int attempt=fallback;
 fallback=0;
 string engine=choice==4?"":choice==1?"cuda":choice==2?"vulkan":attempt<1 && File.Exists(Binary("cuda")) && File.Exists(Path.Combine(Environment.SystemDirectory,"nvcuda.dll"))?"cuda":attempt<2 && File.Exists(Binary("vulkan")) && File.Exists(Path.Combine(Environment.SystemDirectory,"vulkan-1.dll"))?"vulkan":"";
 if(!File.Exists(Binary(engine)) || (choice==3 && engine=="")){MessageBox.Show("İstenen motor bulunamadı. GPU dosyalarını veya CPU modunu kontrol edin.");return;}
 if(engine=="cuda" && IsDory() && ctx>=65536)cache=" -ctk q8_0 -ctv q8_0 -fa on"; selected=engine==""?"CPU":engine.ToUpperInvariant();
 string ngl=engine==""?"0":choice==3?layers.Value.ToString():"auto";
 string opts=engine==""?"":" -lv 4 --fit-target 1024 -ub 128";
 gpuStatus.Text=selected+" • yükleniyor";speed.Text="Üretim  —";ready=false;
 if(IsDory() && loops.Value<4)opts+=" --override-kv dory2.num_loops=int:"+loops.Value;
 var si=new ProcessStartInfo(Binary(engine),"-m \""+model.Text+"\" --host "+ip+" --port "+n+" -a dory2 -c "+ctx+cache+" -np 1 -ngl "+ngl+opts){UseShellExecute=false,CreateNoWindow=true,RedirectStandardError=true,RedirectStandardOutput=true};
 si.EnvironmentVariables["LLAMA_API_KEY"]=token;
 try{Save(token);File.WriteAllText(gpuFile,choice+","+layers.Value+","+loops.Value);File.WriteAllText(pref,ctx.ToString());key.Text=token;p=new Process{StartInfo=si,SynchronizingObject=this};DataReceivedEventHandler show=(s,e)=>{if(s==p&&e.Data!=null){if(log.TextLength>24000)log.Clear();ParseLog(e.Data);log.AppendText(e.Data+Environment.NewLine);}};p.ErrorDataReceived+=show;p.OutputDataReceived+=show;p.Start();p.BeginErrorReadLine();p.BeginOutputReadLine();start.Enabled=pick.Enabled=host.Enabled=port.Enabled=false;loops.Enabled=context.Enabled=mode.Enabled=layers.Enabled=false;key.ReadOnly=true;stop.Enabled=true;Text="Dory API • Yükleniyor";}catch(Exception e){log.Text=e.Message;p=null;}
 }
 [STAThread]static void Main(){Application.EnableVisualStyles();try{Application.Run(new Dory());}catch(Exception e){MessageBox.Show(e.Message,"Dory API");}}
}










