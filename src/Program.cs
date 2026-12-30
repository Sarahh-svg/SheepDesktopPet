using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.Runtime.InteropServices;
class Sheep : Form {
 Bitmap[] sheets=new Bitmap[7];
 double[] rates={0,6.25,10,5,12.5};
 static int Clamp(double x){return Math.Max(0,Math.Min(255,(int)Math.Round(x)));}
 static void Grade(Bitmap art,int action){
 var bits=art.LockBits(new Rectangle(0,0,art.Width,art.Height),ImageLockMode.ReadWrite,PixelFormat.Format32bppPArgb);
 int pitch=bits.Stride;byte[] pixels=new byte[pitch*400];Marshal.Copy(bits.Scan0,pixels,0,pixels.Length);
 var input=(byte[])pixels.Clone();
 for(int y=0;y<400;y++)for(int x=0;x<art.Width;x++){
 int pos=y*pitch+4*x;int alpha=input[pos+3];if(alpha<128)continue;
 double b=input[pos]*255.0/alpha,g=input[pos+1]*255.0/alpha,r=input[pos+2]*255.0/alpha;
 double light=.299*r+.587*g+.114*b;
 if(action==2&&r>185&&g>170&&b>132&&r>b+18){
 double skin=Math.Min(1,(r-b-18)/27)*Math.Min(1,(b-132)/40)*Math.Min(1,(g-170)/30);
 g-=skin*34;b-=skin*13;}
 if(action==3&&r>185&&g>145&&r-g>18&&b>130){r+=12;g+=6;b+=4;}
 double edge=0;
 if(x%400>2&&x%400<397&&y>2&&y<397){
 double lum=0;int count=0;
 for(int j=-2;j<=2;j+=2)for(int k=-2;k<=2;k+=2){
 int q=pos+j*pitch+4*k;if(input[q+3]<236)continue;
 lum+=(input[q]*.114+input[q+1]*.587+input[q+2]*.299)*255/input[q+3];count++;}
 if(count>0)edge=Math.Max(-52,Math.Min(14,(light-lum/count)*1.15));}
 if(light<180)edge-=Math.Min(34,(180-light)*.45);
 if(action==3&&light>224)edge+=10;
 pixels[pos]=(byte)(Clamp(b+edge)*alpha/255);pixels[pos+1]=(byte)(Clamp(g+edge)*alpha/255);pixels[pos+2]=(byte)(Clamp(r+edge)*alpha/255);
 }
 Marshal.Copy(pixels,0,bits.Scan0,pixels.Length);art.UnlockBits(bits);
 }
 void LoadSheets(){
 using(var stream=typeof(Sheep).Assembly.GetManifestResourceStream("classic.png"))
 using(var art=new Bitmap(stream))sheets[5]=new Bitmap(art);
 string[] names={"","nap","eat","sleep","idle"};
 for(int i=1;i<=4;i++)using(var stream=typeof(Sheep).Assembly.GetManifestResourceStream(names[i]+".png"))
 using(var src=new Bitmap(stream)){sheets[i]=new Bitmap(src.Width,400,PixelFormat.Format32bppPArgb);using(var g=Graphics.FromImage(sheets[i]))g.DrawImageUnscaled(src,0,0);if(i!=4)Grade(sheets[i],i);}
 }
 int mode=7,width=200;
 bool drag;Point start,origin;
 Timer timer=new Timer();System.Diagnostics.Stopwatch clock=System.Diagnostics.Stopwatch.StartNew();
 double since;
 const int Smart=6,Combined=7;
 double pausedAt=-1,hoverUntil=-1;bool wasNear;
 bool Interactive {get{return mode==Smart||mode==Combined;}}
 [StructLayout(LayoutKind.Sequential)]struct LastInput{public uint size,tick;}
 [DllImport("user32.dll")]static extern bool GetLastInputInfo(ref LastInput info);
 static double Idle(){
 var data=new LastInput{size=8};
 return GetLastInputInfo(ref data)?unchecked((uint)Environment.TickCount-data.tick)/1000.0:0;}
 bool moved,second,near;
 int gazeX,gazeY,active=-1,fx=0,offset;
 double began,effectAt,clickAt=-1;
 long lastMeal=-1;
 void Choose(int n){mode=n;pausedAt=hoverUntil=-1;since=clock.Elapsed.TotalSeconds;fx=0;active=-1;clickAt=-1;RestoreTop();}
 void RestoreTop(){if(offset!=0){Top+=offset;offset=0;}}
 void Snack(){fx=2;effectAt=clock.Elapsed.TotalSeconds;clickAt=-1;}
 void Clicked(bool twice,double t){
 if(twice){clickAt=-1;fx=7;effectAt=t;}
 else clickAt=t+SystemInformation.DoubleClickTime*.001;}
 int Priority(double t,DateTime now,double idle,out double u){
 u=t-since;
 if(drag&&moved){u=t;return 8;}
 if(clickAt>=0&&t>=clickAt){clickAt=-1;fx=2;effectAt=t;}
 if(fx!=0){
 double elapsed=t-effectAt;
 if(elapsed<(fx==2?5.5:1.1)){u=elapsed;return fx;}
 fx=0;active=-1;}
 if(Interactive){
 if((now.Hour==12||now.Hour==18)&&now.Minute==0&&idle<180&&!drag){
 long meal=now.Ticks/TimeSpan.TicksPerHour;
 if(lastMeal!=meal){lastMeal=meal;fx=2;effectAt=t;u=0;return 2;}}
 int a=(now.Hour>=23||now.Hour<7)?1:idle>=180?3:5;
 if(a==5&&mode==Combined&&t>=hoverUntil){active=-1;return 0;}
 if(a!=active){active=a;began=t;}
 u=t-began;return a;}
 return 0;
 }
 int Decide(double t,DateTime now,double idle,out double u){
 int priority=Priority(t,now,idle,out u);
 if(priority!=0){if(pausedAt<0)pausedAt=t;return priority;}
 if(pausedAt>=0){since+=t-pausedAt;pausedAt=-1;}
 u=Math.Max(0,t-since);
 if(mode!=Combined&&mode!=0)return mode;
 u%=16;
 if(u<3.2)return 5;
 u-=3.2;if(u<4.4)return 2;
 u-=4.4;if(u<5.2)return 3;
 u-=5.2;return 1;
 }
 int ActionAt(double t,out double u){Look(Cursor.Position.X-Left-width*.48,Cursor.Position.Y-Top-width*.44);
 if(mode==Combined&&near&&!wasNear&&!drag&&fx==0&&clickAt<0)hoverUntil=t+2;
 wasNear=near;
 if(!near||drag||fx!=0)hoverUntil=-1;
 return Decide(t,DateTime.Now,Interactive?Idle():0,out u);}
 void Look(double x,double y){
 double distance=Math.Sqrt(x*x+y*y);
 near=distance<=width*1.55;
 double scale=23/Math.Max(width*.27,distance);
 gazeX=near?(int)Math.Round(x*scale):0;gazeY=near?(int)Math.Round(y*scale):0;
 }
 static int Rise(double u,int size){
 double v=u/.55;int k=(int)v;v-=k;
 return (int)Math.Round(4*v*(1-v)*size*(k==0?.24:.13));}
 void Face(Graphics g,int left,int h,int w,int a,bool blink){
 g.SmoothingMode=SmoothingMode.AntiAlias;
 g.TranslateTransform(left,3);g.ScaleTransform(w/610f,h/719f);
 using(var skin=new SolidBrush(Color.FromArgb(253,208,176)))
 using(var pink=new SolidBrush(Color.FromArgb(255,153,145)))
 using(var pen=new Pen(Color.Black,5){StartCap=LineCap.Round,EndCap=LineCap.Round,LineJoin=LineJoin.Round}){
 bool joy=a==7,grump=a==8;
 for(int i=0;i<2;i++){
 int x=224+i*141,y=319+i*3,k=i==0?1:-1;
 g.FillRectangle(skin,x-35,235,72,30);
 if(grump)g.DrawBezier(pen,x-26*k,241,x-10*k,250,x+12*k,260,x+30*k,260);
 else g.DrawBezier(pen,x-25,251,x-14,joy?239:228,x+15,joy?239:228,x+26,248);
 if(grump||joy||blink){
 g.FillEllipse(skin,x-52,y-52,104,104);
 pen.Width=8;
 if(grump)g.DrawLines(pen,new Point[]{new Point(x-26*k,y-16),new Point(x+22*k,y),new Point(x-26*k,y+16)});
 else g.DrawBezier(pen,x-33,y+7,x-16,joy?y-34:y+22,x+16,joy?y-34:y+22,x+33,y+7);
 pen.Width=5;
 }else{
 g.FillEllipse(Brushes.White,x-45,y-45,90,90);
 g.FillEllipse(Brushes.Black,x+gazeX-18,y+gazeY-18,36,36);
 g.FillEllipse(Brushes.White,x+gazeX-14,y+gazeY-14,12,12);}
 if(joy||grump)g.FillEllipse(pink,x-30*k-25,361,50,22);
 }
 g.FillRectangle(skin,238,395,115,84);
 if(joy){
 using(var mouth=new GraphicsPath()){
 mouth.AddBezier(236,402,266,416,321,416,354,401);
 mouth.AddBezier(354,401,351,502,239,502,236,402);
 using(var inside=new SolidBrush(Color.FromArgb(131,46,48)))g.FillPath(inside,mouth);
 var state=g.Save();g.SetClip(mouth);g.FillEllipse(pink,237,433,118,66);g.FillRectangle(Brushes.White,235,401,120,21);g.Restore(state);
 g.DrawPath(pen,mouth);}
 }else if(grump){
 g.DrawBezier(pen,274,409,309,405,319,420,293,426);
 g.DrawBezier(pen,293,426,319,432,308,447,274,443);
 }else if(blink)g.DrawBezier(pen,264,411,277,438,313,438,327,411);
 else{
 using(var inside=new SolidBrush(Color.FromArgb(133,55,48)))g.FillEllipse(inside,278,401,34,40);
 g.FillEllipse(pink,283,423,24,15);g.DrawEllipse(pen,278,401,34,40);}
 }}

