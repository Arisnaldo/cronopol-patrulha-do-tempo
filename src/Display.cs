using System;
namespace Cronopol {
public partial class Game {
    public void Draw(){
       ox=oy=0;
       if(mode==Screen.Title||mode==Screen.Confirm)Title();
       else if(mode==Screen.Play||mode==Screen.Talk||mode==Screen.Pause||mode==Screen.Down||mode==Screen.Grade)Field();
       else if(mode==Screen.Hub||mode==Screen.Photo)Garage();
       else Backdrop(0,34,now*.45);
       ox=oy=0;
       if(mode==Screen.Play)HUD();
       else if(mode==Screen.Talk)Dialogue();
       else if(mode!=Screen.Title&&mode!=Screen.Photo)MenuDraw();
#if !FIRST
       if(mode==Screen.Photo)PhotoOverlay();
#endif
       if(touch&&mode==Screen.Play)TouchDraw();
       if(failedSave){R(0,259,W,11,ink);Text("SALVAMENTO INDISPONÍVEL. PROGRESSO EM MEMÓRIA.",240,261,red,1,1);}
       if(captions&&soundTime>0&&mode==Screen.Play)Text("["+soundText+"]",240,63,white,1,1,true);
    }
    void Field(){
       int k=level,c=(int)Math.Round(cam);
       if(quake>0&&!reduce)c+=Rand(now,5)-2;
       Backdrop(k,c,world);
       if(k==0){Van(43-c,218,1,world);if(c>710){int a=1452-c;R(a-60,117,119,103,navy);R(a-55,122,109,99,blue);R(a-49,127,97,100,ink);Dial(a,165,33,teal,world*.03);}}
       if(k==1&&c<470)Plane(74-c,175);
       if(k==7){
          int u=Mod(373-c/3,944);Tower(u-103,201,127,0x824988);
          int v=Mod(163-c/3,735);
          Poly(0x975382,v-85,188,v,106,v+96,188);Poly(0xce795e,v-85,188,v,106,v+5,188);Poly(gold,v-15,121,v,106,v+17,121);
          for(int j=0;j<4;j++){int a=Mod(155*j-c/2,615)-53;Poly(steel,a-29,219,a,151+Rand(j,42),a+14,219);Poly(ice,a-13,219,a,151+Rand(j,42),a+6,219);}
          if(!L.arena)Blimp(Mod(116+(int)world/5-c/5,651)-77,92,1,0x754468);
       }
       if(k==1&&c>2080)Plane(2898-c,96+SN(world*.021,4));
       for(int i=0;i<L.tiles.Count;i++){
          Tile t=L.tiles[i];int a=t.x-c;
          if(S.heat>69&&i%2==1&&t.kind!=0&&clock%12<3&&!reduce)continue;
          Ground(k==7?(i%5+1):k,a,t.y,t.w,t.kind==0||t.kind==3,t.broken,t.kind==2||t.kind==4);
       }
       if(k>=2)SceneryExtra(c);
       foreach(Thing o in L.things){
         int x=o.x-c,y=o.y,h=y-15+SN(world*.07+o.x,3);if(x< -55||x>535||o.done&&o.type!="post"&&o.type!="npc")continue;
         switch(o.type){
           case "plate":R(x-18,y-5,36,5,ink);R(x-16,y-4,32,3,gold);Text("V",x,y-16,gold,1,1,true);break;
           case "crate":
             R(x-12,y-24,24,24,ink);R(x-10,y-22,20,20,0x9e563d);Box(x-9,y-21,18,18,gold);
             Line(x-8,y-20,x+7,y-5,gold);Line(x-8,y-5,x+7,y-20,gold);Disk(x,y-12,5,navy);Text(">",x,y-15,mint,1,1);break;
           case "wall":case "seal":case "gate":
             if(!IsWall(o))break;
             int tint=o.type=="wall"?violet:gold;
             R(x-7,40,15,y-40,ink);R(x-5,40,11,y-40,navy);R(x-4,42,2,y-43,tint);R(x+3,42,2,y-43,tint);
             for(int j=0;j<10;j++){int v=44+Mod(j*17+(int)world/4,163);R(x-6,v,13,2,blue);}
             R(x-10,y-9,21,9,ink);R(x-9,y-8,19,2,tint);R(x-10,38,21,9,ink);
             Disk(x,178,11,ink);Text(o.type=="wall"?">":"X",x,172,tint,2,1);break;
           case "laser":
             int col=S.stop>0?mint:red;
             for(int j=0;j<2;j++){int v=j==0?57:y-9;R(x-10,v,21,9,ink);R(x-7,v+2,15,4,col);}
             if(S.stop>0){for(int v=67;v<211;v+=11)R(x,v,1,5,mint);}else{
               Tint(x-7,66,15,y-75,red,93);R(x-2,66,5,y-75,red);R(x,66,1,y-75,white);Halo(x,y-10,17,red,139);
               for(int j=0;j<10;j++)Dot(x+Rand(j,15)-7,70+Mod(j*17-(int)world,137),gold);}
             break;
           case "frag":case "quest":case "relic":case "letter":case "page":
             int a=o.type=="quest"?gold:o.type=="frag"?mint:white;
             Halo(x,h,17,a);if(o.type=="frag"||o.type=="quest"){
               int n=o.type=="quest"?9:5;Poly(ink,x-n-2,h,x,h-n-4,x+n+2,h,x,h+n+4);Poly(a,x-n,h,x,h-n-2,x+n,h,x,h+n+2);Poly(o.type=="quest"?orange:teal,x,h-n,x+n-1,h,x,h+n);R(x-2,h-3,2,4,white);
               if(o.type=="quest")Text("!",x,h-25,gold,2,1,true);
             }else if(o.type=="relic"){Disk(x,h,8,ink);Disk(x,h,6,gold);Disk(x,h,4,orange);Star(x,h,3,white);}
             else{R(x-6,h-7,13,15,ink);R(x-5,h-6,11,13,white);if(o.type=="page"){for(int j=0;j<3;j++)R(x-3,h-3+3*j,7,1,navy);}else{Line(x-5,h-5,x,h,orange);Line(x,h,x+5,h-5,orange);Disk(x,h,2,red);}}
             break;
           case "post":
             R(x-9,y-5,18,5,ink);R(x-3,y-34,7,30,ink);R(x-1,y-33,3,29,o.done?mint:steel);Disk(x,y-35,11,ink);Ring(x,y-35,9,o.done?mint:gold);R(x,y-41,1,7,white);Line(x,y-35,x+4,y-32,white);
             if(o.done){Halo(x,y-35,22,mint);Star(x,y-45,2,white);}break;
           case "rift":
             Halo(x,y-29,34,red,110);for(int j=0;j<3;j++){
               int r=10+j*5,g=j==0?white:j==1?red:0xf33e81;
               Line(x-r,y-29,x,y-29-r-7,g);Line(x+r,y-29,x,y-29-r-7,g);Line(x-r,y-29,x,y-29+r+7,g);Line(x+r,y-29,x,y-29+r+7,g);}
             R(x-4,y-36,9,15,ink);Text("!",x,y-32,white,1,1);
             for(int j=0;j<9;j++)R(x+Rand(j*11,56)-26,y-4-Mod((int)world+j*19,52),4,2,red);break;
           case "npc":
             Citizen(x,y,k,1,world);if(!o.done){Disk(x,y-50,7,ink);Text("!",x,y-53,gold,1,1);}break;
           case "exit":
             if(level!=0&&!L.clear)break;
             Halo(x,y-36,48,mint,130);Disk(x,y-33,29,navy);Dial(x,y-33,27,mint,world*.1);
             for(int j=0;j<9;j++)Star(x+SN(world*.04+j*.7,23),y-33+CS(world*.04+j*.7,24),2,white);
             Text(">",x,y-40,white,2,1);break;
           default:DrawEraThing(o,x,y);break;
         }
       }
       foreach(Enemy e in L.foes){
         if(e.dead||e.type>=20&&!L.arena)continue;int x=(int)e.x-c,y=(int)e.y;
         if(x< -55||x>535)continue;
         if(e.elite){Ring(x,y-16,23,red);Text("TENENTE",x,y-56,gold,1,1,true);}
         Foe(x,y,e.type,e.dir,e.tick,e.phase,e.cool<22&&e.cool>0,e.hit>2);
         if(e.type<20&&(e.life<e.max||e.elite)){R(x-13,y-38,27,4,ink);R(x-12,y-37,25*e.life/e.max,2,e.hacked>0?mint:red);}
         if(S.stop>0||e.loop>0){int n=e.type>=20?37:22;Ring(x,y-n+3,n,mint);Line(x-n,y-n+3,x,y-2*n-5,white);Line(x+n,y-n+3,x,y-2*n-5,white);Star(x+n-4,y-n-6,3,white);}
         if(e.type==7&&e.open==0||e.type>=20&&!BossOpen(e)){Ring(x,y-23,e.type>=20?44:25,gold);Star(x+13,y-31,3,white);}
       }
       foreach(Shot b in L.shots){
         int x=(int)b.x-c,y=(int)b.y;int color=b.team==1?red:b.team==2?violet:mint;
         Halo(x,y,11,color,128);Disk(x,y,b.r+1,ink);Disk(x,y,b.r,color);Disk(x,y,b.r-2,white);
         if(b.team!=1){Ring(x-5,y,3,color);Line(x-6,y,x-(int)(b.dx*2),y-(int)b.dy,color);}
         if(S.stop>0&&b.team==1)R(x-9,y-4,19,2,white);
       }
       foreach(Dust u in motes)R((int)u.x-c,(int)u.y,u.r,u.r,u.c);
       for(int j=capturesFx.Count-1;j>=0;j--){
         int[] f=capturesFx[j];int d=clock-f[2];if(d>42||d<0){capturesFx.RemoveAt(j);continue;}
         int x=f[0]-c,y=f[1]-d/2,r=Max(2,17-d/2);Ring(x-r/2,y,r,mint);Ring(x+r/2,y,r,white);
         for(int i=-2;i<=2;i++)R(x+i*r/2,y-r,1,r*2,mint);
         if(d>12)Text("CAPTURA",x,y-19,mint,1,1,true);
       }
       Weather(k,c);
       if(S.stop>0||S.enemyStop>0||S.rewind>0||S.heat>68)Filter();
       if(S.echoPos<S.echo.Count){Frame f=S.echo[S.echoPos];Hero((int)f.x-c,(int)f.y,f.face,clock,1,0,1,0x9f8dff);}
       if(S.anchored){Ring((int)S.ax-c,(int)S.ay-21,15,mint);Text("X",(int)S.ax-c,(int)S.ay-24,mint,1,1);}
       if(S.decoy>0)Tic((int)S.decoyX-c,(int)S.decoyY,2,clock);
       px=(int)P.x-c;py=(int)P.y;
       if(ripple>0)Ring(px,py-20,(28-ripple)*5,mint);
       if(S.guard>0)Ring(px,py-19,24,mint);
       int pose=P.hp<=0?5:P.hurt>0?4:P.cast>0?3:P.shot>=9?1:!P.floor?2:0;
       if(P.floor)Tint(px-12,py-1,25,2,ink,180);
       if(P.hp<=0){py+=downTime/3;Ring(px,py-24,downTime/2,violet);}
       if(S.blink>14)for(int i=3;i>=1;i--)Hero(px-P.face*i*7,py,P.face,clock,1,2,1,i==1?teal:blue);
       if(S.rewind>0)for(int i=-1;i<=1;i+=2){int x=px+SN(clock*.22,29)*i;Star(x,py-19+CS(clock*.22,22)*i,3,mint);}
       Hero(px,py,P.face,clock,1,pose,P.run,P.hurt>8||P.inv>0&&clock%9<2?white:-1);
       Tic(px-P.face*24,py-39,1,clock);
       if(flash>0&&!reduce)Tint(0,0,W,H,P.hurt>0?red:mint,flash*12);
    }
 
