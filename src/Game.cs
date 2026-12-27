using System;
using System.IO;
using System.Windows.Forms;
using System.Collections.Generic;
namespace Cronopol {
public enum Screen {Title,Intro,Play,Pause,Talk,Hub,Map,Skills,Store,Journal,Options,Keys,Grade,Down,Ending,Final,Trial,Race,Gears,Photo,Help,Confirm}
public enum Act {Left,Right,Up,Down,Jump,Fire,Stop,Blink,Rewind,Use,Heal,Anchor,Slow,Echo,Tool,Next,Pause,OK,Back,Prev}
public partial class Game {
    public Screen mode=Screen.Title,parent=Screen.Title,after=Screen.Play;
    public int age,now,pick,remap=-1,book,level,lastLevel,clock,elapsed,checkpoint,captures,hits,grade,bonusXP;
    public int xp,coins,integrity=100,unlocked,skills,owned=1,tool,diff=1,music=2,cycle,medals,endings;
    public bool reduce,contrast,captions,touch,full,saved,testing,exitApp,trial,daily,changed,canSave=true,failedSave;
    public int[] stars=new int[8],best=new int[8],collect=new int[8],rank=new int[8],branch=new int[3];
    public int doneFlags,jobFlags,backup,active=-1;
    public int caseTicks,caseDamage,caseCaptures,caseStyle,caseXP,dailyDay,dailyScore;
    public bool sealedRift,caseRescue,eligible;
    public int[,] scores=new int[8,3];
    public int Today{get{return DateTime.Today.Year*1000+DateTime.Today.DayOfYear;}}
    public string savePath;
    public int[] binding={(int)Keys.A,(int)Keys.D,(int)Keys.W,(int)Keys.S,(int)Keys.Space,(int)Keys.J,(int)Keys.Q,(int)Keys.K,(int)Keys.R,(int)Keys.E,(int)Keys.F,(int)Keys.X,(int)Keys.C,(int)Keys.V,(int)Keys.B,(int)Keys.Tab,(int)Keys.Escape,(int)Keys.Enter,(int)Keys.Back,(int)Keys.Z};
    public static string[] acts={"ESQUERDA","DIREITA","CIMA","BAIXO","PULAR","ALGEMAR","PARAR O TEMPO","PISCADA","REBOBINAR","INTERAGIR","CAFÉ QUÂNTICO","ÂNCORA PESSOAL","CÂMERA LENTA","ECO","USAR GADGET","PRÓX. GADGET","PAUSA","CONFIRMAR","VOLTAR","ANTERIOR"};
    public bool[] held=new bool[20],pressed=new bool[20],previous=new bool[20];
    public Level L;public Player P;public PowerSystem S;
    public string prompt="",notice="",soundText="",gradeName="",target="";
    public int noticeTime,soundTime,quake,flash,ripple,alertTime,transition,downTime,revive,paradoxBoss,gearTimer;
    public double cam,world,oxygen=100;
    public int px,py;
    public List<Dust> motes=new List<Dust>();
    public Random dice;
    public Audio sound;
    public string[] script;
    public int line;
    public Action finishTalk;
    public int Niv {get{return Math.Min(30,1+xp/135);}}
    public int MaxHP {get{return (diff==0?10:diff==1?7:5)+branch[2];}}
    public int End {get{
#if FIRST
        return 1;
#else
        return 7;
#endif
    }}
    public bool Hit(Act a){return pressed[(int)a];}
    public bool Held(Act a){return held[(int)a];}
    public bool Ok {get{return Hit(Act.OK)||Hit(Act.Jump)||Hit(Act.Use)||Hit(Act.Fire);}}
    public bool Back {get{return Hit(Act.Back)||Hit(Act.Pause);}}
    public string Key(Act a){int v=binding[(int)a];return v==32?"ESPAÇO":v==27?"ESC":v==13?"ENTER":v==16?"SHIFT":v==17?"CTRL":((Keys)v).ToString().ToUpperInvariant();}
    public string Hint(Act a){return "["+Key(a)+"] ";}
    public void Go(Screen v,int select=0){mode=v;pick=select;age=0;remap=-1;}
    public void Talk(Action end,params string[] lines){Go(Screen.Talk);script=lines;line=0;finishTalk=end;Beep(5);}
    public void Tip(string s,int len=160){notice=s;noticeTime=len;}
    public void Beep(int id){
       if(sound!=null)sound.Play(id);if(captions&&id!=1&&id!=0){soundText=Audio.titles[id];soundTime=65;}
    }
    public Game(bool test=false){
       testing=test;dice=test?new Random(7294):new Random();
       if(!testing){
         savePath=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Cronopol","patrulha.sav");
         if(End==1)savePath+=".etapa1";
         if(End==7&&!File.Exists(savePath)&&File.Exists(savePath+".etapa1")){
             savePath+=".etapa1";Load();savePath=savePath.Substring(0,savePath.Length-7);
             if((doneFlags&2)!=0)unlocked=Max(2,unlocked);
         }else Load();
       }
    }
    public void StampCheckpoint(){
       if(!trial){caseTicks=elapsed;caseDamage=hits;caseCaptures=captures;caseXP=bonusXP;caseStyle=0;
         foreach(int a in S.used)caseStyle|=1<<a;caseRescue=L.rescue;sealedRift=L.main;}
    }
    public void Save(){
       if(testing||trial)return;
       try{
        Directory.CreateDirectory(Path.GetDirectoryName(savePath));
        using(var w=new BinaryWriter(File.Create(savePath+".new"))){
          w.Write(28910004);
          foreach(int v in new[]{xp,coins,integrity,unlocked,skills,owned,tool,diff,music,cycle,medals,endings,doneFlags,jobFlags,active,checkpoint})w.Write(v);
          foreach(bool b in new[]{reduce,contrast,captions,touch,full,saved})w.Write(b);
          foreach(int[] ar in new[]{stars,best,collect,rank,branch,binding})foreach(int i in ar)w.Write(i);
          w.Write(caseTicks);w.Write(caseDamage);w.Write(caseCaptures);w.Write(caseStyle);w.Write(caseXP);
          w.Write(sealedRift);w.Write(caseRescue);w.Write(dailyDay);w.Write(dailyScore);
          foreach(int n in scores)w.Write(n);
        }
        if(File.Exists(savePath))File.Replace(savePath+".new",savePath,savePath+".bak");else File.Move(savePath+".new",savePath);
       }catch{failedSave=true;}
    }
    public void Load(){
       foreach(string f in new[]{savePath,savePath+".bak"})try{
         if(!File.Exists(f))continue;
         using(var r=new BinaryReader(File.OpenRead(f))){
           if(r.ReadInt32()!=28910004)continue;
           xp=r.ReadInt32();coins=r.ReadInt32();integrity=r.ReadInt32();unlocked=r.ReadInt32();skills=r.ReadInt32();owned=r.ReadInt32();tool=r.ReadInt32();diff=r.ReadInt32();music=r.ReadInt32();cycle=r.ReadInt32();medals=r.ReadInt32();endings=r.ReadInt32();doneFlags=r.ReadInt32();jobFlags=r.ReadInt32();active=r.ReadInt32();checkpoint=r.ReadInt32();
           reduce=r.ReadBoolean();contrast=r.ReadBoolean();captions=r.ReadBoolean();touch=r.ReadBoolean();full=r.ReadBoolean();saved=r.ReadBoolean();
           foreach(int[] ar in new[]{stars,best,collect,rank,branch,binding})for(int i=0;i<ar.Length;i++)ar[i]=r.ReadInt32();
           if(r.BaseStream.Position<r.BaseStream.Length){
             caseTicks=r.ReadInt32();caseDamage=r.ReadInt32();caseCaptures=r.ReadInt32();caseStyle=r.ReadInt32();caseXP=r.ReadInt32();
             sealedRift=r.ReadBoolean();caseRescue=r.ReadBoolean();dailyDay=r.ReadInt32();dailyScore=r.ReadInt32();
             for(int a=0;a<8;a++)for(int b=0;b<3;b++)scores[a,b]=r.ReadInt32();
           }
           if(unlocked<0||unlocked>7||active>7||active< -1||diff<0||diff>2)throw new Exception();
           return;
         }
       }catch{saved=false;active=-1;failedSave=true;}
    }
    public void NewGame(bool plus){
       trial=daily=false;
       if(plus)cycle++;else{xp=coins=cycle=skills=tool=medals=endings=0;owned=1;branch=new int[3];collect=new int[8];}
       stars=new int[8];doneFlags=jobFlags=unlocked=checkpoint=0;integrity=100;saved=true;
       Start(0,true);
    }
    public void Start(int id,bool intro,bool resume=false){
       L=new Level(id,cycle+(diff==2?1:0));P=new Player();S=new PowerSystem();level=id;prompt="";notice="";capturesFx.Clear();downTime=gearTimer=0;
       if(!resume)checkpoint=0;
       if(!trial&&!resume){caseTicks=caseDamage=caseCaptures=caseStyle=caseXP=0;sealedRift=caseRescue=false;}
       eligible=!resume;
       if(checkpoint<0||checkpoint>=L.width-100)checkpoint=0;
       if(!trial)active=id;
       if(trial&&daily)dice=new Random(Today);
       world=elapsed=clock=hits=captures=bonusXP=0;quake=flash=noticeTime=ripple=paradoxBoss=0;
       if(resume&&!trial){elapsed=caseTicks;hits=caseDamage;captures=caseCaptures;bonusXP=caseXP;for(int a=0;a<10;a++)if((caseStyle&(1<<a))!=0)S.used.Add(a);}
       P.hp=MaxHP;P.x=P.safeX=Max(63,checkpoint);P.y=P.safeY=220;P.floor=true;P.inv=50;oxygen=100;
       cam=Clamp((int)P.x-134,0,L.width-W);motes.Clear();target=Missions[id];transition=91;revive=0;
       foreach(Thing o in L.things){
         if(o.type=="post"&&o.x<=checkpoint)o.done=true;
         if((o.type=="crate"||o.type=="plate")&&o.x<checkpoint)o.done=true;
         if(o.type=="rift"&&((!trial&&sealedRift)||o.x<checkpoint))L.main=o.done=true;
         if(o.type=="quest"&&!trial&&caseRescue)L.rescue=L.quest=o.done=true;
         if(o.type=="npc"&&checkpoint>0)L.quest=true;
         if(o.type=="page"||o.type=="letter"||o.type=="relic")o.done=(collect[id]&ItemBit(o.type))!=0;
       }
       foreach(Enemy e in L.foes)if(e.x<checkpoint-50&&e.type<20)e.dead=true;
       foreach(Tile tile in L.tiles)if(tile.x<checkpoint)tile.broken=false;
       L.solved=checkpoint>BossGatePosition();
       if(trial&&daily){L.N(9,534,193);L.N(1,L.width/2,132);}
#if !FIRST
       eventTime=0;outside=null;secretTime=0; 
       foreach(Tile t in L.tiles)if(t.kind==5)t.broken=!L.solved;
#endif
       Go(Screen.Play);
       if(intro&&!trial)Opening(id);
       Save();
    }
    void Opening(int id){
       Action play=()=>{Go(Screen.Play);};
       if(id==0)Talk(play,"TIC|2891. Delegacia do Tempo Zero. Inspetor Vortex, sua aposentadoria acaba de ser revogada.",
         "CAE|Mas eu já tinha aprendido a fazer pão. O que houve, TIC?",
         "TIC|Os Revisionistas invadiram a Delegacia. Valquíria está sozinha com o Núcleo Cronos.",
         "CAE|Minha ex-parceira aguenta cinco minutos. Meu joelho é que não. Vamos.");
       else if(id==1)Talk(play,"TIC|Paris, 1906. Alguém desmontou o 14-Bis na véspera do voo. Siga os rastros de energia vermelha.",
         "CAE|Pega a chave de fenda, TIC. Hoje a gente vai dar asas ao Brasil.");
       else EraIntro(id,play);
    }
    public void Tick(){
       now++;age++;
       if(age>1000000)age=500;
       if(soundTime>0)soundTime--;
       if(noticeTime>0)noticeTime--;
       if(mode==Screen.Play){if(Back){Go(Screen.Pause);Beep(0);}else Step();}
       else if(mode==Screen.Talk){
          if(age>7&&(Ok||Back)){if(Back||++line>=script.Length){finishTalk();}else{age=0;Beep(5);}}
       }else Menus();
       if(sound!=null){sound.volume=music;sound.stage=mode==Screen.Title||mode==Screen.Hub?0:level;
          sound.muteWorld=mode==Screen.Play&&level==5;sound.combat=mode==Screen.Play&&L.arena;
          sound.tempo=mode==Screen.Play?(int)S.heat:0;sound.pause=mode==Screen.Play&&S.stop>0;}
       Array.Clear(pressed,0,20);
    }
    public static int ItemBit(string type){return type=="page"?1:type=="letter"?2:4;}
    public void Reward(int points,int money){
       if(trial)return;
       int old=Niv;int add=S.heat>=66?points*3/2:points;xp=Min(4050,xp+add);coins+=money;bonusXP+=add;
       if(Niv>old){skills+=Niv-old;Tip("NÍVEL "+Niv+"   +1 PONTO NA KOMBI");Beep(6);}
    }
    void Burst(double x,double y,int c,int n=12,double force=2.0){
       for(int i=0;i<n&&motes.Count<230;i++)motes.Add(new Dust{x=x,y=y,dx=(dice.NextDouble()-.5)*force*2,dy=(dice.NextDouble()-.6)*force*2,c=i%4==1?white:c,ttl=12+dice.Next(22),r=1+dice.Next(2)});
    }
    bool Spend(int cost,int heat,int id){
       if(S.energy<cost){Tip("CRONOENERGIA BAIXA. AGUARDE A RECARGA.",65);return false;}
       S.energy-=cost;S.heat+=heat;S.used.Add(id);
       if(S.heat>=100){S.heat=42;P.stun=42;quake=15;Tip("MINIPARADOXO! CONTROLES TRAVADOS.",90);Beep(4);}
       return true;
    }
    void Teleport(double x,double y){
       Burst(P.x,P.y-16,mint);P.x=x;P.y=y;P.dy=0;P.on=null;P.floor=false;P.inv=Max(26,P.inv);Burst(P.x,P.y-13,violet);Beep(3);
    }
    void Powers(){
       if(S.stop>0&&--S.stop==0){quake=8;Beep(9);flash=6;}
       if(S.slow>0)S.slow--;if(S.blink>0)S.blink--;if(S.chain>0)S.chain--;if(S.guard>0)S.guard--;if(S.decoy>0)S.decoy--;if(S.gadget>0)S.gadget--;if(S.enemyStop>0)S.enemyStop--;if(S.rewind>0)S.rewind--;
       if(S.stop==0&&S.slow==0)S.energy=Math.Min(100,S.energy+(diff==0?.25:.151));
       S.heat=Math.Max(0,S.heat-(S.stop>0?.018:.080));
       if(P.stun>0){P.stun--;return;}
       if(Hit(Act.Stop)){
         if(S.stop>0){S.stop=0;Beep(9);quake=6;}
         else if(Spend(26,21,0)){S.stop=172+branch[0]*42;S.enemyStop=0;ripple=27;P.cast=19;Beep(2);if(L.arena&&level==6)L.boss.open=220;}
       }
       if(S.enemyStop>0)return;
       if(Hit(Act.Blink)&&(S.blink==0||S.chain>0)&&Spend(14,15,1)){
         int d=Held(Act.Left)?-1:Held(Act.Right)?1:P.face;P.face=d;
         double start=P.x,x=Bound(P.x+d*(83+branch[1]*11));
         foreach(Thing o in L.things)if(IsWall(o)&&Math.Abs(o.x-x)<14)x=Bound(o.x+d*16);
         foreach(Thing o in L.things)if(IsWall(o)&&o.type!="wall"&&(start-o.x)*(x-o.x)<=0)x=o.x-15*d;
         for(int j=0;j<9;j++)Burst(start+(x-start)*j/9,P.y-7-dice.Next(22),mint,3,1);
         if(branch[1]>=3)foreach(Enemy e in L.foes)if(!e.dead&&Math.Abs(P.y-e.y)<42&&(e.x-start)*(e.x-x)<0)Strike(e,3);
         Teleport(x,P.y);S.chain=(branch[1]>=2||level==6)&&S.chain==0?16:0;S.blink=21;P.dx=d*1.4;
       }
       if(Hit(Act.Rewind)&&S.rewind==0&&Spend(29,21,2)){
         bool local=false;
         foreach(Tile t in L.tiles)if(t.broken&&Math.Abs(t.x+t.w/2-P.x)<213){t.broken=false;Burst(t.x+t.w*.5,t.y,mint,28);local=true;}
         foreach(Enemy e in L.foes)if(!e.dead&&Math.Abs(e.x-P.x)<245&&(e.type==7||e.type==24||e.type==27)){e.open=324;local=true;Burst(e.x,e.y-20,mint);}
         if(S.history.Count>0){
           Frame f=S.history[0];int life=P.hp;foreach(Frame h in S.history)life=Max(life,h.hp);
           P.hp=life;
           if(!local&&f.y<242&&f.x>=Bound(0)){Teleport(f.x,f.y);}
         }
         S.rewind=28;P.inv=Max(P.inv,45);S.history.Clear();flash=5;Beep(7);Tip(local?"MATÉRIA RESTAURADA. ROTA LIVRE.":"REBOBINADO ATÉ 5 S.",95);
       }
       if(Hit(Act.Anchor)){
         if(!S.anchored&&P.y<235){S.ax=P.x;S.ay=P.y;S.anchored=true;Beep(5);Tip("ÂNCORA FIXADA. "+Hint(Act.Anchor)+"VOLTAR");}
         else if(S.anchored&&Spend(12,11,3)){Teleport(Bound(S.ax),S.ay);S.anchored=false;}
       }
       if(Hit(Act.Slow)){
         if(S.slow>0)S.slow=0;else if(Spend(16,15,4)){S.slow=230;Beep(7);}
       }
       if(Hit(Act.Echo)&&S.history.Count>=10&&Spend(22,19,5)){
           S.echo=new List<Frame>(S.history);S.echoPos=0;Burst(S.echo[0].x,S.echo[0].y-12,violet);Beep(3);
       }
       if(Hit(Act.Heal)&&P.hp<MaxHP&&P.coffee>0){P.hp=Min(MaxHP,P.hp+4);P.coffee--;Beep(6);Burst(P.x,P.y-19,gold);Tip("CAFÉ QUÂNTICO! +4 DE VIDA",85);}
       if(Hit(Act.Next)){do{tool=(tool+1)%5;}while((owned&(1<<tool))==0);Tip(tools[tool],65);Beep(0);}
       if(Hit(Act.Tool)&&S.gadget==0&&Spend(8,8,9)){
         S.gadget=Max(90,228-branch[2]*39);Beep(5);
         if(tool==1){double x=Bound(P.x+P.face*46);foreach(Thing o in L.things)if(IsWall(o)&&(P.x-o.x)*(x-o.x)<0)x=P.x;
             P.floor=false;Teleport(x,Math.Max(54,P.y-41));P.dy=-4.1;}
         if(tool==2){S.decoy=300;S.decoyX=P.x+P.face*45;S.decoyY=P.y-35;}
         if(tool==3)S.guard=260;
         if(tool==0||tool==4){ripple=22;foreach(Enemy e in L.foes)if(!e.dead&&Math.Abs(P.x-e.x)<136){if(tool==0)e.loop=e.type>=20?64:180;else Strike(e,5);}}
       }
    }
}
}
