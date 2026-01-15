using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Recom.Core.Utils
{
    public static class NativeMethods
    {
        public static Action<Exception> ExceptionCatchingHandler;
        
        public static void CatchException(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                ExceptionCatchingHandler?.Invoke(ex);
                throw;
            }
        }
        
        public static T CatchException<T>(Func<T> action)
        {
            try
            {
                return action();
            }
            catch (Exception ex)
            {
                ExceptionCatchingHandler?.Invoke(ex);
                throw;
            }
        }
        
        public static List<KeyValuePair<int, string>> MessageIdToNameSource = new List<KeyValuePair<int, string>>()
        {
            #region MessageIdToName
            new KeyValuePair<int, string>(0, "WM_NULL"),
            new KeyValuePair<int, string>(1, "WM_CREATE"),
            new KeyValuePair<int, string>(2, "WM_DESTROY"),
            new KeyValuePair<int, string>(3, "WM_MOVE"),
            new KeyValuePair<int, string>(5, "WM_SIZE"),
            new KeyValuePair<int, string>(6, "WM_ACTIVATE"),
            new KeyValuePair<int, string>(7, "WM_SETFOCUS"),
            new KeyValuePair<int, string>(8, "WM_KILLFOCUS"),
            new KeyValuePair<int, string>(10, "WM_ENABLE"),
            new KeyValuePair<int, string>(11, "WM_SETREDRAW"),
            new KeyValuePair<int, string>(12, "WM_SETTEXT"),
            new KeyValuePair<int, string>(13, "WM_GETTEXT"),
            new KeyValuePair<int, string>(14, "WM_GETTEXTLENGTH"),
            new KeyValuePair<int, string>(15, "WM_PAINT"),
            new KeyValuePair<int, string>(16, "WM_CLOSE"),
            new KeyValuePair<int, string>(17, "WM_QUERYENDSESSION"),
            new KeyValuePair<int, string>(18, "WM_QUIT"),
            new KeyValuePair<int, string>(19, "WM_QUERYOPEN"),
            new KeyValuePair<int, string>(20, "WM_ERASEBKGND"),
            new KeyValuePair<int, string>(21, "WM_SYSCOLORCHANGE"),
            new KeyValuePair<int, string>(22, "WM_ENDSESSION"),
            new KeyValuePair<int, string>(24, "WM_SHOWWINDOW"),
            new KeyValuePair<int, string>(25, "WM_CTLCOLOR"),
            new KeyValuePair<int, string>(26, "WM_WININICHANGE"),
            new KeyValuePair<int, string>(27, "WM_DEVMODECHANGE"),
            new KeyValuePair<int, string>(28, "WM_ACTIVATEAPP"),
            new KeyValuePair<int, string>(29, "WM_FONTCHANGE"),
            new KeyValuePair<int, string>(30, "WM_TIMECHANGE"),
            new KeyValuePair<int, string>(31, "WM_CANCELMODE"),
            new KeyValuePair<int, string>(32, "WM_SETCURSOR"),
            new KeyValuePair<int, string>(33, "WM_MOUSEACTIVATE"),
            new KeyValuePair<int, string>(34, "WM_CHILDACTIVATE"),
            new KeyValuePair<int, string>(35, "WM_QUEUESYNC"),
            new KeyValuePair<int, string>(36, "WM_GETMINMAXINFO"),
            new KeyValuePair<int, string>(38, "WM_PAINTICON"),
            new KeyValuePair<int, string>(39, "WM_ICONERASEBKGND"),
            new KeyValuePair<int, string>(40, "WM_NEXTDLGCTL"),
            new KeyValuePair<int, string>(42, "WM_SPOOLERSTATUS"),
            new KeyValuePair<int, string>(43, "WM_DRAWITEM"),
            new KeyValuePair<int, string>(44, "WM_MEASUREITEM"),
            new KeyValuePair<int, string>(45, "WM_DELETEITEM"),
            new KeyValuePair<int, string>(46, "WM_VKEYTOITEM"),
            new KeyValuePair<int, string>(47, "WM_CHARTOITEM"),
            new KeyValuePair<int, string>(48, "WM_SETFONT"),
            new KeyValuePair<int, string>(49, "WM_GETFONT"),
            new KeyValuePair<int, string>(50, "WM_SETHOTKEY"),
            new KeyValuePair<int, string>(51, "WM_GETHOTKEY"),
            new KeyValuePair<int, string>(55, "WM_QUERYDRAGICON"),
            new KeyValuePair<int, string>(57, "WM_COMPAREITEM"),
            new KeyValuePair<int, string>(61, "WM_GETOBJECT"),
            new KeyValuePair<int, string>(65, "WM_COMPACTING"),
            new KeyValuePair<int, string>(68, "WM_COMMNOTIFY"),
            new KeyValuePair<int, string>(70, "WM_WINDOWPOSCHANGING"),
            new KeyValuePair<int, string>(71, "WM_WINDOWPOSCHANGED"),
            new KeyValuePair<int, string>(72, "WM_POWER"),
            new KeyValuePair<int, string>(73, "WM_COPYGLOBALDATA"),
            new KeyValuePair<int, string>(74, "WM_COPYDATA"),
            new KeyValuePair<int, string>(75, "WM_CANCELJOURNAL"),
            new KeyValuePair<int, string>(78, "WM_NOTIFY"),
            new KeyValuePair<int, string>(80, "WM_INPUTLANGCHANGEREQUEST"),
            new KeyValuePair<int, string>(81, "WM_INPUTLANGCHANGE"),
            new KeyValuePair<int, string>(82, "WM_TCARD"),
            new KeyValuePair<int, string>(83, "WM_HELP"),
            new KeyValuePair<int, string>(84, "WM_USERCHANGED"),
            new KeyValuePair<int, string>(85, "WM_NOTIFYFORMAT"),
            new KeyValuePair<int, string>(123, "WM_CONTEXTMENU"),
            new KeyValuePair<int, string>(124, "WM_STYLECHANGING"),
            new KeyValuePair<int, string>(125, "WM_STYLECHANGED"),
            new KeyValuePair<int, string>(126, "WM_DISPLAYCHANGE"),
            new KeyValuePair<int, string>(127, "WM_GETICON"),
            new KeyValuePair<int, string>(128, "WM_SETICON"),
            new KeyValuePair<int, string>(129, "WM_NCCREATE"),
            new KeyValuePair<int, string>(130, "WM_NCDESTROY"),
            new KeyValuePair<int, string>(131, "WM_NCCALCSIZE"),
            new KeyValuePair<int, string>(132, "WM_NCHITTEST"),
            new KeyValuePair<int, string>(133, "WM_NCPAINT"),
            new KeyValuePair<int, string>(134, "WM_NCACTIVATE"),
            new KeyValuePair<int, string>(135, "WM_GETDLGCODE"),
            new KeyValuePair<int, string>(136, "WM_SYNCPAINT"),
            new KeyValuePair<int, string>(160, "WM_NCMOUSEMOVE"),
            new KeyValuePair<int, string>(161, "WM_NCLBUTTONDOWN"),
            new KeyValuePair<int, string>(162, "WM_NCLBUTTONUP"),
            new KeyValuePair<int, string>(163, "WM_NCLBUTTONDBLCLK"),
            new KeyValuePair<int, string>(164, "WM_NCRBUTTONDOWN"),
            new KeyValuePair<int, string>(165, "WM_NCRBUTTONUP"),
            new KeyValuePair<int, string>(166, "WM_NCRBUTTONDBLCLK"),
            new KeyValuePair<int, string>(167, "WM_NCMBUTTONDOWN"),
            new KeyValuePair<int, string>(168, "WM_NCMBUTTONUP"),
            new KeyValuePair<int, string>(169, "WM_NCMBUTTONDBLCLK"),
            new KeyValuePair<int, string>(171, "WM_NCXBUTTONDOWN"),
            new KeyValuePair<int, string>(172, "WM_NCXBUTTONUP"),
            new KeyValuePair<int, string>(173, "WM_NCXBUTTONDBLCLK"),
            new KeyValuePair<int, string>(176, "EM_GETSEL"),
            new KeyValuePair<int, string>(177, "EM_SETSEL"),
            new KeyValuePair<int, string>(178, "EM_GETRECT"),
            new KeyValuePair<int, string>(179, "EM_SETRECT"),
            new KeyValuePair<int, string>(180, "EM_SETRECTNP"),
            new KeyValuePair<int, string>(181, "EM_SCROLL"),
            new KeyValuePair<int, string>(182, "EM_LINESCROLL"),
            new KeyValuePair<int, string>(183, "EM_SCROLLCARET"),
            new KeyValuePair<int, string>(185, "EM_GETMODIFY"),
            new KeyValuePair<int, string>(187, "EM_SETMODIFY"),
            new KeyValuePair<int, string>(188, "EM_GETLINECOUNT"),
            new KeyValuePair<int, string>(189, "EM_LINEINDEX"),
            new KeyValuePair<int, string>(190, "EM_SETHANDLE"),
            new KeyValuePair<int, string>(191, "EM_GETHANDLE"),
            new KeyValuePair<int, string>(192, "EM_GETTHUMB"),
            new KeyValuePair<int, string>(193, "EM_LINELENGTH"),
            new KeyValuePair<int, string>(194, "EM_REPLACESEL"),
            new KeyValuePair<int, string>(195, "EM_SETFONT"),
            new KeyValuePair<int, string>(196, "EM_GETLINE"),
            new KeyValuePair<int, string>(197, "EM_LIMITTEXT"),
            new KeyValuePair<int, string>(197, "EM_SETLIMITTEXT"),
            new KeyValuePair<int, string>(198, "EM_CANUNDO"),
            new KeyValuePair<int, string>(199, "EM_UNDO"),
            new KeyValuePair<int, string>(200, "EM_FMTLINES"),
            new KeyValuePair<int, string>(201, "EM_LINEFROMCHAR"),
            new KeyValuePair<int, string>(202, "EM_SETWORDBREAK"),
            new KeyValuePair<int, string>(203, "EM_SETTABSTOPS"),
            new KeyValuePair<int, string>(204, "EM_SETPASSWORDCHAR"),
            new KeyValuePair<int, string>(205, "EM_EMPTYUNDOBUFFER"),
            new KeyValuePair<int, string>(206, "EM_GETFIRSTVISIBLELINE"),
            new KeyValuePair<int, string>(207, "EM_SETREADONLY"),
            new KeyValuePair<int, string>(209, "EM_SETWORDBREAKPROC"),
            new KeyValuePair<int, string>(209, "EM_GETWORDBREAKPROC"),
            new KeyValuePair<int, string>(210, "EM_GETPASSWORDCHAR"),
            new KeyValuePair<int, string>(211, "EM_SETMARGINS"),
            new KeyValuePair<int, string>(212, "EM_GETMARGINS"),
            new KeyValuePair<int, string>(213, "EM_GETLIMITTEXT"),
            new KeyValuePair<int, string>(214, "EM_POSFROMCHAR"),
            new KeyValuePair<int, string>(215, "EM_CHARFROMPOS"),
            new KeyValuePair<int, string>(216, "EM_SETIMESTATUS"),
            new KeyValuePair<int, string>(217, "EM_GETIMESTATUS"),
            new KeyValuePair<int, string>(224, "SBM_SETPOS"),
            new KeyValuePair<int, string>(225, "SBM_GETPOS"),
            new KeyValuePair<int, string>(226, "SBM_SETRANGE"),
            new KeyValuePair<int, string>(227, "SBM_GETRANGE"),
            new KeyValuePair<int, string>(228, "SBM_ENABLE_ARROWS"),
            new KeyValuePair<int, string>(230, "SBM_SETRANGEREDRAW"),
            new KeyValuePair<int, string>(233, "SBM_SETSCROLLINFO"),
            new KeyValuePair<int, string>(234, "SBM_GETSCROLLINFO"),
            new KeyValuePair<int, string>(235, "SBM_GETSCROLLBARINFO"),
            new KeyValuePair<int, string>(240, "BM_GETCHECK"),
            new KeyValuePair<int, string>(241, "BM_SETCHECK"),
            new KeyValuePair<int, string>(242, "BM_GETSTATE"),
            new KeyValuePair<int, string>(243, "BM_SETSTATE"),
            new KeyValuePair<int, string>(244, "BM_SETSTYLE"),
            new KeyValuePair<int, string>(245, "BM_CLICK"),
            new KeyValuePair<int, string>(246, "BM_GETIMAGE"),
            new KeyValuePair<int, string>(247, "BM_SETIMAGE"),
            new KeyValuePair<int, string>(248, "BM_SETDONTCLICK"),
            new KeyValuePair<int, string>(255, "WM_INPUT"),
            new KeyValuePair<int, string>(256, "WM_KEYDOWN"),
            new KeyValuePair<int, string>(256, "WM_KEYFIRST"),
            new KeyValuePair<int, string>(257, "WM_KEYUP"),
            new KeyValuePair<int, string>(258, "WM_CHAR"),
            new KeyValuePair<int, string>(259, "WM_DEADCHAR"),
            new KeyValuePair<int, string>(260, "WM_SYSKEYDOWN"),
            new KeyValuePair<int, string>(261, "WM_SYSKEYUP"),
            new KeyValuePair<int, string>(262, "WM_SYSCHAR"),
            new KeyValuePair<int, string>(263, "WM_SYSDEADCHAR"),
            new KeyValuePair<int, string>(264, "WM_KEYLAST"),
            new KeyValuePair<int, string>(265, "WM_UNICHAR"),
            new KeyValuePair<int, string>(265, "WM_WNT_CONVERTREQUESTEX"),
            new KeyValuePair<int, string>(266, "WM_CONVERTREQUEST"),
            new KeyValuePair<int, string>(267, "WM_CONVERTRESULT"),
            new KeyValuePair<int, string>(268, "WM_INTERIM"),
            new KeyValuePair<int, string>(269, "WM_IME_STARTCOMPOSITION"),
            new KeyValuePair<int, string>(270, "WM_IME_ENDCOMPOSITION"),
            new KeyValuePair<int, string>(271, "WM_IME_COMPOSITION"),
            new KeyValuePair<int, string>(271, "WM_IME_KEYLAST"),
            new KeyValuePair<int, string>(272, "WM_INITDIALOG"),
            new KeyValuePair<int, string>(273, "WM_COMMAND"),
            new KeyValuePair<int, string>(274, "WM_SYSCOMMAND"),
            new KeyValuePair<int, string>(275, "WM_TIMER"),
            new KeyValuePair<int, string>(276, "WM_HSCROLL"),
            new KeyValuePair<int, string>(277, "WM_VSCROLL"),
            new KeyValuePair<int, string>(278, "WM_INITMENU"),
            new KeyValuePair<int, string>(279, "WM_INITMENUPOPUP"),
            new KeyValuePair<int, string>(280, "WM_SYSTIMER"),
            new KeyValuePair<int, string>(287, "WM_MENUSELECT"),
            new KeyValuePair<int, string>(288, "WM_MENUCHAR"),
            new KeyValuePair<int, string>(289, "WM_ENTERIDLE"),
            new KeyValuePair<int, string>(290, "WM_MENURBUTTONUP"),
            new KeyValuePair<int, string>(291, "WM_MENUDRAG"),
            new KeyValuePair<int, string>(292, "WM_MENUGETOBJECT"),
            new KeyValuePair<int, string>(293, "WM_UNINITMENUPOPUP"),
            new KeyValuePair<int, string>(294, "WM_MENUCOMMAND"),
            new KeyValuePair<int, string>(295, "WM_CHANGEUISTATE"),
            new KeyValuePair<int, string>(296, "WM_UPDATEUISTATE"),
            new KeyValuePair<int, string>(297, "WM_QUERYUISTATE"),
            new KeyValuePair<int, string>(306, "WM_CTLCOLORMSGBOX"),
            new KeyValuePair<int, string>(307, "WM_CTLCOLOREDIT"),
            new KeyValuePair<int, string>(308, "WM_CTLCOLORLISTBOX"),
            new KeyValuePair<int, string>(309, "WM_CTLCOLORBTN"),
            new KeyValuePair<int, string>(310, "WM_CTLCOLORDLG"),
            new KeyValuePair<int, string>(311, "WM_CTLCOLORSCROLLBAR"),
            new KeyValuePair<int, string>(312, "WM_CTLCOLORSTATIC"),
            new KeyValuePair<int, string>(512, "WM_MOUSEFIRST"),
            new KeyValuePair<int, string>(512, "WM_MOUSEMOVE"),
            new KeyValuePair<int, string>(513, "WM_LBUTTONDOWN"),
            new KeyValuePair<int, string>(514, "WM_LBUTTONUP"),
            new KeyValuePair<int, string>(515, "WM_LBUTTONDBLCLK"),
            new KeyValuePair<int, string>(516, "WM_RBUTTONDOWN"),
            new KeyValuePair<int, string>(517, "WM_RBUTTONUP"),
            new KeyValuePair<int, string>(518, "WM_RBUTTONDBLCLK"),
            new KeyValuePair<int, string>(519, "WM_MBUTTONDOWN"),
            new KeyValuePair<int, string>(520, "WM_MBUTTONUP"),
            new KeyValuePair<int, string>(521, "WM_MBUTTONDBLCLK"),
            new KeyValuePair<int, string>(521, "WM_MOUSELAST"),
            new KeyValuePair<int, string>(522, "WM_MOUSEWHEEL"),
            new KeyValuePair<int, string>(523, "WM_XBUTTONDOWN"),
            new KeyValuePair<int, string>(524, "WM_XBUTTONUP"),
            new KeyValuePair<int, string>(525, "WM_XBUTTONDBLCLK"),
            new KeyValuePair<int, string>(528, "WM_PARENTNOTIFY"),
            new KeyValuePair<int, string>(529, "WM_ENTERMENULOOP"),
            new KeyValuePair<int, string>(530, "WM_EXITMENULOOP"),
            new KeyValuePair<int, string>(531, "WM_NEXTMENU"),
            new KeyValuePair<int, string>(532, "WM_SIZING"),
            new KeyValuePair<int, string>(533, "WM_CAPTURECHANGED"),
            new KeyValuePair<int, string>(534, "WM_MOVING"),
            new KeyValuePair<int, string>(536, "WM_POWERBROADCAST"),
            new KeyValuePair<int, string>(537, "WM_DEVICECHANGE"),
            new KeyValuePair<int, string>(544, "WM_MDICREATE"),
            new KeyValuePair<int, string>(545, "WM_MDIDESTROY"),
            new KeyValuePair<int, string>(546, "WM_MDIACTIVATE"),
            new KeyValuePair<int, string>(547, "WM_MDIRESTORE"),
            new KeyValuePair<int, string>(548, "WM_MDINEXT"),
            new KeyValuePair<int, string>(549, "WM_MDIMAXIMIZE"),
            new KeyValuePair<int, string>(550, "WM_MDITILE"),
            new KeyValuePair<int, string>(551, "WM_MDICASCADE"),
            new KeyValuePair<int, string>(552, "WM_MDIICONARRANGE"),
            new KeyValuePair<int, string>(553, "WM_MDIGETACTIVE"),
            new KeyValuePair<int, string>(560, "WM_MDISETMENU"),
            new KeyValuePair<int, string>(561, "WM_ENTERSIZEMOVE"),
            new KeyValuePair<int, string>(562, "WM_EXITSIZEMOVE"),
            new KeyValuePair<int, string>(563, "WM_DROPFILES"),
            new KeyValuePair<int, string>(564, "WM_MDIREFRESHMENU"),
            new KeyValuePair<int, string>(640, "WM_IME_REPORT"),
            new KeyValuePair<int, string>(641, "WM_IME_SETCONTEXT"),
            new KeyValuePair<int, string>(642, "WM_IME_NOTIFY"),
            new KeyValuePair<int, string>(643, "WM_IME_CONTROL"),
            new KeyValuePair<int, string>(644, "WM_IME_COMPOSITIONFULL"),
            new KeyValuePair<int, string>(645, "WM_IME_SELECT"),
            new KeyValuePair<int, string>(646, "WM_IME_CHAR"),
            new KeyValuePair<int, string>(648, "WM_IME_REQUEST"),
            new KeyValuePair<int, string>(656, "WM_IMEKEYDOWN"),
            new KeyValuePair<int, string>(656, "WM_IME_KEYDOWN"),
            new KeyValuePair<int, string>(657, "WM_IMEKEYUP"),
            new KeyValuePair<int, string>(657, "WM_IME_KEYUP"),
            new KeyValuePair<int, string>(672, "WM_NCMOUSEHOVER"),
            new KeyValuePair<int, string>(673, "WM_MOUSEHOVER"),
            new KeyValuePair<int, string>(674, "WM_NCMOUSELEAVE"),
            new KeyValuePair<int, string>(675, "WM_MOUSELEAVE"),
            new KeyValuePair<int, string>(768, "WM_CUT"),
            new KeyValuePair<int, string>(769, "WM_COPY"),
            new KeyValuePair<int, string>(770, "WM_PASTE"),
            new KeyValuePair<int, string>(771, "WM_CLEAR"),
            new KeyValuePair<int, string>(772, "WM_UNDO"),
            new KeyValuePair<int, string>(773, "WM_RENDERFORMAT"),
            new KeyValuePair<int, string>(774, "WM_RENDERALLFORMATS"),
            new KeyValuePair<int, string>(775, "WM_DESTROYCLIPBOARD"),
            new KeyValuePair<int, string>(776, "WM_DRAWCLIPBOARD"),
            new KeyValuePair<int, string>(777, "WM_PAINTCLIPBOARD"),
            new KeyValuePair<int, string>(778, "WM_VSCROLLCLIPBOARD"),
            new KeyValuePair<int, string>(779, "WM_SIZECLIPBOARD"),
            new KeyValuePair<int, string>(780, "WM_ASKCBFORMATNAME"),
            new KeyValuePair<int, string>(781, "WM_CHANGECBCHAIN"),
            new KeyValuePair<int, string>(782, "WM_HSCROLLCLIPBOARD"),
            new KeyValuePair<int, string>(783, "WM_QUERYNEWPALETTE"),
            new KeyValuePair<int, string>(784, "WM_PALETTEISCHANGING"),
            new KeyValuePair<int, string>(785, "WM_PALETTECHANGED"),
            new KeyValuePair<int, string>(786, "WM_HOTKEY"),
            new KeyValuePair<int, string>(791, "WM_PRINT"),
            new KeyValuePair<int, string>(792, "WM_PRINTCLIENT"),
            new KeyValuePair<int, string>(793, "WM_APPCOMMAND"),
            new KeyValuePair<int, string>(856, "WM_HANDHELDFIRST"),
            new KeyValuePair<int, string>(863, "WM_HANDHELDLAST"),
            new KeyValuePair<int, string>(864, "WM_AFXFIRST"),
            new KeyValuePair<int, string>(895, "WM_AFXLAST"),
            new KeyValuePair<int, string>(896, "WM_PENWINFIRST"),
            new KeyValuePair<int, string>(897, "WM_RCRESULT"),
            new KeyValuePair<int, string>(898, "WM_HOOKRCRESULT"),
            new KeyValuePair<int, string>(899, "WM_GLOBALRCCHANGE"),
            new KeyValuePair<int, string>(899, "WM_PENMISCINFO"),
            new KeyValuePair<int, string>(900, "WM_SKB"),
            new KeyValuePair<int, string>(901, "WM_HEDITCTL"),
            new KeyValuePair<int, string>(901, "WM_PENCTL"),
            new KeyValuePair<int, string>(902, "WM_PENMISC"),
            new KeyValuePair<int, string>(903, "WM_CTLINIT"),
            new KeyValuePair<int, string>(904, "WM_PENEVENT"),
            new KeyValuePair<int, string>(911, "WM_PENWINLAST"),
            new KeyValuePair<int, string>(1024, "DDM_SETFMT"),
            new KeyValuePair<int, string>(1024, "DM_GETDEFID"),
            new KeyValuePair<int, string>(1024, "NIN_SELECT"),
            new KeyValuePair<int, string>(1024, "TBM_GETPOS"),
            new KeyValuePair<int, string>(1024, "WM_PSD_PAGESETUPDLG"),
            new KeyValuePair<int, string>(1024, "WM_USER"),
            new KeyValuePair<int, string>(1025, "CBEM_INSERTITEMA"),
            new KeyValuePair<int, string>(1025, "DDM_DRAW"),
            new KeyValuePair<int, string>(1025, "DM_SETDEFID"),
            new KeyValuePair<int, string>(1025, "HKM_SETHOTKEY"),
            new KeyValuePair<int, string>(1025, "PBM_SETRANGE"),
            new KeyValuePair<int, string>(1025, "RB_INSERTBANDA"),
            new KeyValuePair<int, string>(1025, "SB_SETTEXTA"),
            new KeyValuePair<int, string>(1025, "TB_ENABLEBUTTON"),
            new KeyValuePair<int, string>(1025, "TBM_GETRANGEMIN"),
            new KeyValuePair<int, string>(1025, "TTM_ACTIVATE"),
            new KeyValuePair<int, string>(1025, "WM_CHOOSEFONT_GETLOGFONT"),
            new KeyValuePair<int, string>(1025, "WM_PSD_FULLPAGERECT"),
            new KeyValuePair<int, string>(1026, "CBEM_SETIMAGELIST"),
            new KeyValuePair<int, string>(1026, "DDM_CLOSE"),
            new KeyValuePair<int, string>(1026, "DM_REPOSITION"),
            new KeyValuePair<int, string>(1026, "HKM_GETHOTKEY"),
            new KeyValuePair<int, string>(1026, "PBM_SETPOS"),
            new KeyValuePair<int, string>(1026, "RB_DELETEBAND"),
            new KeyValuePair<int, string>(1026, "SB_GETTEXTA"),
            new KeyValuePair<int, string>(1026, "TB_CHECKBUTTON"),
            new KeyValuePair<int, string>(1026, "TBM_GETRANGEMAX"),
            new KeyValuePair<int, string>(1026, "WM_PSD_MINMARGINRECT"),
            new KeyValuePair<int, string>(1027, "CBEM_GETIMAGELIST"),
            new KeyValuePair<int, string>(1027, "DDM_BEGIN"),
            new KeyValuePair<int, string>(1027, "HKM_SETRULES"),
            new KeyValuePair<int, string>(1027, "PBM_DELTAPOS"),
            new KeyValuePair<int, string>(1027, "RB_GETBARINFO"),
            new KeyValuePair<int, string>(1027, "SB_GETTEXTLENGTHA"),
            new KeyValuePair<int, string>(1027, "TBM_GETTIC"),
            new KeyValuePair<int, string>(1027, "TB_PRESSBUTTON"),
            new KeyValuePair<int, string>(1027, "TTM_SETDELAYTIME"),
            new KeyValuePair<int, string>(1027, "WM_PSD_MARGINRECT"),
            new KeyValuePair<int, string>(1028, "CBEM_GETITEMA"),
            new KeyValuePair<int, string>(1028, "DDM_END"),
            new KeyValuePair<int, string>(1028, "PBM_SETSTEP"),
            new KeyValuePair<int, string>(1028, "RB_SETBARINFO"),
            new KeyValuePair<int, string>(1028, "SB_SETPARTS"),
            new KeyValuePair<int, string>(1028, "TB_HIDEBUTTON"),
            new KeyValuePair<int, string>(1028, "TBM_SETTIC"),
            new KeyValuePair<int, string>(1028, "TTM_ADDTOOLA"),
            new KeyValuePair<int, string>(1028, "WM_PSD_GREEKTEXTRECT"),
            new KeyValuePair<int, string>(1029, "CBEM_SETITEMA"),
            new KeyValuePair<int, string>(1029, "PBM_STEPIT"),
            new KeyValuePair<int, string>(1029, "TB_INDETERMINATE"),
            new KeyValuePair<int, string>(1029, "TBM_SETPOS"),
            new KeyValuePair<int, string>(1029, "TTM_DELTOOLA"),
            new KeyValuePair<int, string>(1029, "WM_PSD_ENVSTAMPRECT"),
            new KeyValuePair<int, string>(1030, "CBEM_GETCOMBOCONTROL"),
            new KeyValuePair<int, string>(1030, "PBM_SETRANGE32"),
            new KeyValuePair<int, string>(1030, "RB_SETBANDINFOA"),
            new KeyValuePair<int, string>(1030, "SB_GETPARTS"),
            new KeyValuePair<int, string>(1030, "TB_MARKBUTTON"),
            new KeyValuePair<int, string>(1030, "TBM_SETRANGE"),
            new KeyValuePair<int, string>(1030, "TTM_NEWTOOLRECTA"),
            new KeyValuePair<int, string>(1030, "WM_PSD_YAFULLPAGERECT"),
            new KeyValuePair<int, string>(1031, "CBEM_GETEDITCONTROL"),
            new KeyValuePair<int, string>(1031, "PBM_GETRANGE"),
            new KeyValuePair<int, string>(1031, "RB_SETPARENT"),
            new KeyValuePair<int, string>(1031, "SB_GETBORDERS"),
            new KeyValuePair<int, string>(1031, "TBM_SETRANGEMIN"),
            new KeyValuePair<int, string>(1031, "TTM_RELAYEVENT"),
            new KeyValuePair<int, string>(1032, "CBEM_SETEXSTYLE"),
            new KeyValuePair<int, string>(1032, "PBM_GETPOS"),
            new KeyValuePair<int, string>(1032, "RB_HITTEST"),
            new KeyValuePair<int, string>(1032, "SB_SETMINHEIGHT"),
            new KeyValuePair<int, string>(1032, "TBM_SETRANGEMAX"),
            new KeyValuePair<int, string>(1032, "TTM_GETTOOLINFOA"),
            new KeyValuePair<int, string>(1033, "CBEM_GETEXSTYLE"),
            new KeyValuePair<int, string>(1033, "CBEM_GETEXTENDEDSTYLE"),
            new KeyValuePair<int, string>(1033, "PBM_SETBARCOLOR"),
            new KeyValuePair<int, string>(1033, "RB_GETRECT"),
            new KeyValuePair<int, string>(1033, "SB_SIMPLE"),
            new KeyValuePair<int, string>(1033, "TB_ISBUTTONENABLED"),
            new KeyValuePair<int, string>(1033, "TBM_CLEARTICS"),
            new KeyValuePair<int, string>(1033, "TTM_SETTOOLINFOA"),
            new KeyValuePair<int, string>(1034, "CBEM_HASEDITCHANGED"),
            new KeyValuePair<int, string>(1034, "RB_INSERTBANDW"),
            new KeyValuePair<int, string>(1034, "SB_GETRECT"),
            new KeyValuePair<int, string>(1034, "TB_ISBUTTONCHECKED"),
            new KeyValuePair<int, string>(1034, "TBM_SETSEL"),
            new KeyValuePair<int, string>(1034, "TTM_HITTESTA"),
            new KeyValuePair<int, string>(1034, "WIZ_QUERYNUMPAGES"),
            new KeyValuePair<int, string>(1035, "CBEM_INSERTITEMW"),
            new KeyValuePair<int, string>(1035, "RB_SETBANDINFOW"),
            new KeyValuePair<int, string>(1035, "SB_SETTEXTW"),
            new KeyValuePair<int, string>(1035, "TB_ISBUTTONPRESSED"),
            new KeyValuePair<int, string>(1035, "TBM_SETSELSTART"),
            new KeyValuePair<int, string>(1035, "TTM_GETTEXTA"),
            new KeyValuePair<int, string>(1035, "WIZ_NEXT"),
            new KeyValuePair<int, string>(1036, "CBEM_SETITEMW"),
            new KeyValuePair<int, string>(1036, "RB_GETBANDCOUNT"),
            new KeyValuePair<int, string>(1036, "SB_GETTEXTLENGTHW"),
            new KeyValuePair<int, string>(1036, "TB_ISBUTTONHIDDEN"),
            new KeyValuePair<int, string>(1036, "TBM_SETSELEND"),
            new KeyValuePair<int, string>(1036, "TTM_UPDATETIPTEXTA"),
            new KeyValuePair<int, string>(1036, "WIZ_PREV"),
            new KeyValuePair<int, string>(1037, "CBEM_GETITEMW"),
            new KeyValuePair<int, string>(1037, "RB_GETROWCOUNT"),
            new KeyValuePair<int, string>(1037, "SB_GETTEXTW"),
            new KeyValuePair<int, string>(1037, "TB_ISBUTTONINDETERMINATE"),
            new KeyValuePair<int, string>(1037, "TTM_GETTOOLCOUNT"),
            new KeyValuePair<int, string>(1038, "CBEM_SETEXTENDEDSTYLE"),
            new KeyValuePair<int, string>(1038, "RB_GETROWHEIGHT"),
            new KeyValuePair<int, string>(1038, "SB_ISSIMPLE"),
            new KeyValuePair<int, string>(1038, "TB_ISBUTTONHIGHLIGHTED"),
            new KeyValuePair<int, string>(1038, "TBM_GETPTICS"),
            new KeyValuePair<int, string>(1038, "TTM_ENUMTOOLSA"),
            new KeyValuePair<int, string>(1039, "SB_SETICON"),
            new KeyValuePair<int, string>(1039, "TBM_GETTICPOS"),
            new KeyValuePair<int, string>(1039, "TTM_GETCURRENTTOOLA"),
            new KeyValuePair<int, string>(1040, "RB_IDTOINDEX"),
            new KeyValuePair<int, string>(1040, "SB_SETTIPTEXTA"),
            new KeyValuePair<int, string>(1040, "TBM_GETNUMTICS"),
            new KeyValuePair<int, string>(1040, "TTM_WINDOWFROMPOINT"),
            new KeyValuePair<int, string>(1041, "RB_GETTOOLTIPS"),
            new KeyValuePair<int, string>(1041, "SB_SETTIPTEXTW"),
            new KeyValuePair<int, string>(1041, "TBM_GETSELSTART"),
            new KeyValuePair<int, string>(1041, "TB_SETSTATE"),
            new KeyValuePair<int, string>(1041, "TTM_TRACKACTIVATE"),
            new KeyValuePair<int, string>(1042, "RB_SETTOOLTIPS"),
            new KeyValuePair<int, string>(1042, "SB_GETTIPTEXTA"),
            new KeyValuePair<int, string>(1042, "TB_GETSTATE"),
            new KeyValuePair<int, string>(1042, "TBM_GETSELEND"),
            new KeyValuePair<int, string>(1042, "TTM_TRACKPOSITION"),
            new KeyValuePair<int, string>(1043, "RB_SETBKCOLOR"),
            new KeyValuePair<int, string>(1043, "SB_GETTIPTEXTW"),
            new KeyValuePair<int, string>(1043, "TB_ADDBITMAP"),
            new KeyValuePair<int, string>(1043, "TBM_CLEARSEL"),
            new KeyValuePair<int, string>(1043, "TTM_SETTIPBKCOLOR"),
            new KeyValuePair<int, string>(1044, "RB_GETBKCOLOR"),
            new KeyValuePair<int, string>(1044, "SB_GETICON"),
            new KeyValuePair<int, string>(1044, "TB_ADDBUTTONSA"),
            new KeyValuePair<int, string>(1044, "TBM_SETTICFREQ"),
            new KeyValuePair<int, string>(1044, "TTM_SETTIPTEXTCOLOR"),
            new KeyValuePair<int, string>(1045, "RB_SETTEXTCOLOR"),
            new KeyValuePair<int, string>(1045, "TB_INSERTBUTTONA"),
            new KeyValuePair<int, string>(1045, "TBM_SETPAGESIZE"),
            new KeyValuePair<int, string>(1045, "TTM_GETDELAYTIME"),
            new KeyValuePair<int, string>(1046, "RB_GETTEXTCOLOR"),
            new KeyValuePair<int, string>(1046, "TB_DELETEBUTTON"),
            new KeyValuePair<int, string>(1046, "TBM_GETPAGESIZE"),
            new KeyValuePair<int, string>(1046, "TTM_GETTIPBKCOLOR"),
            new KeyValuePair<int, string>(1047, "RB_SIZETORECT"),
            new KeyValuePair<int, string>(1047, "TB_GETBUTTON"),
            new KeyValuePair<int, string>(1047, "TBM_SETLINESIZE"),
            new KeyValuePair<int, string>(1047, "TTM_GETTIPTEXTCOLOR"),
            new KeyValuePair<int, string>(1048, "RB_BEGINDRAG"),
            new KeyValuePair<int, string>(1048, "TB_BUTTONCOUNT"),
            new KeyValuePair<int, string>(1048, "TBM_GETLINESIZE"),
            new KeyValuePair<int, string>(1048, "TTM_SETMAXTIPWIDTH"),
            new KeyValuePair<int, string>(1049, "RB_ENDDRAG"),
            new KeyValuePair<int, string>(1049, "TB_COMMANDTOINDEX"),
            new KeyValuePair<int, string>(1049, "TBM_GETTHUMBRECT"),
            new KeyValuePair<int, string>(1049, "TTM_GETMAXTIPWIDTH"),
            new KeyValuePair<int, string>(1050, "RB_DRAGMOVE"),
            new KeyValuePair<int, string>(1050, "TBM_GETCHANNELRECT"),
            new KeyValuePair<int, string>(1050, "TB_SAVERESTOREA"),
            new KeyValuePair<int, string>(1050, "TTM_SETMARGIN"),
            new KeyValuePair<int, string>(1051, "RB_GETBARHEIGHT"),
            new KeyValuePair<int, string>(1051, "TB_CUSTOMIZE"),
            new KeyValuePair<int, string>(1051, "TBM_SETTHUMBLENGTH"),
            new KeyValuePair<int, string>(1051, "TTM_GETMARGIN"),
            new KeyValuePair<int, string>(1052, "RB_GETBANDINFOW"),
            new KeyValuePair<int, string>(1052, "TB_ADDSTRINGA"),
            new KeyValuePair<int, string>(1052, "TBM_GETTHUMBLENGTH"),
            new KeyValuePair<int, string>(1052, "TTM_POP"),
            new KeyValuePair<int, string>(1053, "RB_GETBANDINFOA"),
            new KeyValuePair<int, string>(1053, "TB_GETITEMRECT"),
            new KeyValuePair<int, string>(1053, "TBM_SETTOOLTIPS"),
            new KeyValuePair<int, string>(1053, "TTM_UPDATE"),
            new KeyValuePair<int, string>(1054, "RB_MINIMIZEBAND"),
            new KeyValuePair<int, string>(1054, "TB_BUTTONSTRUCTSIZE"),
            new KeyValuePair<int, string>(1054, "TBM_GETTOOLTIPS"),
            new KeyValuePair<int, string>(1054, "TTM_GETBUBBLESIZE"),
            new KeyValuePair<int, string>(1055, "RB_MAXIMIZEBAND"),
            new KeyValuePair<int, string>(1055, "TBM_SETTIPSIDE"),
            new KeyValuePair<int, string>(1055, "TB_SETBUTTONSIZE"),
            new KeyValuePair<int, string>(1055, "TTM_ADJUSTRECT"),
            new KeyValuePair<int, string>(1056, "TBM_SETBUDDY"),
            new KeyValuePair<int, string>(1056, "TB_SETBITMAPSIZE"),
            new KeyValuePair<int, string>(1056, "TTM_SETTITLEA"),
            new KeyValuePair<int, string>(1057, "MSG_FTS_JUMP_VA"),
            new KeyValuePair<int, string>(1057, "TB_AUTOSIZE"),
            new KeyValuePair<int, string>(1057, "TBM_GETBUDDY"),
            new KeyValuePair<int, string>(1057, "TTM_SETTITLEW"),
            new KeyValuePair<int, string>(1058, "RB_GETBANDBORDERS"),
            new KeyValuePair<int, string>(1059, "MSG_FTS_JUMP_QWORD"),
            new KeyValuePair<int, string>(1059, "RB_SHOWBAND"),
            new KeyValuePair<int, string>(1059, "TB_GETTOOLTIPS"),
            new KeyValuePair<int, string>(1060, "MSG_REINDEX_REQUEST"),
            new KeyValuePair<int, string>(1060, "TB_SETTOOLTIPS"),
            new KeyValuePair<int, string>(1061, "MSG_FTS_WHERE_IS_IT"),
            new KeyValuePair<int, string>(1061, "RB_SETPALETTE"),
            new KeyValuePair<int, string>(1061, "TB_SETPARENT"),
            new KeyValuePair<int, string>(1062, "RB_GETPALETTE"),
            new KeyValuePair<int, string>(1063, "RB_MOVEBAND"),
            new KeyValuePair<int, string>(1063, "TB_SETROWS"),
            new KeyValuePair<int, string>(1064, "TB_GETROWS"),
            new KeyValuePair<int, string>(1065, "TB_GETBITMAPFLAGS"),
            new KeyValuePair<int, string>(1066, "TB_SETCMDID"),
            new KeyValuePair<int, string>(1067, "RB_PUSHCHEVRON"),
            new KeyValuePair<int, string>(1067, "TB_CHANGEBITMAP"),
            new KeyValuePair<int, string>(1068, "TB_GETBITMAP"),
            new KeyValuePair<int, string>(1069, "MSG_GET_DEFFONT"),
            new KeyValuePair<int, string>(1069, "TB_GETBUTTONTEXTA"),
            new KeyValuePair<int, string>(1070, "TB_REPLACEBITMAP"),
            new KeyValuePair<int, string>(1071, "TB_SETINDENT"),
            new KeyValuePair<int, string>(1072, "TB_SETIMAGELIST"),
            new KeyValuePair<int, string>(1073, "TB_GETIMAGELIST"),
            new KeyValuePair<int, string>(1074, "TB_LOADIMAGES"),
            new KeyValuePair<int, string>(1074, "EM_CANPASTE"),
            new KeyValuePair<int, string>(1074, "TTM_ADDTOOLW"),
            new KeyValuePair<int, string>(1075, "EM_DISPLAYBAND"),
            new KeyValuePair<int, string>(1075, "TB_GETRECT"),
            new KeyValuePair<int, string>(1075, "TTM_DELTOOLW"),
            new KeyValuePair<int, string>(1076, "EM_EXGETSEL"),
            new KeyValuePair<int, string>(1076, "TB_SETHOTIMAGELIST"),
            new KeyValuePair<int, string>(1076, "TTM_NEWTOOLRECTW"),
            new KeyValuePair<int, string>(1077, "EM_EXLIMITTEXT"),
            new KeyValuePair<int, string>(1077, "TB_GETHOTIMAGELIST"),
            new KeyValuePair<int, string>(1077, "TTM_GETTOOLINFOW"),
            new KeyValuePair<int, string>(1078, "EM_EXLINEFROMCHAR"),
            new KeyValuePair<int, string>(1078, "TB_SETDISABLEDIMAGELIST"),
            new KeyValuePair<int, string>(1078, "TTM_SETTOOLINFOW"),
            new KeyValuePair<int, string>(1079, "EM_EXSETSEL"),
            new KeyValuePair<int, string>(1079, "TB_GETDISABLEDIMAGELIST"),
            new KeyValuePair<int, string>(1079, "TTM_HITTESTW"),
            new KeyValuePair<int, string>(1080, "EM_FINDTEXT"),
            new KeyValuePair<int, string>(1080, "TB_SETSTYLE"),
            new KeyValuePair<int, string>(1080, "TTM_GETTEXTW"),
            new KeyValuePair<int, string>(1081, "EM_FORMATRANGE"),
            new KeyValuePair<int, string>(1081, "TB_GETSTYLE"),
            new KeyValuePair<int, string>(1081, "TTM_UPDATETIPTEXTW"),
            new KeyValuePair<int, string>(1082, "EM_GETCHARFORMAT"),
            new KeyValuePair<int, string>(1082, "TB_GETBUTTONSIZE"),
            new KeyValuePair<int, string>(1082, "TTM_ENUMTOOLSW"),
            new KeyValuePair<int, string>(1083, "EM_GETEVENTMASK"),
            new KeyValuePair<int, string>(1083, "TB_SETBUTTONWIDTH"),
            new KeyValuePair<int, string>(1083, "TTM_GETCURRENTTOOLW"),
            new KeyValuePair<int, string>(1084, "EM_GETOLEINTERFACE"),
            new KeyValuePair<int, string>(1084, "TB_SETMAXTEXTROWS"),
            new KeyValuePair<int, string>(1085, "EM_GETPARAFORMAT"),
            new KeyValuePair<int, string>(1085, "TB_GETTEXTROWS"),
            new KeyValuePair<int, string>(1086, "EM_GETSELTEXT"),
            new KeyValuePair<int, string>(1086, "TB_GETOBJECT"),
            new KeyValuePair<int, string>(1087, "EM_HIDESELECTION"),
            new KeyValuePair<int, string>(1087, "TB_GETBUTTONINFOW"),
            new KeyValuePair<int, string>(1088, "EM_PASTESPECIAL"),
            new KeyValuePair<int, string>(1088, "TB_SETBUTTONINFOW"),
            new KeyValuePair<int, string>(1089, "EM_REQUESTRESIZE"),
            new KeyValuePair<int, string>(1089, "TB_GETBUTTONINFOA"),
            new KeyValuePair<int, string>(1090, "EM_SELECTIONTYPE"),
            new KeyValuePair<int, string>(1090, "TB_SETBUTTONINFOA"),
            new KeyValuePair<int, string>(1091, "EM_SETBKGNDCOLOR"),
            new KeyValuePair<int, string>(1091, "TB_INSERTBUTTONW"),
            new KeyValuePair<int, string>(1092, "EM_SETCHARFORMAT"),
            new KeyValuePair<int, string>(1092, "TB_ADDBUTTONSW"),
            new KeyValuePair<int, string>(1093, "EM_SETEVENTMASK"),
            new KeyValuePair<int, string>(1093, "TB_HITTEST"),
            new KeyValuePair<int, string>(1094, "EM_SETOLECALLBACK"),
            new KeyValuePair<int, string>(1094, "TB_SETDRAWTEXTFLAGS"),
            new KeyValuePair<int, string>(1095, "EM_SETPARAFORMAT"),
            new KeyValuePair<int, string>(1095, "TB_GETHOTITEM"),
            new KeyValuePair<int, string>(1096, "EM_SETTARGETDEVICE"),
            new KeyValuePair<int, string>(1096, "TB_SETHOTITEM"),
            new KeyValuePair<int, string>(1097, "EM_STREAMIN"),
            new KeyValuePair<int, string>(1097, "TB_SETANCHORHIGHLIGHT"),
            new KeyValuePair<int, string>(1098, "EM_STREAMOUT"),
            new KeyValuePair<int, string>(1098, "TB_GETANCHORHIGHLIGHT"),
            new KeyValuePair<int, string>(1099, "EM_GETTEXTRANGE"),
            new KeyValuePair<int, string>(1099, "TB_GETBUTTONTEXTW"),
            new KeyValuePair<int, string>(1100, "EM_FINDWORDBREAK"),
            new KeyValuePair<int, string>(1100, "TB_SAVERESTOREW"),
            new KeyValuePair<int, string>(1101, "EM_SETOPTIONS"),
            new KeyValuePair<int, string>(1101, "TB_ADDSTRINGW"),
            new KeyValuePair<int, string>(1102, "EM_GETOPTIONS"),
            new KeyValuePair<int, string>(1102, "TB_MAPACCELERATORA"),
            new KeyValuePair<int, string>(1103, "EM_FINDTEXTEX"),
            new KeyValuePair<int, string>(1103, "TB_GETINSERTMARK"),
            new KeyValuePair<int, string>(1104, "EM_GETWORDBREAKPROCEX"),
            new KeyValuePair<int, string>(1104, "TB_SETINSERTMARK"),
            new KeyValuePair<int, string>(1105, "EM_SETWORDBREAKPROCEX"),
            new KeyValuePair<int, string>(1105, "TB_INSERTMARKHITTEST"),
            new KeyValuePair<int, string>(1106, "EM_SETUNDOLIMIT"),
            new KeyValuePair<int, string>(1106, "TB_MOVEBUTTON"),
            new KeyValuePair<int, string>(1107, "TB_GETMAXSIZE"),
            new KeyValuePair<int, string>(1108, "EM_REDO"),
            new KeyValuePair<int, string>(1108, "TB_SETEXTENDEDSTYLE"),
            new KeyValuePair<int, string>(1109, "EM_CANREDO"),
            new KeyValuePair<int, string>(1109, "TB_GETEXTENDEDSTYLE"),
            new KeyValuePair<int, string>(1110, "EM_GETUNDONAME"),
            new KeyValuePair<int, string>(1110, "TB_GETPADDING"),
            new KeyValuePair<int, string>(1111, "EM_GETREDONAME"),
            new KeyValuePair<int, string>(1111, "TB_SETPADDING"),
            new KeyValuePair<int, string>(1112, "EM_STOPGROUPTYPING"),
            new KeyValuePair<int, string>(1112, "TB_SETINSERTMARKCOLOR"),
            new KeyValuePair<int, string>(1113, "EM_SETTEXTMODE"),
            new KeyValuePair<int, string>(1113, "TB_GETINSERTMARKCOLOR"),
            new KeyValuePair<int, string>(1114, "EM_GETTEXTMODE"),
            new KeyValuePair<int, string>(1114, "TB_MAPACCELERATORW"),
            new KeyValuePair<int, string>(1115, "EM_AUTOURLDETECT"),
            new KeyValuePair<int, string>(1115, "TB_GETSTRINGW"),
            new KeyValuePair<int, string>(1116, "EM_GETAUTOURLDETECT"),
            new KeyValuePair<int, string>(1116, "TB_GETSTRINGA"),
            new KeyValuePair<int, string>(1117, "EM_SETPALETTE"),
            new KeyValuePair<int, string>(1118, "EM_GETTEXTEX"),
            new KeyValuePair<int, string>(1119, "EM_GETTEXTLENGTHEX"),
            new KeyValuePair<int, string>(1120, "EM_SHOWSCROLLBAR"),
            new KeyValuePair<int, string>(1121, "EM_SETTEXTEX"),
            new KeyValuePair<int, string>(1123, "TAPI_REPLY"),
            new KeyValuePair<int, string>(1124, "ACM_OPENA"),
            new KeyValuePair<int, string>(1124, "BFFM_SETSTATUSTEXTA"),
            new KeyValuePair<int, string>(1124, "CDM_FIRST"),
            new KeyValuePair<int, string>(1124, "CDM_GETSPEC"),
            new KeyValuePair<int, string>(1124, "EM_SETPUNCTUATION"),
            new KeyValuePair<int, string>(1124, "IPM_CLEARADDRESS"),
            new KeyValuePair<int, string>(1124, "WM_CAP_UNICODE_START"),
            new KeyValuePair<int, string>(1125, "ACM_PLAY"),
            new KeyValuePair<int, string>(1125, "BFFM_ENABLEOK"),
            new KeyValuePair<int, string>(1125, "CDM_GETFILEPATH"),
            new KeyValuePair<int, string>(1125, "EM_GETPUNCTUATION"),
            new KeyValuePair<int, string>(1125, "IPM_SETADDRESS"),
            new KeyValuePair<int, string>(1125, "PSM_SETCURSEL"),
            new KeyValuePair<int, string>(1125, "UDM_SETRANGE"),
            new KeyValuePair<int, string>(1125, "WM_CHOOSEFONT_SETLOGFONT"),
            new KeyValuePair<int, string>(1126, "ACM_STOP"),
            new KeyValuePair<int, string>(1126, "BFFM_SETSELECTIONA"),
            new KeyValuePair<int, string>(1126, "CDM_GETFOLDERPATH"),
            new KeyValuePair<int, string>(1126, "EM_SETWORDWRAPMODE"),
            new KeyValuePair<int, string>(1126, "IPM_GETADDRESS"),
            new KeyValuePair<int, string>(1126, "PSM_REMOVEPAGE"),
            new KeyValuePair<int, string>(1126, "UDM_GETRANGE"),
            new KeyValuePair<int, string>(1126, "WM_CAP_SET_CALLBACK_ERRORW"),
            new KeyValuePair<int, string>(1126, "WM_CHOOSEFONT_SETFLAGS"),
            new KeyValuePair<int, string>(1127, "ACM_OPENW"),
            new KeyValuePair<int, string>(1127, "BFFM_SETSELECTIONW"),
            new KeyValuePair<int, string>(1127, "CDM_GETFOLDERIDLIST"),
            new KeyValuePair<int, string>(1127, "EM_GETWORDWRAPMODE"),
            new KeyValuePair<int, string>(1127, "IPM_SETRANGE"),
            new KeyValuePair<int, string>(1127, "PSM_ADDPAGE"),
            new KeyValuePair<int, string>(1127, "UDM_SETPOS"),
            new KeyValuePair<int, string>(1127, "WM_CAP_SET_CALLBACK_STATUSW"),
            new KeyValuePair<int, string>(1128, "BFFM_SETSTATUSTEXTW"),
            new KeyValuePair<int, string>(1128, "CDM_SETCONTROLTEXT"),
            new KeyValuePair<int, string>(1128, "EM_SETIMECOLOR"),
            new KeyValuePair<int, string>(1128, "IPM_SETFOCUS"),
            new KeyValuePair<int, string>(1128, "PSM_CHANGED"),
            new KeyValuePair<int, string>(1128, "UDM_GETPOS"),
            new KeyValuePair<int, string>(1129, "CDM_HIDECONTROL"),
            new KeyValuePair<int, string>(1129, "EM_GETIMECOLOR"),
            new KeyValuePair<int, string>(1129, "IPM_ISBLANK"),
            new KeyValuePair<int, string>(1129, "PSM_RESTARTWINDOWS"),
            new KeyValuePair<int, string>(1129, "UDM_SETBUDDY"),
            new KeyValuePair<int, string>(1130, "CDM_SETDEFEXT"),
            new KeyValuePair<int, string>(1130, "EM_SETIMEOPTIONS"),
            new KeyValuePair<int, string>(1130, "PSM_REBOOTSYSTEM"),
            new KeyValuePair<int, string>(1130, "UDM_GETBUDDY"),
            new KeyValuePair<int, string>(1131, "EM_GETIMEOPTIONS"),
            new KeyValuePair<int, string>(1131, "PSM_CANCELTOCLOSE"),
            new KeyValuePair<int, string>(1131, "UDM_SETACCEL"),
            new KeyValuePair<int, string>(1132, "EM_CONVPOSITION"),
            new KeyValuePair<int, string>(1132, "EM_CONVPOSITION"),
            new KeyValuePair<int, string>(1132, "PSM_QUERYSIBLINGS"),
            new KeyValuePair<int, string>(1132, "UDM_GETACCEL"),
            new KeyValuePair<int, string>(1133, "MCIWNDM_GETZOOM"),
            new KeyValuePair<int, string>(1133, "PSM_UNCHANGED"),
            new KeyValuePair<int, string>(1133, "UDM_SETBASE"),
            new KeyValuePair<int, string>(1134, "PSM_APPLY"),
            new KeyValuePair<int, string>(1134, "UDM_GETBASE"),
            new KeyValuePair<int, string>(1135, "PSM_SETTITLEA"),
            new KeyValuePair<int, string>(1135, "UDM_SETRANGE32"),
            new KeyValuePair<int, string>(1136, "PSM_SETWIZBUTTONS"),
            new KeyValuePair<int, string>(1136, "UDM_GETRANGE32"),
            new KeyValuePair<int, string>(1136, "WM_CAP_DRIVER_GET_NAMEW"),
            new KeyValuePair<int, string>(1137, "PSM_PRESSBUTTON"),
            new KeyValuePair<int, string>(1137, "UDM_SETPOS32"),
            new KeyValuePair<int, string>(1137, "WM_CAP_DRIVER_GET_VERSIONW"),
            new KeyValuePair<int, string>(1138, "PSM_SETCURSELID"),
            new KeyValuePair<int, string>(1138, "UDM_GETPOS32"),
            new KeyValuePair<int, string>(1139, "PSM_SETFINISHTEXTA"),
            new KeyValuePair<int, string>(1140, "PSM_GETTABCONTROL"),
            new KeyValuePair<int, string>(1141, "PSM_ISDIALOGMESSAGE"),
            new KeyValuePair<int, string>(1142, "MCIWNDM_REALIZE"),
            new KeyValuePair<int, string>(1142, "PSM_GETCURRENTPAGEHWND"),
            new KeyValuePair<int, string>(1143, "MCIWNDM_SETTIMEFORMATA"),
            new KeyValuePair<int, string>(1143, "PSM_INSERTPAGE"),
            new KeyValuePair<int, string>(1144, "EM_SETLANGOPTIONS"),
            new KeyValuePair<int, string>(1144, "MCIWNDM_GETTIMEFORMATA"),
            new KeyValuePair<int, string>(1144, "PSM_SETTITLEW"),
            new KeyValuePair<int, string>(1144, "WM_CAP_FILE_SET_CAPTURE_FILEW"),
            new KeyValuePair<int, string>(1145, "EM_GETLANGOPTIONS"),
            new KeyValuePair<int, string>(1145, "MCIWNDM_VALIDATEMEDIA"),
            new KeyValuePair<int, string>(1145, "PSM_SETFINISHTEXTW"),
            new KeyValuePair<int, string>(1145, "WM_CAP_FILE_GET_CAPTURE_FILEW"),
            new KeyValuePair<int, string>(1146, "EM_GETIMECOMPMODE"),
            new KeyValuePair<int, string>(1147, "EM_FINDTEXTW"),
            new KeyValuePair<int, string>(1147, "MCIWNDM_PLAYTO"),
            new KeyValuePair<int, string>(1147, "WM_CAP_FILE_SAVEASW"),
            new KeyValuePair<int, string>(1148, "EM_FINDTEXTEXW"),
            new KeyValuePair<int, string>(1148, "MCIWNDM_GETFILENAMEA"),
            new KeyValuePair<int, string>(1149, "EM_RECONVERSION"),
            new KeyValuePair<int, string>(1149, "MCIWNDM_GETDEVICEA"),
            new KeyValuePair<int, string>(1149, "PSM_SETHEADERTITLEA"),
            new KeyValuePair<int, string>(1149, "WM_CAP_FILE_SAVEDIBW"),
            new KeyValuePair<int, string>(1150, "EM_SETIMEMODEBIAS"),
            new KeyValuePair<int, string>(1150, "MCIWNDM_GETPALETTE"),
            new KeyValuePair<int, string>(1150, "PSM_SETHEADERTITLEW"),
            new KeyValuePair<int, string>(1151, "EM_GETIMEMODEBIAS"),
            new KeyValuePair<int, string>(1151, "MCIWNDM_SETPALETTE"),
            new KeyValuePair<int, string>(1151, "PSM_SETHEADERSUBTITLEA"),
            new KeyValuePair<int, string>(1152, "MCIWNDM_GETERRORA"),
            new KeyValuePair<int, string>(1152, "PSM_SETHEADERSUBTITLEW"),
            new KeyValuePair<int, string>(1153, "PSM_HWNDTOINDEX"),
            new KeyValuePair<int, string>(1154, "PSM_INDEXTOHWND"),
            new KeyValuePair<int, string>(1155, "MCIWNDM_SETINACTIVETIMER"),
            new KeyValuePair<int, string>(1155, "PSM_PAGETOINDEX"),
            new KeyValuePair<int, string>(1156, "PSM_INDEXTOPAGE"),
            new KeyValuePair<int, string>(1157, "DL_BEGINDRAG"),
            new KeyValuePair<int, string>(1157, "MCIWNDM_GETINACTIVETIMER"),
            new KeyValuePair<int, string>(1157, "PSM_IDTOINDEX"),
            new KeyValuePair<int, string>(1158, "DL_DRAGGING"),
            new KeyValuePair<int, string>(1158, "PSM_INDEXTOID"),
            new KeyValuePair<int, string>(1159, "DL_DROPPED"),
            new KeyValuePair<int, string>(1159, "PSM_GETRESULT"),
            new KeyValuePair<int, string>(1160, "DL_CANCELDRAG"),
            new KeyValuePair<int, string>(1160, "PSM_RECALCPAGESIZES"),
            new KeyValuePair<int, string>(1164, "MCIWNDM_GET_SOURCE"),
            new KeyValuePair<int, string>(1165, "MCIWNDM_PUT_SOURCE"),
            new KeyValuePair<int, string>(1166, "MCIWNDM_GET_DEST"),
            new KeyValuePair<int, string>(1167, "MCIWNDM_PUT_DEST"),
            new KeyValuePair<int, string>(1168, "MCIWNDM_CAN_PLAY"),
            new KeyValuePair<int, string>(1169, "MCIWNDM_CAN_WINDOW"),
            new KeyValuePair<int, string>(1170, "MCIWNDM_CAN_RECORD"),
            new KeyValuePair<int, string>(1171, "MCIWNDM_CAN_SAVE"),
            new KeyValuePair<int, string>(1172, "MCIWNDM_CAN_EJECT"),
            new KeyValuePair<int, string>(1173, "MCIWNDM_CAN_CONFIG"),
            new KeyValuePair<int, string>(1174, "IE_GETINK"),
            new KeyValuePair<int, string>(1174, "IE_MSGFIRST"),
            new KeyValuePair<int, string>(1174, "MCIWNDM_PALETTEKICK"),
            new KeyValuePair<int, string>(1175, "IE_SETINK"),
            new KeyValuePair<int, string>(1176, "IE_GETPENTIP"),
            new KeyValuePair<int, string>(1177, "IE_SETPENTIP"),
            new KeyValuePair<int, string>(1178, "IE_GETERASERTIP"),
            new KeyValuePair<int, string>(1179, "IE_SETERASERTIP"),
            new KeyValuePair<int, string>(1180, "IE_GETBKGND"),
            new KeyValuePair<int, string>(1181, "IE_SETBKGND"),
            new KeyValuePair<int, string>(1182, "IE_GETGRIDORIGIN"),
            new KeyValuePair<int, string>(1183, "IE_SETGRIDORIGIN"),
            new KeyValuePair<int, string>(1184, "IE_GETGRIDPEN"),
            new KeyValuePair<int, string>(1185, "IE_SETGRIDPEN"),
            new KeyValuePair<int, string>(1186, "IE_GETGRIDSIZE"),
            new KeyValuePair<int, string>(1187, "IE_SETGRIDSIZE"),
            new KeyValuePair<int, string>(1188, "IE_GETMODE"),
            new KeyValuePair<int, string>(1189, "IE_SETMODE"),
            new KeyValuePair<int, string>(1190, "IE_GETINKRECT"),
            new KeyValuePair<int, string>(1190, "WM_CAP_SET_MCI_DEVICEW"),
            new KeyValuePair<int, string>(1191, "WM_CAP_GET_MCI_DEVICEW"),
            new KeyValuePair<int, string>(1204, "WM_CAP_PAL_OPENW"),
            new KeyValuePair<int, string>(1205, "WM_CAP_PAL_SAVEW"),
            new KeyValuePair<int, string>(1208, "IE_GETAPPDATA"),
            new KeyValuePair<int, string>(1209, "IE_SETAPPDATA"),
            new KeyValuePair<int, string>(1210, "IE_GETDRAWOPTS"),
            new KeyValuePair<int, string>(1211, "IE_SETDRAWOPTS"),
            new KeyValuePair<int, string>(1212, "IE_GETFORMAT"),
            new KeyValuePair<int, string>(1213, "IE_SETFORMAT"),
            new KeyValuePair<int, string>(1214, "IE_GETINKINPUT"),
            new KeyValuePair<int, string>(1215, "IE_SETINKINPUT"),
            new KeyValuePair<int, string>(1216, "IE_GETNOTIFY"),
            new KeyValuePair<int, string>(1217, "IE_SETNOTIFY"),
            new KeyValuePair<int, string>(1218, "IE_GETRECOG"),
            new KeyValuePair<int, string>(1219, "IE_SETRECOG"),
            new KeyValuePair<int, string>(1220, "IE_GETSECURITY"),
            new KeyValuePair<int, string>(1221, "IE_SETSECURITY"),
            new KeyValuePair<int, string>(1222, "IE_GETSEL"),
            new KeyValuePair<int, string>(1223, "IE_SETSEL"),
            new KeyValuePair<int, string>(1224, "CDM_LAST"),
            new KeyValuePair<int, string>(1224, "EM_SETBIDIOPTIONS"),
            new KeyValuePair<int, string>(1224, "IE_DOCOMMAND"),
            new KeyValuePair<int, string>(1224, "MCIWNDM_NOTIFYMODE"),
            new KeyValuePair<int, string>(1225, "EM_GETBIDIOPTIONS"),
            new KeyValuePair<int, string>(1225, "IE_GETCOMMAND"),
            new KeyValuePair<int, string>(1226, "EM_SETTYPOGRAPHYOPTIONS"),
            new KeyValuePair<int, string>(1226, "IE_GETCOUNT"),
            new KeyValuePair<int, string>(1227, "EM_GETTYPOGRAPHYOPTIONS"),
            new KeyValuePair<int, string>(1227, "IE_GETGESTURE"),
            new KeyValuePair<int, string>(1227, "MCIWNDM_NOTIFYMEDIA"),
            new KeyValuePair<int, string>(1228, "EM_SETEDITSTYLE"),
            new KeyValuePair<int, string>(1228, "IE_GETMENU"),
            new KeyValuePair<int, string>(1229, "EM_GETEDITSTYLE"),
            new KeyValuePair<int, string>(1229, "IE_GETPAINTDC"),
            new KeyValuePair<int, string>(1229, "MCIWNDM_NOTIFYERROR"),
            new KeyValuePair<int, string>(1230, "IE_GETPDEVENT"),
            new KeyValuePair<int, string>(1231, "IE_GETSELCOUNT"),
            new KeyValuePair<int, string>(1232, "IE_GETSELITEMS"),
            new KeyValuePair<int, string>(1233, "IE_GETSTYLE"),
            new KeyValuePair<int, string>(1243, "MCIWNDM_SETTIMEFORMATW"),
            new KeyValuePair<int, string>(1244, "EM_OUTLINE"),
            new KeyValuePair<int, string>(1244, "EM_OUTLINE"),
            new KeyValuePair<int, string>(1244, "MCIWNDM_GETTIMEFORMATW"),
            new KeyValuePair<int, string>(1245, "EM_GETSCROLLPOS"),
            new KeyValuePair<int, string>(1245, "EM_GETSCROLLPOS"),
            new KeyValuePair<int, string>(1246, "EM_SETSCROLLPOS"),
            new KeyValuePair<int, string>(1246, "EM_SETSCROLLPOS"),
            new KeyValuePair<int, string>(1247, "EM_SETFONTSIZE"),
            new KeyValuePair<int, string>(1247, "EM_SETFONTSIZE"),
            new KeyValuePair<int, string>(1248, "EM_GETZOOM"),
            new KeyValuePair<int, string>(1248, "MCIWNDM_GETFILENAMEW"),
            new KeyValuePair<int, string>(1249, "EM_SETZOOM"),
            new KeyValuePair<int, string>(1249, "MCIWNDM_GETDEVICEW"),
            new KeyValuePair<int, string>(1250, "EM_GETVIEWKIND"),
            new KeyValuePair<int, string>(1251, "EM_SETVIEWKIND"),
            new KeyValuePair<int, string>(1252, "EM_GETPAGE"),
            new KeyValuePair<int, string>(1252, "MCIWNDM_GETERRORW"),
            new KeyValuePair<int, string>(1253, "EM_SETPAGE"),
            new KeyValuePair<int, string>(1254, "EM_GETHYPHENATEINFO"),
            new KeyValuePair<int, string>(1255, "EM_SETHYPHENATEINFO"),
            new KeyValuePair<int, string>(1259, "EM_GETPAGEROTATE"),
            new KeyValuePair<int, string>(1260, "EM_SETPAGEROTATE"),
            new KeyValuePair<int, string>(1261, "EM_GETCTFMODEBIAS"),
            new KeyValuePair<int, string>(1262, "EM_SETCTFMODEBIAS"),
            new KeyValuePair<int, string>(1264, "EM_GETCTFOPENSTATUS"),
            new KeyValuePair<int, string>(1265, "EM_SETCTFOPENSTATUS"),
            new KeyValuePair<int, string>(1266, "EM_GETIMECOMPTEXT"),
            new KeyValuePair<int, string>(1267, "EM_ISIME"),
            new KeyValuePair<int, string>(1268, "EM_GETIMEPROPERTY"),
            new KeyValuePair<int, string>(1293, "EM_GETQUERYRTFOBJ"),
            new KeyValuePair<int, string>(1294, "EM_SETQUERYRTFOBJ"),
            new KeyValuePair<int, string>(1536, "FM_GETFOCUS"),
            new KeyValuePair<int, string>(1537, "FM_GETDRIVEINFOA"),
            new KeyValuePair<int, string>(1538, "FM_GETSELCOUNT"),
            new KeyValuePair<int, string>(1539, "FM_GETSELCOUNTLFN"),
            new KeyValuePair<int, string>(1540, "FM_GETFILESELA"),
            new KeyValuePair<int, string>(1541, "FM_GETFILESELLFNA"),
            new KeyValuePair<int, string>(1542, "FM_REFRESH_WINDOWS"),
            new KeyValuePair<int, string>(1543, "FM_RELOAD_EXTENSIONS"),
            new KeyValuePair<int, string>(1553, "FM_GETDRIVEINFOW"),
            new KeyValuePair<int, string>(1556, "FM_GETFILESELW"),
            new KeyValuePair<int, string>(1557, "FM_GETFILESELLFNW"),
            new KeyValuePair<int, string>(1625, "WLX_WM_SAS"),
            new KeyValuePair<int, string>(2024, "SM_GETSELCOUNT"),
            new KeyValuePair<int, string>(2024, "UM_GETSELCOUNT"),
            new KeyValuePair<int, string>(2024, "WM_CPL_LAUNCH"),
            new KeyValuePair<int, string>(2025, "SM_GETSERVERSELA"),
            new KeyValuePair<int, string>(2025, "UM_GETUSERSELA"),
            new KeyValuePair<int, string>(2025, "WM_CPL_LAUNCHED"),
            new KeyValuePair<int, string>(2026, "SM_GETSERVERSELW"),
            new KeyValuePair<int, string>(2026, "UM_GETUSERSELW"),
            new KeyValuePair<int, string>(2027, "SM_GETCURFOCUSA"),
            new KeyValuePair<int, string>(2027, "UM_GETGROUPSELA"),
            new KeyValuePair<int, string>(2028, "SM_GETCURFOCUSW"),
            new KeyValuePair<int, string>(2028, "UM_GETGROUPSELW"),
            new KeyValuePair<int, string>(2029, "SM_GETOPTIONS"),
            new KeyValuePair<int, string>(2029, "UM_GETCURFOCUSA"),
            new KeyValuePair<int, string>(2030, "UM_GETCURFOCUSW"),
            new KeyValuePair<int, string>(2031, "UM_GETOPTIONS"),
            new KeyValuePair<int, string>(2032, "UM_GETOPTIONS2"),
            new KeyValuePair<int, string>(4096, "LVM_FIRST"),
            new KeyValuePair<int, string>(4096, "LVM_GETBKCOLOR"),
            new KeyValuePair<int, string>(4097, "LVM_SETBKCOLOR"),
            new KeyValuePair<int, string>(4098, "LVM_GETIMAGELIST"),
            new KeyValuePair<int, string>(4099, "LVM_SETIMAGELIST"),
            new KeyValuePair<int, string>(4100, "LVM_GETITEMCOUNT"),
            new KeyValuePair<int, string>(4101, "LVM_GETITEMA"),
            new KeyValuePair<int, string>(4102, "LVM_SETITEMA"),
            new KeyValuePair<int, string>(4103, "LVM_INSERTITEMA"),
            new KeyValuePair<int, string>(4104, "LVM_DELETEITEM"),
            new KeyValuePair<int, string>(4105, "LVM_DELETEALLITEMS"),
            new KeyValuePair<int, string>(4106, "LVM_GETCALLBACKMASK"),
            new KeyValuePair<int, string>(4107, "LVM_SETCALLBACKMASK"),
            new KeyValuePair<int, string>(4108, "LVM_GETNEXTITEM"),
            new KeyValuePair<int, string>(4109, "LVM_FINDITEMA"),
            new KeyValuePair<int, string>(4110, "LVM_GETITEMRECT"),
            new KeyValuePair<int, string>(4111, "LVM_SETITEMPOSITION"),
            new KeyValuePair<int, string>(4112, "LVM_GETITEMPOSITION"),
            new KeyValuePair<int, string>(4113, "LVM_GETSTRINGWIDTHA"),
            new KeyValuePair<int, string>(4114, "LVM_HITTEST"),
            new KeyValuePair<int, string>(4115, "LVM_ENSUREVISIBLE"),
            new KeyValuePair<int, string>(4116, "LVM_SCROLL"),
            new KeyValuePair<int, string>(4117, "LVM_REDRAWITEMS"),
            new KeyValuePair<int, string>(4118, "LVM_ARRANGE"),
            new KeyValuePair<int, string>(4119, "LVM_EDITLABELA"),
            new KeyValuePair<int, string>(4120, "LVM_GETEDITCONTROL"),
            new KeyValuePair<int, string>(4121, "LVM_GETCOLUMNA"),
            new KeyValuePair<int, string>(4122, "LVM_SETCOLUMNA"),
            new KeyValuePair<int, string>(4123, "LVM_INSERTCOLUMNA"),
            new KeyValuePair<int, string>(4124, "LVM_DELETECOLUMN"),
            new KeyValuePair<int, string>(4125, "LVM_GETCOLUMNWIDTH"),
            new KeyValuePair<int, string>(4126, "LVM_SETCOLUMNWIDTH"),
            new KeyValuePair<int, string>(4127, "LVM_GETHEADER"),
            new KeyValuePair<int, string>(4129, "LVM_CREATEDRAGIMAGE"),
            new KeyValuePair<int, string>(4130, "LVM_GETVIEWRECT"),
            new KeyValuePair<int, string>(4131, "LVM_GETTEXTCOLOR"),
            new KeyValuePair<int, string>(4132, "LVM_SETTEXTCOLOR"),
            new KeyValuePair<int, string>(4133, "LVM_GETTEXTBKCOLOR"),
            new KeyValuePair<int, string>(4134, "LVM_SETTEXTBKCOLOR"),
            new KeyValuePair<int, string>(4135, "LVM_GETTOPINDEX"),
            new KeyValuePair<int, string>(4136, "LVM_GETCOUNTPERPAGE"),
            new KeyValuePair<int, string>(4137, "LVM_GETORIGIN"),
            new KeyValuePair<int, string>(4138, "LVM_UPDATE"),
            new KeyValuePair<int, string>(4139, "LVM_SETITEMSTATE"),
            new KeyValuePair<int, string>(4140, "LVM_GETITEMSTATE"),
            new KeyValuePair<int, string>(4141, "LVM_GETITEMTEXTA"),
            new KeyValuePair<int, string>(4142, "LVM_SETITEMTEXTA"),
            new KeyValuePair<int, string>(4143, "LVM_SETITEMCOUNT"),
            new KeyValuePair<int, string>(4144, "LVM_SORTITEMS"),
            new KeyValuePair<int, string>(4145, "LVM_SETITEMPOSITION32"),
            new KeyValuePair<int, string>(4146, "LVM_GETSELECTEDCOUNT"),
            new KeyValuePair<int, string>(4147, "LVM_GETITEMSPACING"),
            new KeyValuePair<int, string>(4148, "LVM_GETISEARCHSTRINGA"),
            new KeyValuePair<int, string>(4149, "LVM_SETICONSPACING"),
            new KeyValuePair<int, string>(4150, "LVM_SETEXTENDEDLISTVIEWSTYLE"),
            new KeyValuePair<int, string>(4151, "LVM_GETEXTENDEDLISTVIEWSTYLE"),
            new KeyValuePair<int, string>(4152, "LVM_GETSUBITEMRECT"),
            new KeyValuePair<int, string>(4153, "LVM_SUBITEMHITTEST"),
            new KeyValuePair<int, string>(4154, "LVM_SETCOLUMNORDERARRAY"),
            new KeyValuePair<int, string>(4155, "LVM_GETCOLUMNORDERARRAY"),
            new KeyValuePair<int, string>(4156, "LVM_SETHOTITEM"),
            new KeyValuePair<int, string>(4157, "LVM_GETHOTITEM"),
            new KeyValuePair<int, string>(4158, "LVM_SETHOTCURSOR"),
            new KeyValuePair<int, string>(4159, "LVM_GETHOTCURSOR"),
            new KeyValuePair<int, string>(4160, "LVM_APPROXIMATEVIEWRECT"),
            new KeyValuePair<int, string>(4161, "LVM_SETWORKAREAS"),
            new KeyValuePair<int, string>(4162, "LVM_GETSELECTIONMARK"),
            new KeyValuePair<int, string>(4163, "LVM_SETSELECTIONMARK"),
            new KeyValuePair<int, string>(4164, "LVM_SETBKIMAGEA"),
            new KeyValuePair<int, string>(4165, "LVM_GETBKIMAGEA"),
            new KeyValuePair<int, string>(4166, "LVM_GETWORKAREAS"),
            new KeyValuePair<int, string>(4167, "LVM_SETHOVERTIME"),
            new KeyValuePair<int, string>(4168, "LVM_GETHOVERTIME"),
            new KeyValuePair<int, string>(4169, "LVM_GETNUMBEROFWORKAREAS"),
            new KeyValuePair<int, string>(4170, "LVM_SETTOOLTIPS"),
            new KeyValuePair<int, string>(4171, "LVM_GETITEMW"),
            new KeyValuePair<int, string>(4172, "LVM_SETITEMW"),
            new KeyValuePair<int, string>(4173, "LVM_INSERTITEMW"),
            new KeyValuePair<int, string>(4174, "LVM_GETTOOLTIPS"),
            new KeyValuePair<int, string>(4179, "LVM_FINDITEMW"),
            new KeyValuePair<int, string>(4183, "LVM_GETSTRINGWIDTHW"),
            new KeyValuePair<int, string>(4191, "LVM_GETCOLUMNW"),
            new KeyValuePair<int, string>(4192, "LVM_SETCOLUMNW"),
            new KeyValuePair<int, string>(4193, "LVM_INSERTCOLUMNW"),
            new KeyValuePair<int, string>(4211, "LVM_GETITEMTEXTW"),
            new KeyValuePair<int, string>(4212, "LVM_SETITEMTEXTW"),
            new KeyValuePair<int, string>(4213, "LVM_GETISEARCHSTRINGW"),
            new KeyValuePair<int, string>(4214, "LVM_EDITLABELW"),
            new KeyValuePair<int, string>(4235, "LVM_GETBKIMAGEW"),
            new KeyValuePair<int, string>(4236, "LVM_SETSELECTEDCOLUMN"),
            new KeyValuePair<int, string>(4237, "LVM_SETTILEWIDTH"),
            new KeyValuePair<int, string>(4238, "LVM_SETVIEW"),
            new KeyValuePair<int, string>(4239, "LVM_GETVIEW"),
            new KeyValuePair<int, string>(4241, "LVM_INSERTGROUP"),
            new KeyValuePair<int, string>(4243, "LVM_SETGROUPINFO"),
            new KeyValuePair<int, string>(4245, "LVM_GETGROUPINFO"),
            new KeyValuePair<int, string>(4246, "LVM_REMOVEGROUP"),
            new KeyValuePair<int, string>(4247, "LVM_MOVEGROUP"),
            new KeyValuePair<int, string>(4250, "LVM_MOVEITEMTOGROUP"),
            new KeyValuePair<int, string>(4251, "LVM_SETGROUPMETRICS"),
            new KeyValuePair<int, string>(4252, "LVM_GETGROUPMETRICS"),
            new KeyValuePair<int, string>(4253, "LVM_ENABLEGROUPVIEW"),
            new KeyValuePair<int, string>(4254, "LVM_SORTGROUPS"),
            new KeyValuePair<int, string>(4255, "LVM_INSERTGROUPSORTED"),
            new KeyValuePair<int, string>(4256, "LVM_REMOVEALLGROUPS"),
            new KeyValuePair<int, string>(4257, "LVM_HASGROUP"),
            new KeyValuePair<int, string>(4258, "LVM_SETTILEVIEWINFO"),
            new KeyValuePair<int, string>(4259, "LVM_GETTILEVIEWINFO"),
            new KeyValuePair<int, string>(4260, "LVM_SETTILEINFO"),
            new KeyValuePair<int, string>(4261, "LVM_GETTILEINFO"),
            new KeyValuePair<int, string>(4262, "LVM_SETINSERTMARK"),
            new KeyValuePair<int, string>(4263, "LVM_GETINSERTMARK"),
            new KeyValuePair<int, string>(4264, "LVM_INSERTMARKHITTEST"),
            new KeyValuePair<int, string>(4265, "LVM_GETINSERTMARKRECT"),
            new KeyValuePair<int, string>(4266, "LVM_SETINSERTMARKCOLOR"),
            new KeyValuePair<int, string>(4267, "LVM_GETINSERTMARKCOLOR"),
            new KeyValuePair<int, string>(4269, "LVM_SETINFOTIP"),
            new KeyValuePair<int, string>(4270, "LVM_GETSELECTEDCOLUMN"),
            new KeyValuePair<int, string>(4271, "LVM_ISGROUPVIEWENABLED"),
            new KeyValuePair<int, string>(4272, "LVM_GETOUTLINECOLOR"),
            new KeyValuePair<int, string>(4273, "LVM_SETOUTLINECOLOR"),
            new KeyValuePair<int, string>(4275, "LVM_CANCELEDITLABEL"),
            new KeyValuePair<int, string>(4276, "LVM_MAPINDEXTOID"),
            new KeyValuePair<int, string>(4277, "LVM_MAPIDTOINDEX"),
            new KeyValuePair<int, string>(4278, "LVM_ISITEMVISIBLE"),
            new KeyValuePair<int, string>(8192, "OCM__BASE"),
            new KeyValuePair<int, string>(8197, "LVM_SETUNICODEFORMAT"),
            new KeyValuePair<int, string>(8198, "LVM_GETUNICODEFORMAT"),
            new KeyValuePair<int, string>(8217, "OCM_CTLCOLOR"),
            new KeyValuePair<int, string>(8235, "OCM_DRAWITEM"),
            new KeyValuePair<int, string>(8236, "OCM_MEASUREITEM"),
            new KeyValuePair<int, string>(8237, "OCM_DELETEITEM"),
            new KeyValuePair<int, string>(8238, "OCM_VKEYTOITEM"),
            new KeyValuePair<int, string>(8239, "OCM_CHARTOITEM"),
            new KeyValuePair<int, string>(8249, "OCM_COMPAREITEM"),
            new KeyValuePair<int, string>(8270, "OCM_NOTIFY"),
            new KeyValuePair<int, string>(8465, "OCM_COMMAND"),
            new KeyValuePair<int, string>(8468, "OCM_HSCROLL"),
            new KeyValuePair<int, string>(8469, "OCM_VSCROLL"),
            new KeyValuePair<int, string>(8498, "OCM_CTLCOLORMSGBOX"),
            new KeyValuePair<int, string>(8499, "OCM_CTLCOLOREDIT"),
            new KeyValuePair<int, string>(8500, "OCM_CTLCOLORLISTBOX"),
            new KeyValuePair<int, string>(8501, "OCM_CTLCOLORBTN"),
            new KeyValuePair<int, string>(8502, "OCM_CTLCOLORDLG"),
            new KeyValuePair<int, string>(8503, "OCM_CTLCOLORSCROLLBAR"),
            new KeyValuePair<int, string>(8504, "OCM_CTLCOLORSTATIC"),
            new KeyValuePair<int, string>(8720, "OCM_PARENTNOTIFY"),
            new KeyValuePair<int, string>(32768, "WM_APP"),
            new KeyValuePair<int, string>(52429, "WM_RASDIALEVENT" )
            #endregion
        };

        public static ILookup<int, string> MessageIdToNameSourceLookup = MessageIdToNameSource.ToLookup(x => x.Key, x => x.Value);


        [DllImport("kernel32.dll")]
        public static extern uint GetCurrentThreadId();
                
        [DllImport("kernel32.dll")]
        internal static extern int GetCurrentProcessId();

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        public class NMDATETIMECHANGE
        {
            public NMHDR nmhdr;
            public int dwFlags;
            public SYSTEMTIME st;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct NMHDR
        {
            public int hwndFrom;
            public int idFrom;
            public int code;
        }

        [StructLayout(LayoutKind.Sequential)]
        public class SYSTEMTIME
        {
            public short wYear;
            public short wMonth;
            public short wDayOfWeek;
            public short wDay;
            public short wHour;
            public short wMinute;
            public short wSecond;
            public short wMilliseconds;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct Rect
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
            public int Width { get { return this.Right - this.Left; } }
            public int Height { get { return this.Bottom - this.Top; } }
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct CWPRETSTRUCT
        {
            public IntPtr lResult;
            public IntPtr lParam;
            public IntPtr wParam;
            public uint message;
            public IntPtr hwnd;
        };

        public static int HCBT_Hook = 5;
        public static int HCBT_CREATEWND  = 3;
        public static int HCBT_DESTROYWND  = 4;
        
        
        public delegate IntPtr HookProc(int nCode, IntPtr wParam, IntPtr lParam);
   
        [DllImport("Kernel32", EntryPoint = "GetCurrentThreadId", ExactSpelling = true)]
        public static extern uint GetCurrentWin32ThreadId();
        
        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsWindow(IntPtr hWnd);
        
        [DllImport("USER32", SetLastError = true)]
        public static extern IntPtr SetWindowsHookEx(int idHook, HookProc lpfn, IntPtr hMod, uint dwThreadId);

        [DllImport("USER32", SetLastError = true)]
        public static extern bool UnhookWindowsHookEx(IntPtr hHook);

        [DllImport("USER32", SetLastError = true)]
        public static extern IntPtr CallNextHookEx(IntPtr hHook, int code, IntPtr wParam, IntPtr lParam);

        public delegate bool EnumChildProc(IntPtr hWnd, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern bool EnumChildWindows(IntPtr hWndParent, EnumChildProc lpEnumFunc, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern IntPtr GetActiveWindow();

        [DllImport("user32.dll")]
        public static extern bool GetWindowRect(IntPtr hwnd, ref Rect rectangle);

        [DllImport("user32.dll")]
        public static extern bool GetClientRect(IntPtr hWnd, ref Rect rectangle);

        [DllImport("user32.dll")]
        public static extern bool GetUpdateRect(IntPtr hWnd, ref Rect rect, bool bErase);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern IntPtr LoadCursor(IntPtr hInstance, int lpCursorName);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SetProcessDPIAware();

        [DllImport("user32.dll", SetLastError = true)]
        private static extern int GetDialogBaseUnits();

        [DllImport("user32.dll", EntryPoint = "GetClassNameW", CharSet = CharSet.Unicode)]
        public static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

        [DllImport("user32.dll")]
        public static extern int GetDlgCtrlID(IntPtr hwndCtl);

        [DllImport("user32.dll")]
        public static extern IntPtr GetDlgItem(IntPtr hDlg, int nIDDlgItem);

        [DllImport("uxtheme.dll", ExactSpelling=true, CharSet=CharSet.Unicode)]
        private static extern int SetWindowTheme(IntPtr hwnd, string pszSubAppName, string pszSubIdList);

        [DllImport("user32.dll")]
        public static extern bool GetLastInputInfo(ref LASTINPUTINFO plii);

        [StructLayout(LayoutKind.Sequential)]
        public struct LASTINPUTINFO
        {
            public uint cbSize;
            public int dwTime;
        }

        public static bool EnableDPIAware()
        {
            return SetProcessDPIAware();
        }

        public static int DialogBaseUnits()
        {
            return GetDialogBaseUnits();
        }

        [DllImport("kernel32.dll")]
        public static extern IntPtr GetModuleHandle(string lpModuleName);

        [DllImport("kernel32.dll")]
        public static extern IntPtr GetProcAddress(IntPtr hModule, string procedureName);

        [DllImport("kernel32", SetLastError = true)]
        public static extern bool FreeLibrary(IntPtr hModule);

        [DllImport("DbuInvoker.dll", CharSet = CharSet.Ansi)]
        public static extern bool ExecuteScript(string dbuScript, string dbConfig, IntPtr logFunction);

        [StructLayout(LayoutKind.Sequential)]
        public struct INPUT
        {
            public uint Type;
            public MOUSEKEYBDHARDWAREINPUT Data;
        }

        [StructLayout(LayoutKind.Explicit)]
        public struct MOUSEKEYBDHARDWAREINPUT
        {
            [FieldOffset(0)]
            public MOUSEINPUT Mouse;

            [FieldOffset(0)]
            public KEYBDINPUT Keyboard;

            [FieldOffset(0)]
            public HARDWAREINPUT Hardware;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MOUSEINPUT
        {
            public Int32 X;
            public Int32 Y;
            public UInt32 MouseData;
            public UInt32 Flags;
            public UInt32 Time;
            public int ExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct HARDWAREINPUT
        {
            public UInt32 Msg;
            public UInt16 ParamL;
            public UInt16 ParamH;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct KEYBDINPUT
        {
            public ushort Vk;
            public ushort Scan;
            public uint Flags;
            public uint Time;
            public int ExtraInfo;
        }
        
        [DllImport("USER32.dll")]
        public static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);
        

        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        public static extern int GetWindowTextLength(IntPtr hWnd);

        public static string GetWindowText(IntPtr hwnd)
        {
            // Allocate correct string length first
            int length = GetWindowTextLength(hwnd);
            StringBuilder sb = new StringBuilder(length + 1);
            GetWindowText(hwnd, sb, sb.Capacity);
            return sb.ToString();
        }
        
        public static string GetClassName(IntPtr hwnd)
        {
            StringBuilder sb = new StringBuilder(256);
            GetClassName(hwnd, sb, sb.Capacity);
            return sb.ToString();
        }
        
        [DllImport("user32.dll", EntryPoint = "SetWindowTextW", CharSet = CharSet.Unicode)]
        public static extern bool SetWindowText(IntPtr hWnd, string lpString);

        [DllImport("gdi32.dll", ExactSpelling = true, SetLastError = true)]
        public static extern IntPtr CreateCompatibleDC(IntPtr hdc);

        [DllImport("gdi32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool BitBlt(IntPtr hdc, int nXDest, int nYDest, int nWidth, int nHeight, IntPtr hdcSrc, int nXSrc, int nYSrc, uint dwRop);

        [DllImport("gdi32.dll", ExactSpelling = true, SetLastError = true)]
        public static extern bool DeleteDC(IntPtr hdc);

        [DllImport("gdi32.dll", EntryPoint = "TextOutW")]
        public static extern bool TextOut(IntPtr hdc, int x, int y, [MarshalAs(UnmanagedType.LPWStr)] string str, int len);

        [DllImport("gdi32.dll", EntryPoint = "GetTextExtentExPointW")]
        public static extern bool GetTextExtentExPoint(IntPtr hDc, [MarshalAs(UnmanagedType.LPWStr)]string str, int nLength, int nMaxExtent, int[] lpnFit, int[] alpDx, ref Size size);

        [DllImport("gdi32.dll", EntryPoint = "GetTextExtentPoint32W")]
        public static extern int GetTextExtentPoint32(IntPtr hdc, [MarshalAs(UnmanagedType.LPWStr)] string str, int len, ref Size size);

        [DllImport("gdi32.dll")]
        public static extern int SetTextColor(IntPtr hdc, int color);

        [DllImport("gdi32.dll")]
        public static extern int SetBkMode(IntPtr hdc, int mode);

        [DllImport("gdi32.dll")]
        public static extern int SetGraphicsMode(IntPtr hdc, int iMode);

        [DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
        public static extern IntPtr LoadLibrary(string lpFileName);

        [DllImport("user32.dll")]
        public static extern bool ModifyMenu(IntPtr hMnu, uint uPosition, uint uFlags, IntPtr uIDNewItem, string lpNewItem);

        [DllImport("user32.dll")]
        public static extern bool SetMenuItemBitmaps(IntPtr hMenu, uint uPosition, uint uFlags, IntPtr hBitmapUnchecked, IntPtr hBitmapChecked);

        [DllImport("user32.dll")]
        public static extern bool InsertMenu(IntPtr hMenu, Int32 wPosition, Int32 wFlags, Int32 wIDNewItem, string lpNewItem);

        [DllImport("user32.dll")]
        public static extern IntPtr GetSystemMenu(IntPtr hWnd, bool bRevert);

        [DllImport("msvcrt.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int memcmp(byte[] b1, byte[] b2, long count);

        [DllImport("gdi32.dll")]
        public static extern int SelectClipRgn(IntPtr hdc, IntPtr hrgn);

        [DllImport("gdi32.dll")]
        public static extern IntPtr SelectObject(IntPtr hdc,
        IntPtr hgdiobj);

        [DllImport("gdi32.dll")]
        public static extern bool BitBlt(IntPtr hdcDest,
        int nXDest, int nYDest,
        int nWidth, int nHeight,
        IntPtr hdcSrc,
        int nXSrc, int nYSrc, int dwRop);

        [DllImport("gdi32.dll")]
        public static extern bool DeleteObject(IntPtr hObject);

        [DllImport("user32.dll")]
        public static extern IntPtr GetDCEx(IntPtr hWnd, IntPtr hrgnClip, int flags);

        [DllImport("user32.dll")]
        public static extern IntPtr GetDC(IntPtr hwnd);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern UInt32 SendInput(UInt32 numberOfInputs, INPUT[] inputs, Int32 sizeOfInputStructure);

        [DllImport("user32.dll")]
        public static extern int ReleaseDC(IntPtr hWnd, IntPtr hDc);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public int Left;        // x position of upper-left corner
            public int Top;         // y position of upper-left corner
            public int Right;       // x position of lower-right corner
            public int Bottom;      // y position of lower-right corner
        }

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, int uFlags);


        [DllImport("user32.dll")]
        public static extern IntPtr GetParent(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern IntPtr SetParent(IntPtr hWndChild, IntPtr hWndNewParent);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool MoveWindow(IntPtr hWnd, int X, int Y, int nWidth, int nHeight, bool bRepaint);

        [DllImport("user32.dll")]
        public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll")]
        public static extern bool CloseWindow(IntPtr hWnd);

        [DllImport("USER32.DLL")]
        public static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        //Gets window attributes
        [DllImport("USER32.DLL")]
        public static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll", EntryPoint = "FindWindow", SetLastError = true)]
        static extern IntPtr FindWindowByCaption(IntPtr ZeroOnly, string lpWindowName);

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, Int32 wMsg, bool wParam, Int32 lParam);

        [DllImport("user32.dll")]
        public static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, uint msg, int wParam, int lParam);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, StringBuilder lParam);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, [MarshalAs(UnmanagedType.LPWStr)] string lParam);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, [MarshalAs(UnmanagedType.LPWStr)] string lParam);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, ref IntPtr lParam);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, IntPtr lParam);

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GetKeyboardState(byte [] lpKeyState);

        // MapVirtualKeyEx und GetKeyboardLayout werden benötigt, um aus einem virtuellen Key das passende Zeichen / Scancode zu ermitteln
        public const uint MAPVK_VK_TO_VSC = 0;
        public const uint MAPVK_VSC_TO_VK = 1;
        public const uint MAPVK_VK_TO_CHAR = 2;
        public const uint MAPVK_VSC_TO_VK_EX = 3;

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern uint MapVirtualKeyEx(uint uCode, uint uMapType, IntPtr dwhkl);

        [DllImport("user32.dll")]
        public static extern IntPtr GetKeyboardLayout(uint idThread);

        //assorted constants needed
        public const int GWL_STYLE = -16;
        public const uint WS_CHILD =  0x40000000; //child window
        public const uint WS_POPUP = 0x80000000;
        public const uint WS_BORDER = 0x00800000; //window with border
        public const uint WS_DLGFRAME = 0x00400000; //window with double border but no title
        public const uint WS_CAPTION = WS_BORDER | WS_DLGFRAME; //window with a title bar
        public const uint WS_SYSMENU = 524288;
        public const uint WS_THICKFRAME = 262144;
        public const uint WS_MINIMIZE = 536870912;
        public const uint WS_MAXIMIZEBOX = 65536;
        public const int WM_SYSCOMMAND = 0x0112;
        public const int SC_CLOSE = 0xF060;
        
        public const int WM_PASTE = 0x0302;
        public const int WM_NCPAINT = 0x85;
        public const int WM_ERASEBKGND = 0x0014;
        public const int WM_PAINT = 0x000F;
        public const int WM_KILLFOCUS = 0x0008;

        public const int DCX_WINDOW = 0x1;
        public const int DCX_CACHE = 0x2;
        public const int DCX_CLIPCHILDREN = 0x8;
        public const int DCX_CLIPSIBLINGS = 0x10;
        public const int DCX_LOCKWINDOWUPDATE = 0x400;
        public const int SW_HIDE = 0;
        public const int SW_SHOWNORMAL = 1;
        public const int SW_SHOW = 5;
        public const int SWP_NOSIZE = 0x0001;
        public const int SWP_FRAMECHANGED = 0x0020;
        public const int SWP_NOMOVE = 0x0002;
        public const int SWP_NOACTIVATE = 0x0010;
        public const int SWP_NOZORDER = 0x0004;
        public const int SWP_SHOWWINDOW = 0x0040;
        public const int SRCCOPY = 0xCC0020;
        public const int WH_KEYBOARD = 2;
        public const int WH_KEYBOARD_LL = 13;
        public const int WM_KEYDOWN = 0x0100;    // https://docs.microsoft.com/en-us/windows/win32/inputdev/wm-keydown
        public const int WM_KEYUP = 0x0101;      // https://docs.microsoft.com/en-us/windows/win32/inputdev/wm-keyup
        public const int WM_CHAR = 0x0102;       // https://docs.microsoft.com/en-us/windows/win32/inputdev/wm-char
        public const int WM_SYSKEYDOWN = 0x0104; // https://docs.microsoft.com/en-us/windows/win32/inputdev/wm-syskeydown
        public const int WM_SYSKEYUP = 0x0105;   // https://docs.microsoft.com/en-us/windows/win32/inputdev/wm-syskeyup
        public const int WM_MOUSEWHEEL = 0x020A;
        public const int WM_NULL = 0x0;
        
        // http://sanity-free.org/143/csharp_dotnet_single_instance_application.html
        public const int HWND_BROADCAST = 0xffff;
        public static readonly int WM_SHOWME = RegisterWindowMessage("WM_SHOWME");
        [DllImport("user32")]
        public static extern bool PostMessage(IntPtr hwnd, int msg, IntPtr wparam, IntPtr lparam);
        [DllImport("user32")]
        public static extern int RegisterWindowMessage(string message);
        
        [DllImport("User32")]
        public static extern int GetGuiResources(IntPtr hProcess, int uiFlags);
        
        public const uint LOAD_LIBRARY_SEARCH_DEFAULT_DIRS = 0x00001000;

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern bool SetDefaultDllDirectories(uint flags);
        
        [DllImport("kernel32", CharSet=CharSet.Unicode, SetLastError = true)]
        public static extern int AddDllDirectory(string path);
        
        [DllImport("kernel32", CharSet=CharSet.Unicode, SetLastError = true)]
        public static extern int RemoveDllDirectory(int cookie);
    }
}

