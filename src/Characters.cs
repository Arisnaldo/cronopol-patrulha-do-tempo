using System;
namespace Cronopol {
public partial class Game {
    void Citizen(int x,int y,int k,int z,double t){
       Action<int,int,int,int,int> a=(u,v,w,h,c)=>R(x+u*z,y+v*z,w*z,h*z,c);
       int skin=k==3||k==2?0xcb774f:k==4?0xb86942:0xffbb80;
       int hair=k==1?0x5d3441:k==6?0x5b2362:dark;
       int suit=k==1?white:k==2?0x33b895:k==3?gold:k==4?0x875867:k==5?ice:k==6?0xcd507c:violet;
       int trim=Mix(suit,navy,135);
       if(k==7){Tic(x,y-19*z,z+1,t);return;}
       for(int i=-1;i<=1;i+=2){a(i*3-3,-12,5,12,ink);a(i*3-2,-11,3,8,trim);a(i*3-2,-3,5,2,blue);}
       a(-8,-22,17,14,ink);a(-7,-21,15,11,suit);a(-7,-13,15,3,trim);
       a(-5,-22,10,2,white);a(-2,-21,4,4,red);a(-9,-19,3,8,ink);a(-8,-18,2,5,trim);
       a(7,-18,3,7,ink);a(7,-15,2,3,skin);
       a(-7,-34,15,13,ink);a(-6,-33,13,11,skin);a(-6,-31,4,10,hair);a(-2,-24,8,2,0x994638);
       a(-3,-28,2,3,skin);a(6,-28,3,3,skin);a(1,-29,5,1,hair);a(3,-28,2,2,t%120<5?skin:ink);
       if(k==1){
          a(-10,-34,22,2,ink);a(-6,-39,13,6,ink);a(-9,-34,20,1,white);a(-5,-38,11,3,white);
          a(0,-25,8,2,hair);a(0,-18,1,8,ink);a(1,-20,2,4,red);a(-4,-17,3,2,teal);
       }else if(k==2){
          a(-8,-35,13,5,hair);a(-9,-31,5,15,hair);a(-6,-34,13,2,orange);a(-3,-34,3,2,gold);
          a(-4,-25,2,3,gold);a(-5,-16,11,2,gold);a(2,-12,4,3,red);a(2,-25,5,1,red);
          a(11,-27,2,26,ink);a(11,-29,2,8,gold);a(10,-30,4,3,mint);
       }else if(k==3){
          a(-8,-36,14,5,ink);a(-8,-33,16,2,gold);a(-7,-30,4,12,navy);
          for(int j=0;j<4;j++)a(-7,-31+j*3,4,1,teal);a(3,-23,3,6,navy);
          a(-6,-17,12,4,white);a(-5,-16,11,1,teal);a(-8,-10,16,4,white);
       }else if(k==4){
          a(-10,-33,5,16,0x6c4147);a(-6,-37,12,4,white);a(-10,-34,6,4,ice);a(-7,-32,2,9,white);
          a(-9,-22,18,4,ice);a(-6,-18,9,2,0xc97b54);a(0,-12,4,3,gold);a(3,-33,6,3,hair);
       }else if(k==5){
          Disk(x,y-28*z,z*11,ink);Disk(x,y-28*z,z*10,white);Disk(x+2*z,y-28*z,z*8,navy);Disk(x+3*z,y-28*z,z*6,0xbf6832);
          a(-1,-32,6,2,gold);a(4,-31,4,3,white);a(-10,-22,4,12,steel);a(-5,-17,9,6,navy);a(-4,-16,3,2,red);a(0,-16,3,2,mint);a(1,-20,7,2,red);
       }else{
          a(-9,-35,14,6,hair);a(-8,-37,12,3,hair);a(-12,-34,5,6,hair);a(-13,-31,5,11,hair);
          a(-4,-28,12,2,mint);a(-6,-20,11,2,mint);a(-2,-29,4,1,white);
          if(k==6){Ring(x,y-z*26,z*15,mint);for(int i=0;i<6;i++)a(-10,-33+i*5,21,1,teal);}
       }
    }
    void Beast(int x,int y,int d,double t,bool frost,bool warn,bool hit){
       int c=hit?white:warn?red:frost?0x7899c7:0xea9245;
       int shadow=Mix(c,navy,115),light=frost?0xcefbff:gold;
       Action<int,int,int,int,int> a=(u,v,w,h,q)=>R(x+(d>0?u:-u-w),y+v,w,h,q);
       int bob=SN(t*.11,2);y+=bob;
       if(frost){
          Disk(x-6*d,y-28,26,ink);Disk(x-6*d,y-28,23,shadow);a(-33,-39,47,26,ink);a(-31,-37,42,22,c);
          for(int i=0;i<5;i++){a(-32+8*i,-34,7,13,shadow);a(-32+8*i,-33,7,3,light);a(-31+8*i,-28,2,2,ice);}
          for(int i=-2;i<=1;i++){int u=i*13;int b=SN(t*.12+i,2);a(u-4,-19,11,18-b-bob,ink);a(u-2,-17,7,12-b,shadow);a(u-2,-8-b,7,4,light);}
          Disk(x+15*d,y-32,19,ink);Disk(x+15*d,y-32,17,c);Disk(x+10*d,y-31,12,navy);Disk(x+10*d,y-31,9,shadow);Ring(x+10*d,y-31,7,mint);
          a(20,-40,14,17,ink);a(21,-39,12,7,c);a(23,-31,8,3,red);a(30,-30,8,23,ink);a(31,-25,5,17,steel);a(31,-12,11,5,ice);
          for(int i=0;i<12;i++){a(17+i*2,-15-i*i/8,4,5,ink);a(17+i*2,-14-i*i/8,4,3,white);}
          Stamp(x-14*d,y-66,d,1,face);a(-10,-54,15,4,mint);a(-11,-58,15,2,blue);
          a(-15,-50,26,5,navy);a(-15,-50,26,2,ice);
       }else{
          for(int i=0;i<16;i++){int y0=-18-SN(t*.09+i*.16,6)-(i*i/10);a(-22-2*i,y0,5,6,ink);a(-22-2*i,y0+1,5,3,i%4<2?c:shadow);}
          for(int i=-2;i<2;i++){int u=13*i+SN(t*.12+i*2,4),f=SN(t*.15+i,2);
             a(u,-18,10,16-f-bob,ink);a(u+2,-16,6,11-f,shadow);a(u,-6-f,13,5,ink);a(u+3,-5-f,9,2,light);}
          a(-27,-31,50,20,ink);a(-25,-29,46,16,c);a(-23,-17,42,4,shadow);a(-19,-12,34,3,white);
          for(int i=0;i<10;i++){int b=Rand(i,36)-23;a(b,-28+Rand(i*31,9),4,3,navy);}
          a(10,-42,24,25,ink);a(11,-40,21,20,c);a(8,-45,8,9,ink);a(26,-45,8,8,ink);a(10,-43,4,5,red);a(28,-43,4,5,red);
          a(13,-34,22,7,ink);a(17,-33,6,3,mint);a(28,-33,5,3,mint);a(18,-27,19,6,white);a(27,-28,7,4,ink);
          a(20,-21,3,6,white);a(32,-21,3,6,white);Disk(x-8*d,y-27,9,ink);Ring(x-8*d,y-27,7,teal);Star(x-8*d,y-27,4,mint);
       }
    }
    void Commissioner(int x,int y,int d,double t,bool warn,bool hit){
       int c=hit?white:warn?gold:0xef496a,bob=SN(t*.06,2);
       Action<int,int,int,int,int> a=(u,v,w,h,q)=>R(x+(d>0?u:-u-w),y+v,w,h,q);
       for(int j=0;j<2;j++){int u=j==0?-12:4;a(u,-23,9,23,ink);a(u+2,-17,5,13,blue);a(u+2,-8,5,2,c);a(u,-4,12,4,ink);}
       y+=bob;
       Poly(ink,x-11*d,y-38,x-34*d,y-6,x+8*d,y-11);Poly(0x911f4f,x-11*d,y-35,x-31*d,y-7,x+4*d,y-14);
       a(-13,-40,26,24,ink);a(-11,-38,22,20,navy);a(-10,-36,16,3,c);a(-10,-23,22,4,blue);
       a(-13,-55,25,18,ink);a(-10,-51,21,13,0xe6a571);a(-12,-55,10,17,0x683353);a(-17,-53,7,19,0x83375d);
       a(-7,-47,19,3,c);a(5,-47,5,1,white);a(5,-41,6,1,0xab3953);
       a(-14,-61,26,8,ink);a(-12,-60,22,4,blue);a(-13,-55,29,3,c);a(-8,-53,26,3,ink);
       Disk(x+2*d,y-57,3,gold);Disk(x+2*d,y-57,1,red);
       a(-17,-39,10,23,ink);a(-16,-38,9,6,c);a(-15,-26,7,5,steel);a(7,-35,23,10,ink);a(14,-33,18,6,steel);a(26,-33,6,5,red);
       Disk(x,y-27,6,ink);Ring(x,y-27,5,gold);Star(x,y-27,3,c);
       for(int i=0;i<3;i++){int u=x+SN(t*.036+i*2.094,39),v=y-31+CS(t*.036+i*2.094,24);Disk(u,v,5,ink);Ring(u,v,4,c);Dot(u,v,white);}
    }
}
}
