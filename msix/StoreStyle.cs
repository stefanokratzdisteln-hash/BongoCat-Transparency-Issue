using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

// All dimensions are in 96-dpi design units. Text is measured and rendered at
// device resolution, including Latin runs embedded in Chinese sentences.
internal sealed class StoreType : IDisposable
{
    static readonly string ChineseFamily = FirstAvailable("PingFang SC", "苹方-简", "苹方 简", "HarmonyOS Sans SC", "Noto Sans SC", "Microsoft YaHei UI");
    static readonly string LatinFamily = FirstAvailable("Times New Roman", "Georgia", "Segoe UI");
    readonly Dictionary<int,Font> cache = new Dictionary<int,Font>();
    readonly float scale;
    const TextFormatFlags Flags=TextFormatFlags.NoPadding|TextFormatFlags.NoPrefix|TextFormatFlags.SingleLine|TextFormatFlags.PreserveGraphicsClipping;
    internal StoreType(float scale) { this.scale=scale; }
    static string FirstAvailable(params string[] names)
    {
        foreach(string name in names)
        {
            try { using(var family=new FontFamily(name)) return family.Name; }
            catch (ArgumentException) { }
        }
        return SystemFonts.MessageBoxFont.Name;
    }
    internal Font Get(float size,bool bold,bool cjk)
    {
        int key=(int)(size*10)*4+(bold?2:0)+(cjk?1:0);
        Font result;
        if(!cache.TryGetValue(key,out result))
        {
            float px=(float)Math.Round(size*scale*(cjk?1f:1.095f),1);
            result=new Font(cjk?ChineseFamily:LatinFamily,px,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel);
            cache.Add(key,result);
        }
        return result;
    }
    public void Dispose()
    {
        foreach(Font font in cache.Values) font.Dispose();
        cache.Clear();
    }
    static bool Cjk(char ch) { return ch>=0x2e80 || ch=='“' || ch=='”'; }
    struct Run
    {
        public Font Font;
        public string Text;
        public int Width;
        public Run(Font font, string text,int width) {Font=font;Text=text;Width=width;}
    }
    // Break at words in English and between ideographs in Chinese. Measure
    // full runs, so kerning and the widths used for wrapping stay in sync.
    internal int Draw(Graphics g,string text,Rectangle bounds,float size,bool bold,Color color,
        bool center=false,bool wrap=false,bool measureOnly=false)
    {
        if(String.IsNullOrEmpty(text)) return 0;
        var lines=new List<List<Run>>();
        var line=new List<Run>();
        int width=0;
        var max=new Size(Int32.MaxValue,Int32.MaxValue);
        for(int i=0;i<text.Length;)
        {
            int start=i;
            bool cjk=Cjk(text[i]);
            if(text[i]=='\n')
            {
                lines.Add(line); line=new List<Run>(); width=0; i++; continue;
            }
            i++;
            while(i<text.Length && Cjk(text[i])==cjk && text[i]!='\n' &&
                (!wrap || (cjk ? "，。！？、：）”".IndexOf(text[i])>=0 : text[i]!=' ' && text[start]!=' '))) i++;
            string word=text.Substring(start,i-start);
            if(width==0 && word==" ") continue;
            Font font=Get(size,bold,cjk);
            bool join=line.Count>0 && line[line.Count-1].Font==font;
            Run last=join?line[line.Count-1]:new Run();
            string part=join?last.Text+word:word;
            int w=TextRenderer.MeasureText(g,part,font,max,Flags).Width;
            if(wrap && line.Count>0 && width-last.Width+w>bounds.Width)
            {
                lines.Add(line);line=new List<Run>();width=0;
                if(word==" ") continue;
                join=false;part=word;w=TextRenderer.MeasureText(g,word,font,max,Flags).Width;
            }
            if(join) { line.RemoveAt(line.Count-1);width-=last.Width; }
            line.Add(new Run(font,part,w));
            width+=w;
        }
        if(line.Count>0) lines.Add(line);
        if(measureOnly) return width;
        int step=(int)Math.Round(size*scale*1.47f);
        int top=bounds.Top+(bounds.Height-step*lines.Count)/2;
        foreach(var row in lines)
        {
            int x=bounds.X;
            if(center)
            {
                int total=0;
                foreach(var run in row) total+=run.Width;
                x+=(bounds.Width-total)/2;
            }
            foreach(var run in row)
            {
                TextRenderer.DrawText(g,run.Text,run.Font,new Rectangle(x,top,run.Width+2,step),color,
                    Flags|TextFormatFlags.VerticalCenter|TextFormatFlags.NoClipping);
                x+=run.Width;
            }
            top+=step;
        }
        return width;
    }
}

