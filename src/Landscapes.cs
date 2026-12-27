#if !FIRST
using System;
namespace Cronopol {
public partial class Game {
    void Leaves(int x,int y,int size,int c,int l){
       Disk(x,y,size,c);Disk(x-size,y+5,size*2/3,c);Disk(x+size,y+5,size*2/3,c);
       for(int j=0;j<11;j++){int q=x+Rand(j*41,size*3)-size*3/2;int f=y-Rand(j+32,size);R(q,f,6,2,l);R(q+2,f+2,7,2,l);}
    }
    void Natural(int k,int camX,double t,int f,int m,int n,int light){
       if(k==2){
          for(int i=0;i<8;i++){
            int x=Mod(i*95-camX/7,760)-62,b=104+Rand(i,41);
            for(int j=0;j<6;j++)R(x+4*j,b-j*7,62-8*j,9,f);R(x+22,b-51,20,15,f);R(x,b,65,95,f);
          }
          for(int j=0;j<2;j++)for(int i=0;i<9;i++){
            int x=Mod(i*93-(camX*(j+1))/4,827)-81,y=52+Rand(i+j*32,76),c=j==0?m:n;
            R(x-5,y,10,146,c);Poly(c,x,y+23,x-36,y-18,x,y+4);R(x+3,y,2,99,0x337563);Leaves(x,y,30+j*7,c,Mix(c,light,41));
            for(int u=-2;u<=2;u++){int w=x+u*15;for(int q=0;q<13;q++)R(w+SN(u+q*.55,3),y+6+q*4,2,5,c);}
          }
          R(0,191,W,80,teal);for(int i=0;i<140;i++)R(Mod(i*113-camX/2+(int)t/4,500),194+Rand(i,57),14,1,i%3==0?mint:m);
          for(int i=0;i<4;i++){int x=Mod(i*143-camX*3/4,566)-18;Leaves(x,220,21,n,m);}
       }else if(k==3){
          for(int i=0;i<4;i++){
            int x=Mod(i*233-camX/7,890)-118,y=47+Rand(i+6,47),s=171-y;
            Poly(f,x,y,x-s,171,x+s,171);Poly(m,x,y,x+17,171,x+s,171);
            for(int q=0;q<14;q++){int j=q*7;if(j<s)R(x-j,y+j,j,1,0xe98850);}
            Poly(light,x,y,x-17,y+17,x+16,y+17);
          }
          for(int i=0;i<10;i++){int x=Mod(i*94-camX/3,918)-60,b=153+Rand(i,36);Disk(x,b+68,81,m);Disk(x+27,b+92,90,0xc36b4a);}
          for(int i=0;i<6;i++){
            int x=Mod(i*138-camX*2/3,827)-84,b=109+Rand(i*12,37);
            R(x,b,21,114,n);R(x+2,b,9,102,0x95504a);R(x-5,b-7,31,12,n);R(x-5,b-7,31,2,light);
            for(int q=0;q<5;q++){R(x,b+14+q*13,21,2,m);R(x+6,b+7+q*13,4,4,n);R(x+13,b+7+q*13,5,2,light);}
          }
       }else{
          for(int j=0;j<3;j++)for(int i=0;i<10;i++){
             int x=Mod(i*126-camX*(2+j*2)/10,1214)-105,y=75+Rand(i*17+j,61)+j*33;int c=j==0?f:j==1?m:n;
             Poly(c,x-126,258,x,y,x+150,258);
             Poly(Mix(c,ink,49),x,y,x+26,258,x+150,258);
             if(k==4){Poly(ice,x-21,y+32,x,y,x+31,y+32,x+5,y+21);Poly(white,x,y,x-3,y+27,x-23,y+34);}
             else for(int h=0;h<7;h++)R(x-10+Rand(i+h,25),y+26+h*9,13,2,Mix(c,ink,46));
          }
          if(k==4){
             for(int j=0;j<5;j++){int x=Mod(168*j-camX*3/4,800)-82;
               for(int i=-2;i<=2;i++){int y=149+Rand(i*71+j,44);int a=x+i*13;Poly(teal,a-15,224,a-6,y,a+7,224);Poly(ice,a-7,224,a-6,y,a+6,224);Line(a-6,y,a-9,y+42,white);}}
             int mam=Mod(389-camX/2,1000)-42;Disk(mam,168,23,n);Disk(mam+23,167,14,n);R(mam+30,167,6,30,n);
             for(int i=-1;i<=1;i+=2)R(mam+12*i-4,177,8,29,n);Line(mam+29,176,mam+43,172,ice);Line(mam+43,172,mam+45,167,ice);
          }else{
             int x=Mod(358-camX/2,710)-42;
             for(int i=-1;i<=1;i+=2){Line(x+i*16,168,x+i*42,212,ice);Line(x+i*18,168,x+i*42,209,white);R(x+i*42-7,210,14,4,n);}
             R(x-23,162,46,23,0xb77742);R(x-23,163,46,3,gold);R(x-17,170,34,12,0xe7ae64);R(x-16,135,31,27,ice);
             R(x-23,142,46,17,steel);R(x-12,139,24,19,white);R(x-8,143,14,8,navy);R(x-6,145,7,3,teal);
             R(x-12,114,2,27,white);Ring(x-12,116,7,ice);R(x+8,121,1,16,ice);Disk(x+8,121,2,red);
             R(x+63,166,2,41,ice);R(x+65,166,22,13,white);for(int j=0;j<4;j++)R(x+65,166+3*j,22,2,red);R(x+65,166,10,6,steel);
          }
       }
    }
    void SceneryExtra(int c){
       if(level==2)foreach(Tile t in L.tiles)if(t.kind==5&&!t.broken)for(int i=0;i<7;i++){int x=t.x-c+t.w/2+SN(i*.6,5);R(x,t.y+15+i*8,4,10,0x47855c);R(x-4,t.y+17+i*8,11,2,0x9cc348);}
       if(level==6)for(int i=0;i<9;i++){int x=Mod(i*61-c,550)-31;R(x,236,51,1,red);R(x+Mod((int)world,51),236,5,2,white);}
       if(eventTime>0&&!L.hidden){
          if(eventKind==1)for(int j=0;j<13;j++){int x=Rand(j*41,484),y=Mod(j*81-eventTime,273);Disk(x,y,6,navy);Ring(x,y,5,gold);R(x,y-3,1,6,white);R(x,y,3,1,white);R(x+4,y+3,1,6,gold);}
          else{
             int x=eventX-c;R(x-8,199,19,13,0x2b9268);R(x-9,184,9,26,0x2b9268);R(x-16,182,16,10,0x6fdd7f);
             R(x-10,184,2,2,ink);R(x-16,188,9,1,ink);R(x-6,207,4,13,0x2b9268);R(x+5,207,4,13,0x2b9268);Poly(0x2b9268,x+3,201,x+27,195,x+10,210);
             Text("?",x,170,gold,1,1,true);
          }
       }
    }
    void DrawEraThing(Thing o,int x,int y){
       switch(o.type){
         case "plant":for(int i=-1;i<=1;i++){Poly(0x68d068,x,y,x-4+i*11,y-20,x+10+i*8,y-16);Line(x,y,x+i*8,y-19,mint);}break;
         case "dial":R(x-10,y-7,20,7,orange);Poly(gold,x-4,y-7,x+5,y-39,x+5,y-7);Ring(x,y-26,19,gearTimer>0?mint:gold);break;
         case "sun":Disk(x,y-15,12,gold);Star(x,y-15,15,white);break;
         case "spike":if(world%114<72)for(int i=-1;i<=1;i++)Poly(white,x+i*9-4,y,x+i*9,y-17,x+i*9+4,y);R(x-15,y-3,30,3,red);break;
         case "freeze":Halo(x,y-30,47,ice);for(int i=0;i<8;i++)Star(x+SN(i*34,33),y-34+CS(i*34,29),3,ice);break;
         case "air":R(x-7,y-27,14,27,ink);R(x-5,y-25,10,22,ice);R(x-5,y-21,10,7,teal);R(x-3,y-30,6,3,red);Text("O2",x,y-42,mint,1,1,true);break;
         case "acid":R(x-52,79,104,4,navy);for(int i=-2;i<=2;i++)R(x+i*20,83,3,5,red);break;
         case "console":R(x-3,y-23,6,23,ink);R(x-14,y-34,28,21,ink);Box(x-12,y-32,24,17,mint);Text(">_",x,y-27,mint,1,1);break;
         case "padA":case "padB":R(x-24,y-5,48,5,ink);R(x-22,y-5,44,3,L.solved?mint:gold);Text(o.type=="padA"?"A":"B",x,y-27,L.solved?mint:gold,2,1,true);break;
         case "secret":Ring(x,y-18,17,violet);Ring(x,y-18,15,teal);Star(x+SN(world*.06,16),y-18+CS(world*.06,16),3,white);break;
         case "shard":Disk(x,y-12,6,gold);Star(x,y-12,4,white);break;
       }
    }
}
}
#endif
