using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Windows.Forms;

// A damped height field in the open space above the settings panel.
// Windows paints the cached layer under the native controls. There is no
// render loop at rest and no browser or network dependency.
internal sealed class StoreRipple : IDisposable
{
    const int Left=224, Width=720, Height=344, Pitch=10, Columns=Width/Pitch, Rows=35;
    const int Count=Columns*Rows;
    const string Glyphs="·.:-~+=*#%@";
    readonly Form owner;
    readonly Timer clock=new Timer {Interval=30};
    readonly float[] mask=new float[Count], calm=new float[Count];
    float[] current=new float[Count], previous=new float[Count];
    readonly Bitmap[,] stamps=new Bitmap[Glyphs.Length,2];
    struct Cell
    {
        internal Bitmap Ink;
        internal Rectangle Bounds;
    }
    readonly Cell[] cells=new Cell[Count];
    Bitmap surface, cleanWater;
    Rectangle waterPixels;
    float scale,lastX,lastY;
    int frames;

    internal StoreRipple(Form window)
    {
        owner=window;
        Track(window);
        clock.Tick+=delegate { Advance(); };
        // Keep the lettering quiet under the title, its explanation and controls.
        for(int j=0;j<Rows;j++)
        for(int i=0;i<Columns;i++)
        {
            int k=j*Columns+i;
            float x=i*Pitch+5, y=j*Pitch+5;
            float clear=Math.Max(Smooth((x-250)/200),1-Smooth((y-28)/80));
            float border=Smooth(x/76)*Smooth((Width-x)/70)*Smooth(y/56)*Smooth((Height-y)/72);
            mask[k]=border*(.06f+.94f*clear);
            double r=Math.Sqrt((x-540)*(x-540)+(y-185)*(y-185));
            calm[k]=(float)((.55+.45*Math.Cos(r*.061+y*.014))*(.5+.5*Math.Sin(x*.033-y*.016)));
        }
    }
    static float Smooth(float a)
    {
        a=Math.Min(1,Math.Max(0,a));
        return a*a*(3-2*a);
    }
    internal void Track(Control part)
    {
        part.MouseMove+=Disturb;
        part.MouseDown+=Disturb;
    }
    void Disturb(object sender,MouseEventArgs e)
    {
        if(surface==null || owner.Disposing || owner.IsDisposed || SystemInformation.HighContrast ||
            !SystemInformation.IsMenuAnimationEnabled) return;
        var part=(Control)sender;
        float x=((e.X+(part==owner?0:part.Left))/scale-Left)/Pitch-.5f;
        float y=(e.Y+(part==owner?0:part.Top))/scale/Pitch-.5f;
        if(x<0 || x>=Columns || y<0 || y>=Rows) return;
        bool click=e.Clicks>0;
        if(!click && frames>0 && Math.Abs(x-lastX)+Math.Abs(y-lastY)<.94f) return;
        lastX=x;lastY=y;
        int radius=click?5:3;
        for(int j=Math.Max(1,(int)y-radius);j<=Math.Min(Rows-2,(int)y+radius);j++)
        for(int i=Math.Max(1,(int)x-radius);i<=Math.Min(Columns-2,(int)x+radius);i++)
        {
            float r2=(x-i)*(x-i)+(y-j)*(y-j);
            float impulse=(click?1.7f:.57f)*(float)Math.Exp(-r2/(click?5f:2.2f));
            int k=j*Columns+i;
            current[k]=Math.Min(2,current[k]+impulse);
            previous[k]+=impulse*.9f;
        }
        frames=32;
        clock.Start();
    }
    void Advance()
    {
        if(owner.IsDisposed || owner.Disposing || surface==null) { clock.Stop(); return; }
        if(owner.WindowState==FormWindowState.Minimized || !SystemInformation.IsMenuAnimationEnabled ||
            SystemInformation.HighContrast) frames=1;
        if(--frames<=0) Stop();
        else
        {
            // Two short steps keep propagation stable; the outer cells absorb echoes.
            for(int pass=0;pass<2;pass++)
            {
                for(int j=1;j<Rows-1;j++)
                for(int i=1;i<Columns-1;i++)
                {
                    int k=j*Columns+i;
                    float h=current[k];
                    float lap=current[k-1]+current[k+1]+current[k-Columns]+current[k+Columns]-4*h;
                    float damping=(i<4 || j<4 || i>=Columns-4 || j>=Rows-4) ? .72f : .964f;
                    previous[k]=h*.991f+damping*(h-previous[k])+.35f*lap;
                }
                float[] swap=current;current=previous;previous=swap;
            }
        }
        var damage=Render();
        if(!damage.IsEmpty) owner.Invalidate(damage,true);
    }
    void Stop()
    {
        clock.Stop();
        frames=0;
        Array.Clear(current,0,Count);
        Array.Clear(previous,0,Count);
    }
    internal void Reset(float dpi,Bitmap background)
    {
        Stop();
        surface=background;
        Array.Clear(cells,0,Count);
        // Leave the panel outline to the light below. The two cached regions never overlap.
        int left=(int)(Left*dpi);
        waterPixels=new Rectangle(left,0,background.Width-left,(int)(Height*dpi)-3);
        if(cleanWater!=null) cleanWater.Dispose();
        cleanWater=background.Clone(waterPixels,PixelFormat.Format32bppPArgb);
        if(scale!=dpi)
        {
            ReleaseImages();
            scale=dpi;
            int dim=(int)Math.Ceiling(18*scale);
            using(var font=new Font("Consolas",12*scale,FontStyle.Regular,GraphicsUnit.Pixel))
            using(var format=new StringFormat { Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center })
            for(int i=0;i<Glyphs.Length;i++)
            for(int tone=0;tone<2;tone++)
            {
                var image=new Bitmap(dim,dim,PixelFormat.Format32bppPArgb);
                stamps[i,tone]=image;
                int alpha=i<4?22+i*6:40+(i-3)*16;
                using(var g=Graphics.FromImage(image))
                using(var ink=new SolidBrush(Color.FromArgb(alpha,tone==0?PaintKit.Rgb(0xa1d3ff):PaintKit.Rgb(0xb69af9))))
                {
                    g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
                    g.DrawString(Glyphs[i].ToString(),font,ink,new RectangleF(0,0,dim,dim),format);
                }
            }
        }
        Render();
    }
    Rectangle Render()
    {
        int dim=stamps[0,0].Width, half=dim/2;
        bool contrast=SystemInformation.HighContrast;
        Rectangle dirty=Rectangle.Empty;
        for(int j=1;j<Rows-1;j++)
        for(int i=1;i<Columns-1;i++)
        {
            int k=j*Columns+i;
            float sx=current[k-1]-current[k+1],sy=current[k-Columns]-current[k+Columns];
            float height=current[k];
            float wave=(Math.Abs(height)*2.3f+Math.Abs(sx)+Math.Abs(sy))*Math.Min(1,frames/14f);
            int noise=((k*73+31*(frames/4)+i*j*29) % 101)-50;
            float value=mask[k]*(.52f+calm[k]*3.5f+Math.Min(8.6f,wave*13)*(1+noise*.006f));
            Cell next=default(Cell), old=cells[k];
            if(!contrast && value>=.62f)
            {
                int glyph=Math.Min(Glyphs.Length-1,(int)(value-.55f));
                int x=waterPixels.X+(int)Math.Round((i*Pitch+5+Math.Tanh(sx)*4)*scale)-half;
                int y=(int)Math.Round((j*Pitch+5+Math.Tanh(sy)*4)*scale)-half;
                next.Ink=stamps[glyph,height<-.01f && frames>4?1:0];
                next.Bounds=new Rectangle(x,y,dim,dim);
            }
            if(next.Ink==old.Ink && next.Bounds==old.Bounds) continue;
            if(old.Ink!=null) dirty=dirty.IsEmpty?old.Bounds:Rectangle.Union(dirty,old.Bounds);
            if(next.Ink!=null) dirty=dirty.IsEmpty?next.Bounds:Rectangle.Union(dirty,next.Bounds);
            cells[k]=next;
        }
        dirty.Intersect(waterPixels);
        if(dirty.Width<=0 || dirty.Height<=0) return Rectangle.Empty;
        // Include neighbours crossing the dirty edge so overlapping glyphs never leave trails.
        var src=dirty;
        src.Offset(-waterPixels.Left,0);
        using(var g=Graphics.FromImage(surface))
        {
            g.SetClip(dirty);
            g.DrawImage(cleanWater,dirty,src,GraphicsUnit.Pixel);
            foreach(var cell in cells)
                if(cell.Ink!=null && cell.Bounds.IntersectsWith(dirty))
                    g.DrawImageUnscaled(cell.Ink,cell.Bounds.X,cell.Bounds.Y);
        }
        return dirty;
    }
    void ReleaseImages()
    {
        foreach(var glyph in stamps) if(glyph!=null) glyph.Dispose();
    }
    public void Dispose()
    {
        clock.Dispose();
        if(cleanWater!=null) cleanWater.Dispose();
        ReleaseImages();
    }
}
