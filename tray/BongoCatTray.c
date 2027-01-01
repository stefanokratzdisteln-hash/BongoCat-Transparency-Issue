// Local notification icon for a single already running Steam Bongo Cat instance.
#ifndef UNICODE
#define UNICODE
#endif
#define _UNICODE
#define _WIN32_WINNT 0x0601
#define WIN32_LEAN_AND_MEAN
#include <windows.h>
#include <shellapi.h>
#include <wchar.h>
#include <stdint.h>

enum { TRAY_MESSAGE = WM_APP + 49, EXIT_GAME = 1, MENU_WATCH = 3, RETRY_ICON = 4 };
static DWORD gamePid;
static HANDLE game;
static NOTIFYICONDATAW tray;
static UINT explorerRestarted;
static BOOL showingMenu;
static BOOL chinese;
static unsigned retries;
static const WCHAR className[] = L"BongoCatHover.LocalTray.3419430";

static BOOL decimal(const WCHAR *s, ULONGLONG *out) {
    ULONGLONG x = 0;
    if (!*s) return FALSE;
    for (; *s; ++s) {
        if (*s < L'0' || *s > L'9') return FALSE;
        unsigned digit = *s - L'0';
        if (x > (UINT64_MAX - digit) / 10) return FALSE;
        x = x * 10 + digit;
    }
    *out = x;
    return x != 0;
}

static BOOL running(void) {
    return WaitForSingleObject(game, 0) == WAIT_TIMEOUT;
}

// Never accept a window handle or close command from the command line.
static BOOL verifyGame(ULONGLONG stamp, WCHAR *path, DWORD capacity) {
    DWORD ownSession, gameSession;
    FILETIME created, ended, system, user;
    if (!ProcessIdToSessionId(GetCurrentProcessId(), &ownSession) ||
        !ProcessIdToSessionId(gamePid, &gameSession) || ownSession != gameSession ||
        !GetProcessTimes(game,&created,&ended,&system,&user) ||
        (((ULONGLONG)created.dwHighDateTime << 32) | created.dwLowDateTime) != stamp ||
        !QueryFullProcessImageNameW(game,0,path,&capacity)) return FALSE;
    const WCHAR suffix[] = L"\\steamapps\\common\\BongoCat\\BongoCat.exe";
    size_t n = wcslen(suffix);
    return capacity > n && !_wcsicmp(path + capacity - n, suffix) && running();
}

static BOOL isGameWindow(HWND w) {
    WCHAR name[80];
    DWORD pid = 0;
    return w && GetWindowThreadProcessId(w,&pid) && pid == gamePid &&
           !GetWindow(w,GW_OWNER) && GetClassNameW(w,name,80) &&
           !wcscmp(name,L"UnityWndClass");
}

static BOOL CALLBACK findWindow(HWND w, LPARAM result) {
    if (!isGameWindow(w)) return TRUE;
    *(HWND *)result = w;
    return FALSE;
}

static void requestExit(void) {
    HWND w = NULL;
    if (!running()) return;
    EnumWindows(findWindow,(LPARAM)&w);
    if (!running()) return;
    // WM_CLOSE lets Unity save its state. Never terminate a process.
    if (isGameWindow(w) && PostMessageW(w,WM_CLOSE,0,0)) return;
    NOTIFYICONDATAW warning = tray;
    warning.uFlags = NIF_INFO;
    warning.dwInfoFlags = NIIF_WARNING;
    lstrcpyW(warning.szInfoTitle,L"Bongo Cat");
    lstrcpyW(warning.szInfo,chinese ? L"无法请求游戏退出。请在游戏设置中退出。" :
             L"Could not close the game. Use the exit button in Bongo Cat's settings.");
    Shell_NotifyIconW(NIM_MODIFY,&warning);
}

static BOOL installIcon(void) {
    if (!Shell_NotifyIconW(NIM_ADD,&tray)) return FALSE;
    tray.uVersion = NOTIFYICON_VERSION_4;
    Shell_NotifyIconW(NIM_SETVERSION,&tray);
    return TRUE;
}

static void addOrRetry(HWND w) {
    if (installIcon()) {
        KillTimer(w,RETRY_ICON);
        retries = 0;
    } else if (++retries > 20 || !SetTimer(w,RETRY_ICON,1000,NULL)) {
        PostQuitMessage(0);
    }
}