 Bitmap Frame(int size,int a,double u){
 Bitmap img=new Bitmap(size,size,PixelFormat.Format32bppPArgb);
 using(var g=Graphics.FromImage(img)){
 g.InterpolationMode=InterpolationMode.HighQualityBicubic;g.PixelOffsetMode=PixelOffsetMode.HighQuality;
 if(a==5||a==7||a==8){
 if(a==8){g.TranslateTransform(size/2f,size/2f);g.RotateTransform((float)Math.Sin(u*20)*4.2f);g.TranslateTransform(-size/2f,-size/2f);}
 int h=size-6,w=(int)Math.Round((double)h*sheets[5].Width/sheets[5].Height);
 g.DrawImage(sheets[5],new Rectangle((size-w)/2,3,w,h),0,0,sheets[5].Width,sheets[5].Height,GraphicsUnit.Pixel);
 if(near||a!=5||Blink(u))Face(g,(size-w)/2,h,w,a,Blink(u));
 return img;}
 int index=(int)(u*rates[a])%(sheets[a].Width/400);
 int side=a==2?(int)(size*.98):size;
 g.DrawImage(sheets[a],new Rectangle((size-side)/2,size-side+(a==1?size/5:-2),side,side),new Rectangle(400*index,0,400,400),GraphicsUnit.Pixel);
 }return img;}
 [DllImport("user32.dll")]static extern bool SetProcessDPIAware();
 [DllImport("user32.dll")]static extern IntPtr GetDC(IntPtr h);
 [DllImport("user32.dll")]static extern int ReleaseDC(IntPtr h,IntPtr dc);
 [DllImport("gdi32.dll")]static extern IntPtr CreateCompatibleDC(IntPtr dc);
 [DllImport("gdi32.dll")]static extern bool DeleteDC(IntPtr dc);
 [DllImport("gdi32.dll")]static extern IntPtr SelectObject(IntPtr dc,IntPtr o);
 [DllImport("gdi32.dll")]static extern bool DeleteObject(IntPtr o);
 [StructLayout(LayoutKind.Sequential,Pack=1)]struct Blend{public byte op,flags,alpha,format;}
 [DllImport("user32.dll",SetLastError=true)]static extern bool UpdateLayeredWindow(IntPtr h,IntPtr dst,ref Point p,ref Size size,IntPtr src,ref Point zero,int key,ref Blend b,int flags);
 protected override CreateParams CreateParams{get{var cp=base.CreateParams;cp.ExStyle|=0x80080;return cp;}}


