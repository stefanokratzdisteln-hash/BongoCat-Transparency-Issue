using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

// All rows share one light in window coordinates, including their child controls.
// A transparent texture is built only on first use. No idle polling is needed.
internal sealed class PawLight : IDisposable
{
    internal static readonly Rectangle Panel=new Rectangle(264,344,640,184);
    readonly Form owner;
    readonly Timer timer=new Timer { Interval=26 };
    Bitmap glow, cleanPanel, surface;
    Rectangle panelPixels;
    float x,y,toX,toY,power,goal,scale;
    const int Radius=144;
    internal PawLight(Form window)
    {
        owner=window;
        Track(window);
        timer.Tick+=delegate { Step(false); };
    }
    internal void Track(Control item)
    {
        item.MouseMove+=Move;
        item.MouseLeave+=Leave;
    }
    internal void Reset(float dpi,Bitmap background)
    {
        timer.Stop();
        scale=dpi;
        power=goal=0;
        surface=background;
        panelPixels=Rectangle.FromLTRB((int)(Panel.Left*scale)-3,(int)(Panel.Top*scale)-3,
            (int)(Panel.Right*scale)+4,(int)(Panel.Bottom*scale)+4);
        if(cleanPanel!=null) cleanPanel.Dispose();
        cleanPanel=surface.Clone(panelPixels,PixelFormat.Format32bppPArgb);
    }
    void Move(object sender,MouseEventArgs e)
    {
        if(scale<=0 || owner.Disposing || owner.IsDisposed) return;
        var item=(Control)sender;
        float px=(e.X+(item==owner?0:item.Left))/scale;
        float py=(e.Y+(item==owner?0:item.Top))/scale;
        if(SystemInformation.HighContrast || !Panel.Contains((int)px,(int)py))
        {
            Leave(sender,e);
            return;
        }
        if(goal==1 && px==toX && py==toY) return;
        if(power==0) {x=px; y=py;}
        toX=px; toY=py; goal=1;
        Start();
    }
    void Leave(object sender,EventArgs e)
    {
        if(goal==0 || owner.Disposing || owner.IsDisposed) return;
        goal=0;
        Start();
    }
    void Start()
    {
        if(SystemInformation.IsMenuAnimationEnabled) timer.Start();
        else Step(true);
    }
    void Step(bool immediate)
    {
        if(owner.IsDisposed || owner.Disposing || surface==null) {timer.Stop();return;}
        if(owner.WindowState==FormWindowState.Minimized || SystemInformation.HighContrast)
        {
            goal=0;
            immediate=true;
        }
        float ox=x,oy=y;
        x+=(toX-x)*.68f; y+=(toY-y)*.68f;
        power+=(goal-power)*(goal>0?.55f:.42f);
        if(immediate || Math.Abs(x-toX)+Math.Abs(y-toY)<.35f) { x=toX; y=toY; }
        if(immediate || Math.Abs(goal-power)<.02f) power=goal;
        if(power==goal && x==toX && y==toY) timer.Stop();
        var dirty=RectangleF.FromLTRB(Math.Min(ox,x)-Radius,Math.Min(oy,y)-Radius,
            Math.Max(ox,x)+Radius,Math.Max(oy,y)+Radius);
        dirty.Intersect(Panel);
        var pixels=Rectangle.FromLTRB((int)(dirty.Left*scale)-2,(int)(dirty.Top*scale)-2,
            (int)(dirty.Right*scale)+3,(int)(dirty.Bottom*scale)+3);
        // Compose once per tick, not once per overlapping child HWND. Restoring
        // the union of the two footprints also clears the last frame on leave.
        var source=pixels;
        source.Offset(-panelPixels.X,-panelPixels.Y);
        using(var g=Graphics.FromImage(surface))
        {
            g.SetClip(pixels);
            g.DrawImage(cleanPanel,pixels,source,GraphicsUnit.Pixel);
            if(power>0)
            {
                g.ScaleTransform(scale,scale);
                g.SmoothingMode=SmoothingMode.AntiAlias;
                Paint(g,Panel,24,x,y,1);
            }
        }
        owner.Invalidate(pixels,true);
    }
    static Bitmap MakeGlow()
    {
        var image=new Bitmap(Radius*2,Radius*2,PixelFormat.Format32bppPArgb);
        using(var g=Graphics.FromImage(image))
        {
            g.SmoothingMode=SmoothingMode.AntiAlias;
            g.TranslateTransform(Radius,Radius);
            using(var path=new GraphicsPath())
            {
                path.AddEllipse(-Radius,-Radius,Radius*2,Radius*2);
                using(var halo=new PathGradientBrush(path))
                {
                    halo.CenterColor=Color.FromArgb(92,78,138,255);
                    halo.SurroundColors=new[]{Color.FromArgb(0,107,70,235)};
                    halo.SetSigmaBellShape(1f);
                    g.FillPath(halo,path);
                }
            }
            // A wide bloom and a feathered print, both from the preview's silhouette.
            g.RotateTransform(-12);
            g.ScaleTransform(1.13f,1.13f);
            for(int layer=0;layer<2;layer++)
            {
                float spread=layer==0?2.9f:.86f;
                for(int i=-4;i<=4;i++)
                for(int j=-4;j<=4;j++)
                {
                    int distance=i*i+j*j;
                    if(distance>16) continue;
                    var state=g.Save();
                    g.TranslateTransform(i*spread,j*spread);
                    StoreArt.Paw(g,0,layer==0?Color.FromArgb(1,124,92,255):
                        Color.FromArgb(distance<9?3:1,111,192,255));
                    g.Restore(state);
                }
            }
        }
        return image;
    }
    internal void PaintButton(Graphics g,Control button,float radius)
    {
        if(power<=0) return;
        Paint(g,new RectangleF(0,0,button.Width/scale,button.Height/scale),radius,
            x-button.Left/scale,y-button.Top/scale,.66f);
    }
    void Paint(Graphics g,RectangleF bounds,float radius,float cx,float cy,float strength)
    {
        var dest=new Rectangle((int)Math.Round(cx)-Radius,(int)Math.Round(cy)-Radius,Radius*2,Radius*2);
        if(!bounds.IntersectsWith(dest)) return;
        if(glow==null) glow=MakeGlow();
        using(var shape=PaintKit.Round(bounds.X,bounds.Y,bounds.Width,bounds.Height,radius))
        using(var opacity=new ImageAttributes())
        using(var pool=new GraphicsPath())
        {
            var clip=g.Save();
            if(dest.Left>=bounds.Left+radius && dest.Right<=bounds.Right-radius)
                g.SetClip(bounds,CombineMode.Intersect);
            else g.SetClip(shape,CombineMode.Intersect);
            opacity.SetColorMatrix(new ColorMatrix { Matrix33=power*strength });
            g.DrawImage(glow,dest,0,0,glow.Width,glow.Height,GraphicsUnit.Pixel,opacity);
            g.Restore(clip);
            pool.AddEllipse(dest);
            using(var rim=new PathGradientBrush(pool))
            {
                rim.CenterColor=Color.FromArgb((int)(230*power),138,203,255);
                rim.SurroundColors=new[]{Color.FromArgb(0,142,96,255)};
                using(var pen=new Pen(rim,1.55f)) g.DrawPath(pen,shape);
            }
        }
    }
    public void Dispose()
    {
        timer.Dispose();
        if(cleanPanel!=null) cleanPanel.Dispose();
        if(glow!=null) glow.Dispose();
    }
}

