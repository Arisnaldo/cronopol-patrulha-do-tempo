using System;
namespace Cronopol {
public partial class Game {
    static int[,] colors={
      {0x191537,0x484492,0xe47ea6,0x665590,0x373463,0x202846,0x416082,0x59eedc},
      {0x44437e,0xf38279,0xffd387,0xc37478,0x854b68,0x342b54,0x75495e,0xffbd73},
      {0x16435e,0x57c3a4,0xfbe28d,0x4f9f84,0x266864,0x123744,0x39665a,0x94e356},
      {0x6c4678,0xff9956,0xffdf94,0xcc7053,0xa04a4a,0x523045,0x93504a,0xffc36b},
      {0x233564,0x50a0bb,0xe8eff1,0x73adc6,0x47709f,0x273c67,0x486298,0x9eeeed},
      {0x040a1e,0x111532,0x465081,0x64688d,0x434b79,0x232944,0x55567e,0xc1d6f3},
      {0x230d41,0xb02e80,0xff9b71,0x963363,0x592466,0x29193f,0x5a3265,0xf85992},
      {0x110e33,0x5d3497,0xfd667f,0x803b87,0x493078,0x201944,0x594588,0xc49aff}};
    void Cloud(int x,int y,int w,int c,int cc,int id){
       for(int i=0;i<8;i++){int a=Rand(id+i*41,w),r=Rand(id-i,w/8+2)+2;Disk(x+a,y-r/2,r,c);}
       R(x-3,y,w+8,4,c);R(x-w/4,y+4,w*5/4,2,cc);R(x+w/2,y+8,w/2,1,cc);
    }
    void Tower(int x,int y,int h,int c){
       R(x-1,y-h-10,3,15,c);R(x-4,y-h+4,9,4,c);Dot(x,y-h-11,white);
       for(int k=0;k<h;k++){
         double v=k/(double)h;int d=(int)(v*v*v*h*.26+2),w=2+k/23;
         R(x-d,y-h+k,w,1,c);R(x+d-w+1,y-h+k,w,1,c);
         if(k%9==0&&k<h*.79){
           int next=(int)(Math.Pow((k+9.0)/h,3)*h*.26)+2;
           R(x-d,y-h+k,d*2,1,c);
           Line(x-d,y-h+k,x+next,y-h+k+9,c);Line(x+d,y-h+k,x-next,y-h+k+9,c);}
         if(k>h*.77&&k<h*.85){int q=(int)(d*Math.Sqrt((k-h*.77)/(.08*h)));R(x-d,y-h+k,d-q,1,c);R(x+q,y-h+k,d-q,1,c);}
         if(k==(int)(h*.77)||k==(int)(h*.58)){R(x-d-5,y-h+k-2,2*d+11,5,c);R(x-d-5,y-h+k-3,2*d+11,1,0xffc582);}
         if(k%12==0){Dot(x-d,y-h+k,gold);Dot(x+d,y-h+k,gold);}
       }
    }
    void Blimp(int x,int y,int n,int c){
       R(x-29*n,y-6*n,7*n,13*n,c);R(x-26*n,y-3*n,47*n,7*n,c);
       for(int i=-8;i<=8;i++){int w=(int)(Math.Sqrt(80-i*i)*2.75);R(x-w*n,y+i*n,(w*2)*n,n,i<-5?0xffdf9d:i<-2?0xf6aa73:i>4?c:0xd77965);}
       for(int i=-2;i<=2;i++)R(x+i*n*9,y-6*n,n,13*n,c);
       R(x-8*n,y+8*n,n*14,n*5,c);for(int i=-2;i<2;i++)R(x+i*3*n,y+10*n,n*2,n,gold);
       R(x-25*n,y,50*n,n,c);R(x-26*n,y+10*n,7*n,n,c);
    }
    void Plane(int x,int y){
       int c=0xffecbd;
       for(int i=0;i<3;i++){int a=x-26+6*i,b=y-8-i*2;R(a,b,24,2,c);R(a,b+11,24,2,c);
         for(int j=0;j<4;j++){R(a+j*8,b,1,12,0x83526c);Line(a+j*8,b,a+j*8+8,b+11,0xd49365);}}
       Line(x,y,x+36,y+4,navy);Line(x,y+7,x+36,y+4,navy);R(x+29,y-2,14,2,c);R(x+29,y+7,14,2,c);R(x+29,y-2,2,10,c);R(x+42,y-2,2,10,c);
       R(x-6,y-1,3,7,navy);Disk(x-5,y-2,2,ink);R(x-32,y-4,2,15,0xffcd88);
       Disk(x-10,y+10,2,navy);Disk(x-2,y+10,2,navy);
    }
    void Building(int x,int b,int w,int k,int seed,int depth){
       int c=colors[k,3+depth],lit=Mix(c,colors[k,2],46),sh=Mix(c,ink,48),accent=colors[k,7];
       R(x,b,w,242,c);R(x+w-6,b,6,242,sh);R(x,b,2,242,lit);
       if(k==1){
         int roof=depth==2?13:8;
         Poly(sh,x-2,b,x+4,b-roof,x+w-5,b-roof,x+w+2,b);
         R(x+4,b-roof-1,w-8,2,lit);R(x+6,b-roof-6,4,8,c);R(x+5,b-roof-7,6,2,sh);
         R(x+w-9,b-roof-5,3,6,c);R(x-1,b,w+2,2,lit);
         for(int u=x+5;u<x+w-6;u+=11){R(u,b-7,6,6,c);R(u+1,b-6,4,4,lit);Line(u-1,b-7,u+3,b-10,lit);Line(u+3,b-10,u+7,b-7,lit);}
       }else{
         R(x+4,b-6,w-10,6,c);R(x+w/2,b-19,1,20,c);Dot(x+w/2,b-19,red);
         if(depth>0){R(x+2,b+3,w-8,1,accent);R(x+w-5,b+4,1,24,accent);}
       }
       int step=7+depth*3;
       for(int i=0;b+6+i*step<227;i++){
         int yy=b+6+i*step;
         for(int u=3;u<w-6;u+=step-2){
           int a=Rand(seed*571+i*422+u*997,11);
           int light=a<4?lit:a<8?sh:Mix(c,accent,depth*60+60);
           R(x+u,yy,step-5,step-4,sh);R(x+u+1,yy+1,step-7+1,step-6,light);
           if(depth==2){R(x+u+3,yy,1,step-4,c);R(x+u-1,yy+step-4,step-3,1,lit);}
         }
         if(k==1)R(x,yy+step-3,w,1,sh);
       }
    }
    void Backdrop(int k,int cam,double tm){
       ox=oy=0;int top=colors[k,0],sky=colors[k,1],haze=colors[k,2],far=colors[k,3],mid=colors[k,4],near=colors[k,5],light=colors[k,7];
       double cyc=(1-Math.Cos(tm*.00072))*.5;int night=(int)(cyc*156);
       for(int i=0;i<H;i+=2)R(0,i,W,2,i<104?Mix(top,sky,i*255/104):Mix(sky,haze,Clamp((i-104)*4,0,256)));
       for(int i=0;i<84;i++){
         int x=Mod(Rand(i+1,W)-cam/19,W),y=Rand(i+121,k==5?155:84);
         if((i+(int)tm/15)%17==2)Star(x,y,1,white);else Dot(x,y,Mix(sky,white,100));}
       int sun=Mod(350-cam/15,580),sy=83+(int)(cyc*54);
       if(k==5){
          Halo(sun,80,75,0x4aaaff,95);Disk(sun,80,38,0x4487c4);Disk(sun+4,79,34,0x415994);
          for(int i=0;i<32;i++){int yy=Rand(i+19,55)-28;int xx=Rand(i+17,44)-22;R(sun+xx-4,80+yy,8,3,i%3==0?0x65ccb8:ice);}
          Disk(sun+14,84,31,0x1a2344);Ring(sun,80,38,ice);
       }else{
          Halo(sun,sy,92,0xffbf79,128);Disk(sun,sy,28,k==0||k==4?0xf7dbeb:0xffefb0);
          if(k==6)for(int i=0;i<6;i++)R(sun-28,sy+3+i*5,57,1+i/3,sky);
          for(int i=0;i<7;i++){int x=Mod(i*108-cam/12+(int)tm/15,700)-110,y=44+Rand(i+4,83);
            int c=Mix(sky,haze,Clamp((y-45)*2,0,255));Cloud(x,y,43+Rand(i,40),Mix(c,top,48),Mix(c,white,65),i*4);}
       }
       if(k==1){Tower(Mod(304-cam/6,573)-10,156,124,0x794764);Blimp(Mod(95-cam/5+(int)tm/12,610)-33,74,1,0x764563);}
       if(k==0||k==6||k==7){
          int b=Mod(377-cam/6,540)-55;
          R(b-32,85,65,107,far);R(b-30,71,61,22,far);R(b-23,56,46,35,far);
          R(b-2,20,4,80,far);R(b-8,43,16,27,far);R(b-28,86,56,90,mid);
          Disk(b,94,41,far);Disk(b,94,37,mid);Dial(b,94,34,light,tm*.007);R(b-19,132,3,66,light);R(b+16,132,3,66,light);
          if(k==6)for(int i=0;i<3;i++){int cx=Mod(i*222-cam/5,640)-47;Ring(cx,160,57,light);Ring(cx,160,54,mid);}
       }
       if(k==1||k==0||k>=6){
          for(int layer=0;layer<3;layer++){
            int w=26+layer*17,s=cam*(2+layer*2)/10;for(int j=-1;j<W/w+2;j++){int i=j+s/w,u=j*w-Mod(s,w),b=121+layer*26+Rand(i*41+layer*143,34);
              Building(u,b,w-1,k,i+layer*100,layer);}
          }
          if(k==1){
            int car=Mod((int)(tm*.58)-cam*7/10+76,817)-85;
            R(0,190,480,2,near);R(0,159,W,1,mid);
            R(car,167,66,22,0x9f4355);R(car-2,166,70,3,near);R(car,181,66,2,gold);
            Line(car+27,166,car+37,159,mid);Line(car+32,166,car+42,159,mid);
            for(int i=0;i<8;i++){R(car+i*8+2,170,6,9,0xffb65f);R(car+i*8+2,170,6,2,0xab685c);}
            Disk(car+12,188,3,near);Disk(car+54,188,3,near);
            if(integrity>=60&&cam>290&&cam<2020)Plane(Mod(52+(int)(tm*.35)-cam/3,800)-55,102+SN(tm*.008,7));
          }else for(int i=0;i<8;i++){int x=Mod((int)(tm*(1+i%3)*.6)+i*87-cam/2,600)-28,y=79+Rand(i*4,64);
             R(x,y,16,3,near);R(x+5,y-2,8,2,near);R(x-6,y+1,9,1,light);}
       }else Natural(k,cam,tm,far,mid,near,light);
       if(k!=5&&night>0)Tint(0,0,W,H,0x0a1333,night);
       if(k==0||k==1||k==6){
         int u=cam*4/5;for(int i=-1;i<5;i++){
           int x=i*151-Mod(u,151),c=Mix(near,ink,90);
           R(x,132,3,83,c);R(x-4,136,12,2,c);
           for(int j=0;j<15;j++){Line(x+10*j,132+j*(15-j)/4,x+10*j+10,132+(j+1)*(14-j)/4,c);}
           if(k!=1){R(x-16,142,34,18,c);Box(x-14,144,30,14,light);Text(k==0?"DTZ":"2347",x+1,148,light,1,1);}
           else{R(x-4,122,11,11,c);R(x-2,123,7,8,gold);R(x,119,3,5,c);Halo(x+1,127,18,gold);}
         }
       }
       if(integrity<65)for(int i=0;i<10;i++){int x=Mod(i*79-cam/4,510),y=27+Rand(i,133);Line(x,y,x+6,y+8,red);Line(x+6,y+8,x-1,y+23,red);Star(x,y,2,white);}
    }
    void Ground(int k,int x,int y,int w,bool baseTile,bool broken,bool moving){
       if(x>W||x+w<0)return;
       int c=colors[k,6],l=colors[k,7],n=colors[k,5],h=baseTile?H-y:13;
       if(broken){for(int i=0;i<w;i+=8)R(x+i,y,4,1,mint);return;}
       if(moving)l=mint;
       if(baseTile&&(k==0||k==1||k>=6)){
          for(int u=Max(0,(-x)/8*8);u<w&&x+u<W;u+=8){
             R(x+u,y-13,1,13,n);R(x+u,y-13,8,2,n);R(x+u,y-7,8,1,n);
             if(u%32==0){R(x+u-1,y-18,3,18,n);R(x+u-1,y-18,3,2,c);}}
       }
       R(x,y,w,h,ink);R(x+1,y+1,w-2,8,c);R(x,y,w,2,l);R(x+2,y+2,w-4,1,white);R(x+1,y+5,w-2,2,n);
       for(int i=0;i<w;i+=16){int u=x+i;if(u<-20||u>W)continue;R(u,y,1,9,n);R(u+3,y+4,2,1,l);R(u+9,y+7,5,1,n);
         if(baseTile){int off=Rand(i,4);R(u+1,y+12,14,13,n);R(u+2,y+13,13,11,Mix(n,ink,100));R(u+1,y+28,14,30,n);R(u+off+2,y+32,6,8,ink);R(u+off+2,y+34,6,1,c);
           if(k==2||k==4)Poly(c,u,y+2,u+10,y+2,u+3,y+12+Rand(i,21));}
       }
       if(!baseTile){R(x+4,y+10,w-8,2,n);R(x+8,y+13,w-16,2,ink);if(moving)R(x+9,y+12,w-18,1,mint);}
    }
}
}
