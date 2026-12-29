using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

sealed partial class StudioWindow
{
    const float RateLeft=Rx+24, RateWidth=Rw-48, RateY=242;
    static readonly int[] rateTicks={FrameLimit.Min,60,120,160,FrameLimit.Max};
    int dragHz;
    int DisplayHz { get { return dragHz!=0?dragHz:current.Limit.Hz; } }
    string RateText { get { return DisplayHz+" Hz"; } }

    static float RateX(int hz)
    {
        return RateLeft+RateWidth*(hz-FrameLimit.Min)/(FrameLimit.Max-FrameLimit.Min);
    }

    void RateSlider(Graphics g)
    {
        bool manual=dragHz!=0 || current.Limit.Enabled;
        bool hover=IsHover("frameRate",0) || dragHz!=0;
        FillRound(g,R(Rx,188,Rw,90),11,soft,line,1);
        Write(g,words.FrameRate,R(Rx+14,193,277,21),14,ink,true,true);
        string hint=!manual?words.RateAutoHint:current.Reduce?words.RateReduced:words.RateHint;
        Write(g,hint,R(Rx+14,213,277,18),12,muted,false,true);
        Btn(g,R(Rx+303,197,78,30),words.RateAuto,"frameAuto",0,!manual,12.5f);
        Btn(g,R(Rx+393,197,32,30),"−","rateStep",-1,false,17);
        Write(g,RateText,R(Rx+425,197,78,30),15,manual?accentInk:muted,true);
        Btn(g,R(Rx+503,197,32,30),"+","rateStep",1,false,17);

        float x=RateX(DisplayHz);
        Color active=manual?accent:muted;
        using(var pen=new Pen(line,5){StartCap=LineCap.Round,EndCap=LineCap.Round})
        {
            g.DrawLine(pen,RateLeft,RateY,RateLeft+RateWidth,RateY);
            pen.Color=active;
            if(x>RateLeft)g.DrawLine(pen,RateLeft,RateY,x,RateY);
        }
        foreach(int rate in rateTicks)
        {
            float tick=RateX(rate);
            Dot(g,tick,RateY,1.5f,tick<x?soft:muted);
            Write(g,rate.ToString(),R(tick-19,252,38,20),11.5f,muted,false);
        }
        if(hover)Dot(g,x,RateY,12,Color.FromArgb(42,active));
        Dot(g,x,RateY,8,active);
        Dot(g,x,RateY,4,soft);
        AddZone(R(Rx+8,231,Rw-16,44),"frameRate",0,words.FrameRate);
    }

    void ChangeRate(int hz,bool automatic=false)
    {
        hz=Math.Max(FrameLimit.Min,Math.Min(FrameLimit.Max,hz));
        if(current.Limit.Enabled!=automatic && current.Limit.Hz==hz)return;
        if(ComfortChanged!=null)ComfortChanged("frameRate",automatic?0:hz);
        Invalidate();
    }

    // Preview locally during a drag. Write preferences once on release.
    void PreviewRate(int clientX)
    {
        double fraction=Math.Max(0,Math.Min(1,(clientX/dpi-RateLeft)/RateWidth));
        int hz=FrameLimit.Min+(int)Math.Round(fraction*(FrameLimit.Max-FrameLimit.Min));
        if(dragHz==hz)return;
        dragHz=hz;
        Invalidate();
    }

    void EndRateDrag(bool apply)
    {
        int hz=dragHz;
        dragHz=0;
        Capture=false;
        if(apply)ChangeRate(hz);
        Invalidate();
    }

    protected override void OnMouseCaptureChanged(EventArgs e)
    {
        base.OnMouseCaptureChanged(e);
        if(!Capture && dragHz!=0){dragHz=0;Invalidate();}
    }

    bool RateKey(Keys key)
    {
        switch(key)
        {
            case Keys.Left:case Keys.Down: ChangeRate(DisplayHz-1);break;
            case Keys.Right:case Keys.Up: ChangeRate(DisplayHz+1);break;
            case Keys.PageDown: ChangeRate(DisplayHz-10);break;
            case Keys.PageUp: ChangeRate(DisplayHz+10);break;
            case Keys.Home: ChangeRate(FrameLimit.Min);break;
            case Keys.End: ChangeRate(FrameLimit.Max);break;
            default:return false;
        }
        return true;
    }
}