static void popup(HWND w, POINT p) {
    if (!running() || showingMenu) return;
    HMENU menu = CreatePopupMenu();
    if (!menu) return;
    if (!AppendMenuW(menu,MF_STRING,EXIT_GAME,chinese ? L"退出 Bongo Cat" : L"Exit Bongo Cat")) {
        DestroyMenu(menu);
        return;
    }
    if (p.x == -1 && p.y == -1) GetCursorPos(&p);
    showingMenu = TRUE;
    SetForegroundWindow(w);
    // TrackPopupMenu runs its own message loop while the menu is visible.
    SetTimer(w,MENU_WATCH,400,NULL);
    UINT selected = (UINT)TrackPopupMenuEx(menu,TPM_RIGHTBUTTON | TPM_NONOTIFY |
        TPM_RETURNCMD | TPM_RIGHTALIGN | TPM_BOTTOMALIGN,p.x,p.y,w,NULL);
    KillTimer(w,MENU_WATCH);
    DestroyMenu(menu);
    showingMenu = FALSE;
    PostMessageW(w,WM_NULL,0,0);
    Shell_NotifyIconW(NIM_SETFOCUS,&tray);
    if (selected == EXIT_GAME) requestExit();
}

static LRESULT CALLBACK proc(HWND w,UINT msg,WPARAM wp,LPARAM lp) {
    if (explorerRestarted && msg == explorerRestarted) {
        if (showingMenu) EndMenu();
        addOrRetry(w);
        return 0;
    }
    switch (msg) {
    case TRAY_MESSAGE: {
        UINT event = LOWORD(lp);
        POINT p = { (SHORT)LOWORD(wp), (SHORT)HIWORD(wp) };
        if (event == WM_RBUTTONUP && HIWORD(lp) == 0) {
            GetCursorPos(&p);
            popup(w,p);
        } else if (event == WM_CONTEXTMENU || event == NIN_KEYSELECT) {
            popup(w,p);
        }
        return 0;
    }
    case WM_TIMER:
        if (wp == MENU_WATCH && !running()) EndMenu();
        if (wp == RETRY_ICON) addOrRetry(w);
        return 0;
    case WM_CLOSE:
        if (showingMenu) EndMenu();
        PostQuitMessage(0);
        return 0;
    default:
        return DefWindowProcW(w,msg,wp,lp);
    }
}

static int serve(HINSTANCE app, const WCHAR *path) {
    WNDCLASSW wc = {0};
    wc.lpfnWndProc=proc; wc.hInstance=app; wc.lpszClassName=className;
    if (!RegisterClassW(&wc)) return 5;
    HWND w = CreateWindowExW(WS_EX_TOOLWINDOW,className,L"Bongo Cat Tray",
        WS_POPUP,0,0,0,0,NULL,NULL,app,NULL);
    if (!w) return 6;
    HICON icon = NULL;
    ExtractIconExW(path,0,NULL,&icon,1);
    tray.cbSize = sizeof(tray);
    tray.hWnd = w;
    tray.uID = 1;
    tray.uFlags = NIF_ICON | NIF_MESSAGE | NIF_TIP | NIF_SHOWTIP;
    tray.uCallbackMessage = TRAY_MESSAGE;
    tray.hIcon = icon ? icon : LoadIconW(NULL,IDI_APPLICATION);
    lstrcpyW(tray.szTip,L"Bongo Cat");
    explorerRestarted=RegisterWindowMessageW(L"TaskbarCreated");
    addOrRetry(w);
    for (;;) {
        DWORD result = MsgWaitForMultipleObjectsEx(1,&game,INFINITE,QS_ALLINPUT,MWMO_INPUTAVAILABLE);
        if (result != WAIT_OBJECT_0 + 1) break;
        MSG m;
        while (PeekMessageW(&m,NULL,0,0,PM_REMOVE)) {
            if (m.message == WM_QUIT) goto done;
            TranslateMessage(&m);
            DispatchMessageW(&m);
        }
    }
done:
    Shell_NotifyIconW(NIM_DELETE,&tray);
    if (icon) DestroyIcon(icon);
    DestroyWindow(w);
    return 0;
}

int WINAPI wWinMain(HINSTANCE app,HINSTANCE prev,PWSTR tail,int show) {
    (void)prev; (void)tail; (void)show;
    int argc = 0;
    LPWSTR *args = CommandLineToArgvW(GetCommandLineW(),&argc);
    ULONGLONG pid, stamp;
    BOOL ok = args && argc == 3 && decimal(args[1],&pid) && pid <= MAXDWORD &&
              decimal(args[2],&stamp);
    if (args) LocalFree(args);
    if (!ok) return 2;
    chinese = PRIMARYLANGID(GetUserDefaultUILanguage()) == LANG_CHINESE;
    gamePid = (DWORD)pid;
    game = OpenProcess(SYNCHRONIZE|PROCESS_QUERY_LIMITED_INFORMATION,FALSE,gamePid);
    if (!game) return 3;
    static WCHAR image[32768];
    if (!verifyGame(stamp,image,32768)) {CloseHandle(game);return 3;}
    WCHAR mutexName[100];
    wsprintfW(mutexName,L"Local\\BongoCatHover.Tray.3419430.%lu",gamePid);
    HANDLE guard = CreateMutexW(NULL,FALSE,mutexName);
    BOOL unique = guard && GetLastError() != ERROR_ALREADY_EXISTS;
    int result = unique ? serve(app,image) : 4;
    if (guard) CloseHandle(guard);
    CloseHandle(game);
    return result;
}
