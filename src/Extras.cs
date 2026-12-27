#if !FIRST
using System;
using System.IO;
using System.Drawing.Imaging;
namespace Cronopol {
public partial class Game {
    int oldPost,oldActive,oldDiff,oldTool,photoTimer,finish,raceT,lane,stamps,bump,raceInv;
    bool photoFailed;
    int[] gears={1,2,3};
    string[] notes={
       "Faz 18 anos que não abro meu armário. O bilhete da Lia ainda está aqui. Compre pão, pai.",
       "Dumont me emprestou o chapéu. Por cinco segundos, entendi a aerodinâmica.",
       "Iara guarda as sementes de uma cidade que sabe esperar. Preciso aprender isso.",
       "Hémiunu mediu o tempo com uma sombra. E eu pago assinatura de relógio.",
       "Frost pediu ajuda pelo rádio. A ordem foi recuar. Eu devia ter voltado.",
       "O céu daqui parece um quadro apagado. Na Terra, a Lia teria achado uma estrela.",
       "No alto dos trilhos uma gravação dela ri. Quase apertei repetir. Quase.",
       "Não sei o que fazer com o amanhã. Escrevi isso ontem. Ainda bem que chegou."};
    string[] letters={"","Val, o sonho daquele homem pesa menos que o seu luto. Deixe que voe.","A guardiã não é minha arma. Eu a consertei para proteger o rio.","Se a sombra parar ao meio-dia, o portal responde ao salto.","Cae, parei de contar os invernos. Ainda sei a frequência do seu rádio.","Meu visor deu erro. O planeta inteiro coube numa única fotografia.","A memória de uma criança não cabe em uma máquina. TIC me fez mudar de ideia.","Pai, eu sei que você vai se atrasar. Guardo sua fatia. Beijo, Lia."};
    string[] relics={"","BÚSSOLA DE BOLSO","SEMENTE DE ÂMBAR","DISCO SOLAR","DENTE DE MARFIM","FILTRO DO VISOR","CHIP DE MEMÓRIA","PONTEIRO DO NÚCLEO"};
    string[] finalTitle={"O DIA SEGUINTE","UM SEGUNDO A MAIS","A ÚLTIMA FATIA"};
    string[] finalText={
       "TIC devolve cada lembrança à sua época. Val entrega o distintivo. Cae abre uma padaria ao lado da Delegacia. Às seis, toda manhã, o relógio pede dois cafés.",
       "Cae ocupa o lugar do Núcleo. TIC se recusa a desligar e divide a eternidade com ele. Val passa a ouvir duas vozes no rádio, discutindo a receita do pão de queijo.",
       "Por uma noite, Cae chega a tempo do aniversário da filha. Ela sopra as velas. TIC grava o riso e apaga o caminho de volta. Para todos os outros, o inspetor jamais existiu."};
    void BeginTrial(int id,bool day){
       oldPost=checkpoint;oldActive=active;oldDiff=diff;oldTool=tool;
       trial=true;daily=day;if(day)diff=1+DateTime.Today.DayOfYear%2;Start(id,false);
    }
    void EndTrial(){trial=false;daily=false;checkpoint=oldPost;active=oldActive;diff=oldDiff;tool=oldTool;Save();}
    void Photograph(){
       try{
          string dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Cronopol","Fotos");
          if(!testing){
            Directory.CreateDirectory(dir);Garage();using(var b=BitmapCopy(3))b.Save(Path.Combine(dir,"Kombi-"+DateTime.Now.ToString("yyyyMMdd-HHmmssfff")+".png"),ImageFormat.Png);
          }
          photoFailed=false;Beep(5);
       }catch{photoFailed=true;}
       photoTimer=135;
    }
    void ExtraMenus(){
       if(mode==Screen.Ending){
          Navigate(3);if(Ok){finish=pick;endings|=1<<finish;Beep(7);Save();
             Talk(()=>Go(Screen.Final),"TIC|Cae, eu era um relógio de bolso. Você me deu tempo. Deixe que eu decida o que fazer com ele.",
             "CAE|"+new[]{"Então abra o amanhã, parceiro.","Fique com a Val. Diga para ela que valeu cada segundo.","Uma noite, TIC. Nem um minuto a mais."}[finish],
             "TIC|"+new[]{"Primeira ordem como inspetor. Vamos tomar o café ainda quente.","Pedido negado. O senhor não vai ficar sozinho outra vez.","Programei o alarme para o parabéns. Leve guardanapos."}[finish]);}return;
       }
       if(mode==Screen.Final){if(Ok||Back)Go(Screen.Hub);return;}
       if(Back){Go(Screen.Hub);return;}
       if(mode==Screen.Journal){Navigate(Min(unlocked,7)+1);if(Ok)Go(Screen.Hub);return;}
       if(mode==Screen.Photo){Navigate(Min(unlocked,7)+1);if(Ok)Photograph();if(photoTimer>0)photoTimer--;return;}
       if(mode==Screen.Gears){
          if(gearTimer==0){Navigate(2);if(Ok){if(pick==1){Go(Screen.Race);raceT=stamps=bump=raceInv=0;lane=1;}else{gearTimer=1;pick=0;gears=new int[]{1,2,3};}}return;}
          if(gearTimer>1){if(Ok)Go(Screen.Hub);return;}
          Navigate(3);
          if(Ok){gears[pick]=(gears[pick]+1)%4;if(pick<2)gears[pick+1]=(gears[pick+1]+3)%4;Beep(0);
            if(gears[0]+gears[1]+gears[2]==0){gearTimer=2;coins+=15;Save();Beep(6);}}
          return;
       }
       if(mode==Screen.Race){
          if(raceT>=1140){if(Ok)Go(Screen.Hub);return;}
          if(Hit(Act.Up)||Hit(Act.Left))lane=Max(0,lane-1);if(Hit(Act.Down)||Hit(Act.Right))lane=Min(2,lane+1);
          raceT++;if(raceInv>0)raceInv--;
          for(int i=0;i<18;i++){
             int diffX=406+185*i-raceT*3;
             if(diffX>=0&&diffX<3&&lane==Rand(i*47,3)){
               if(i%4==2||i%4==3){bump++;raceInv=23;Beep(4);}else{stamps++;Beep(5);}
             }
          }
          if(raceT==1140){coins+=Max(0,stamps*3-bump*2);Save();Beep(6);}
       }
    }
    void ExtraDraw(){
       if(mode==Screen.Ending){
          Panel(38,31,404,212,red);Text("ÚLTIMA ESCOLHA",240,48,white,2,1);
          Wrap("O NÚCLEO PRECISA DE UMA MEMÓRIA PARA RECOMEÇAR. QUAL INSTANTE VOCÊ QUER GUARDAR?",63,84,340,ice);
          DrawList(Rows(),60,124,360,23);Text("INTEGRIDADE   "+integrity+"%      ENTER  DECIDIR",240,218,gold,1,1);return;
       }
       if(mode==Screen.Final){
          Panel(40,24,400,226,mint);Text(finalTitle[finish],240,46,gold,2,1);
          int y=Wrap(finalText[finish],64,84,352,white,14);
          Wrap(integrity>=80?"As eras voltam ao lugar. Até o 14-Bis cruza o céu na hora certa.":integrity>=45?"Algumas cidades acordam em outro século. TIC ainda recebe pedidos de resgate.":"Fendas tomam o céu. Só os diários provam que o passado já foi diferente.",64,y+10,352,ice,13);
          Text("FIM "+(finish+1)+"/3   +   MODO PARADOXO LIBERADO",240,205,mint,1,1);Text("ENTER  VOLTAR À KOMBI",240,227,gold,1,1);return;
       }
       if(mode==Screen.Journal){
          Panel(31,17,418,237,teal);Text("<  "+Places[pick]+"  >",240,30,white,2,1);
          int b=collect[pick];Text("DIÁRIO DE CAE",49,62,gold);Wrap((b&1)>0?notes[pick]:"PÁGINA NÃO ENCONTRADA.",49,78,381,ice);
          Text("ARQUIVO DOS DESERTORES",49,128,gold);Wrap((b&2)>0?letters[pick]:pick==0?"NENHUMA MENSAGEM.":"CARTA NÃO ENCONTRADA.",49,143,378,ice);
          Text("RELÍQUIA   /   "+((b&4)>0?relics[pick]:pick==0?"SEM REGISTRO":"OCULTA"),49,193,mint);
          Text("SETAS  TROCAR ERA   /   ESC  VOLTAR",240,232,white,1,1);return;
       }
       if(mode==Screen.Gears){
          Panel(35,30,410,210,teal);
          if(gearTimer==0){Text("PASSATEMPOS",240,51,gold,2,1);DrawList(new[]{"ENGRENAGENS","CORRIDA DE KOMBI"},78,108,324,26);Text("ENTER  JOGAR   /   ESC  VOLTAR",240,211,ice,1,1);return;}
          Text("ENGRENAGENS",240,46,white,2,1);Text("APONTE TUDO PARA CIMA. A VIZINHA GIRA AO CONTRÁRIO.",240,80,ice,1,1);
          for(int i=0;i<3;i++){
             int x=151+i*89,y=136,c=i==pick?mint:steel;
             for(int j=0;j<12;j++)R(x-4+SN(j*.5236,31),y-4+CS(j*.5236,31),9,9,c);
             Disk(x,y,31,c);Disk(x,y,26,navy);
             int a=x+SN(gears[i]*1.5708,19),b=y-CS(gears[i]*1.5708,19);Line(x,y,a,b,gold);Disk(a,b,4,gold);
          }
          Text(gearTimer==2?"PERFEITO! +15 FRAGMENTOS. ENTER  VOLTAR":"SETAS  SELECIONAR   /   ENTER  GIRAR",240,206,gold,1,1);return;
       }
       Backdrop(7,raceT*3,raceT);
       for(int j=0;j<3;j++){R(0,75+54*j,W,50,navy);for(int i=0;i<12;i++)R(i*45-Mod(raceT*4,45),113+54*j,24,2,steel);}
       for(int i=0;i<18;i++){
          int x=486+185*i-raceT*3,y=99+Rand(i*47,3)*54;if(x< -25||x>510)continue;
          if(i%4>=2)Foe(x,y+17,0,-1,raceT,1,false,false);else{Disk(x,y,10,gold);Ring(x,y,8,orange);Star(x,y,5,white);}
       }
       if(raceInv%6<3)Van(80,120+54*lane,1,raceT);
       Panel(11,13,458,37);Text("FICHAS  "+stamps+"    BATIDAS  "+bump+"    TEMPO  "+(1140-raceT)/60,240,28,white,1,1);
       Text("CIMA E BAIXO  TROCAR FAIXA   /   ESC  SAIR",240,253,white,1,1,true);
       if(raceT>=1140){Panel(63,86,354,99,mint);Text("CHEGADA!",240,104,gold,2,1);Text("+"+Max(0,stamps*3-bump*2)+" FRAGMENTOS  /  ENTER  SAIR",240,148,white,1,1);}
    }
    void PhotoOverlay(){
        R(0,243,W,27,ink);Text(photoTimer>0?(photoFailed?"NÃO FOI POSSÍVEL SALVAR A FOTO.":"FOTO SALVA EM %LOCALAPPDATA%/CRONOPOL/FOTOS"):"SETAS  ERA     ENTER  TIRAR FOTO     ESC  VOLTAR",240,253,white,1,1);
    }
}
}
#endif