 int last=-1,lastSize=-1;
 static bool Blink(double u){return u%3.2>2.96&&u%3.2<3.12;}
 void Draw(){
 double t=clock.Elapsed.TotalSeconds,u;int a=ActionAt(t,out u);
 int up=a==7?Math.Min(Rise(u,width),Math.Max(0,Top+offset-Screen.FromControl(this).WorkingArea.Top)):0;
 if(up!=offset){Top+=offset-up;offset=up;}
 if(a==5||a==7)Look(Cursor.Position.X-Left-width*.48,Cursor.Position.Y-Top-width*.44);
 int key=a*10000+(a==5||a==7?(near?1+(gazeX+24)*50+gazeY+24:0):a==8?(int)(t*25)%9999:(int)(u*rates[a])%(sheets[a].Width/400));
 if(a==5&&Blink(u))key+=3000;
 if(last==key&&lastSize==width)return;
 last=key;lastSize=width;
 using(Bitmap bmp=Frame(width,a,u)){
 IntPtr d=GetDC(IntPtr.Zero),dc=CreateCompatibleDC(d),obj=bmp.GetHbitmap(Color.FromArgb(0)),prev=SelectObject(dc,obj);
 Point p=Location,z=Point.Empty; Size sz=bmp.Size;var b=new Blend{alpha=255,format=1};
 bool ok=UpdateLayeredWindow(Handle,d,ref p,ref sz,dc,ref z,0,ref b,2);
 SelectObject(dc,prev);DeleteObject(obj);DeleteDC(dc);ReleaseDC(IntPtr.Zero,d);
 if(!ok)throw new Exception("绘制窗口失败");
 }}
 void Fit(int w){
 var a=Screen.FromControl(this).WorkingArea;
 int x=Left+(width-w)/2,y=Top+(width-w);width=w;
 Location=new Point(Math.Max(a.Left,Math.Min(x,a.Right-w)),Math.Max(a.Top,Math.Min(y,a.Bottom-w)));Draw();}
 Sheep(){LoadSheets();
 Text="懒羊羊 · 经典画风";FormBorderStyle=FormBorderStyle.None;ShowInTaskbar=false;TopMost=true;StartPosition=FormStartPosition.Manual;Cursor=Cursors.Hand;
 var a=Screen.PrimaryScreen.WorkingArea;Location=new Point(a.Right-width-45,a.Bottom-width-10);
 var menu=new ContextMenuStrip();

 string[] actions={"仅定时轮换","侧躺小睡","吃菜叶","摇椅睡觉","嘟嘴","高清站姿","仅智能触发","自动轮换 + 智能触发（默认）"};
 for(int i=0;i<actions.Length;i++){int n=i;menu.Items.Add(actions[i],null,delegate{Choose(n);});}
 var smartItem=menu.Items[7];menu.Items.RemoveAt(7);menu.Items.Insert(0,smartItem);
 menu.Opening+=delegate{for(int j=0;j<actions.Length;j++)((ToolStripMenuItem)menu.Items[j]).Checked=(j==0?7:j-1)==mode;};
 menu.Items.Add(new ToolStripSeparator());
 var scales=new ToolStripMenuItem("调整大小");menu.Items.Add(scales);
 foreach(int v in new[]{130,170,200,270,340,420}){int n=v;scales.DropDownItems.Add(n+" px",null,delegate{Fit(n);});}
 var top=new ToolStripMenuItem("保持置顶"){Checked=true,CheckOnClick=true};top.Click+=delegate{TopMost=top.Checked;};menu.Items.Add(top);
 menu.Items.Add("退出",null,delegate{Close();});ContextMenuStrip=menu;
 MouseDown+=delegate(object o,MouseEventArgs e){
 if(e.Button!=MouseButtons.Left)return;
 second=e.Clicks>1||clickAt>=clock.Elapsed.TotalSeconds;
 clickAt=-1;fx=0;RestoreTop();drag=true;moved=false;Capture=true;start=Cursor.Position;origin=Location;};
 MouseMove+=delegate{if(!drag)return;
 Point delta=Cursor.Position-(Size)start;
 if(Math.Abs(delta.X)+Math.Abs(delta.Y)>=5)moved=true;
 if(moved)Location=origin+(Size)delta;};
 MouseUp+=delegate(object o,MouseEventArgs e){if(drag&&e.Button==MouseButtons.Left){
 drag=false;Capture=false;if(!moved)Clicked(second,clock.Elapsed.TotalSeconds);Fit(width);}};
 MouseCaptureChanged+=delegate{if(drag&&!Capture&&Control.MouseButtons!=MouseButtons.None)drag=false;};
 timer.Interval=40;timer.Tick+=delegate{Draw();};Shown+=delegate{Draw();timer.Start();};FormClosed+=delegate{timer.Dispose();};
 }
 [STAThread]static void Main(string[] args){
 SetProcessDPIAware(); Application.EnableVisualStyles();
 using(var f=new Sheep()){

 DateTime day=new DateTime(2026,12,30,10,0,0);
 if(args.Length>0&&args[0]=="preview"){
 for(int i=0;i<330;i++){
 double t=i*.04;
 if(i==20)f.hoverUntil=t+2;
 if(i==80)f.Clicked(true,t);
 if(i==124)f.drag=f.moved=true;
 if(i==157)f.drag=f.moved=false;
 f.Look(i>=20&&i<70?140*Math.Cos((t-.8)*3.14):500,60*Math.Sin((t-.8)*3.14));
 double u;int a=f.Decide(t,day,0,out u);
 using(var pic=new Bitmap(320,284))using(var g=Graphics.FromImage(pic)){
 g.Clear(Color.FromArgb(227,240,235));
 using(var img=f.Frame(200,a,u))g.DrawImageUnscaled(img,60+(a==8?(int)(40*Math.Sin((t-4.96)*4.76)):0),64-(a==7?Rise(u,200):0));
 pic.Save("combined/"+i+".png",ImageFormat.Png);}}
 return;}
 if(args.Length>0&&args[0]=="test"){
 f.Shown+=delegate{
 double v;
 Action<int,int> check=delegate(int actual,int expected){if(actual!=expected)throw new Exception(actual+" != "+expected);};
 check(f.mode,7);
 check(f.Decide(4,day,0,out v),2);
 f.Clicked(true,4);check(f.Decide(4,day,0,out v),7);check(f.Decide(5.2,day,0,out v),2);
 check((int)Math.Round(v*100),80);
 f.drag=f.moved=true;check(f.Decide(5.4,day,0,out v),8);f.drag=false;
 check(f.Decide(10,day,0,out v),2);check((int)Math.Round(v*100),100);
 check(f.Decide(11,day,180,out v),3);check(f.Decide(50,day,0,out v),2);check((int)Math.Round(v*100),200);
 check(f.Decide(51,day.AddHours(13),0,out v),1);check(f.Decide(100,day.AddHours(-3),0,out v),2);
 check((int)Math.Round(v*100),300);
 check(f.Decide(101,day.AddHours(2),0,out v),2);check(f.Decide(107,day.AddHours(2),0,out v),2);
 check((int)Math.Round(v*100),400);check(f.Decide(108,day,0,out v),3);
 f.Clicked(false,108);check(f.Decide(110,day,0,out v),2);check(f.Decide(116,day,0,out v),3);
 f.hoverUntil=120;check(f.Decide(117,day,0,out v),5);check(f.Decide(121,day,0,out v),3);
 for(int i=0;i<=7;i++){((ToolStripMenuItem)f.ContextMenuStrip.Items[i]).PerformClick();check(f.mode,i==0?7:i-1);f.Fit(170);f.Draw();}
 f.Close();};}
 Application.Run(f);}
 }
}
