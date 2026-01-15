using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows.Forms;
using Recom.Core.Utils;
using Recom.Utils;

namespace DxTest;

public partial class Form1 : Form
{
    readonly object _mutex = new object();

    public Form1()
    {
        InitializeComponent();

        this.Shown += (s, e) => { control.Focus(); };
        this.Closed += (s, e) => { this.UnregisterKeyboardHook(); };
    }

    BindingList<Data> dataList = new BindingList<Data>()
    {
        new Data() { Value = 1, Display = "Grube, Claire" },
        new Data() { Value = 2, Display = "Baum, Jan" },
        new Data() { Value = 2, Display = "Böhm, Hans" },
        new Data() { Value = 3, Display = "Tom, Ate" },
        new Data() { Value = 2, Display = "Häcker, Böser" },
    };

    private void Form1_Load(object sender, EventArgs e)
    {
        control.DataSource = dataList;
        control.DisplayMember = nameof(Data.Display);
        control.ValueMember = nameof(Data.Value);

        control.GotFocus += (s, e) => { this.RegisterKeyboardHook(); };
        control.LostFocus += (s, e) => { this.UnregisterKeyboardHook(); };
    }


    private GlobalKeyboardHook _globalKeyboardHook;

    private void UnregisterKeyboardHook()
    {
        if (_globalKeyboardHook != null)
        {
            //this.Disposables.Remove(_globalKeyboardHook);
            _globalKeyboardHook.Dispose();
            _globalKeyboardHook = null;
        }
    }

    private void RegisterKeyboardHook()
    {
        if (_globalKeyboardHook != null)
        {
            this.UnregisterKeyboardHook();
        }

        _globalKeyboardHook = new GlobalKeyboardHook(this.OnKeyPressed);
        //this.Disposables.Add(_globalKeyboardHook);
    }

    private void OnKeyPressed(KeyEventArgs e)
    {
        this.HandleKeypress(e, out bool forwardToControl);

        // mutex is required as the control might get invalid due tue stopping or canceling from outside/descendant
        // just when messages are still about to process
        lock (_mutex)
        {
            if (forwardToControl && !e.Handled
                                 && control != null && control.IsHandleCreated && !control.IsDisposed)
            {
                Debug.WriteLine($"Forward {e.KeyValue} -> {e.KeyCode}");

                // Determine scan code using current keyboard layout
                try
                {
                    IntPtr hkl = Recom.Core.Utils.NativeMethods.GetKeyboardLayout(0);
                    uint scanCode = Recom.Core.Utils.NativeMethods.MapVirtualKeyEx((uint)e.KeyValue, Recom.Core.Utils.NativeMethods.MAPVK_VK_TO_VSC, hkl);

                    // lParam format for key messages: repeat count (low 16), scan code (bits 16-23), extended (bit 24), context (bit 29), previous key state (bit 30), transition state (bit 31)
                    int lParamKeyDown = (1 & 0xffff) | ((int)(scanCode & 0xff) << 16);
                    int lParamKeyUp = lParamKeyDown | (1 << 30) | (1 << 31);

                    // For WM_CHAR we need the character value as wParam. Try to translate virtual key to char using MapVirtualKeyEx with MAPVK_VK_TO_CHAR.
                    uint charCode = Recom.Core.Utils.NativeMethods.MapVirtualKeyEx((uint)e.KeyValue, Recom.Core.Utils.NativeMethods.MAPVK_VK_TO_CHAR, hkl);
                    int wParamChar = (int)(charCode != 0 ? charCode : (uint)e.KeyValue);

                    int result = 0;
                    result += Recom.Core.Utils.NativeMethods.SendMessage(control.Handle, Recom.Core.Utils.NativeMethods.WM_KEYDOWN, e.KeyValue, lParamKeyDown);
                    result += Recom.Core.Utils.NativeMethods.SendMessage(control.Handle, Recom.Core.Utils.NativeMethods.WM_CHAR, wParamChar, (int)((1 & 0xffff) | ((scanCode & 0xff) << 16)));
                    result += Recom.Core.Utils.NativeMethods.SendMessage(control.Handle, Recom.Core.Utils.NativeMethods.WM_KEYUP, e.KeyValue, lParamKeyUp);

                    Debug.WriteLine($"Forward returned {result}");

                    e.Handled = result == 0;
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Error forwarding key: {ex}");
                }
            }
        }
    }

    /// <summary>
    /// Allow to override some handling in descendant classes.
    /// </summary>
    /// <param name="eventArgs">The globally caught key stroke information.</param>
    /// <param name="forwardToControl">When set to true, the key stroke is forwarded to the inner control using SendMessage.</param>
    protected virtual void HandleKeypress(KeyEventArgs e, out bool forwardToControl)
    {
        if (!e.Handled)
        {
            Debug.WriteLine($"KEY {e.KeyValue} -> {e.KeyCode} +{e.Modifiers}");
        }

        forwardToControl = true;
    }
}

public class Data
{
    public int Value { get; set; }

    public string Display { get; set; }
}