internal sealed class StoreLabel : Label
{
    internal StoreType Type;
    internal float SizePx;
    internal bool Heavy, Center, Wrap, Tooltip;
    protected override void OnPaint(PaintEventArgs e)
    {
        if(Tooltip)
        {
            var g=e.Graphics;
            g.SmoothingMode=SmoothingMode.AntiAlias;
            float unit=Height/28f;
            var fill=SystemInformation.HighContrast?SystemColors.Info:PaintKit.Rgb(0x26272c);
            var edge=SystemInformation.HighContrast?SystemColors.InfoText:Color.FromArgb(45,Color.White);
            PaintKit.Fill(g,fill,0,0,Width-1,Height-1,8*unit);
            PaintKit.Outline(g,edge,0,0,Width-1,Height-1,8*unit,unit);
        }
        Type.Draw(e.Graphics,Text,ClientRectangle,SizePx,Heavy,ForeColor,Center,Wrap);
    }
}

// Keep a fixed hit region while the title moves, so the fade cannot trigger
// its own MouseLeave. Never move the action button or hide a warning.
internal sealed class StoreHeading : Control
{
    readonly StoreType type;
    readonly float scale;
    readonly string note, status;
    readonly Color statusColor;
    readonly bool pinned, hero;
    internal bool ShowMessage;
    readonly Timer motion=new Timer { Interval=15 };
    bool pointer, keyboard;
    float progress, target;
    Rectangle hit;
    int D(int value) { return (int)Math.Round(value*scale); }
    internal StoreHeading(StoreType type,float scale,string title,string note,StoreButton button,
        string status=null,Color color=default(Color),bool pinned=false)
    {
        SetStyle(ControlStyles.SupportsTransparentBackColor|ControlStyles.UserPaint|
            ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer,true);
        SetStyle(ControlStyles.Selectable,false);
        TabStop=false; BackColor=Color.Transparent;
        this.type=type; this.scale=scale; this.note=note; this.status=status;
        statusColor=color; hero=status!=null; this.pinned=pinned;
        Text=title;
        AccessibleRole=AccessibleRole.StaticText;
        AccessibleName=hero?title+" · "+status:title;
        AccessibleDescription=note;
        button.AccessibleDescription=hero?status+" · "+note:note;
        button.GotFocus+=delegate {keyboard=button.KeyboardFocus; UpdateHint();};
        button.LostFocus+=delegate {keyboard=false; UpdateHint();};
        progress=target=pinned?1:0;
        motion.Tick+=delegate {
            progress=target>progress?Math.Min(target,progress+.125f):Math.Max(target,progress-.125f);
            if(progress==target) motion.Stop();
            Invalidate();
        };
    }
    void UpdateHint()
    {
        if(IsDisposed || Disposing) return;
        float next=pinned || pointer || keyboard?1:0;
        if(target==next) return;
        target=next;
        if(SystemInformation.IsMenuAnimationEnabled) motion.Start();
        else { progress=target; Invalidate(); }
    }
    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        pointer=hit.Contains(e.Location);
        UpdateHint();
    }
    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e); pointer=false; UpdateHint();
    }
    protected override void Dispose(bool disposing)
    {
        if(disposing) motion.Dispose();
        base.Dispose(disposing);
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g=e.Graphics;
        float fraction=progress*progress*(3-2*progress);
        int distance=hero?34:18;
        int offset=(int)Math.Round((1-fraction)*D(distance));
        if(ShowMessage)
            type.Draw(g,status,new Rectangle(D(2),D(2)+offset,Width-D(2),D(28)),14,true,statusColor);
        int top=D(hero?(ShowMessage?36:22):7), height=D(hero?44:26);
        var titleBox=new Rectangle(hero?D(1):0,top+offset,Width-D(1),height);
        int width=type.Draw(g,Text,titleBox,hero?30:17,true,PaintKit.Ink);
        hit=new Rectangle(0,pointer?top:top+offset,width+D(5),height+(pointer?D(distance):0));
        if(fraction<=.55f) return;
        float alpha=(fraction-.55f)/.45f;
        Color muted=PaintKit.Muted;
        Color ink=Color.FromArgb((int)(35+(muted.R-35)*alpha),(int)(36+(muted.G-36)*alpha),
            (int)(42+(muted.B-42)*alpha));
        var noteBox=hero?new Rectangle(D(2),top+D(45),Width-D(5),D(46)):new Rectangle(0,D(32),Width,D(39));
        noteBox.Y+=offset/2;
        type.Draw(g,note,noteBox,hero?15:13.5f,false,ink,false,true);
    }
}

