using System;
namespace Cronopol {
public partial class Game:Pixels {
    const int dark=0x10152e,blue=0x2f4666,steel=0x6386ae,pale=0xe6f8ff,teal=0x168c9e,orange=0xe76a39;
    int[] pal={ink,navy,blue,steel,0xa3d1ef,pale,white,0xffbd83,0xbc604a,red,0xaa2848,0x681d43,gold,mint,teal,0x007592};
    // Sprite coordinates are in source pixels. 0 is transparent.
    void Stamp(int x,int y,int dir,int z,string[] rows,int shade=-1){
        for(int j=0;j<rows.Length;j++){string row=rows[j];for(int i=0;i<row.Length;i++){
          int index="0123456789ABCDEFG".IndexOf(row[i])-1;
          if(index>=0)R(x+(dir>0?i:-i-1)*z,y+j*z,z,z,shade<0?pal[index]:shade);}}
    }
    static string[] face={
      "000100000010001000000",
      "000161100161116100010",
      "001156611565565611610",
      "016455665566665566510",
      "001655566666666665510",
      "011555466566556665100",
      "145544554188888811110",
      "014554418888881111110",
      "00134441881111EE6EE1",
      "0014528111EE6EEEEE51",
      "0001458751EE6EE111881",
      "000013448811111878881",
      "000001345587766655110",
      "0000011545551888110",
      "0000000134556555100",
      "0000000011345511000"};
    static string[] coat={
      "00111111111111100",
      "015661BAAAAAB1100",
      "0165561BBBC156100",
      "00146561DD1566100",
      "01445651121551100",
      "015345561154D5110",
      "01433155111555110",
      "01541144414434100",
      "014211111DD11100",
      "013345522DD25100",
      "0145514441224510",
      "0155145512125510",
      "0141455111214510",
      "0314511000011351",
      "1141100000000111"};
    static string[] gun={
       "0000000000011100000","00000111111EE111100","0111113455555666110","1566513DD12EEE5EE10",
       "1455512221111111100","0134111111000000000","0011012210000000000","0000001100000000000"};
    void Hero(int x,int y,int d,double t,int z,int pose,int stride,int shade=-1){
        int bob=pose==4?3:pose==5?6:stride!=0?SN(t*.33,1):SN(t*.07,1);
        int dy=y+bob*z;
        for(int side=-1;side<=1;side+=2){
           int foot=x+(side*(3+(stride==0?0:SN(t*.34,4)))+(pose==2?-side*3:0))*z*d;
           int by=y-(pose==2?(side>0?5:1):stride!=0?Max(0,SN(t*.34+side*1.57,3)):0)*z;
           R(foot-3*z,dy-11*z,6*z,by-dy+10*z,shade>=0?shade:ink);
           R(foot-2*z,dy-10*z,3*z,by-dy+8*z,shade>=0?shade:blue);
           R(foot-3*z+(d>0?0:-2*z),by-3*z,8*z,3*z,shade>=0?shade:ink);
           R(foot-z,by-3*z,3*z,z,shade>=0?shade:steel);
        }
        int drift=stride!=0?10:pose==2?7:0;
        for(int i=0;i<20+drift;i++){
           int cx=x-(i+5)*d*z,cy=dy+(-22+SN(t*.12-i*.24,2+i*.1)+i/6)*z;
           int h=(i>16+drift?3:5);
           R(cx,cy-z,z,(h+2)*z,shade>=0?shade:ink);
           R(cx,cy,z,h*z,shade>=0?shade:0xb72b47);
           R(cx,cy,z,(i%11==7?3:2)*z,shade>=0?shade:i%11==7?gold:red);
        }
        if(stride!=0||pose==2){
          for(int i=1;i<12;i++){int u=x-(6+i)*z*d,v=dy+(-14+SN(i*.2+t*.12,1)+i/3)*z;R(u,v,z,(8-i/2)*z,shade>=0?shade:ink);R(u,v+z,z,(6-i/2)*z,shade>=0?shade:i>8?steel:0x9cc7df);}
        }
        Stamp(x-9*z*d,dy-21*z,d,z,coat,shade);
        Stamp(x-11*z*d,dy-36*z,d,z,face,shade);
        int hand=dy-(pose==1?21:pose==3?27:pose==6?25:pose==0&&t%210>164?19:16)*z;
        Stamp(x-1*z*d,hand,d,z,gun,shade);
        if(pose==0&&stride==0&&t%210>164&&shade<0){Disk(x+7*d*z,hand+2*z,3*z,ink);Ring(x+7*d*z,hand+2*z,2*z,gold);R(x+7*d*z,hand,z,3*z,white);}
        if(pose==3&&shade<0){Line(x+9*d*z,dy-23*z,x+18*d*z,dy-32*z,ice);Star(x+18*d*z,dy-32*z,4*z,mint);}
        if(shade<0){
          R(x-7*d*z,dy-22*z,13*z*(d==1?1:0),2*z,red);
          R(x-6*z,dy-22*z,12*z,2*z,red);R(x-4*z,dy-20*z,8*z,z,0xb72b47);
          Disk(x-6*d*z,dy-14*z,3*z,ink);Disk(x-6*d*z,dy-14*z,2*z,gold);Disk(x-6*d*z,dy-14*z,z,blue);
          if(pose==1){Star(x+d*19*z,hand+3*z,4*z,mint);Halo(x+d*19*z,hand+3*z,10*z,mint);}
          if(pose==5)Star(x+2*z,y-39*z,3*z,red);
        }
    }
    void Tic(int x,int y,int z,double t){
        y+=SN(t*.09,2);Halo(x,y,z*13,mint);
        Ring(x,y-7*z,2*z,ink);R(x-z,y-8*z,3*z,3*z,gold);
        Disk(x,y,z*7,ink);Disk(x,y,z*6,orange);Disk(x,y-z,z*5,gold);Disk(x,y,z*4,navy);
        for(int i=-1;i<=1;i+=2)R(x+i*2*z,y-z,z,t%128<5?1:3*z,mint);
        R(x-4*z,y-5*z,4*z,z,white);Dot(x+2*z,y+5*z,gold);
    }
    void Van(int x,int y,int z,double t){
        Action<int,int,int,int,int> a=(u,v,w,h,c)=>R(x+u*z,y+v*z,w*z,h*z,c);
        for(int i=0;i<2;i++){int cx=x+(-25+50*i)*z;Disk(cx,y-6*z,8*z,ink);Disk(cx,y-6*z,5*z,blue);Disk(cx,y-6*z,3*z,ice);Disk(cx,y-6*z,z,teal);}
        a(-38,-35,70,29,ink);a(-36,-39,62,4,ink);a(-35,-38,61,4,white);a(-37,-34,68,18,white);
        for(int i=-1;i<=7;i++)a(27+i,-36+i*2,4,16,ink);
        a(29,-30,3,14,white);a(31,-26,3,9,white);a(33,-22,4,7,white);
        a(-37,-21,73,12,teal);a(-37,-21,73,3,mint);a(-37,-10,74,2,0x225073);
        for(int i=0;i<4;i++){int u=-34+i*15;a(u,-34,13,11,blue);a(u,-33,12,7,navy);a(u,-33,4,8,0x3d7292);a(u,-33,2,6,0x6aa8b8);}
        a(26,-33,2,10,blue);a(28,-30,2,7,navy);a(30,-27,2,4,navy);
        a(10,-23,1,13,blue);a(13,-19,4,1,navy);a(33,-19,5,4,gold);a(-38,-20,3,6,red);
        a(-40,-11,11,3,ice);a(31,-11,9,3,ice);a(-23,-42,38,4,blue);a(-20,-44,20,4,navy);
        for(int i=0;i<5;i++)a(-19+i*4,-43,2,3,(i+(int)t/8)%5==0?white:mint);
        a(8,-45,5,3,red);a(9,-46,3,2,white);
        Disk(x-9*z,y-16*z,7*z,white);Disk(x-9*z,y-16*z,6*z,navy);Ring(x-9*z,y-16*z,4*z,mint);
        a(-9,-20,1,5,white);a(-9,-16,4,1,white);Halo(x+37*z,y-18*z,11*z,gold);
    }
    void Foe(int x,int y,int k,int d,double t,int phase,bool warn,bool hit){
        int c=hit?white:warn?gold:k==0?0x739be0:k==1?0xae83ee:k==2?0xfb775e:k==3?gold:k==4?0x53d8ad:k==5?ice:k==6?0xe65998:k==7?0x92a4ba:k==8?0x48eee8:red;
        int lo=Mix(c,navy,140),hi=Mix(c,white,120),eye=warn?white:0xff374d;
        if(k==22||k==24){Beast(x,y,d,t,k==24,warn,hit);}
        else if(k==26)Commissioner(x,y,d,t,warn,hit);
        else if(k==1){
           for(int h=-1;h<=1;h+=2){int a=x+h*12;R(a-4,y-14,9,8,ink);R(a-3,y-13,7,4,c);R(a-7,y-16,15,2,ink);R(a-3+SN(t,4),y-17,7,1,ice);R(a-1,y-6,3,2+SN(t*.5,1),gold);}
           Disk(x,y-9,10,ink);Disk(x,y-10,8,lo);R(x-6,y-16,12,3,hi);Disk(x,y-9,6,navy);Disk(x+d*2,y-9,3,eye);R(x+d*2,y-10,2,2,white);
        }else if(k==2){
           int n=k==2?1:2;
           for(int h=-3;h<=3;h++)if(h!=0){
             int ax=x+h*5*n,ay=y-10*n+SN(t*.18+h*2,2*n),foot=ax+Math.Sign(h)*n*3;
             R(ax-2*n,ay,4*n,y-ay,ink);R(ax-n,ay,n*2,y-ay-2,c);R(foot-2*n,y-3*n,n*4,3*n,ink);
           }
           Disk(x,y-n*10,9*n,ink);Disk(x,y-11*n,7*n,lo);R(x-5*n,y-17*n,10*n,n*3,hi);
           int head=x+d*n*7;R(head-7*n,y-14*n,14*n,10*n,ink);R(head-6*n,y-13*n,12*n,3*n,c);
           R(head-4*n,y-10*n,9*n,2*n,eye);
           R(head+d*4,y-7,3,4,white);
        }else if(k>=20){
           int world=k-20;c=hit?white:warn?red:new int[]{steel,0xe49a4e,gold,0xf7bb53,ice,0xc4d5ed,0xf95e85,0xb58bff}[world];
           lo=Mix(c,navy,150);int a=SN(t*.08,2);
           for(int h=-1;h<=1;h+=2){int b=x+10*h;
             R(b-7,y-20,14,20,ink);R(b-5,y-18,10,14,lo);R(b-5,y-14,10,3,c);R(b-8,y-6,16,6,ink);R(b-7,y-5,14,2,c);}
           y+=a;R(x-17,y-43,34,30,ink);R(x-15,y-40,30,22,lo);R(x-14,y-41,28,7,c);
           for(int h=-1;h<=1;h+=2){
             int b=x+h*21,q=y-29+SN(t*.09+h*2,4);Disk(b,q,11,ink);Disk(b,q,9,lo);R(b-6,q-7,13,5,c);R(b-5,q-7,8,2,white);
             R(b-7,q+3,15,14,ink);R(b-6,q+5,13,8,c);R(b-4,q+7,9,3,navy);R(b-3,q+8,7,1,eye);
           }
           Disk(x,y-29,10,ink);Disk(x,y-29,8,c);Disk(x,y-29,6,navy);Ring(x,y-29,4,phase>1?red:gold);Line(x,y-29,x+SN(t*.08,5),y-29+CS(t*.08,5),white);
           if(world>=6){Stamp(x-11*d,y-54,d,1,face);R(x-9,y-46,19,2,red);R(x-10,y-40,20,3,c);if(world==6){R(x-9,y-56,18,6,ink);R(x-11,y-51,24,2,c);Disk(x,y-53,2,gold);}}
           else{
             R(x-11,y-55,22,17,ink);R(x-9,y-54,18,6,c);R(x-8,y-46,17,3,eye);R(x-4,y-41,8,3,steel);
             if(world==1){R(x-11,y-69,22,16,ink);R(x-8,y-67,15,10,blue);R(x-10,y-59,20,4,red);R(x-16,y-55,32,3,ink);Disk(x+5,y-57,4,gold);Disk(x+5,y-57,2,navy);
               for(int h=-1;h<=1;h+=2){R(x+h*7-6,y-43,13,3,white);R(x+h*13-2,y-46,4,4,white);}}
             else if(world==3){for(int i=0;i<8;i++){R(x-9-i,y-57+3*i,4,3,i%2==0?gold:teal);R(x+6+i,y-57+3*i,4,3,i%2==0?gold:teal);}Disk(x,y-55,5,gold);Disk(x,y-55,3,mint);}
             else{Ring(x,y-48,13,ice);R(x-15,y-49,4,8,c);R(x+11,y-49,4,8,c);R(x+12,y-63,1,16,c);Disk(x+12,y-63,2,red);}
           }
        }else{
           for(int h=-1;h<=1;h+=2){int v=x+5*h+SN(t*.19,2)*h;R(v-3,y-10,7,10,ink);R(v-2,y-9,4,6,lo);R(v-3,y-4,6,2,c);}
           R(x-9,y-20,18,14,ink);R(x-7,y-18,14,10,lo);R(x-5,y-13,10,2,c);
           R(x-11,y-27,22,15,ink);R(x-9,y-26,18,5,c);R(x-8,y-26,10,2,hi);
           R(x-7+d*3,y-20,14,4,navy);R(x-5+d*4,y-19,10,2,eye);R(x+d*6,y-20,2,3,white);
           R(x+d*11-5,y-14,12,7,ink);R(x+d*11-4,y-13,10,3,c);R(x+d*16-1,y-12,3,3,eye);
           if(k==0){R(x-6,y-32,2,6,ink);R(x-7,y-33,4,3,red);}
           if(k==3||k==4){R(x-13,y-28,26,3,ink);R(x-8,y-32,16,5,c);R(x-6,y-31,12,2,red);R(x-8,y-15,16,2,red);}
           if(k==5||k==8){Ring(x,y-19,14,mint);R(x-4,y-13,8,3,mint);}
           if(k==6||k==9){Poly(lo,x-d*6,y-25,x-d*17,y-3,x-d*4,y-10);R(x-10,y-29,20,3,ink);R(x-7,y-31,14,4,c);}
           if(k==7){R(x-14,y-23,9,19,ink);R(x-13,y-21,7,15,c);R(x-9,y-31,19,5,ink);R(x-8,y-30,17,3,steel);}
        }
        if(warn){int h=k>=20?80:43;Disk(x,y-h,6,red);Text("!",x,y-h-3,white,1,1);}
    }
}
}
