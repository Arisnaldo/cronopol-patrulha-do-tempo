using System;
using System.Collections.Generic;
namespace Cronopol {
public class Player {
    public double x,y,dx,dy,safeX,safeY;
    public int face=1,hp,inv,coyote,buffer,run,shot,hurt,coffee=2,stun,cast,drop;
    public bool floor;
    public Tile on;
}
public class Tile {
    public int x,y,w,baseX,baseY,kind;
    public bool broken;
    public Tile(int a,int b,int c,int k){x=baseX=a;y=baseY=b;w=c;kind=k;broken=k==3;}
}
public class Thing {
    public int x,y; public string type; public bool done;public int timer;
    public Thing(string name,int a,int b){type=name;x=a;y=b;}
}
public class Enemy {
    public double x,y,home,baseY,tick,cool,lockX,lockY;
    public int type,life,max,hit,phase=1,open,loop,hacked,act,dir=-1;
    public bool dead,elite,alert,clone;
    public Enemy(int k,int a,int b,int bonus,bool mini){
        type=k;x=home=a;y=baseY=b;max=life=(mini?9:k==7?5:k==0?3:k==1||k==2?2:4)+bonus;cool=68+Pixels.Rand(a,42);elite=mini;
    }
}
public class Boss:Enemy {
    public Boss(int k,int a,int bonus):base(20+k,a,220,bonus,false){max=life=36+k*6+bonus*6;cool=64;}
}
public class Shot {
    public double x,y,dx,dy,ttl=162;public int team,damage,r;
    public Shot(double a,double b,double c,double d,int side,int pow,int rad){x=a;y=b;dx=c;dy=d;team=side;damage=pow;r=rad;}
}
public class Dust {
    public double x,y,dx,dy;public int c,ttl,r;
}
public struct Frame {
    public double x,y,dy;public int hp,face;public bool shot;
}
public class PowerSystem {
    public double energy=100,heat,ax,ay;public bool anchored;
    public int stop,slow,blink,chain,rewind,freeze,guard,decoy,gadget,enemyStop,lockout,echoPos;
    public double decoyX,decoyY;
    public List<Frame> history=new List<Frame>(),echo=new List<Frame>();
    public HashSet<int> used=new HashSet<int>();
}
public partial class Level {
    public int k,width,bossStart,bonus;public bool arena,clear,quest,rescue,solved,unlocked,hidden,main;
    public List<Tile> tiles=new List<Tile>();
    public List<Thing> things=new List<Thing>();
    public List<Enemy> foes=new List<Enemy>();
    public List<Shot> shots=new List<Shot>();
    public Boss boss;
    public void T(int x,int y,int w,int type=1){tiles.Add(new Tile(x,y,w,type));}
    public void G(int a,int b){T(a,220,b-a,0);}
    public void O(string name,int x,int y=220){things.Add(new Thing(name,x,y));}
    public void N(int k,int x,int y=220,bool mini=false){foes.Add(new Enemy(k,x,y,bonus,mini));}
    public Level(int key,int scale){
      k=key;bonus=scale;
      if(k==0){
        width=1530;G(0,610);G(675,1040);G(1180,width);T(1038,220,144,3);
        T(196,180,66);T(284,145,88);O("frag",227,176);O("page",325,141);
        N(0,364);O("laser",512);O("post",727);O("wall",865);N(1,994,171);O("rift",1304);O("exit",1450);
        O("frag",1084,190);O("frag",1136,190);
      }else{
        if(k==1){
          bossStart=2520;
          G(0,528);G(626,965);G(1110,1525);G(1710,2080);G(2150,bossStart);
          T(510,181,60);T(594,149,74);T(964,220,148,3);T(1551,193,74,2);T(1647,161,61);
          T(223,181,72);T(322,140,77);T(735,169,96);T(1190,179,75);T(1318,146,88);T(1819,174,86);T(1965,137,75);T(2278,179,85);
          O("npc",134);O("frag",257,177);O("page",359,136);O("wall",446);O("frag",625,145);
          O("laser",826);O("post",908);O("quest",1361,142);O("rift",1424);
          O("frag",1672,157);O("relic",2001,133);O("letter",2314,175);
          N(0,302);N(2,709);N(1,786,142);N(3,1212);N(1,1504,153);N(2,1815);N(0,1972);N(6,2330,220,true);
          O("post",1782);O("post",2463);
          O("crate",1150);O("plate",1246);
        }else BuildEra();
        width=bossStart+480;G(bossStart,width);
        T(bossStart+61,165,81);T(bossStart+324,165,85);O("exit",width-45);
        boss=new Boss(k,bossStart+354,scale);foes.Add(boss);
      }
    }
}
public partial class Game {
    public static string[] Places={"DELEGACIA ZERO","PARIS","AMAZÔNIA","EGITO","ERA GLACIAL","LUA","MARTE","NEXUS"};
    public static string[] Years={"2891","1906","1542","2560 A.C.","20.000 A.C.","20 JUL 1969","2347","FIM DO TEMPO"};
    public static string[] Names={"VALQUÍRIA ZERO","BARÃO MECÂNICO","ONÇA-MÁQUINA","FARAÓ CIBORGUE","MAMUTE E FROST","DROIDE SENTINELA","VALQUÍRIA ZERO","VORTEX ZERO"};
    public static string[] Friends={"TIC","SANTOS DUMONT","IARA","HÉMIUNU","NARA","BUZZ ALDRIN","LIA","TIC"};
    public static string[] Jobs={"","RECUPERE A HÉLICE DE RESERVA.","ENCONTRE AS SEMENTES DA ALDEIA.","RECUPERE A RÉGUA DO MESTRE.","RESGATE O FILHOTE DE MAMUTE.","BUSQUE A AMOSTRA LUNAR.","SALVE AS MEMÓRIAS DO ROBÔ.","ENCONTRE A ÚLTIMA CARTA DE LIA."};
    public static string[] Missions={"SELE A FENDA E ALCANCE O NÚCLEO","SALVE O VOO DO 14-BIS","LIBERTE A CIDADE DA MATA","DESLIGUE O RELÓGIO SOLAR","IMPEÇA A AVALANCHE","PROTEJA O APOLLO 11","LIBERTE A COLÔNIA","RECUPERE O NÚCLEO CRONOS"};
}
}
