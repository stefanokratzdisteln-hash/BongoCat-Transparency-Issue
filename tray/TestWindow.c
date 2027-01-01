#include <windows.h>
static LRESULT CALLBACK handler(HWND w,UINT msg,WPARAM wp,LPARAM lp) {
    if(msg==WM_CLOSE) {DestroyWindow(w);PostQuitMessage(27);return 0;}
    return DefWindowProcW(w,msg,wp,lp);
}
int WINAPI wWinMain(HINSTANCE h,HINSTANCE prev,PWSTR cmd,int show) {
    (void)prev;(void)show;
    WNDCLASSW c={0};
    c.hInstance=h;
    c.lpfnWndProc=handler;
    c.lpszClassName=*cmd?L"TrayTestOtherClass":L"UnityWndClass";
    if(!RegisterClassW(&c))return 1;
    HWND w=CreateWindowExW(WS_EX_TOOLWINDOW,c.lpszClassName,L"Bongo Cat Tray test only",
                          WS_POPUP,0,0,1,1,NULL,NULL,h,NULL);
    if(!w)return 2;
    MSG m;
    while(GetMessageW(&m,NULL,0,0)>0){
        TranslateMessage(&m); DispatchMessageW(&m);
    }
    return (int)m.wParam;
}