// Navigation and refresh share the same circular lens and press feedback.
internal static class GlassIcon
{
    internal static void Draw(Graphics g,Symbol glyph,float cx,float cy,bool enabled,bool pressed,bool focus,float light)
    {
        var saved=g.Save();
        g.TranslateTransform(cx,cy);
        bool contrast=SystemInformation.HighContrast;
        if(focus)
            using(var ring=new Pen(contrast?SystemColors.Highlight:PaintKit.Blue,1.6f))
                g.DrawEllipse(ring,-24,-24,48,48);
        if(pressed) g.ScaleTransform(.92f,.92f);
        Color ink=enabled?PaintKit.Ink:PaintKit.Muted;
        if(contrast)
        {
            bool hot=enabled && (light>0 || pressed);
            g.FillEllipse(hot?SystemBrushes.Highlight:SystemBrushes.Control,-21,-21,42,42);
            ink=!enabled?SystemColors.GrayText:hot?SystemColors.HighlightText:SystemColors.ControlText;
            using(var edge=new Pen(ink,1.4f)) g.DrawEllipse(edge,-21,-21,42,42);
        }
        else
        {
            int glow=enabled?(int)(light*28):0;
            using(var face=new LinearGradientBrush(new Point(0,-21),new Point(0,21),
                Color.FromArgb(38+glow,233,241,255),Color.FromArgb(16+glow,195,213,247)))
                g.FillEllipse(face,-21,-21,42,42);
            using(var rim=new LinearGradientBrush(new Point(-9,-21),new Point(9,21),
                Color.FromArgb(78+glow,Color.White),Color.FromArgb(16+glow,Color.White)))
            using(var edge=new Pen(rim,.85f)) g.DrawEllipse(edge,-21,-21,42,42);
        }
        PaintKit.Icon(g,glyph,ink,-11.5f,-11.5f,23);
        g.Restore(saved);
    }
}