    void Filter(){
       Array.Copy(p,scratch,p.Length);
       for(int y=0;y<H;y++){
         int n=reduce?0:S.heat>68&&Rand(y+clock,21)==0?Rand(y+clock*3,11)-5:SN(y*.09+clock*.09,S.rewind>0?4:1);
         for(int x=0;x<W;x++){int i=y*W+x,v=scratch[y*W+Clamp(x+n,0,W-1)];
           if(S.stop>0||S.enemyStop>0){int g=((v>>16)+(v>>8&255)*2+(v&255))/4;v=Mix(g*65793,0x644738,47);}
           if(n>1||n< -1)v=(v&0x00ffff)|(scratch[y*W+Clamp(x-n,0,W-1)]&0xff0000);
           p[i]=v;
         }
       }
    }
    void Weather(int k,int c){
       for(int i=0;i<(k==5?16:64);i++){
         int x=Mod(Rand(i,533)-c/2-(int)world*(k==3?3:1)/3,511),y=Mod(Rand(i*23,302)+(int)(world*(k==0||k==6?2.3:k==4?.66:.28)),280);
         if(k==0||k==6)Line(x,y,x-1,y+4,k==6?0xd379bb:0x6384af);
         else if(k==3)R(x,y,4,1,0xffc06d);
         else if(k==4||k==2||k==1)Dot(x,y,k==4?white:gold);
         else if(k==7)R(x,y,2,2,violet);
       }
    }
    void Panel(int x,int y,int w,int h,int border=blue){
       R(x+2,y,w-4,h,ink);R(x,y+2,w,h-4,ink);R(x+2,y,w-4,1,border);R(x+2,y+h-1,w-4,1,border);R(x,y+2,1,h-4,border);R(x+w-1,y+2,1,h-4,border);
    }
    void Bar(int x,int y,int w,int h,int v,int max,int c){
       R(x,y,w,h,blue);R(x,y,Clamp(w*v/Max(1,max),0,w),h,c);R(x,y,Clamp(w*v/Max(1,max),0,w),1,Mix(c,white,80));
    }
    void HUD(){
       int a=contrast?0x78dfff:mint,b=contrast?gold:red;
       Panel(6,6,161,38);Stamp(12,15,1,1,face);Text("NV "+Niv,39,12,white);
       for(int j=0;j<MaxHP;j++){int w=89/MaxHP;R(72+w*j,12,w-1,6,j<P.hp?b:blue);if(j<P.hp)R(72+w*j,12,w-1,1,white);}
       Text("ENE",39,23,a);Bar(63,23,96,6,(int)S.energy,100,a);
       Text("!",40,33,gold);Bar(50,34,42,4,(int)S.heat,100,S.heat<67?gold:red);
       Text("XP",98,33,violet);Bar(114,34,45,4,Niv==30?135:xp%135,135,violet);
       Panel(310,6,164,38);string loc=Places[level]+" / "+Years[level];
       Ring(320,16,5,gold);Line(320,16,320,12,white);Line(320,16,320+CS(world*.021,4),16+SN(world*.021,4),white);
       Text(loc,397,13,white,1,1);R(320,31,143,2,blue);
       foreach(Thing o in L.things)if(o.type=="post"||o.type=="rift"&&!o.done||o.type=="quest"&&!o.done){int u=320+142*o.x/L.width;R(u,28,2,7,o.type=="post"?ice:o.type=="rift"?red:gold);}
       R(460,27,4,9,violet);Disk(320+(int)(142*P.x/L.width),31,3,a);
       if(L.arena){Panel(106,48,268,23,red);Text(Names[level]+"   /   FASE "+L.boss.phase,240,52,white,1,1);Bar(114,62,252,5,L.boss.life,L.boss.max,red);}
       else if(transition>0){Panel(115,49,250,18);Text(target,240,55,gold,1,1);}
       string power=S.stop>0?"TEMPO PARADO "+((S.stop+59)/60):S.enemyStop>0?"CONTRA-ATAQUE "+Key(Act.Stop):S.slow>0?"CÂMERA LENTA":S.guard>0?"ESCUDO":S.echoPos<S.echo.Count?"ECO ATIVO":S.heat>=66?"PARADOXO":trial?TimeStr(elapsed):"CAFÉ X"+P.coffee+"  "+coins+" FT";
       Text(power,238,14,white,1,1,true);
       if(level==5){Text("O2 "+(int)oxygen+"%",240,27,ice,1,1,true);Bar(205,36,70,3,(int)oxygen,100,mint);}
       else Text(S.gadget>0?"RECARGA "+((S.gadget+59)/60):Hint(Act.Tool)+toolShort[tool],239,29,gold,1,1,true);
       string hint=prompt!=""?prompt:noticeTime>0?notice:L.quest&&!L.rescue?Jobs[level]:level>0&&!L.clear?"SIGA PARA A DIREITA   >   "+Missions[level]:"";
       if(hint!=""){int w=Min(468,Width(hint)+40);int y=touch?72:240;Panel(240-w/2,y,w,23,teal);Tic(253-w/2,y+11,1,now);Text(hint,249,y+8,white,1,1);}
       if(noticeTime>0&&prompt!=""&&!touch)Text(notice,240,228,gold,1,1,true);
       if(trial&&L.arena)Text(TimeStr(elapsed),240,78,white,1,1,true);
    }
}
}