internal enum Symbol { None, Overview, Steam, Login, Folder, Help, Language, Refresh, Play, Undo, Copy, Settings, Tools, Arrow, Info, Check }
internal enum Kind { Nav, Selected, Utility, Refresh, Primary, Row, OverviewAction, Toggle }

internal static class PaintKit
{
    internal static readonly Color Ink=Color.FromArgb(246,246,248);
    internal static readonly Color Muted=Color.FromArgb(179,183,194);
    internal static readonly Color Blue=Color.FromArgb(137,191,255);
    internal static Color Rgb(int hex) { return Color.FromArgb(hex>>16,(hex>>8)&255,hex&255); }
    // A small monochrome dither gives dark gradients a matte finish at any DPI.
    internal static void Grain(Graphics g,Size size)
    {
        var state=g.Save();
        g.ResetTransform();
        using(var tile=new Bitmap(96,96,System.Drawing.Imaging.PixelFormat.Format32bppPArgb))
        {
            var random=new Random(101);
            for(int y=0;y<tile.Height;y++)
                for(int x=0;x<tile.Width;x++)
                {
                    int level=random.Next(-3,4);
                    tile.SetPixel(x,y,level<0?Color.FromArgb(-level*7,Color.Black):Color.FromArgb(level,Color.White));
                }
            using(var grain=new TextureBrush(tile,WrapMode.Tile)) g.FillRectangle(grain,0,0,size.Width,size.Height);
        }
        g.Restore(state);
    }
    internal static GraphicsPath Round(float x,float y,float w,float h,float r)
    {
        var path=new GraphicsPath();
        float d=Math.Min(Math.Min(w,h),r*2);
        path.AddArc(x,y,d,d,180,90);
        path.AddArc(x+w-d,y,d,d,270,90);
        path.AddArc(x+w-d,y+h-d,d,d,0,90);
        path.AddArc(x,y+h-d,d,d,90,90);
        path.CloseFigure();
        return path;
    }
    internal static void Fill(Graphics g,Color c,float x,float y,float w,float h,float r)
    {
        using(var b=new SolidBrush(c))
        using(var path=Round(x,y,w,h,r)) g.FillPath(b,path);
    }
    internal static void Gradient(Graphics g,Color a,Color b,float x,float y,float w,float h,float r,float angle)
    {
        using(var fill=new LinearGradientBrush(new RectangleF(x-1,y-1,w+2,h+2),a,b,angle))
        using(var path=Round(x,y,w,h,r)) g.FillPath(fill,path);
    }
    internal static void Outline(Graphics g,Color c,float x,float y,float w,float h,float r,float width)
    {
        using(var p=new Pen(c,width))
        using(var path=Round(x,y,w,h,r)) g.DrawPath(p,path);
    }
    internal static void Shadow(Graphics g,Color c,float x,float y,float w,float h,float r,int spread,int alpha)
    {
        for(int i=spread;i>0;i--)
        {
            float t=i/(float)spread;
            Fill(g,Color.FromArgb((int)(alpha*(1-t)*2/spread),c),x-i,y-i,w+2*i,h+2*i,r+i);
        }
    }
    internal static void Icon(Graphics g,Symbol s,Color color,float x,float y,float size)
    {
        var state=g.Save();
        g.TranslateTransform(x,y); g.ScaleTransform(size/24,size/24);
        using(var p=new Pen(color,1.85f))
        using(var fill=new SolidBrush(color))
        {
            p.LineJoin=LineJoin.Round; p.StartCap=p.EndCap=LineCap.Round;
            switch(s)
            {
                case Symbol.Overview:
                    for(int i=0;i<4;i++)
                        using(var box=Round(2.5f+11*(i%2),2.5f+11*(i/2),8,8,2.4f)) g.DrawPath(p,box);
                    break;
                case Symbol.Steam:
                    using(var path=new GraphicsPath())
                    {
                        path.AddBezier(8,5,4,4,3,7,1.5f,15);
                        path.AddBezier(1.5f,15,.6f,21,5,21,8.5f,16);
                        path.AddLine(8.5f,16,15.5f,16);
                        path.AddBezier(15.5f,16,19,21,23.4f,21,22.5f,15);
                        path.AddBezier(22.5f,15,21,7,20,4,16,5);
                        path.AddBezier(16,5,14,5.6f,10,5.6f,8,5);
                        g.DrawPath(p,path);
                    }
                    g.DrawLine(p,5.5f,10.5f,9.5f,10.5f);
                    g.DrawLine(p,7.5f,8.5f,7.5f,12.5f);
                    g.FillEllipse(fill,14,10.3f,2.3f,2.3f); g.FillEllipse(fill,17,8.2f,2.3f,2.3f);break;
                case Symbol.Login:
                    g.DrawArc(p,3,3.5f,18,18,-55,290); g.DrawLine(p,12,2,12,12);break;
                case Symbol.Folder:
                    using(var path=new GraphicsPath())
                    {
                        path.AddLines(new[]{new PointF(2,9),new PointF(2,6),new PointF(4,4),new PointF(9,4),
                            new PointF(11.5f,6.5f),new PointF(20,6.5f),new PointF(22,8.5f),new PointF(22,9)});
                        g.DrawPath(p,path);
                    }
                    using(var box=Round(2,9,20,11,2.4f)) g.DrawPath(p,box);
                    break;
                case Symbol.Help:
                    g.DrawEllipse(p,2,2,20,20);g.DrawArc(p,8.8f,6,6.4f,6,190,250);
                    g.DrawLine(p,12.6f,12,12,13.7f); g.FillEllipse(fill,10.8f,16,2.4f,2.4f);break;
                case Symbol.Language:
                    g.DrawEllipse(p,2,2,20,20);g.DrawEllipse(p,7.5f,2,9,20);g.DrawLine(p,2,12,22,12);break;
                case Symbol.Refresh:
                    p.Width=2.15f;
                    using(var arc=new GraphicsPath())
                    {
                        arc.AddArc(3.6f,4.9f,16.8f,16.8f,-13,283);
                        arc.AddLine(12,4.9f,16,4.9f);
                        g.DrawPath(p,arc);
                    }
                    g.DrawLines(p,new[]{new PointF(12.4f,1.3f),new PointF(16,4.9f),new PointF(12.4f,8.5f)});
                    break;
                case Symbol.Play:
                    using(var path=new GraphicsPath())
                    {
                        path.AddBezier(5,5,5,3,6.5f,2.6f,8,3.5f);
                        path.AddLine(8,3.5f,20,10.5f);
                        path.AddBezier(20,10.5f,21.4f,11.3f,21.4f,12.7f,20,13.5f);
                        path.AddLine(20,13.5f,8,20.5f);
                        path.AddBezier(8,20.5f,6.5f,21.4f,5,21,5,19);
                        g.FillPath(fill,path);
                    }
                    break;
                case Symbol.Undo:
                    g.DrawArc(p,3,3,18,18,205,290);
                    g.DrawLines(p,new[]{new Point(3,2),new Point(3,9),new Point(10,9)});
                    g.DrawLine(p,12,7,12,12);g.DrawLine(p,12,12,15,14);break;
                case Symbol.Copy:
                    using(var box=Round(8,7,13,15,3))g.DrawPath(p,box);
                    g.DrawArc(p,3,2,6,6,180,90);g.DrawLine(p,3,5,3,14);g.DrawLine(p,6,2,15,2);break;
                case Symbol.Settings:
                    for(int i=0;i<3;i++)
                    {
                        int cx=(i==1?15:8),cy=5+i*7;
                        g.DrawLine(p,2,cy,cx-2,cy);g.DrawLine(p,cx+2,cy,22,cy);g.DrawEllipse(p,cx-2,cy-2,4,4);
                    }
                    break;
                case Symbol.Tools:
                    g.DrawEllipse(p,3,3,13,13);g.DrawLine(p,15,15,21,21);break;
                case Symbol.Arrow:
                    g.DrawLines(p,new[]{new Point(9,5),new Point(16,12),new Point(9,19)});break;
                case Symbol.Info:
                    g.DrawEllipse(p,2,2,20,20); g.DrawLine(p,12,11,12,17);g.FillEllipse(fill,10.7f,6,2.6f,2.6f);break;
                case Symbol.Check:
                    g.DrawLines(p,new[]{new Point(4,12),new Point(10,18),new Point(20,6)});break;
            }
        }
        g.Restore(state);
    }
}

