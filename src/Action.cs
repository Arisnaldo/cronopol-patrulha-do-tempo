using System;
using System.Collections.Generic;
namespace Cronopol {
public partial class Game {
    double Bound(double x){return Math.Max(L.arena?L.bossStart+12:11,Math.Min(L.width-11,x));}
    bool IsWall(Thing o){return o.type=="wall"||o.type=="seal"&&!L.solved||o.type=="gate"&&!L.main;}
    bool Near(double x,double y,double dx=35,double dy=39){return Math.Abs(x-P.x)<dx&&Math.Abs(y-P.y)<dy;}
    void Step(){
       clock++;elapsed++;prompt="";if(transition>0)transition--;if(flash>0)flash--;if(quake>0)quake--;if(ripple>0)ripple--;
       if(P.inv>0)P.inv--;if(P.shot>0)P.shot--;if(P.hurt>0)P.hurt--;if(P.cast>0)P.cast--;
       if(P.drop>0)P.drop--;
       if(P.hp<=0){if(++downTime>47){Go(Screen.Down);downTime=0;}return;}
       Powers();double dt=S.stop>0?0:S.slow>0?.29:1;
       world+=dt;
       bool free=P.stun==0&&S.enemyStop==0;
       foreach(Tile t in L.tiles)if(t.kind==2||t.kind==4){
         int a=t.x,b=t.y;
         if(t.kind==2)t.x=t.baseX+SN(world*.031,34);else t.y=t.baseY+SN(world*.028,38);
         if(P.on==t){P.x+=t.x-a;P.y+=t.y-b;}
       }
       int move=free?((Held(Act.Right)?1:0)-(Held(Act.Left)?1:0)):0;
       if(free){
         if(move!=0){P.face=move;P.run++;}else P.run=0;
         double speed=level==4?.17:.48;
         P.dx+=Math.Max(-speed,Math.Min(speed,move*2.32-P.dx));
         if(P.floor)P.coyote=6;else P.coyote=Max(0,P.coyote-1);
         if(Hit(Act.Jump)||Hit(Act.Up))P.buffer=7;else P.buffer=Max(0,P.buffer-1);
         if(P.buffer>0&&P.coyote>0){
           P.coyote=P.buffer=0;
           if(Held(Act.Down)&&P.on!=null&&P.on.kind!=0){P.drop=16;P.dy=1;}
           else{P.dy=level==5?-4.82:-6.32;Beep(1);Burst(P.x,P.y,ice,4,.8);}
           P.floor=false;P.on=null;
         }
         if(P.dy< -2.65&&!Held(Act.Jump)&&!Held(Act.Up)&&S.gadget<75)P.dy=-2.65;
         double old=P.x;P.x=Bound(P.x+P.dx);
         foreach(Thing o in L.things)if(IsWall(o)&&Math.Abs(P.x-o.x)<14){P.x=o.x+(old<=o.x?-14:14);P.dx=0;}
         double prev=P.y;
         P.dy=Math.Min(8.1,P.dy+(level==5?.127:level==3&&gearTimer>0?.148:.281));P.y+=P.dy;
         P.floor=false;P.on=null;
         if(P.dy>=0){
           foreach(Tile t in L.tiles)if(!t.broken&&(t.kind==0||P.drop==0)&&P.x>=t.x-6&&P.x<t.x+t.w+6&&prev<=t.y+.6&&P.y>=t.y){
             P.y=t.y;P.dy=0;P.floor=true;P.on=t;
             if(t.kind==0&&P.x>t.x+13&&P.x<t.x+t.w-13){P.safeX=P.x;P.safeY=t.y;}
           }
           if(S.stop>0)foreach(Shot s in L.shots)if(s.team==1&&Math.Abs(s.x-P.x)<13&&prev<=s.y-2&&P.y>=s.y-3){P.floor=true;P.dy=0;P.y=s.y-3;}
         }
         if(P.y>287){P.inv=0;Hurt(1);Teleport(Bound(P.safeX),P.safeY);P.dx=0;P.inv=90;}
         if(P.y<38){P.y=38;P.dy=0;}
         if(Held(Act.Fire)&&P.shot==0){Shoot(P.x,P.y-15,P.face,false);P.shot=13;Beep(8);}
       }
       if(S.echoPos<S.echo.Count){Frame f=S.echo[S.echoPos++];if(f.shot)Shoot(f.x,f.y-15,f.face,true);}
       if(free){S.history.Add(new Frame{x=P.x,y=P.y,dy=P.dy,hp=P.hp,face=P.face,shot=P.shot==13});if(S.history.Count>300)S.history.RemoveAt(0);}
       if(S.heat>=67&&paradoxBoss==0&&!L.arena&&!L.hidden){
          paradoxBoss=500;Enemy h=new Enemy(9,(int)Bound(P.x+170),190,0,false);h.clone=true;L.foes.Add(h);
          for(int u=0;u<L.foes.Count;u++){Enemy e=L.foes[u];if(e.dead||e.clone||e.elite||e.type>=7||Math.Abs(e.x-P.x)>205)continue;
             L.foes.Add(new Enemy(e.type,(int)e.x+38,(int)e.y,0,false){clone=true});break;}
          Tip("PARADOXO! CAÇADOR NA SUA COLA. DANO E XP +50%.");
       }
       if(paradoxBoss>0)paradoxBoss--;
       foreach(Enemy e in L.foes)if(!e.dead&&(e.type<20||L.arena)&&Math.Abs(e.x-P.x)<355)Think(e,dt);
       Shots(dt);
       Interact();
       if(level>1)EraStep(dt);
       if(level>0&&!L.hidden&&!L.arena&&!L.clear&&P.x>L.bossStart+10&&mode==Screen.Play){
         if(!L.main){P.x=L.bossStart+8;Tip("FENDA ABERTA! VOLTE ATÉ O LOSANGO VERMELHO.");}
         else if(HasGuard()){P.x=L.bossStart+8;Tip("CAPTURE O TENENTE ANTES DE AVANÇAR.");}
         else{L.arena=true;S.anchored=false;S.history.Clear();P.safeX=L.bossStart+30;P.safeY=220;P.hp=MaxHP;P.coffee=2;S.energy=100;
           L.shots.Clear();cam=L.bossStart;Beep(4);
           if(!trial)Talk(()=>{Go(Screen.Play);P.inv=80;},Names[level]+"|"+Threats[level],"CAE|"+Replies[level]);
         }
       }
       for(int i=motes.Count-1;i>=0;i--){Dust u=motes[i];u.x+=u.dx;u.y+=u.dy;u.dy+=.055;if(--u.ttl<=0)motes.RemoveAt(i);}
       double aim=Math.Max(0,Math.Min(L.width-W,P.x-164+P.face*16));cam+=(aim-cam)*.108;
       if(L.arena)cam=L.bossStart;
    }
    bool HasGuard(){foreach(Enemy e in L.foes)if(e.elite&&!e.dead)return true;return false;}
    void Hurt(int n){
       if(P.inv>0||S.guard>0||P.hp<=0||L.clear)return;
       P.hp-=n;hits++;P.inv=74;P.hurt=14;quake=7;flash=4;Beep(4);Burst(P.x,P.y-17,red);
       if(P.hp<=0){P.hp=0;quake=13;downTime=0;Beep(10);}
       else if(P.hp<4&&P.coffee>0)Tip(Hint(Act.Heal)+"BEBER CAFÉ E RECUPERAR VIDA",85);
    }
    void Shoot(double x,double y,int d,bool echo){
       double vx=d*6.15,vy=0,nearest=277;
       foreach(Enemy e in L.foes){
         if(e.dead||e.hacked>0||(e.type>=20&&!L.arena))continue;
         double ax=e.x-x,ay=e.y-(e.type>=20?26:e.type==1||e.type==2?10:15)-y;
         double dist=Math.Sqrt(ax*ax+ay*ay);
         if(dist<nearest&&(ax*d>=-12||dist<65)&&Math.Abs(ay)<129){nearest=dist;vx=6.2*ax/Math.Max(1,dist);vy=6.2*ay/Math.Max(1,dist);}
       }
       L.shots.Add(new Shot(x+vx*1.7,y+vy*1.7,vx,vy,echo?2:0,(S.heat>=66?3:2)+(Niv>=10?1:0),3));
    }
    void Strike(Enemy e,int pow){
       if(e.dead||e.alert||e.type>=20&&!L.arena)return;
       if(e.type==7&&e.open<=0||e.type>=20&&!BossOpen(e)){
         if(e.hit<=0){Tip(e.type==7?Hint(Act.Rewind)+"EXPONHA O NÚCLEO DO CEIFADOR":BossHint(),62);Burst(e.x,e.y-15,gold,4);e.hit=4;}return;
       }
       if(e.type==5&&S.slow==0&&S.stop==0&&e.open==0){e.x=e.home+SN(world*.21,55);e.open=40;return;}
       if(S.stop>0&&branch[0]>=2)e.loop=70;
       e.life-=pow;e.hit=6;Burst(e.x,e.y-16,mint,5);
       if(e.type>=20){int threshold=e.phase==1?e.max/2:e.phase==2&&level>=3?e.max/3:0;
          if(threshold>0&&e.life<=threshold){
            e.life=threshold;e.phase++;e.cool=38;e.open=0;e.loop=0;S.stop=0;S.slow=0;S.energy=Math.Max(46,S.energy);
            e.alert=true;e.hit=31;quake=10;Beep(4);Burst(e.x,e.y-21,gold,23);
            if(level==6)S.enemyStop=78;
          }
       }
       if(e.life>0)return;
       e.dead=true;captures++;S.energy=Math.Min(100,S.energy+19);
       Reward(e.type>=20?115:e.elite?67:26,e.type>=20?20:e.elite?10:4);
       Burst(e.x,e.y-16,mint,e.type>=20?65:21,3);Beep(6);
       capturesFx.Add(new int[]{(int)e.x,(int)e.y-15,clock});
       if(e.type>=20){L.clear=true;L.arena=false;L.shots.Clear();quake=11;P.cast=48;Tip("CAPTURA CONFIRMADA! ENTRE NO PORTAL À DIREITA.",240);}
       else if(e.elite){Tip("TENENTE NA CELA ATEMPORAL. CAMINHO LIVRE.");L.shots.RemoveAll(s=>s.team==1);}
    }
    public List<int[]> capturesFx=new List<int[]>();
    void Shots(double dt){
       for(int i=L.shots.Count-1;i>=0;i--){
          if(i>=L.shots.Count)continue;
          Shot b=L.shots[i];double time=b.team==1?dt:1;
          b.x+=b.dx*time;b.y+=b.dy*time;b.ttl-=time;
          bool gone=b.ttl<=0||Math.Abs(b.x-P.x)>400||b.y< -30||b.y>280;
          if(!gone&&b.team==1){
            if(S.stop==0&&Near(b.x,b.y+15,7+b.r,14+b.r)){Hurt(b.damage);gone=true;}
          }else if(!gone){
             foreach(Enemy e in L.foes){
               if(e.dead||e.hacked>0||e.type>=20&&!L.arena)continue;
               if(Math.Abs(e.x-b.x)<(e.type>=20?27:14)&&b.y<=e.y+3&&b.y>e.y-(e.type>=20?55:e.type==2?22:34)){Strike(e,b.damage);gone=true;break;}
             }
          }
          if(gone&&i<L.shots.Count&&L.shots[i]==b)L.shots.RemoveAt(i);
       }
    }
    void ShootAt(Enemy e,double offset,double speed,int r){
       double y=e.y-(e.type>=20?27:14),angle=Math.Atan2(e.lockY-y,e.lockX-e.x)+offset;
       L.shots.Add(new Shot(e.x,y,Math.Cos(angle)*speed,Math.Sin(angle)*speed,1,1,r));Beep(11);
    }
    void Think(Enemy e,double dt){
       if(e.hit>0)e.hit--;if(e.open>0)e.open--;
       if(e.alert){if(e.hit>0)return;e.alert=false;}
       if(e.loop>0){e.loop--;return;}
       if(dt<=0){
         if(e.type<20&&Near(e.x,e.y,19)&&Math.Abs(P.dx)>.1)e.home=e.x=Bound(e.x+P.dx);
         return;
       }
       e.tick+=dt;e.dir=P.x<e.x?-1:1;
       if(e.hacked>0){if(--e.hacked%38==0)Shoot(e.x,e.y-16,e.dir*-1,true);if(e.hacked<=0){e.open=100;Strike(e,999);}return;}
       if(e.type>=20){BossStep(e,dt);return;}
       if(e.type==1){e.x=e.home+SN(e.tick*.034,37);e.y=e.baseY+SN(e.tick*.07,14);}
       else if(e.type==2||e.type==9){
         e.x+=Math.Sign(P.x-e.x)*dt*(e.type==2?1.12:1.52);
         if(e.type==9)e.y+=(P.y-e.y)*.09;
         else {e.x=Math.Max(e.home-99,Math.Min(e.home+105,e.x));e.y=e.baseY-Math.Max(0,SN(e.tick*.08,17));}
       }else e.x=e.home+SN(e.tick*.031,e.elite?37:24);
       if(Near(e.x,e.y,e.type==2?20:16,24)&&S.stop==0)Hurt(1);
       if(Math.Abs(P.x-e.x)>225||e.type==2)return;
       e.cool-=dt*(diff==0?.77:diff==2?1.19:1)*(1+.04*cycle);
       if(e.cool>22){e.lockX=S.decoy>0?S.decoyX:P.x;e.lockY=S.decoy>0?S.decoyY:P.y-13;}
       if(e.cool<=0){
         ShootAt(e,0,e.elite?2.0:1.55,e.type==7?6:3);
         if(e.type==3||e.type==4||e.elite)ShootAt(e,-.24,1.6,3);
         e.act++;if(e.type==6&&e.act%3==1){Burst(e.x,e.y-10,violet);e.home+=e.dir*47;e.life=Min(e.max,e.life+1);if(level>=4)S.enemyStop=24;}
         e.cool=e.elite?89:e.type==1?118:129;
       }
       if((e.type==0||e.type==7||e.type==1)&&Near(e.x,e.y,58,78)&&branch[2]>=2){
          prompt=Hint(Act.Use)+"HACKEAR ROBÔ";if(Hit(Act.Use)){e.hacked=199;Beep(5);}}
    }
    void Interact(){
       foreach(Thing o in L.things){
         if(o.done)continue;
         int dx=o.x-(int)P.x;
         switch(o.type){
           case "crate":
             if(Math.Abs(dx)<82&&P.y>179)prompt=S.stop>0?"EMPURRE A CAIXA ATÉ A PLACA DOURADA.":Hint(Act.Stop)+"PARE O TEMPO E EMPURRE A CAIXA. BÔNUS!";
             if(S.stop>0&&P.y>186&&dx> -18&&dx<18&&Math.Abs(P.dx)>.2&&dx*P.dx>=0){
                o.x=Clamp((int)Math.Round(P.x+17*Math.Sign(P.dx)),1135,1247);
                foreach(Thing plate in L.things)if(plate.type=="plate"&&Math.Abs(plate.x-o.x)<=9){
                   o.done=plate.done=true;Reward(45,15);Beep(6);Burst(o.x,203,gold,25);Tip("CARGA RECUPERADA. +15 FRAGMENTOS!");
                }
             }break;
           case "wall":if(Math.Abs(dx)<74)prompt=Hint(Act.Blink)+"PISQUE ATRAVÉS DA BARREIRA";break;
           case "laser":
              if(Math.Abs(dx)<99&&S.stop==0)prompt=Hint(Act.Stop)+"CONGELE O LASER E ATRAVESSE";
              if(Math.Abs(dx)<9&&S.stop==0){Hurt(1);if(P.inv==74)P.x=o.x+P.face*13;}break;
           case "post":if(Near(o.x,o.y)){
              if(level==1&&o.x>1424&&!L.main)break;
              checkpoint=o.x;o.done=true;P.hp=MaxHP;P.coffee=2;S.energy=100;oxygen=100;StampCheckpoint();Save();Tip("ÂNCORA TEMPORAL ATIVADA. VIDA RESTAURADA.");Burst(o.x,o.y-20,mint);Beep(5);}break;
           case "frag":case "page":case "relic":case "letter":
              if(Near(o.x,o.y,17,33)){
                if(o.type=="frag"){Reward(9,5);Tip("+5 FRAGMENTOS DE TEMPO",65);}
                else{if(!trial)collect[level]|=ItemBit(o.type);Reward(35,8);Tip((o.type=="page"?"DIÁRIO":o.type=="letter"?"CARTA":"RELÍQUIA")+" DE "+Places[level]+" NO CÓDEX");}
                Beep(5);Burst(o.x,o.y-10,gold);o.done=true;
              }break;
           case "npc":if(Near(o.x,o.y,52)){prompt=Hint(Act.Use)+"FALAR COM "+Friends[level];if(Hit(Act.Use)){o.done=true;L.quest=true;Talk(()=>Go(Screen.Play),Friends[level]+"|"+Requests[level],"TIC|"+Jobs[level]+" O sinal dourado marca a posição.");}}break;
           case "quest":if(Near(o.x,o.y,25,29)){
              L.rescue=o.done=true;Reward(48,13);if(!trial)jobFlags|=1<<level;Tip("PEDIDO DE "+Friends[level]+" CONCLUÍDO! +13 FRAGMENTOS");Burst(o.x,o.y-9,gold);Beep(6);
           }break;
           case "rift":if(Math.Abs(dx)<104){
              prompt=Hint(Act.Use)+"RESTAURAR A FENDA VERMELHA";
              if(Near(o.x,o.y,49,60)&&Hit(Act.Use)){L.main=o.done=true;Reward(49,5);ripple=23;Burst(o.x,o.y-23,mint,35);Tip("FENDA RESTAURADA! AVANCE PARA A DIREITA.");Beep(6);}
           }break;
           case "exit":if(Near(o.x,o.y,47)){
              prompt=!L.main?"VOLTE E RESTAURE A FENDA":Hint(Act.Use)+(level==0?"ENTRAR NA SALA DO NÚCLEO":"VOLTAR À KOMBI");
              if(Hit(Act.Use)&&L.main&&(level==0||L.clear)){
                 o.done=true;if(level==0&&!trial)Talk(Complete,"VALQUÍRIA ZERO|Chegou tarde, Cae. Com o Núcleo Cronos eu posso trazer a Lia de volta.",
                  "CAE|Val, a nossa filha não ia querer que você apagasse o mundo por ela.",
                  "VALQUÍRIA ZERO|Você escolheu a Delegacia. Eu escolhi a Lia. Revisionistas, abrir portal!",
                  "TIC|Ela foi para Paris. Liguei a Kombi. E deixei o banco de trás livre, como sempre.");else Complete();
              }
           }break;
         }
       }
       foreach(Tile t in L.tiles)if(t.broken&&t.x-P.x<132&&t.x+t.w-P.x> -95)prompt=Hint(Act.Rewind)+"RECONSTRUA A PONTE";
       if(level==0&&P.x<182)prompt=Hint(Act.Left)+Hint(Act.Right)+"MOVER   "+Hint(Act.Jump)+"PULAR   "+Hint(Act.Fire)+"ALGEMAR";
       if(level==0&&P.x>182&&P.x<400)prompt=Hint(Act.Fire)+"SEGURE PARA ALGEMAR. MIRA AUTOMÁTICA.";
       if(level==0&&P.x>515&&P.x<620)prompt=Hint(Act.Jump)+"SEGURE O PULO PARA CRUZAR O VÃO.";
       if(level==1&&P.x>470&&P.x<560)prompt="PULE PARA A PLATAFORMA OU PISQUE NO AR.";
       if(level==1&&P.x>1460&&P.x<1530)prompt=Hint(Act.Stop)+"CONGELE A PLATAFORMA ANTES DE PULAR.";
       if(L.arena)prompt=BossHint();
       if(L.clear&&!Near(L.width-45,220,47))prompt="CAPTURA CONCLUÍDA. PORTAL À DIREITA >";
    }
    public void Complete(){
       lastLevel=level;
       int pts=(elapsed<60*(level==0?80:155)?1:0)+(hits<3?1:0)+(S.used.Count>=3?1:0)+(level==0||L.rescue?1:0)+(captures>=3||level==0&&captures>=1?1:0);
       grade=pts==5?4:pts>=4?3:pts>=2?2:1;gradeName="CBAS"[grade-1].ToString();
       if(!trial){
         int bit=1<<level;
         if(level!=0&&(doneFlags&bit)==0)integrity=Clamp(integrity+(L.rescue?4:-14),0,100);
         else if(level!=0&&L.rescue&&(medals&bit)==0)integrity=Min(100,integrity+14);
         if(L.rescue)medals|=bit;
         doneFlags|=bit;unlocked=Max(unlocked,Min(End,level+1));stars[level]=Max(stars[level],grade);
         active=-1;checkpoint=0;Reward(61+grade*10,12+grade*4);
       }
       if(eligible){
         if(trial&&daily){if(dailyDay!=Today||dailyScore==0||elapsed<dailyScore)dailyScore=elapsed;dailyDay=Today;}
         else{
           if(best[level]==0||elapsed<best[level])best[level]=elapsed;
           int v=elapsed;for(int i=0;i<3;i++)if(scores[level,i]==0||scores[level,i]>v){int temp=scores[level,i];scores[level,i]=v;v=temp;if(v==0)break;}
         }
       }
       Go(Screen.Grade);if(!trial)Save();Beep(6);
    }
}
}
