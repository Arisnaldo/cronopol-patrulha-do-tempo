using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
namespace Cronopol {
public class Verify {
   static void Snap(Game g,string name,int z=2){g.Draw();using(Bitmap b=g.BitmapCopy(z))b.Save(name+".png",ImageFormat.Png);}
   [STAThread]public static void Main(string[] args){
      if(args.Length>0&&args[0]=="--window"){WindowTest();return;}
      Game g=new Game(true);g.now=232;Snap(g,"title");g.NewGame(false);Snap(g,"story");
      g.Go(Screen.Play);g.clock=77;g.world=140;g.prompt="A D  MOVER   ESPAÇO  PULAR   J  ALGEMAR";Snap(g,"prologue");
      g.Start(1,false);g.world=71;g.P.inv=0;g.P.x=179;g.P.face=1;g.P.shot=10;Snap(g,"paris");
      g.cam=2460;g.L.arena=true;g.P.x=2610;g.transition=0;Snap(g,"baron");
      g.Go(Screen.Hub);Snap(g,"van");
      Stopwatch sw=Stopwatch.StartNew();
      g.Start(1,false);for(int i=0;i<300;i++){g.Tick();g.Draw();}
      Console.WriteLine("Render 300 frames = "+sw.ElapsedMilliseconds+"ms");
      using(Bitmap b=g.BitmapCopy(1))using(Bitmap ico=b.Clone(new Rectangle(0,0,48,48),PixelFormat.Format32bppArgb)){
         for(int y=0;y<48;y++)for(int x=0;x<48;x++){int n=(x-23)*(x-23)+(y-24)*(y-24);
           ico.SetPixel(x,y,n>484?Color.Transparent:Color.FromArgb(n>377?255:255,n>377?255:15,n>377?181:25,n>377?74:52));}
         for(int i=0;i<12;i++){int x=23+Pixels.SN(i*Math.PI/6,16),y=24+Pixels.CS(i*Math.PI/6,16);for(int j=0;j<2;j++)for(int k=0;k<2;k++)ico.SetPixel(x+j,y+k,Color.Aquamarine);}
         for(int i=0;i<13;i++)for(int j=-1;j<=1;j++){ico.SetPixel(23+j,24-i,Color.White);ico.SetPixel(23+i,24+i/2+j,Color.Aquamarine);}
         using(Icon ic=Icon.FromHandle(ico.GetHicon()))using(FileStream fs=File.Create("Clock.ico"))ic.Save(fs);
      }
      Check(g);
      CheckMore();
   }
   static void WindowTest(){
      System.Windows.Forms.Application.EnableVisualStyles();
      using(Desktop f=new Desktop(true)){
         f.ShowInTaskbar=false;f.Opacity=0;var timer=new System.Windows.Forms.Timer{Interval=200};int step=0;
         var priv=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
         var keys=typeof(System.Windows.Forms.Control).GetMethod("OnKeyDown",priv);var up=typeof(System.Windows.Forms.Control).GetMethod("OnKeyUp",priv);
         Game g=(Game)typeof(Desktop).GetField("g",priv).GetValue(f);
         timer.Tick+=(sender,e)=>{
            Console.WriteLine("Native window "+step+" "+g.mode+" frame "+g.now+" x="+(g.P==null?0:g.P.x));
            int code=step==0?13:step==1?27:step==2?68:0;
            if(code>0){var a=new System.Windows.Forms.KeyEventArgs((System.Windows.Forms.Keys)code);keys.Invoke(f,new object[]{a});if(step!=2)up.Invoke(f,new object[]{a});}
            if(++step>=7){timer.Stop();f.Close();}
         };
         timer.Start();System.Windows.Forms.Application.Run(f);timer.Dispose();
         Assert(g.mode==Screen.Play&&g.P.x>90,"render loop + key input");
      }
   }
   static void Assert(bool result,string name){Console.WriteLine((result?"OK ":"FAIL ")+name);if(!result)Environment.ExitCode=1;}
   static void Press(Game g,Act a){g.age=99;Tap(g,a);g.Tick();Array.Clear(g.held,0,20);}
   static void CheckMore(){
     Game g=new Game(true);g.NewGame(false);Press(g,Act.Pause);
     Assert(g.mode==Screen.Play,"skip opening");
     Press(g,Act.Stop);double w=g.world;for(int i=0;i<50;i++)g.Tick();
     Assert(g.world==w&&g.S.stop>0,"time stop");Press(g,Act.Stop);Press(g,Act.Blink);Assert(g.P.x>130&&g.P.inv>0,"blink");
     g.P.hp=3;Press(g,Act.Rewind);Assert(g.P.hp==g.MaxHP&&g.P.x<100,"rewind");
     for(int i=0;i<420;i++)g.Tick();
     Press(g,Act.Anchor);g.P.x+=90;Press(g,Act.Anchor);Assert(g.P.x<100,"anchor");
     Press(g,Act.Echo);Assert(g.S.echo.Count==300,"five-second echo");
     Press(g,Act.Slow);Assert(g.S.slow>0,"slow motion");
     g.P.x=727;g.P.y=220;g.Tick();g.testing=false;g.savePath=Path.GetFullPath("testsave/patrulha.sav");g.Save();g.Save();
     Game h=new Game(true);h.savePath=g.savePath;h.Load();Assert(h.active==0&&h.saved&&h.checkpoint==727&&!g.failedSave,"save roundtrip");
     h.Start(0,false,true);Assert(h.P.x==727,"restore checkpoint");
     int posts=0;for(int j=0;j<=g.End;j++){
       var stage=new Level(j,0);
       foreach(Thing o in stage.things)if(o.type=="post"){
          h.checkpoint=o.x;h.Start(j,false,true);for(int f=0;f<5;f++)h.Tick();
          if(h.P.y!=220||h.P.x!=o.x||!h.P.floor)throw new Exception("Checkpoint "+j+"/"+o.x);
          h.Draw();posts++;
       }
     }
     Console.WriteLine("OK "+posts+" checkpoint spawns");
     g.testing=true;g.unlocked=g.End;
     g.Start(1,false);g.P.x=1118;Press(g,Act.Stop);Hold(g,Act.Right);
     for(int f=0;f<57;f++)g.Tick();Array.Clear(g.held,0,20);
     Assert(g.L.things.Exists(o=>o.type=="plate"&&o.done),"move crate onto plate");
     Audio snd=new Audio(false);short[] block=new short[11025];int peak=0;
     for(int j=0;j<8;j++){snd.stage=j;snd.Play(j);snd.Fill(block);foreach(short s in block)peak=Math.Max(peak,Math.Abs(s));}
     Assert(peak>0&&peak<32767,"PCM audio signal");
     for(int k=0;k<=g.End;k++){g.Start(k,false);g.world=89;g.P.inv=0;g.cam=50;g.P.x=202;g.transition=0;g.P.shot=11;g.Tick();Snap(g,"stage"+k);
       if(k>0){g.cam=g.L.bossStart;g.L.arena=true;g.P.x=g.cam+125;g.P.inv=0;g.Tick();Snap(g,"boss"+k,1);}}
     foreach(Screen u in new[]{Screen.Skills,Screen.Map,Screen.Trial,Screen.Help,Screen.Options,Screen.Store,Screen.Pause}){g.Go(u);Snap(g,"menu"+u,1);}
#if !FIRST
     g.Start(2,false);g.P.x=2342;g.P.y=129;Press(g,Act.Use);Assert(g.L.hidden,"secret pocket");Press(g,Act.Use);Assert(!g.L.hidden,"secret return");
     for(int k=0;k<3;k++){g.Start(7,false);g.Go(Screen.Ending,k);Press(g,Act.OK);g.Draw();Press(g,Act.Pause);Assert(g.mode==Screen.Final&&g.endings==(1<<(k+1))-1,"ending "+k);Snap(g,"ending"+k,1);}
     g.Go(Screen.Gears);g.gearTimer=0;Press(g,Act.OK);g.Draw();int cash=g.coins;
     for(int i=0;i<3;i++)Press(g,Act.OK);Press(g,Act.Right);Press(g,Act.OK);Press(g,Act.Right);Press(g,Act.OK);Press(g,Act.OK);
     Assert(g.gearTimer==2&&g.coins==cash+15,"gear puzzle");
     g.Go(Screen.Gears,1);g.gearTimer=0;Press(g,Act.OK);for(int j=0;j<1170;j++){g.Tick();if(j%100==0)g.Draw();}
     Assert(g.mode==Screen.Race,"van race");Snap(g,"race",1);
     g.Go(Screen.Photo);Press(g,Act.OK);g.Draw();
     g.Go(Screen.Trial);Press(g,Act.OK);Assert(g.trial&&g.daily,"daily trial");Press(g,Act.Pause);g.pick=4;Press(g,Act.OK);Assert(!g.trial,"close trial");
#endif
   }
   static void Tap(Game g,Act a){g.pressed[(int)a]=true;g.held[(int)a]=true;}
   static void Hold(Game g,Act a){g.held[(int)a]=true;}
   static void Check(Game g){
      for(int k=0;k<=g.End;k++){
        g.Start(k,true);
        int lastX=0,stuck=0;marsJump=0;
        for(int i=0;i<6000&&g.mode!=Screen.Grade;i++){
          Array.Clear(g.held,0,20);
          if(g.mode==Screen.Talk){Tap(g,Act.OK);g.Tick();continue;}
          if(g.mode!=Screen.Play)break;
          Player p=g.P;Level l=g.L;PowerSystem s=g.S;
          int x=(int)p.x;
          if(x==lastX)stuck++;else stuck=0;lastX=x;
          if(!l.arena||x<l.bossStart+175)Hold(g,Act.Right);
          if(l.arena&&l.boss.x<x&&p.face==1){g.held[1]=false;Hold(g,Act.Left);}
          if(l.arena&&l.boss.x>x&&p.face==-1)Hold(g,Act.Right);
          Hold(g,Act.Fire);
          if(p.hp<4&&p.coffee>0)Tap(g,Act.Heal);
          if(l.arena&&l.boss.phase>1&&s.stop==0){
            if(k==4&&l.boss.open<=0&&s.rewind==0)Tap(g,Act.Rewind);
            else if((k==5||k==7&&l.boss.phase==2)&&s.echoPos>=s.echo.Count)Tap(g,Act.Echo);
            else if(k!=4&&k!=5&&k!=7)Tap(g,Act.Stop);
            else if(k==7&&l.boss.phase==3)Tap(g,Act.Stop);
          }
          if(!p.floor&&p.dy<0)Hold(g,Act.Jump);
          foreach(Tile t in l.tiles){
            if(t.broken&&t.x-x<78&&t.x>x&&s.rewind<=0)Tap(g,Act.Rewind);
            if(t==p.on&&t.x+t.w-x<12&&p.floor&&x<l.width-100&&t.kind!=3)Tap(g,Act.Jump);
          }
          foreach(Thing o in l.things){
            if(o.done)continue;
            int d=o.x-x;
            if(o.type=="wall"&&d>0&&d<40&&s.blink==0)Tap(g,Act.Blink);
            if(o.type=="laser"&&d>0&&d<56&&s.stop==0)Tap(g,Act.Stop);
            if((o.type=="npc"||o.type=="rift"||o.type=="exit")&&Math.Abs(d)<29&&Math.Abs(p.y-o.y)<30)Tap(g,Act.Use);
          }
          if(k>=2)Pilot(g,i,stuck);
          if(stuck>480)break;
          g.Tick();if(i%10==0)g.Draw();
        }
        Console.WriteLine(k+" "+g.mode+" x="+(int)g.P.x+" y="+(int)g.P.y+" hp="+g.P.hp+" t="+g.elapsed+" captures="+g.captures+" XP="+g.xp+" "+g.prompt+" "+g.notice);
        if(g.mode!=Screen.Grade){Snap(g,"fail"+k);Environment.ExitCode=1;}
        else if(k>0)Assert(g.L.boss.phase==(k>=3?3:2),"all boss phases "+k);
      }
   }
   static int marsJump;
   static void Pilot(Game g,int i,int stuck){
      int k=g.level,x=(int)g.P.x,y=(int)g.P.y;
      if(g.L.arena)return;
      foreach(Thing o in g.L.things){
        int d=o.x-x;
        if(!o.done&&(o.type=="plant"||o.type=="console"||o.type=="sun"||o.type=="dial"&&g.gearTimer==0)&&Math.Abs(d)<30&&Math.Abs(y-o.y)<29)Tap(g,Act.Use);
      }
      if(k==2&&x>460&&x<477)Tap(g,Act.Jump);
      if(k==3&&x>2004&&x<2011&&g.P.floor)Tap(g,Act.Jump);
      if(k==5&&x>1715&&!g.L.main){g.held[1]=false;if(x>1730)Hold(g,Act.Left);if(y>=190)Tap(g,Act.Use);}
      if(k==3&&g.gearTimer>0&&!g.L.solved){
         if(y==220&&x>1039)Tap(g,Act.Jump);if(x>=1135)g.held[1]=false;
      }
      if(k==6&&!g.L.solved&&x>950){
         if(y==220&&x>971&&g.P.floor){Tap(g,Act.Jump);marsJump=1;}
         if(y==171&&x>1050&&g.P.floor){Tap(g,Act.Jump);marsJump=2;}
         if(y==124&&x>1045&&g.P.floor){Tap(g,Act.Jump);marsJump=3;}
         if(marsJump==2&&x>1090)g.held[1]=false;
         if(marsJump==3){g.held[1]=false;if(x>1004)Hold(g,Act.Left);}
      }
      if(k==7&&!g.L.solved&&x>1128){
         g.held[1]=false;if(g.S.echoPos>=g.S.echo.Count)Tap(g,Act.Echo);
      }
      if(g.P.floor&&stuck>60&&stuck%43==0)Tap(g,Act.Jump);
      if(g.P.floor&&x<g.L.bossStart-85){
         if(k==3&&x>=550&&x<620||k==4&&x>=2150&&x<2190||k==5&&x>=1070&&x<1100||k==7&&x>=2622&&x<2661)Tap(g,Act.Jump);
         if(g.P.on!=null&&g.P.on.x+g.P.on.w-x<19&&g.P.on.kind!=3&&x>480)Tap(g,Act.Jump);
      }
      if(!g.P.floor&&g.P.dy>0.3&&g.P.y>=184&&g.S.blink==0&&x<g.L.bossStart-100){
        bool gap=true;foreach(Tile t in g.L.tiles)if(t.kind==0&&x>=t.x-6&&x<t.x+t.w)gap=false;
        if(gap)Tap(g,Act.Blink);
      }
   }
}
}
