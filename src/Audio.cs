using System;
using System.Threading;
using System.Runtime.InteropServices;
namespace Cronopol {
public class Audio {
    public static string[] titles={"CLIQUE","SALTO","TEMPO PARADO","PISCADA","IMPACTO","SINAL DO TIC","CAPTURA","REBOBINAR","ALGEMAS","TEMPO RETOMADO","QUEDA","DISPARO INIMIGO"};
    [StructLayout(LayoutKind.Sequential)]struct Wave {public ushort format,channels;public uint rate,bytes;public ushort align,bits,extra;}
    [StructLayout(LayoutKind.Sequential)]struct Header {public IntPtr data;public uint bytes,record;public IntPtr tag;public uint flags,loops;public IntPtr next,reserved;}
    [DllImport("winmm.dll")]static extern int waveOutOpen(out IntPtr h,int device,ref Wave fmt,IntPtr cb,IntPtr target,uint flags);
    [DllImport("winmm.dll")]static extern int waveOutPrepareHeader(IntPtr h,IntPtr header,int size);
    [DllImport("winmm.dll")]static extern int waveOutUnprepareHeader(IntPtr h,IntPtr header,int size);
    [DllImport("winmm.dll")]static extern int waveOutWrite(IntPtr h,IntPtr header,int size);
    [DllImport("winmm.dll")]static extern int waveOutReset(IntPtr h);
    [DllImport("winmm.dll")]static extern int waveOutClose(IntPtr h);
    const int Rate=22050,N=512,Count=4;
    public volatile int stage,tempo,volume=2; public volatile bool pause,combat,muteWorld,closed;
    int[] cues=new int[12];int[] hz={500,235,650,260,168,831,490,176,1140,130,293,410};
    int[] len={1000,1900,7450,3700,3460,1764,6500,6820,2270,5500,9800,3600};
    int[] tune={0,7,12,14,15,14,12,7,3,10,12,15,19,17,15,10,5,12,17,19,20,19,17,12,7,10,14,15,14,10,7,3};
    double[] root={110,130.81,98,123.47,82.41,55,146.83,92.5};
    int[] speeds={3750,3480,3200,3980,4850,5900,2756,3420};
    Random noise=new Random(333);long sample;int beat,next,clockTick;double lead,bass,baseHz,lp,bp;
    public void Play(int id){Interlocked.Exchange(ref cues[id],len[id]);}
    public Audio(bool start=true){if(start){Thread t=new Thread(Output);t.IsBackground=true;t.Start();}}
    public void Fill(short[] buffer){
       int k=stage;bool fight=combat;int speed=speeds[k]*(fight?3:4)/4;
       for(int i=0;i<buffer.Length;i++,sample++){
          double v=0;
          if(--next<=0){next=speed;beat++;baseHz=root[k];bass=baseHz*Math.Pow(2,tune[(beat&31)/8*8]/12.0);
             lead=baseHz*Math.Pow(2,tune[(beat*(k==2?3:1))&31]/12.0)*2;}
          double f=next/(double)speed;lp=(lp+lead/Rate)%1;bp=(bp+bass/Rate)%1;
          if(!pause&&!muteWorld){
            double s=Math.Sin(lp*6.283);
            v+=.086*(k==6?(lp-.5)*2:k==4?s*.52:s)*f*f+.077*Math.Sin(bp*6.283);
            if(k==4)v+=.035*Math.Sin(lead*sample*.00029)*f;
            if(k==2||fight||k==6){double u=1-f;if((beat&1)==0)v+=.15*Math.Sin(u*66)*f*f*f*f;else if(f>.88)v+=.054*(noise.NextDouble()-.5);}
          }
          if(--clockTick<=0)clockTick=pause?11800:22050-tempo*122;
          if(clockTick<850&&!muteWorld)v+=Math.Sin(clockTick*(pause?.048:.224))*(pause?.20:.052)*clockTick/850.0;
          for(int j=0;j<12;j++){
             if(cues[j]<=0)continue;
             int n=Interlocked.Decrement(ref cues[j]);double t=1-n/(double)len[j];double h=hz[j]*6.283/Rate;
             double wave=Math.Sin((len[j]-n)*h*(j==2||j==8||j==4||j==10?1-.44*t:j==6||j==7||j==1||j==3||j==9?1+.72*t:1));
             if(j==4||j==11)wave=wave*.52+noise.NextDouble()-.5;
             v+=wave*(1-t)*(j==8?.11:.21)*(muteWorld?.31:1);
          }
          buffer[i]=(short)(Math.Max(-1,Math.Min(1,v))*volume*9000);
       }
    }
    void Output(){
       IntPtr h=IntPtr.Zero;IntPtr[] heads=new IntPtr[Count],blocks=new IntPtr[Count];
       int size=Marshal.SizeOf(typeof(Header));
       try{
         Wave w=new Wave{format=1,channels=1,rate=Rate,bytes=Rate*2,align=2,bits=16};
         if(waveOutOpen(out h,-1,ref w,IntPtr.Zero,IntPtr.Zero,0)!=0)return;
         for(int j=0;j<Count;j++){heads[j]=Marshal.AllocHGlobal(size);blocks[j]=Marshal.AllocHGlobal(N*2);Header b=new Header{data=blocks[j],bytes=N*2};
           Marshal.StructureToPtr(b,heads[j],false);if(waveOutPrepareHeader(h,heads[j],size)!=0)return;}
         short[] buf=new short[N];int index=0;
         while(!closed){Header info=(Header)Marshal.PtrToStructure(heads[index],typeof(Header));if((info.flags&16)==0){
           Fill(buf);Marshal.Copy(buf,0,blocks[index],N);if(waveOutWrite(h,heads[index],size)!=0)break;index=(index+1)%Count;
         }else Thread.Sleep(4);}
       }catch{}finally{if(h!=IntPtr.Zero){waveOutReset(h);for(int i=0;i<Count;i++)if(heads[i]!=IntPtr.Zero){
           waveOutUnprepareHeader(h,heads[i],size);Marshal.FreeHGlobal(heads[i]);Marshal.FreeHGlobal(blocks[i]);}waveOutClose(h);}}
    }
}
}
