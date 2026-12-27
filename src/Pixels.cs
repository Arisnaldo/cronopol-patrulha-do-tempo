using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Collections.Generic;

namespace Cronopol {
public class Pixels {
    public const int W=480,H=270, ink=0x0a1025, navy=0x182142, white=0xfff6d9, mint=0x53f6de, gold=0xffc159, red=0xff515e, ice=0xb4d8ed, violet=0xb99aff, dim=0x597198;
    public int[] p=new int[W*H], scratch=new int[W*H];
    public int ox,oy;
    public static int Min(int a,int b){return a<b?a:b;}
    public static int Max(int a,int b){return a>b?a:b;}
    public static int Clamp(int a,int l,int h){return a<l?l:a>h?h:a;}
    public static int SN(double a,double r){return (int)Math.Round(Math.Sin(a)*r);}
    public static int CS(double a,double r){return (int)Math.Round(Math.Cos(a)*r);}
    public static int Mod(int a,int n){return (a%n+n)%n;}
    public static int Rand(int a,int max){unchecked{uint x=(uint)a+0x4f2383u;x^=x<<13;x*=0x93759365u;x^=x>>15;return (int)(x%(uint)max);}}
    public static int Mix(int a,int b,int t){
        unchecked{int u=256-t;return (((a&0xff00ff)*u+(b&0xff00ff)*t)>>8&0xff00ff)|(((a&65280)*u+(b&65280)*t)>>8&65280);}
    }
    public void Dot(int x,int y,int c){x+=ox;y+=oy;if((uint)x<W&&(uint)y<H)p[y*W+x]=c;}
    public void R(int x,int y,int w,int h,int c){
        x+=ox;y+=oy;int e=Min(W,x+w),f=Min(H,y+h);x=Max(0,x);if(e<=x)return;
        for(int j=Max(0,y);j<f;j++){int s=j*W;for(int i=s+x;i<s+e;i++)p[i]=c;}
    }
    public void Box(int x,int y,int w,int h,int c){R(x,y,w,1,c);R(x,y+h-1,w,1,c);R(x,y,1,h,c);R(x+w-1,y,1,h,c);}
    public void Tint(int x,int y,int w,int h,int c,int t){
        x+=ox;y+=oy;int e=Min(W,x+w),f=Min(H,y+h);x=Max(0,x);
        for(int j=Max(0,y);j<f;j++)for(int i=j*W+x;i<j*W+e;i++)p[i]=Mix(p[i],c,t);
    }
    public void Line(int x,int y,int u,int v,int c){
        int dx=Math.Abs(u-x),dy=-Math.Abs(v-y),sx=x<u?1:-1,sy=y<v?1:-1,e=dx+dy;
        for(;;){Dot(x,y,c);if(x==u&&y==v)break;int e2=e*2;if(e2>=dy){e+=dy;x+=sx;}if(e2<=dx){e+=dx;y+=sy;}}
    }
    public void Disk(int x,int y,int r,int c){
        for(int j=-r;j<=r;j++){int d=(int)Math.Sqrt(r*r-j*j);R(x-d,y+j,2*d+1,1,c);}
    }
    public void Halo(int x,int y,int r,int c,int a=86){
        x+=ox;y+=oy;if(x+r<0||x-r>=W||y+r<0||y-r>=H)return;
        int rr=r*r;
        for(int j=Max(0,y-r);j<=Min(H-1,y+r);j++){int dy=(j-y)*(j-y);
          for(int i=Max(0,x-r);i<=Min(W-1,x+r);i++){int d=rr-dy-(i-x)*(i-x);if(d>0){int k=j*W+i;p[k]=Mix(p[k],c,(d*d/rr)*a/rr);}}}
    }
    public void Ring(int x,int y,int r,int c){
        int i=0,j=r,k=1-r;while(i<=j){
          Dot(x+i,y+j,c);Dot(x+i,y-j,c);Dot(x-i,y+j,c);Dot(x-i,y-j,c);
          Dot(x+j,y+i,c);Dot(x+j,y-i,c);Dot(x-j,y+i,c);Dot(x-j,y-i,c);
          i++;if(k<0)k+=2*i+1;else{j--;k+=2*(i-j)+1;}}
    }
    public void Poly(int color,params int[] v){
        int y0=9999,y1=-9999;for(int i=1;i<v.Length;i+=2){y0=Min(v[i],y0);y1=Max(v[i],y1);}
        for(int y=Max(y0,-oy);y<=Min(y1,H-1-oy);y++){
          int left=9999,right=-9999;for(int i=0,j=v.Length-2;i<v.Length;j=i,i+=2){
            int a=v[i+1],b=v[j+1];if(a==b||(y<a&&y<b)||(y>a&&y>b))continue;
            int x=v[i]+(v[j]-v[i])*(y-a)/(b-a);left=Min(left,x);right=Max(right,x);}
          if(right>=left)R(left,y,right-left+1,1,color);}
    }
    public void Star(int x,int y,int s,int c){R(x-s,y,2*s+1,1,c);R(x,y-s,1,2*s+1,c);if(s>2)R(x-1,y-1,3,3,c);}
    public void Dial(int x,int y,int r,int c,double time){
        Ring(x,y,r,c);Ring(x,y,r-3,c);
        for(int i=0;i<60;i++){double a=i*Math.PI/30;int d=r-(i%5==0?10:5);Line(x+CS(a,d),y+SN(a,d),x+CS(a,r-3),y+SN(a,r-3),c);}
        Line(x,y,x+CS(time,r-9),y+SN(time,r-9),c);Line(x,y,x+CS(time/12-2,r/2),y+SN(time/12-2,r/2),c);Disk(x,y,2,c);
    }
    protected static readonly Dictionary<char,string> font=MakeFont();
    static Dictionary<char,string> MakeFont(){
        string data="A0E11111F111111 B1E11111E11111E C0F10101010100F D1E11111111111E E1F10101E10101F F1F10101E101010 G0F10101711110F H1111111F111111 I0E04040404040E J0702020202120C K11121418141211 L1010101010101F M111B1515111111 N11191515131111 O0E11111111110E P1E11111E101010 Q0E11111115120D R1E11111E141211 S0F10100E01011E T1F040404040404 U1111111111110E V11111111110A04 W1111111515150A X11110A040A1111 Y11110A04040404 Z1F01020408101F 00E11131519110E 1040C040404040E 20E11010204081F 31E01010E01011E 402060A121F0202 51F10101E01011E 60E10101E11110E 71F010204080808 80E11110E11110E 90E11110F01010E .00000000000C0C ,00000000000408 !04040404040004 ?0E110102040004 :00040000000400 -0000001F000000 +0004041F040400 /01010204081010 [0E08080808080E ]0E02020202020E (02040808080402 )08040202020408 <01020408040201 >10080402040810 =00001F001F0000 %19190204081313 *0015041F041500 #0A0A1F0A1F0A0A |04040404040404 '04040000000000 _0000000000001F";
        var f=new Dictionary<char,string>();foreach(string s in data.Split(' ')){string m="";for(int i=1;i<15;i+=2)m+=(char)Convert.ToInt32(s.Substring(i,2),16);f[s[0]]=m;}return f;
    }
    public static int Width(string s,int z=1){return Max(0,s.Length*6-1)*z;}
    public void Text(string s,int x,int y,int c,int z=1,int align=0,bool shadow=false){
        if(String.IsNullOrEmpty(s))return;
        if(shadow)Text(s,x+z,y+z,ink,z,align);
        x-=Width(s,z)*align/2;
        foreach(char raw in s){
          char a=char.ToUpperInvariant(raw);string bits;int id="ÁÉÍÓÚÀÂÊÔÃÕÇÜ".IndexOf(a);
          if(id>=0){a="AEIOUAAEOAOCU"[id];int top=y-3*z;
            if(id<5){R(x+3*z,top,z,z,c);R(x+2*z,top+z,z,z,c);}
            else if(id==5){R(x+z,top,z,z,c);R(x+2*z,top+z,z,z,c);}
            else if(id==11){R(x+2*z,y+7*z,z,z,c);R(x+z,y+8*z,z,z,c);}
            else if(id==9||id==10){R(x+z,top,2*z,z,c);R(x,top+z,z,z,c);R(x+3*z,top+z,z,z,c);R(x+4*z,top,z,z,c);}
            else{R(x+z,top+z,z,z,c);R(x+3*z,top+z,z,z,c);if(id!=12)R(x+2*z,top,z,z,c);}
          }
          if(font.TryGetValue(a,out bits))for(int j=0;j<7;j++)for(int i=0;i<5;i++)if((bits[j]&(16>>i))!=0)R(x+i*z,y+j*z,z,z,c);
          x+=6*z;
        }
    }
    public int Wrap(string s,int x,int y,int w,int c,int spacing=13,int z=1){
        string line="";foreach(string word in s.Split(' ')){if(Width(line+" "+word,z)>w&&line.Length>0){Text(line,x,y,c,z);y+=spacing;line="";}line+=(line==""?"":" ")+word;}Text(line,x,y,c,z);return y+spacing;
    }
    public Bitmap BitmapCopy(int zoom){
        Bitmap b=new Bitmap(W*zoom,H*zoom,PixelFormat.Format32bppRgb);
        var d=b.LockBits(new Rectangle(0,0,b.Width,b.Height),ImageLockMode.WriteOnly,b.PixelFormat);
        int[] line=new int[W*zoom];for(int j=0;j<H;j++){for(int i=0;i<line.Length;i++)line[i]=p[j*W+i/zoom];for(int n=0;n<zoom;n++)Marshal.Copy(line,0,IntPtr.Add(d.Scan0,d.Stride*(j*zoom+n)),line.Length);}b.UnlockBits(d);return b;
    }
}
}
