using System;
namespace Cronopol {
public partial class Game {
    static string[] Threats={"","O futuro não tem lugar para um brasileiro de chapéu. Meu escudo é pontual como um relógio!","Vocês trouxeram ferro à mata. Eu devolvo os dentes.","Mandei construir uma eternidade. Você não vai roubá-la de mim.","Foi você quem me deixou no gelo, inspetor. Passei vinte mil anos contando os dias.","Protocolo de silêncio. Nenhuma pegada humana será autorizada.","Fiquei com a Lia até o último segundo. Onde você estava, Caetano?","Sou você depois de todas as tentativas. Nenhuma traz nossa filha de volta. Vamos apagar tudo."};
    static string[] Replies={"","Pontual? Ótimo. Vou parar o relógio e preencher sua ficha com calma.","TIC, cancele a assinatura de brinquedo para gato.","Eternidade sem alvará. Vai dar uma multa e tanto.","Frost, eu procurei você. E vou te levar para casa.","Desculpe o barulho. É o meu joelho.","Na Delegacia, salvando o mundo. Menos o nosso. Val, eu devia ter ficado.","Uma coisa a gente ainda pode escolher. Quem vai estar lá comigo no fim."};
    static string[] Requests={"","Inspetor! Uma hélice reserva sumiu. Vi um brilho dourado nos telhados, depois da ponte.","O rio levou as sementes da nossa aldeia. Pode buscá-las nas copas?","Sem a régua, o sol mente. Suba nas ruínas e procure a marca dourada.","A avalanche separou o filhote da manada. Leve-o para um lugar seguro.","Separei uma amostra no alto da cratera. Pode recuperar a cápsula?","Pai? Sou só uma gravação. Tem um robô aqui com medo de esquecer o próprio nome.","Guardei a última carta dela. Escondi tão bem que nem eu sei mais onde está."};
    bool BossOpen(Enemy e){
       if(e.phase==1||e.open>0)return true;
       switch(level){
          case 1:return S.stop>0||e.cool<26;
          case 2:return S.slow>0||e.loop>0||S.stop>0;
          case 3:return !P.floor||S.stop>0;
          case 4:return e.open>0;
          case 5:return S.echoPos<S.echo.Count||e.cool<23;
          case 6:return S.stop>0;
          case 7:return e.phase==2?S.echoPos<S.echo.Count:S.stop>0;
       }return true;
    }
    string BossHint(){
       if(L.boss.phase==1)return "DESVIE QUANDO APARECER O SINAL DE ALERTA!";
       switch(level){
          case 1:return Hint(Act.Stop)+"PARE O TEMPO OU ATIRE DURANTE O ALERTA";
          case 2:return Hint(Act.Slow)+"DESACELERE A ONÇA PARA ATINGI-LA";
          case 3:return "ATIRE ENQUANTO ESTIVER NO AR!";
          case 4:return Hint(Act.Rewind)+"REBOBINE A ARMADURA DO MAMUTE";
          case 5:return Hint(Act.Echo)+"O ECO DESLIGA A DEFESA";
          case 6:return Hint(Act.Stop)+"PARE O TEMPO DENTRO DA PAUSA DELA";
          default:return L.boss.phase==2?Hint(Act.Echo)+"USE O ECO CONTRA VORTEX":Hint(Act.Stop)+"PARE O TEMPO OU REBOBINE O ESCUDO";
       }
    }
    void BossStep(Enemy e,double dt){
       int phase=e.phase;
       int dir=e.dir;double wave=e.tick*(.021+phase*.006);
       e.x=e.home+SN(wave,level==2?83:54);e.y=220;
       if(level==1||level==5||level==3)e.y-=Math.Max(0,SN(wave,level==5?72:29));
       if(level==2||level==4){double attack=Math.Max(0,Math.Sin(e.tick*.027));e.x=e.home-attack*attack*203;e.y-=SN(attack*3,23);}
       if(e.cool>25){e.lockX=S.decoy>0?S.decoyX:P.x;e.lockY=S.decoy>0?S.decoyY:P.y-17;}
       e.cool-=dt*(diff==0?.78:diff==2?1.16:1);
       if(e.cool<=0){
         e.act++;e.cool=Max(49,102-13*phase-3*cycle);
         for(int j=-phase;j<=phase;j++)ShootAt(e,j*.19,1.5+phase*.32,4);
         if(level==1&&phase>1||level==3||level==7)for(int i=0;i<4;i++)L.shots.Add(new Shot(L.bossStart+65+i*112,0,0,1.66,1,1,5));
         if((level==6||level==7)&&e.act%2==0){S.enemyStop=56;Burst(e.x,e.y-31,violet);e.home=L.bossStart+(e.home>L.bossStart+225?99:361);}
         if(level==4&&e.act%3==0)S.enemyStop=36;
         if(level==7&&e.act%3==0)e.life=Min(e.max,e.life+2);
       }
       if(Near(e.x,e.y,33,39))Hurt(1);
    }
}
}