// The illustration is drawn at the monitor resolution. Only the foreground
// tile responds to the pointer. The rear tile is visible through it on hover.
internal sealed class StoreArt : Control
{
    readonly Bitmap rear, front;
    readonly Timer motion=new Timer { Interval=16 };
    readonly bool preview;
    float fade, target;
    internal StoreArt(Rectangle bounds,Symbol page,string description)
    {
        SetStyle(ControlStyles.SupportsTransparentBackColor|ControlStyles.UserPaint|
            ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer,true);
        Bounds=bounds; BackColor=Color.Transparent; TabStop=false;
        AccessibleRole=AccessibleRole.Graphic; AccessibleName=description;
        preview=page==Symbol.Overview;
        rear=Layer(false,page);
        front=Layer(true,page);
        motion.Tick+=delegate {
            fade+=(target-fade)*0.24f;
            if(Math.Abs(fade-target)<.02f) {fade=target;motion.Stop();}
            Invalidate();
        };
    }
    protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); SetFade(1); }
    protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); SetFade(0); }
    void SetFade(float value)
    {
        if(!preview || IsDisposed) return;
        target=value;
        if(SystemInformation.IsMenuAnimationEnabled) motion.Start();
        else {fade=target;Invalidate();}
    }
    protected override void Dispose(bool disposing)
    {
        if(disposing)
        {
            motion.Dispose(); if(rear!=null) rear.Dispose(); if(front!=null) front.Dispose();
        }
        base.Dispose(disposing);
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g=e.Graphics;
        g.DrawImageUnscaled(rear,0,0);
        if(fade==0)g.DrawImageUnscaled(front,0,0);
        else using(var attr=new ImageAttributes())
        {
            var matrix=new ColorMatrix(); matrix.Matrix33=1-.68f*fade;
            attr.SetColorMatrix(matrix);
            g.DrawImage(front,ClientRectangle,0,0,front.Width,front.Height,GraphicsUnit.Pixel,attr);
        }
        if(!preview) return;
        g.SmoothingMode=SmoothingMode.AntiAlias;
        g.ScaleTransform(Width/242f,Height/208f);
        g.TranslateTransform(142-16*fade,119-11*fade);
        g.RotateTransform(-10);
        using(var shape=new GraphicsPath())
        {
            shape.AddPolygon(new[]{new Point(1,2),new Point(51,30),new Point(31,35),
                new Point(43,56),new Point(32,62),new Point(20,41),new Point(5,56)});
            using(var edge=new Pen(Color.FromArgb(68,0,0,0),8){LineJoin=LineJoin.Round})
            {
                g.TranslateTransform(1,4);g.DrawPath(edge,shape);g.TranslateTransform(-1,-4);
                edge.Width=5;edge.Color=PaintKit.Rgb(0x202430);g.DrawPath(edge,shape);
                edge.Width=2;edge.Color=Color.White;g.DrawPath(edge,shape);
            }
            using(var b=new LinearGradientBrush(new Point(5,3),new Point(34,64),Color.White,PaintKit.Rgb(0xd4dbe6)))
                g.FillPath(b,shape);
        }
    }
    Bitmap Layer(bool foreground,Symbol page)
    {
        var bmp=new Bitmap(Width,Height,PixelFormat.Format32bppPArgb);
        using(var g=Graphics.FromImage(bmp))
        {
            g.SmoothingMode=SmoothingMode.AntiAlias;
            g.ScaleTransform(Width/242f,Height/208f);
            var original=g.Save();
            if(!foreground)
            {
                g.TranslateTransform(93,91);g.RotateTransform(-15);
                PaintKit.Shadow(g,Color.Black,-60,-52,120,120,32,15,43);
                PaintKit.Gradient(g,PaintKit.Rgb(0x8796b2),PaintKit.Rgb(0x414b61),-60,-60,120,120,32,59);
                PaintKit.Outline(g,Color.FromArgb(100,255,255,255),-59,-59,118,118,31,1.7f);
                g.Restore(original);
                return bmp;
            }
            g.TranslateTransform(132,110);g.RotateTransform(11);
            PaintKit.Shadow(g,Color.Black,-62,-51,124,122,32,15,90);
            PaintKit.Gradient(g,PaintKit.Rgb(0x878e9c),PaintKit.Rgb(0x101116),-65,-62,130,130,35,55);
            PaintKit.Gradient(g,Color.FromArgb(230,100,111,133),Color.FromArgb(238,18,21,30),-65,-66,130,130,35,57);
            using(var tile=PaintKit.Round(-65,-66,130,130,35))
            {
                var cut=g.Save();
                g.SetClip(tile,CombineMode.Intersect);
                using(var glow=new LinearGradientBrush(new Point(0,-67),new Point(0,28),
                    Color.FromArgb(61,255,255,255),Color.FromArgb(0,255,255,255)))
                    g.FillEllipse(glow,-123,-119,246,125);
                g.Restore(cut);
                using(var rim=new Pen(Color.FromArgb(133,255,255,255),1.6f))g.DrawPath(rim,tile);
            }
            if(page==Symbol.Overview)
            {
                g.TranslateTransform(-4,-5);
                Paw(g,2,Color.FromArgb(133,11,15,29)); Paw(g,0,Color.White);
            }
            else
            {
                PaintKit.Icon(g,page,Color.FromArgb(105,11,15,29),-37,-34,74);
                PaintKit.Icon(g,page,Color.White,-37,-37,74);
            }
            g.Restore(original);
        }
        return bmp;
    }
    internal static void Paw(Graphics g,int offset,Color color)
    {
        var state=g.Save();g.TranslateTransform(0,offset);
        using(var fill=new SolidBrush(color))
        using(var paw=new GraphicsPath())
        {
            paw.AddBezier(-28,19,-27,11,-12,-5,0,-5);
            paw.AddBezier(0,-5,12,-5,27,11,28,19);
            paw.AddBezier(28,19,30,34,16,33,8,30);
            paw.AddBezier(8,30,2,28,-2,28,-8,30);
            paw.AddBezier(-8,30,-16,33,-30,34,-28,19);
            g.FillPath(fill,paw);
            for(int i=0;i<4;i++)
            {
                var saved=g.Save();
                int sign=i<2?-1:1;
                bool inner=i==1 || i==2;
                g.TranslateTransform(sign*(inner?11:30),inner?-23:-8);
                g.RotateTransform(sign*(inner?11:29));
                g.FillEllipse(fill,-8,-12,16,24);
                g.Restore(saved);
            }
        }
        g.Restore(state);
    }
}