internal sealed class StoreButton : Button
{
    internal bool KeyboardFocus { get { return Focused && ShowFocusCues; } }
    internal StoreType Type;
    internal float ScaleFactor;
    internal Symbol Glyph;
    internal Kind Look;
    internal bool On;
    internal PawLight Light;
    bool hover,press;
    Timer glassTimer;
    float highlight;
    bool HasGlass { get { return Look==Kind.Selected || Look==Kind.Nav || Look==Kind.Refresh; } }
    void AnimateIcon()
    {
        if(!HasGlass || IsDisposed || Disposing) return;
        if(!SystemInformation.IsMenuAnimationEnabled || SystemInformation.HighContrast)
        {
            highlight=hover || KeyboardFocus?1:0;
            if(glassTimer!=null) glassTimer.Stop();
            Invalidate();
            return;
        }
        if(glassTimer==null)
        {
            glassTimer=new Timer {Interval=15};
            glassTimer.Tick+=delegate {
                if(Ease(ref highlight,hover || KeyboardFocus?1:0)) glassTimer.Stop();
                Invalidate();
            };
        }
        glassTimer.Start();
    }
    static bool Ease(ref float value,float target)
    {
        value+=(target-value)*.29f;
        if(Math.Abs(target-value)>.018f) return false;
        value=target;
        return true;
    }
    protected override void Dispose(bool disposing)
    {
        if(disposing && glassTimer!=null) glassTimer.Dispose();
        base.Dispose(disposing);
    }
    internal StoreButton()
    {
        FlatStyle=FlatStyle.Flat;
        FlatAppearance.BorderSize=0;
        SetStyle(ControlStyles.UserPaint|ControlStyles.Opaque|
            ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer,true);
        Cursor=Cursors.Hand;
        UseMnemonic=false;
        UseVisualStyleBackColor=false;
    }
    protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); hover=true;AnimateIcon();Invalidate(); }
    protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); hover=press=false;AnimateIcon();Invalidate(); }
    protected override void OnMouseDown(MouseEventArgs e) {base.OnMouseDown(e);press=e.Button==MouseButtons.Left;Invalidate();}
    protected override void OnMouseUp(MouseEventArgs e) {base.OnMouseUp(e);press=false;Invalidate();}
    protected override void OnKeyDown(KeyEventArgs e){base.OnKeyDown(e);if(e.KeyCode==Keys.Space) {press=true;Invalidate();}}
    protected override void OnKeyUp(KeyEventArgs e){base.OnKeyUp(e);press=false;Invalidate();}
    protected override void OnGotFocus(EventArgs e){base.OnGotFocus(e);if(KeyboardFocus)AnimateIcon();}
    protected override void OnLostFocus(EventArgs e){base.OnLostFocus(e);press=false;AnimateIcon();Invalidate();}
    void DrawAccent(Graphics g,float x,float y,float w,float h)
    {
        Color a=PaintKit.Rgb(press?0x4a5e78:hover?0x647793:0x5c708e);
        Color b=PaintKit.Rgb(press?0x3e5068:hover?0x556a86:0x4b5e7a);
        if(!Enabled) a=b=PaintKit.Rgb(0x384352);
        PaintKit.Gradient(g,a,b,x,y,w,h,h/2,65);
        PaintKit.Outline(g,Color.FromArgb(54,Color.White),x+.5f,y+.5f,w-1,h-1,h/2-.5f,1);
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g=e.Graphics;
        // ButtonBase skips OnPaintBackground. Always initialize the whole
        // buffer, including the corners outside the rounded outline.
        var window=Parent as StoreWindow;
        if(window!=null) window.PaintButtonBase(g,Bounds);
        else g.Clear(BackColor);
        var state=g.Save();
        g.SmoothingMode=SmoothingMode.AntiAlias;
        float u=ScaleFactor, w=Width/u, h=Height/u;
        g.ScaleTransform(u,u);
        if(Look==Kind.Refresh)
        {
            GlassIcon.Draw(g,Glyph,w/2,h/2,Enabled,press,KeyboardFocus,highlight);
            g.Restore(state);
            return;
        }
        bool nav=Look==Kind.Nav || Look==Kind.Selected || Look==Kind.Utility;
        bool primary=Look==Kind.Primary;
        bool selected=Look==Kind.Selected;
        bool overviewAction=Look==Kind.OverviewAction;
        bool glass=HasGlass;
        float radius=overviewAction || glass?14:nav?12:h/2;
        bool hot=Enabled && hover;
        if(primary) DrawAccent(g,0,0,w,h);
        else if(selected || Look==Kind.Row || overviewAction)
        {
            Color bg=selected ? PaintKit.Rgb(press?0x2e3039:hot?0x41444d:0x353740)
                : PaintKit.Rgb(press?0x28292f:hot?0x42454f:0x32343a);
            PaintKit.Fill(g,bg,0,0,w,h,radius);
            PaintKit.Outline(g,Color.FromArgb(13,Color.White),.5f,.5f,w-1,h-1,radius-.5f,1);
            if(Light!=null) Light.PaintButton(g,this,radius);
        }
        else if(hot || press) PaintKit.Fill(g,Color.FromArgb(press?29:16,Color.White),0,0,w,h,radius);
        Color ink=primary?Color.White:!Enabled?PaintKit.Muted:selected?PaintKit.Rgb(0xf6f7fb):PaintKit.Ink;
        float left=0, right=0;
        if(nav)
        {
            left=glass?62:50;right=6;
            if(glass) GlassIcon.Draw(g,Glyph,h/2,h/2,Enabled,press,false,highlight);
            else PaintKit.Icon(g,Glyph,PaintKit.Muted,14,(h-22)/2,22);
            if(Glyph==Symbol.Language)
            {
                right=27;
                PaintKit.Icon(g,Symbol.Arrow,PaintKit.Muted,w-27,(h-15)/2,15);
            }
        }
        else if(Look==Kind.Toggle)
        {
            left=10;right=58;
            if(On) DrawAccent(g,w-55,h/2-13,45,26);
            else PaintKit.Fill(g,PaintKit.Rgb(0x585960),w-55,h/2-13,45,26,13);
            PaintKit.Fill(g,Color.White,w-(On?34:53),h/2-11,22,22,11);
        }
        else if(Glyph!=Symbol.None)
        {
            left=21;
            PaintKit.Icon(g,Glyph,ink,16,(h-17)/2,17);
        }
        if(Focused && ShowFocusCues)
            PaintKit.Outline(g,primary?Color.White:PaintKit.Blue,2,2,w-4,h-4,radius-2,1.6f);
        g.Restore(state);
        Rectangle box=ClientRectangle;
        box.X=(int)(left*u);
        box.Width-=(int)((left+right)*u);
        float size=overviewAction?17:nav?15:primary?16:14;
        bool bold=overviewAction || primary || selected || Look==Kind.Toggle;
        Type.Draw(g,Text,box,size,bold,ink,!nav && Look!=Kind.Toggle);
    }
}
