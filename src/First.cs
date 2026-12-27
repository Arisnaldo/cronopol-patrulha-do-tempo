#if FIRST
using System;
namespace Cronopol {
public partial class Level {void BuildEra(){throw new Exception();}}
public partial class Game {
    int cp;
    void BeginTrial(int id,bool day){trial=true;daily=day;cp=checkpoint;Start(id,false);}
    void EndTrial(){trial=false;daily=false;checkpoint=cp;Save();}
    void EraIntro(int k,Action p){p();}
    void Natural(int k,int cam,double t,int f,int m,int n,int l){}
    void SceneryExtra(int c){}
    void EraStep(double dt){}
    void DrawEraThing(Thing o,int x,int y){}
    int BossGatePosition(){return 1560;}
    void ExtraMenus(){if(Back||Ok)Go(Screen.Hub);}
    void ExtraDraw(){Text("PRÉVIA   /   ENTER  VOLTAR",240,130,white,1,1);}
}
}
#endif
