using System;
using System.Collections.Generic;
namespace Cronopol {
public partial class Game {
    public static string[] tools={"GRANADA DE LOOP","GANCHO QUÂNTICO","DRONE-RELÓGIO","ESCUDO DE PARADOXO","ALGEMA EM ÁREA"};
    public static string[] toolShort={"LOOP","GANCHO","DRONE","ESCUDO","ÁREA"};
    static string[] toolDesc={"PRENDE ALVOS PRÓXIMOS POR 3 S.","PUXA CAE PARA CIMA E À FRENTE.","DESVIA A MIRA INIMIGA POR 5 S.","ABSORVE ATAQUES POR 4 S.","DISPARA ALGEMAS EM UM RAIO DE 136 PX."};
    static string[] branches={"PAUSA","ESPAÇO","TECNOLOGIA"};
    static string[,] perks={{"PARADA MAIS LONGA","TIROS PROLONGAM O GELO","MAIS 0,7 S DE PARADA"},{"ALCANCE MAIOR","PISCADA DUPLA","DANO AO ATRAVESSAR"},{"VIDA E RECARGA","HACKEAR ROBÔS COM E","RECARGA EXPRESSA"}};
    static string[] modes={"TRANQUILO","INSPETOR","VETERANO"};
    static string[] volumes={"MUDO","BAIXO","MÉDIO","ALTO"};
    public static string TimeStr(int ticks){return (ticks/3600).ToString("00")+":"+((ticks/60)%60).ToString("00")+"."+(ticks%60*100/60).ToString("00");}
    string On(bool v){return v?"SIM":"NÃO";}
    string[] TitleRows(){return new[]{saved?"CONTINUAR":"INICIAR PATRULHA",saved?"NOVA PATRULHA":"COMO JOGAR","CONTRA O TEMPO","OPÇÕES","SAIR"};}
    public string[] Rows(){
       switch(mode){
         case Screen.Title:return TitleRows();
#if FIRST
         case Screen.Hub:return new[]{active>=0?"RETOMAR MISSÃO":"JOGAR PARIS","MAPA DAS ERAS","HABILIDADES   +"+skills,"LOJA DA KOMBI","OPÇÕES","TELA INICIAL"};
#endif
         case Screen.Confirm:return new[]{"CANCELAR","INICIAR DO ZERO"};
         case Screen.Pause:return new[]{"CONTINUAR","COMO JOGAR","OPÇÕES",trial?"REINICIAR CORRIDA":"REINICIAR NA ÂNCORA",trial?"VOLTAR AOS TEMPOS":"VOLTAR À KOMBI",trial?"TELA INICIAL":"SALVAR E SAIR"};
         case Screen.Down:return new[]{trial?"REINICIAR CORRIDA":"TENTAR NA ÂNCORA","RECOMEÇAR A FASE",trial?"VOLTAR AOS TEMPOS":"VOLTAR À KOMBI"};
#if !FIRST
         case Screen.Hub:return new[]{active>=0?"RETOMAR MISSÃO":"PRÓXIMA MISSÃO","MAPA DAS ERAS","HABILIDADES   +"+skills,"LOJA DA KOMBI","DIÁRIO E CÓDEX","PASSATEMPOS","MODO FOTO","OPÇÕES",(doneFlags&128)!=0?"MODO PARADOXO +":"TELA INICIAL"};
#endif
         case Screen.Map:case Screen.Trial:{
            var list=new List<string>();if(mode==Screen.Trial)list.Add("DESAFIO DE HOJE   /   "+Places[DailyId()]);
            for(int i=0;i<=End;i++)list.Add((i==0?"00":"0"+i)+"  "+Places[i]+(i<=unlocked?"   "+Years[i]:"   / BLOQUEADA"));return list.ToArray();}
         case Screen.Skills:{string[] m=new string[3];for(int i=0;i<3;i++)m[i]=branches[i]+"  "+branch[i]+"/3   "+(branch[i]<3?perks[i,branch[i]]:"RAMO COMPLETO");return m;}
         case Screen.Store:{string[] m=new string[5];for(int i=0;i<5;i++)m[i]=tools[i]+((owned&(1<<i))==0?"   "+(i*15+10)+" FT":tool==i?"   EQUIPADO":"   EQUIPAR");return m;}
         case Screen.Options:return new[]{"DIFICULDADE     "+modes[diff],"ÁUDIO           "+volumes[music],"TELA CHEIA      "+On(full),"MODO DALTÔNICO  "+On(contrast),"REDUZIR FLASHES "+On(reduce),"LEGENDAR SONS   "+On(captions),"TOQUE NA TELA   "+On(touch),"REMAPEAR TECLAS"};
         case Screen.Ending:return new[]{"RESTAURAR A LINHA DO TEMPO","ENTREGAR MINHA VIDA AO NÚCLEO","REESCREVER UM ÚNICO MOMENTO"};
         default:return new string[0];
       }
    }
    int DailyId(){return DateTime.Today.DayOfYear%(Math.Min(End,unlocked)+1);}
    void Navigate(int n){
       int d=Hit(Act.Up)||Hit(Act.Left)?-1:Hit(Act.Down)||Hit(Act.Right)?1:0;
       if(d!=0&&n>0){pick=Mod(pick+d,n);Beep(0);}
    }
    public void Rebind(int code){
       if(mode!=Screen.Keys||remap<0)return;
       if(code!=27&&code!=13&&code!=8&&code!=122&&code!=18&&code!=91&&code!=92&&!(code>=37&&code<=40)){int old=Array.IndexOf(binding,code);if(old>=0)binding[old]=binding[remap];binding[remap]=code;Save();}
       remap=-1;age=0;Beep(0);
    }
    void ResumeCampaign(){if(active>=0)Start(active,false,true);else Go(Screen.Hub);}
    void LeaveStage(){
       if(trial){EndTrial();Go(Screen.Trial);}else{Save();Go(Screen.Hub);}
    }
    public void Menus(){
       if(age<4)return;
       if(mode==Screen.Race||mode==Screen.Gears||mode==Screen.Final||mode==Screen.Photo||mode==Screen.Journal||mode==Screen.Ending){ExtraMenus();return;}
       if(mode==Screen.Keys){
         if(remap>=0)return;
         Navigate(16);if(Back){Go(Screen.Options,7);return;}if(Ok)remap=pick;return;
       }
       if(mode==Screen.Help){if(Back||Ok)Go(parent);return;}
       if(mode==Screen.Grade){
          if(age>22&&(Ok||Back)){
             if(trial){EndTrial();Go(Screen.Trial);}
             else if(lastLevel==7)Go(Screen.Ending);
             else Go(Screen.Hub);
          }return;
       }
       string[] r=Rows();Navigate(r.Length);
       if(Back){
          switch(mode){
            case Screen.Title:pick=4;break;
            case Screen.Pause:Go(Screen.Play);break;
            case Screen.Options:Save();Go(parent);break;
            case Screen.Confirm:case Screen.Trial:case Screen.Hub:Go(Screen.Title);break;
            case Screen.Down:LeaveStage();break;
            default:Go(Screen.Hub);break;
          }return;
       }
       if(!Ok)return;Beep(0);
       switch(mode){
          case Screen.Confirm:if(pick==0)Go(Screen.Title);else NewGame(false);break;
          case Screen.Title:
            if(pick==0){if(saved)ResumeCampaign();else NewGame(false);}
            else if(pick==1){parent=mode;Go(saved?Screen.Confirm:Screen.Help);}
            else if(pick==2)Go(Screen.Trial);
            else if(pick==3){parent=mode;Go(Screen.Options);}
            else exitApp=true;break;
          case Screen.Pause:
            if(pick==0)Go(Screen.Play);
            else if(pick<3){parent=mode;Go(pick==1?Screen.Help:Screen.Options);}
            else if(pick==3)Start(level,false,!trial);
            else if(pick==4)LeaveStage();
            else{if(trial)EndTrial();Save();Go(Screen.Title);}break;
          case Screen.Down:if(pick==2)LeaveStage();else Start(level,false,pick==0&&!trial);break;
          case Screen.Hub:
#if FIRST
            if(pick==4)pick=7;else if(pick==5)pick=8;
#endif
            switch(pick){
             case 0:if(active>=0)Start(active,false,true);else Start(Min(End,unlocked),true);break;
             case 1:Go(Screen.Map,Min(End,unlocked));break;
             case 2:Go(Screen.Skills);break;
             case 3:Go(Screen.Store);break;
             case 4:Go(Screen.Journal);break;
             case 5:Go(Screen.Gears);gearTimer=0;break;
             case 6:Go(Screen.Photo);break;
             case 7:parent=mode;Go(Screen.Options);break;
             case 8:if((doneFlags&128)!=0)NewGame(true);else Go(Screen.Title);break;
            }break;
          case Screen.Map:if(pick<=unlocked)Start(pick,true);else Beep(4);break;
          case Screen.Trial:if(pick==0||pick-1<=unlocked)BeginTrial(pick==0?DailyId():pick-1,pick==0);break;
          case Screen.Store:
            if((owned&(1<<pick))!=0)tool=pick;
            else if(coins>=pick*15+10){coins-=pick*15+10;owned|=1<<pick;tool=pick;Beep(6);}else Beep(4);
            Save();break;
          case Screen.Skills:if(skills>0&&branch[pick]<3){skills--;branch[pick]++;Beep(6);Save();}else Beep(4);break;
          case Screen.Options:
            switch(pick){
             case 0:diff=(diff+1)%3;if(P!=null)P.hp=Min(P.hp,MaxHP);break;
             case 1:music=(music+1)%4;break;
             case 2:full=!full;break;
             case 3:contrast=!contrast;break;
             case 4:reduce=!reduce;break;
             case 5:captions=!captions;break;
             case 6:touch=!touch;break;
             case 7:Go(Screen.Keys);break;
            }Save();break;
       }
    }
    void Logo(int x,int y){
       string s="CRONOPOL";
       for(int a=0;a<4;a++){
         int dy=a==0?5:a==1?3:a==2?1:0;
         for(int i=0;i<s.Length;i++){
           string bits=font[s[i]];
           for(int j=0;j<35;j++)for(int l=0;l<5;l++)if((bits[j/5]&(16>>l))!=0){
             int col=a==0?ink:a==1?0x126679:a==2?navy:j<17?white:j==17?0xc2f4f1:Mix(0x65cde4,ice,(35-j)*10);
             int v=x+i*31+7-j/5+l*5;
             if(a==0)R(v-2,y+j-2,11,10,ink);
             else R(v,y+j+dy,7,1,col);
           }
         }
       }
       R(x+4,y+49,34,2,gold);R(x+212,y+49,32,2,gold);
       Text("PATRULHA DO TEMPO",x+126,y+47,gold,1,1,true);
       for(int i=0;i<4;i++){R(x+42+i*4,y+48,2,4,orange);R(x+206-i*4,y+48,2,4,orange);}
    }
    void Title(){
       Backdrop(1,130,now*.56);Tint(0,0,W,H,0x251433,51);
       for(int i=0;i<284;i++)Tint(i,0,1,H,ink,168-i*168/284);
       int x=363,y=129;
       Halo(x,y,116,0xff8b36,148);Disk(x,y,93,0x573450);Disk(x,y,88,0x983f57);
       Dial(x,y,92,0xffcb79,now*.012);Dial(x,y,79,0xeb8058,now*.012);Ring(x,y,95,white);
       for(int i=0;i<12;i++){double a=i*Math.PI/6;int u=x+SN(a,86),v=y+CS(a,86);Disk(u,v,3,ink);Disk(u,v,2,gold);}
       for(int i=0;i<36;i++){int u=Mod(i*31+now/3,478),v=Mod(173*i-now/4,244);if(u>210)R(u,v,2+Rand(i,8),1,gold);}
       Ground(1,0,218,480,true,false,false);
       Hero(363,219,1,now,4,0,0);Tic(287,102,3,now);
       Logo(19,37);
       Text("D T Z    /    DIVISÃO TEMPORAL    +    2891",26,17,mint,1,0,true);
       Panel(23,111,190,110,blue);DrawList(TitleRows(),30,118,174,19);
       R(0,244,W,26,ink);R(0,244,W,1,blue);Text("SETAS  SELECIONAR",21,254,ice);Text("ENTER  CONFIRMAR",154,254,white);
       Text("F11  TELA CHEIA",459,254,mint,1,2);
    }
    void DrawList(string[] rows,int x,int y,int w,int step){
       for(int i=0;i<rows.Length;i++){
         bool on=i==pick;int v=y+i*step;int color=on?ink:ice;
         if(on){R(x,v,w,step-2,mint);R(x+2,v+step-3,w-2,1,teal);Text(">",x+6,v+(step-9)/2,ink);}
         Text(rows[i],x+18,v+(step-9)/2,color);
       }
    }
    void Garage(){
       Backdrop(mode==Screen.Photo?pick:0,55,now*.7);
       Ground(mode==Screen.Photo?pick:0,0,215,W,true,false,false);
       Van(142,211,3,now);Hero(213,215,1,now,2,0,0);Tic(179,137,2,now);
       if(mode==Screen.Hub){Text("KOMBI TEMPORAL",17,25,white,2,0,true);Text("OFICINA  /  FORA DO TEMPO",18,47,gold,1,0,true);}
    }
    void Dialogue(){
       Tint(0,0,W,H,ink,80);R(0,0,W,19,ink);R(0,251,W,19,ink);
       string[] a=script[line].Split('|');int col=a[0]=="TIC"?mint:a[0]=="CAE"?gold:red;
       Panel(12,154,456,93,col);
       R(20,162,79,77,navy);for(int j=0;j<18;j++)Line(20,166+j*4,95,162+j*4,blue);
       if(a[0]=="TIC")Tic(59,201,4,age);
       else if(a[0]=="CAE"){Stamp(27,174+SN(age*.07,1),1,3,face);R(39,220,43,6,red);R(36,226,45,3,0xab3653);}
       else if(a[0]==Names[level])Foe(59,233,20+(level==0?6:level),1,age,1,false,false);
       else Citizen(57,240,level,2,age);
       Text(a[0],110,168,col);Text((line+1)+"/"+script.Length,453,168,dim,1,2);
       Wrap(a[1],110,186,340,white,13);
       Text("ENTER  AVANÇAR     ESC  PULAR",454,230,ice,1,2);
       Text(Places[level]+" / "+Years[level],18,6,mint);Text("ARQUIVO "+level+"."+line,461,6,gold,1,2);
    }
    void MenuDraw(){
       if(mode==Screen.Hub){
          Panel(259,18,211,216,teal);DrawList(Rows(),267,26,195,22);
          R(0,240,W,30,ink);Text("NV "+Niv+"   "+coins+" FT",16,251,gold);Text("INTEGRIDADE "+integrity+"%",168,251,mint);
          Text("ESC  INÍCIO",464,251,ice,1,2);return;
       }
       Tint(0,0,W,H,ink,145);
       if(mode==Screen.Grade){
          Panel(56,25,368,221,mint);Text("CASO ENCERRADO",240,43,mint,2,1);
          Text(Places[lastLevel]+"   /   "+Years[lastLevel],240,67,white,1,1);
          Disk(132,135,40,navy);Ring(132,135,40,gold);Text(gradeName,132,114,gold,6,1,true);
          string[] stats={"TEMPO     "+TimeStr(elapsed),"CAPTURAS  "+captures,"DANOS     "+hits,"PODERES   "+S.used.Count,"MISSÃO    "+(lastLevel==0||L.rescue?"COMPLETA":"PENDENTE"),"XP        +"+bonusXP};
          for(int j=0;j<stats.Length;j++)Text(stats[j],212,92+j*16,j==5?mint:white);
          Text("INTEGRIDADE  "+integrity+"%",240,200,ice,1,1);
          Text("ENTER   /   CONTINUAR",240,224,gold,1,1);return;
       }
       if(mode==Screen.Help||mode==Screen.Keys){
         Panel(21,13,438,244,teal);Text(mode==Screen.Keys?"REMAPEAR TECLAS":"MANUAL DO INSPETOR",240,27,mint,2,1);
         for(int i=0;i<16;i++){
            int x=34+i/8*214,y=59+i%8*18;
            if(mode==Screen.Keys&&i==pick)R(x-4,y-5,204,16,blue);
            Text(acts[i],x,y,white);Text(remap==i?"...":Key((Act)i),x+194,y,gold,1,2);
         }
         Text(mode==Screen.Keys?"ENTER  ALTERAR     ESC  VOLTAR":"SEGURE O TIRO PARA MIRAR. BAIXO + PULO PARA DESCER.",240,216,ice,1,1);
         Text(mode==Screen.Keys?"PRESSIONE UMA TECLA PARA SUBSTITUIR A ATUAL.":"ESC  PAUSA     ENTER  AVANÇAR     F11  TELA CHEIA",240,236,mint,1,1);return;
       }
       if(mode==Screen.Race||mode==Screen.Gears||mode==Screen.Final||mode==Screen.Journal||mode==Screen.Ending){ExtraDraw();return;}
       string title=mode==Screen.Options?"OPÇÕES":mode==Screen.Map?"LINHA DO TEMPO":mode==Screen.Trial?"CONTRA O TEMPO":mode==Screen.Skills?"HABILIDADES":mode==Screen.Store?"LOJA DA KOMBI":mode==Screen.Down?"TEMPO ESGOTADO":mode==Screen.Confirm?"NOVA PATRULHA":"PAUSA";
       string[] rows=Rows();int gap=rows.Length>8?17:rows.Length>6?19:22;
       Panel(46,14,388,240,blue);Text(title,240,29,mint,2,1);R(61,51,358,1,blue);
       DrawList(rows,62,60,356,gap);
       if(mode==Screen.Map||mode==Screen.Trial){
         for(int i=0;i<rows.Length;i++){
           int j=mode==Screen.Map?i:i-1;if(j<0)continue;
           Text(mode==Screen.Map?(stars[j]>0?"CBAS"[stars[j]-1].ToString():"-"):best[j]==0?"--:--.--":TimeStr(best[j]),405,60+i*gap+(gap-9)/2,j==pick?ink:gold,1,2);
         }
       }
       if(mode==Screen.Store){Text(toolDesc[pick],240,182,ice,1,1);Text("SALDO   "+coins+" FRAGMENTOS",240,204,gold,1,1);}
       if(mode==Screen.Skills){Text("PONTOS DISPONÍVEIS   "+skills,240,159,gold,1,1);Text("GANHE UM PONTO POR NÍVEL. CADA MELHORIA CUSTA 1.",240,187,ice,1,1);}
       if(mode==Screen.Confirm)Text("A CAMPANHA ATUAL SERÁ SUBSTITUÍDA.",240,161,red,1,1);
       if(mode==Screen.Pause)Text("ÂNCORA   /   "+Places[level]+"   +   "+TimeStr(elapsed),240,210,gold,1,1);
       if(mode==Screen.Trial){
          if(pick==0)Text("HOJE  "+(dailyDay==Today&&dailyScore!=0?TimeStr(dailyScore):"--:--.--")+"    +2 ADVERSÁRIOS",240,217,gold,1,1);
          else for(int j=0;j<3;j++)Text((j+1)+"  "+(scores[pick-1,j]>0?TimeStr(scores[pick-1,j]):"--:--.--"),129+j*110,217,gold,1,1);
       }
       Text("ENTER  CONFIRMAR      ESC  VOLTAR",240,235,ice,1,1);
    }
}
}
