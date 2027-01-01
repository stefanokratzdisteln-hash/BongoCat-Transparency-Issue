using System;
using System.Runtime.InteropServices;
using System.Text;
public static class InspectTray {
    public delegate bool EnumCallback(IntPtr window, IntPtr context);
    [DllImport("user32.dll")] static extern bool EnumWindows(EnumCallback cb, IntPtr l);
    [DllImport("user32.dll")] static extern int GetWindowThreadProcessId(IntPtr w, out int pid);
    [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern int GetClassName(IntPtr w,StringBuilder text,int n);
    [DllImport("user32.dll",CharSet=CharSet.Unicode)] public static extern bool PostMessage(IntPtr w,uint msg,IntPtr wp,IntPtr lp);
    [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern IntPtr SendMessage(IntPtr w,uint msg,IntPtr wp,IntPtr lp);
    [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern int GetMenuString(IntPtr menu,int id,StringBuilder text,int n,int f);
    [DllImport("user32.dll")] static extern int GetMenuItemCount(IntPtr menu);
    [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr w);
    [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] public static extern bool GetMenuItemRect(IntPtr owner,IntPtr menu,uint index,out Rect r);
    [DllImport("user32.dll")] public static extern IntPtr SetThreadDpiAwarenessContext(IntPtr ctx);
    [DllImport("user32.dll")] public static extern bool GetCursorPos(out Pt p);
    [DllImport("user32.dll")] public static extern bool SetCursorPos(int x,int y);
    [DllImport("user32.dll")] public static extern IntPtr WindowFromPoint(Pt p);
    [DllImport("user32.dll")] public static extern void mouse_event(uint flags,int x,int y,int data,IntPtr extra);
    [DllImport("user32.dll")] public static extern short GetAsyncKeyState(int key);
    [StructLayout(LayoutKind.Sequential)] public struct Rect {public int x,y,right,bottom;}
    [StructLayout(LayoutKind.Sequential)] public struct Pt {public int x,y;}
    [StructLayout(LayoutKind.Sequential)] struct Identity {public int size;public IntPtr hWnd;public uint id;public Guid guid;}
    [DllImport("shell32.dll")] static extern int Shell_NotifyIconGetRect(ref Identity i, out Rect r);
    public static bool HasIcon(IntPtr h){
        Identity i=new Identity {size=Marshal.SizeOf(typeof(Identity)),hWnd=h,id=1};
        Rect r; return Shell_NotifyIconGetRect(ref i,out r)==0;
    }
    public static IntPtr Find(int target, string name) {
        IntPtr found=IntPtr.Zero;
        EnumWindows(delegate(IntPtr w,IntPtr l){
            int pid;
            GetWindowThreadProcessId(w,out pid);
            if(pid!=target)return true;
            var title=new StringBuilder(128);
            GetClassName(w,title,128);
            if(title.ToString()!=name)return true;
            found=w;return false;
        },IntPtr.Zero);
        return found;
    }
    public static IntPtr Menu(IntPtr w) {return SendMessage(w,0x1E1,IntPtr.Zero,IntPtr.Zero);}
    public static string Text(IntPtr w) {
        IntPtr m=Menu(w);
        if(m==IntPtr.Zero || GetMenuItemCount(m)!=1)return "";
        var b=new StringBuilder(128);
        GetMenuString(m,0,b,128,0x400);
        return b.ToString();
    }
}
