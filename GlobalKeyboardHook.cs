using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Windows.Input;
using Recom.Core.Utils;
using KeyEventArgs = System.Windows.Forms.KeyEventArgs;

namespace Recom.Utils;

public class GlobalKeyboardHook : IDisposable
{
    // somewhere out there there should be a documentation for these numbers, but i didn't found one
    private const uint LParamAlt = 0x2;
    private const uint LParamKeyUp = 0xC;
    private const uint LParamKeyDown = 0x0;
    private const uint LParamKeyRepeat = 0x4;
    private readonly Action<KeyEventArgs> _keyDownHookForward;
    private readonly Action<KeyEventArgs> _keyUpHookForward;

    private IntPtr _windowsHookHandle;
    private IntPtr _user32LibraryHandle;
    private NativeMethods.HookProc _hookProc;


    /// <summary>
    ///     Instead of using events, i use a Action here. This is because, the hook is triggered by the event queue. So don't
    ///     want to put
    ///     any more messages to the event queue until the hook is processed.
    /// </summary>
    /// <param name="keyDownHookForward">The action that should be called when a keyboard down input occurs</param>
    /// <param name="keyUpHookForward">The action that should be called when a keyboard up input occurs</param>
    public GlobalKeyboardHook(Action<KeyEventArgs> keyDownHookForward, Action<KeyEventArgs> keyUpHookForward = null)
    {
        _keyDownHookForward = keyDownHookForward;
        _keyUpHookForward = keyUpHookForward;
        _windowsHookHandle = IntPtr.Zero;
        _user32LibraryHandle = IntPtr.Zero;
        _hookProc = LowLevelKeyboardProc; // we must keep alive _hookProc, because GC is not aware about SetWindowsHookEx behaviour.

        _user32LibraryHandle = NativeMethods.LoadLibrary("user32");
        if (_user32LibraryHandle == IntPtr.Zero)
        {
            int errorCode = Marshal.GetLastWin32Error();
            throw new ApplicationException("Failed to load library 'user32.dll'. See inner exception.", new Win32Exception(errorCode));
        }

        _windowsHookHandle = NativeMethods.SetWindowsHookEx(NativeMethods.WH_KEYBOARD, _hookProc, _user32LibraryHandle, NativeMethods.GetCurrentThreadId());
        if (_windowsHookHandle == IntPtr.Zero)
        {
            int errorCode = Marshal.GetLastWin32Error();
            throw new ApplicationException($"Failed to adjust keyboard hooks for ''. See inner exception.", new Win32Exception(errorCode));
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    private void Dispose(bool disposing)
    {
        if (disposing)
        {
            // because we can unhook only in the same thread, not in garbage collector thread
            if (_windowsHookHandle != IntPtr.Zero)
            {
                if (!NativeMethods.UnhookWindowsHookEx(_windowsHookHandle))
                {
                    int errorCode = Marshal.GetLastWin32Error();
                    throw new ApplicationException($"Failed to remove keyboard hooks for ''. See inner exception.", new Win32Exception(errorCode));
                }

                _windowsHookHandle = IntPtr.Zero;

                // ReSharper disable once DelegateSubtraction
                _hookProc -= LowLevelKeyboardProc;
            }
        }

        if (_user32LibraryHandle != IntPtr.Zero)
        {
            if (!NativeMethods.FreeLibrary(_user32LibraryHandle)) // reduces reference to library by 1.
            {
                int errorCode = Marshal.GetLastWin32Error();
                throw new ApplicationException("Failed to unload library 'user32.dll'. See inner exception.", new Win32Exception(errorCode));
            }

            _user32LibraryHandle = IntPtr.Zero;
        }
    }

    ~GlobalKeyboardHook()
    {
        Dispose(false);
    }


    /// <remarks>
    ///     https://docs.microsoft.com/en-us/previous-versions/windows/desktop/legacy/ms644985(v=vs.85)
    /// </remarks>
    private IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam)
    {
        if (nCode != 0)
        {
            // If nCode is less than zero, the hook procedure must pass the message to the CallNextHookEx function
            // without further processing and should return the value returned by CallNextHookEx. 
            return NativeMethods.CallNextHookEx(IntPtr.Zero, nCode, wParam, lParam);
        }

        // easy, just cast the wParam
        int keyCode = (int)wParam;

        // Magic, due the lack of documentation, but with some luck we except the KeyBordState information in the highest 4 bits of lparam
        uint keyState = ((uint)lParam >> 28) & (LParamKeyUp | LParamKeyDown | LParamKeyRepeat);

        if (_keyUpHookForward != null && keyState == LParamKeyUp && InvokeHookForward(keyCode, _keyUpHookForward))
        {
            // If the hook procedure processed the message, it may return a nonzero value to prevent the system from
            // passing the message to the rest of the hook chain or the target window procedure.
            NativeMethods.CallNextHookEx(IntPtr.Zero, nCode, wParam, lParam);
            return (IntPtr)1;
        }

        if (_keyDownHookForward != null && keyState == LParamKeyDown && InvokeHookForward(keyCode, _keyDownHookForward))
        {
            // If the hook procedure processed the message, it may return a nonzero value to prevent the system from
            // passing the message to the rest of the hook chain or the target window procedure.
            NativeMethods.CallNextHookEx(IntPtr.Zero, nCode, wParam, lParam);
            return (IntPtr)1;
        }

        // If nCode is greater than or equal to zero, and the hook procedure did not process the message,
        // it is highly recommended that you call CallNextHookEx and return the value it returns;
        return NativeMethods.CallNextHookEx(IntPtr.Zero, nCode, wParam, lParam);
    }


    private bool InvokeHookForward(int vkCode, Action<KeyEventArgs> keyHookForward)
    {
        var modifiers = Keyboard.Modifiers;

        var keysModifier = ((modifiers & ModifierKeys.Alt) != 0 ? (int)Keys.Alt : 0)
                           | ((modifiers & ModifierKeys.Control) != 0 ? (int)Keys.Control : 0)
                           | ((modifiers & ModifierKeys.Shift) != 0 ? (int)Keys.Shift : 0)
                           | ((modifiers & ModifierKeys.Windows) != 0 ? (int)Keys.LWin : 0);

        var keys = (Keys)(vkCode | keysModifier);


        KeyEventArgs keyEventArgs = new KeyEventArgs(keys);

        keyHookForward?.Invoke(keyEventArgs);

        if (keyEventArgs.Handled)
        {
            // If the hook procedure processed the message, it may return a nonzero value to prevent the system from
            // passing the message to the rest of the hook chain or the target window procedure.
            {
                return true;
            }
        }

        return false;
    }


    [DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
    private static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    private static extern int GetWindowThreadProcessId(IntPtr handle, out int processId);
}