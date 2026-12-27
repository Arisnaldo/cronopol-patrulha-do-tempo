using System;
using System.Drawing;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Threading;
using System.Collections.Generic;
namespace Cronopol {
public partial class Game {
    public static int[,] pads={{32,210,0},{86,210,1},{436,205,4},{389,211,5},{346,210,6},{435,161,7},{391,164,8},{347,164,9},{301,210,10},{301,164,11},{256,210,12},{256,164,13},{133,210,14},{134,165,15},{455,59,16}};
    public int Virtual(int x,int y){
       for(int j=0;j<pads.GetLength(0);j++)if(Math.Abs(pads[j,0]-x)<21&&Math.Abs(pads[j,1]-y)<21)return pads[j,2];return -1;
    }
    void TouchDraw(){
       string[] codes={"<",">","PULO","TIRO","PARA","DASH","REBO","USAR","CAFÉ","FIXA","LENTO","ECO","ITEM","TROCA","II"};
       for(int j=0;j<pads.GetLength(0);j++){int a=pads[j,0],b=pads[j,1];Tint(a-18,b-16,37,33,ink,155);Box(a-18,b-16,37,33,ice);Text(codes[j],a,b-3,white,1,1);}
    }
}
public class Desktop:Form {
    [StructLayout(LayoutKind.Sequential)]struct BI {public int size,width,height;public short planes,bits;public int compression,image,x,y,colors,important;}
    [StructLayout(LayoutKind.Sequential)]struct Pad {public uint packet;public ushort buttons;public byte left,right;public short lx,ly,rx,ry;}
    [StructLayout(LayoutKind.Sequential)]struct Msg {public IntPtr h;public uint m;public IntPtr w,l;public uint t;public int x,y;public uint priv;}
    [DllImport("user32.dll")]static extern bool PeekMessage(out Msg m,IntPtr h,int a,int b,int flags);
    [DllImport("user32.dll")]static extern bool SetProcessDPIAware();
    [DllImport("user32.dll")]static extern bool GetPointerType(int id,out int kind);
    [DllImport("user32.dll")]static extern IntPtr GetDC(IntPtr h);
    [DllImport("user32.dll")]static extern int ReleaseDC(IntPtr h,IntPtr dc);
    [DllImport("gdi32.dll")]static extern int StretchDIBits(IntPtr h,int x,int y,int w,int f,int a,int b,int c,int d,int[] data,ref BI info,uint usage,uint op);
    [DllImport("xinput1_4.dll")]static extern int XInputGetState(int id,out Pad state);
    [DllImport("winmm.dll")]static extern int timeBeginPeriod(int ms);
    [DllImport("winmm.dll")]static extern int timeEndPeriod(int ms);
    Game g;BI info=new BI{size=40,width=480,height=-270,planes=1,bits=32};
    HashSet<int> keys=new HashSet<int>();Dictionary<int,int> pointers=new Dictionary<int,int>();
    bool wide,mouse,noPad,active=true;int skip;Rectangle dest,normal;
    Stopwatch watch=new Stopwatch();double last,bank;
    public Desktop(bool test=false){
       g=new Game(test);Text="CRONOPOL  |  Patrulha do Tempo";StartPosition=FormStartPosition.CenterScreen;
       SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.Opaque,true);
       Size s=System.Windows.Forms.Screen.PrimaryScreen.WorkingArea.Size;int z=s.Width>=1480&&s.Height>=870?3:2;
       ClientSize=new Size(480*z,270*z);MinimumSize=new Size(500,321);BackColor=Color.Black;
       try{Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);}catch{}
       KeyPreview=true;KeyDown+=OnPress;KeyUp+=(sender,e)=>keys.Remove((int)e.KeyCode);
       Deactivate+=(sender,e)=>{active=false;keys.Clear();pointers.Clear();mouse=false;if(g.mode==Screen.Play)g.Go(Screen.Pause);};
       Activated+=(sender,e)=>{active=true;};
       MouseDown+=(sender,e)=>{if(e.Button==MouseButtons.Left){mouse=true;ClickAt(e.Location,-1);}else g.pressed[18]=true;};
       MouseUp+=(sender,e)=>{mouse=false;pointers.Remove(-1);};
       Resize+=(sender,e)=>Invalidate();
       FormClosing+=(sender,e)=>{if(g.sound!=null)g.sound.closed=true;if(!g.trial)g.Save();Application.Idle-=Loop;};
       Shown+=(sender,e)=>{g.sound=new Audio(!test);if(test)g.sound.volume=0;watch.Start();Application.Idle+=Loop;};
    }
    protected override bool IsInputKey(Keys keyData){return true;}
    protected override void WndProc(ref Message m){
       if((m.Msg==0x246||m.Msg==0x247||m.Msg==0x245)&&g!=null&&g.touch){
         int id=(int)(m.WParam.ToInt64()&65535),kind;
         if(GetPointerType(id,out kind)&&kind==2){
           if(m.Msg==0x247)pointers.Remove(id);
           else {long v=m.LParam.ToInt64();if(g.mode==Screen.Play||m.Msg==0x246)ClickAt(PointToClient(new Point((short)v,(short)(v>>16))),id);}
           m.Result=IntPtr.Zero;return;
         }
       }
       base.WndProc(ref m);
    }
    void ClickAt(Point v,int id){
       if(dest.Width==0)return;
       int x=(v.X-dest.X)*480/dest.Width,y=(v.Y-dest.Y)*270/dest.Height;
       if(g.mode==Screen.Play){int action=g.touch?g.Virtual(x,y):5;if(action>=0){if(!pointers.ContainsKey(id)||pointers[id]!=action)g.pressed[action]=true;pointers[id]=action;}else pointers.Remove(id);return;}
       if(g.mode==Screen.Title||g.mode==Screen.Hub||g.mode==Screen.Pause||g.mode==Screen.Map||g.mode==Screen.Store||g.mode==Screen.Options||g.mode==Screen.Skills||g.mode==Screen.Trial||g.mode==Screen.Down||g.mode==Screen.Confirm){
         string[] rows=g.Rows();int y0=g.mode==Screen.Title?118:g.mode==Screen.Hub?26:60;
         int step=g.mode==Screen.Title?19:g.mode==Screen.Hub?22:rows.Length>8?17:rows.Length>6?19:22;
         if(y>=y0&&y<y0+step*rows.Length)g.pick=(y-y0)/step;
         else{if(y>226&&g.mode!=Screen.Title)g.pressed[18]=true;return;}
       }
       g.pressed[17]=true;
    }
    void OnPress(object sender,KeyEventArgs e){
       int v=(int)e.KeyCode;if(!keys.Add(v))return;
       if(g.remap>=0){g.Rebind(v);keys.Remove(v);return;}
       if(v==122){g.full=!g.full;return;}
       if(e.Alt&&e.KeyCode==Keys.F4)return;
       e.SuppressKeyPress=true;int a=Array.IndexOf(g.binding,v);if(a>=0)g.pressed[a]=true;
       if(v>=37&&v<=40)g.pressed[new[]{0,2,1,3}[v-37]]=true;
    }
    void Input(){
       for(int i=0;i<20;i++)g.held[i]=active&&keys.Contains(g.binding[i]);
       g.held[0]|=keys.Contains(37);g.held[1]|=keys.Contains(39);g.held[2]|=keys.Contains(38);g.held[3]|=keys.Contains(40);g.held[7]|=keys.Contains(16);
       foreach(int i in pointers.Values)g.held[i]=true;
       if(mouse&&!g.touch&&g.mode==Screen.Play)g.held[5]=true;
       if(active&&!noPad&&--skip<=0)try{Pad s;
         if(XInputGetState(0,out s)==0){
           int b=s.buttons;
           g.held[0]|=(b&4)!=0||s.lx< -15000;g.held[1]|=(b&8)!=0||s.lx>15000;
           g.held[2]|=(b&1)!=0||s.ly>17500;g.held[3]|=(b&2)!=0||s.ly< -17500;
           bool modifier=g.mode==Screen.Play&&(b&2)!=0;
           g.held[4]|=(b&4096)!=0;g.held[5]|=(!modifier&&(b&16384)!=0)||s.right>99;g.held[6]|=(b&256)!=0;
           g.held[14]|=modifier&&(b&16384)!=0;g.held[15]|=modifier&&(b&32768)!=0;
           g.held[7]|=(b&512)!=0;g.held[8]|=s.left>99;g.held[9]|=!modifier&&(b&32768)!=0;
           g.held[10]|=(b&64)!=0;g.held[11]|=(b&128)!=0;g.held[12]|=(b&32)!=0;
           g.held[13]|=(b&8192)!=0&&g.mode==Screen.Play;g.held[16]|=(b&16)!=0;g.held[18]|=(b&8192)!=0&&g.mode!=Screen.Play;
         }else skip=100;
       }catch{noPad=true;}
       for(int i=0;i<20;i++){g.pressed[i]|=g.held[i]&&!g.previous[i];g.previous[i]=g.held[i];}
    }
    void SetWide(){
       wide=g.full;if(wide){normal=Bounds;var rect=System.Windows.Forms.Screen.FromControl(this).Bounds;WindowState=FormWindowState.Normal;FormBorderStyle=FormBorderStyle.None;Bounds=rect;}
       else{FormBorderStyle=FormBorderStyle.Sizable;Bounds=normal;}Invalidate();
    }
    void ShowPixels(){
       int w=Math.Min(ClientSize.Width,ClientSize.Height*16/9),h=w*9/16;if(w<=0)return;
       dest=new Rectangle((ClientSize.Width-w)/2,(ClientSize.Height-h)/2,w,h);
       IntPtr dc=GetDC(Handle);StretchDIBits(dc,dest.X,dest.Y,w,h,0,0,480,270,g.p,ref info,0,0xcc0020);ReleaseDC(Handle,dc);
    }
    protected override void OnPaint(PaintEventArgs e){e.Graphics.Clear(Color.Black);if(g!=null)ShowPixels();}
    void Loop(object sender,EventArgs e){
       Msg msg;while(!IsDisposed&&!PeekMessage(out msg,IntPtr.Zero,0,0,0)){
         double t=watch.Elapsed.TotalSeconds;bank+=Math.Min(.1,t-last);last=t;
         if(bank<1.0/60){Thread.Sleep(1);continue;}
         while(bank>=1.0/60){Input();g.Tick();bank-=1.0/60;}
         if(g.exitApp){Close();return;}if(wide!=g.full)SetWide();
         if(WindowState!=FormWindowState.Minimized){g.Draw();ShowPixels();}else Thread.Sleep(35);
       }
    }
    [STAThread]public static void Main(){
       SetProcessDPIAware();Application.EnableVisualStyles();timeBeginPeriod(1);
       try{Application.Run(new Desktop());}finally{timeEndPeriod(1);}
    }
}
}
