using System.Diagnostics;
using System.Runtime.InteropServices;

namespace WindowManager;

public partial class Form1 : Form
{
    [DllImport("user32.dll")]
    private static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

    [DllImport("user32.dll")]
    private static extern bool MoveWindow(IntPtr hWnd, int x, int y, int width, int height, bool repaint);

    [DllImport("user32.dll")]
    private static extern bool IsWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    private static extern bool SetForegroundWindow(IntPtr hWnd);

    [DllImport("shcore.dll")]
    private static extern int SetProcessDpiAwareness(int awareness);

    private const int PROCESS_PER_MONITOR_DPI_AWARE = 2;

    [StructLayout(LayoutKind.Sequential)]
    private struct RECT
    {
        public int Left, Top, Right, Bottom;
    }

    private Process? _process;
    private IntPtr _hWnd;
    private readonly System.Windows.Forms.Timer _pollTimer;

    private int _savedLeft, _savedTop, _savedWidth, _savedHeight;

    public Form1()
    {
        try { SetProcessDpiAwareness(PROCESS_PER_MONITOR_DPI_AWARE); } catch { }

        InitializeComponent();
        RefreshScreenList();

        _pollTimer = new System.Windows.Forms.Timer { Interval = 100 };
        _pollTimer.Tick += PollTimer_Tick;

        FormClosed += (_, _) => _pollTimer.Stop();
    }

    private void RefreshScreenList()
    {
        lstScreens.Items.Clear();
        foreach (var screen in Screen.AllScreens)
        {
            var b = screen.Bounds;
            var primary = screen.Primary ? " [Primary]" : "";
            lstScreens.Items.Add($"{screen.DeviceName}{primary}  —  {b.Width}x{b.Height} at ({b.Left}, {b.Top})");
        }
    }

    private void BtnBrowse_Click(object? sender, EventArgs e)
    {
        using var dlg = new OpenFileDialog
        {
            Filter = "Executable files (*.exe)|*.exe|All files (*.*)|*.*",
            Title = "Select an executable"
        };
        if (dlg.ShowDialog() == DialogResult.OK)
        {
            txtExePath.Text = dlg.FileName;
            lblStatus.Text = "Executable selected. Click Launch or Attach.";
        }
    }

    private void BtnLaunch_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtExePath.Text))
        {
            MessageBox.Show("Please select an executable first.", "No File", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            _process = Process.Start(new ProcessStartInfo
            {
                FileName = txtExePath.Text,
                UseShellExecute = true
            });

            if (_process == null)
            {
                lblStatus.Text = "Failed to start process.";
                return;
            }

            _process.WaitForInputIdle(3000);
            _hWnd = _process.MainWindowHandle;

            if (_hWnd == IntPtr.Zero)
            {
                Task.Delay(500).ContinueWith(_ =>
                {
                    Invoke(() =>
                    {
                        _process.Refresh();
                        _hWnd = _process.MainWindowHandle;
                        if (_hWnd == IntPtr.Zero)
                            lblStatus.Text = "Process started but no window found. Try Attach.";
                        else
                            StartTracking();
                    });
                });
                return;
            }

            StartTracking();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error launching: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnAttach_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtExePath.Text))
        {
            MessageBox.Show("Please select an executable first.", "No File", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var exeName = Path.GetFileNameWithoutExtension(txtExePath.Text);
        var procs = Process.GetProcessesByName(exeName);

        if (procs.Length == 0)
        {
            MessageBox.Show($"No running process found for '{exeName}'.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        foreach (var p in procs)
        {
            if (p.MainWindowHandle != IntPtr.Zero)
            {
                _process = p;
                _hWnd = p.MainWindowHandle;
                StartTracking();
                return;
            }
        }

        MessageBox.Show($"Process '{exeName}' is running but has no visible window.", "No Window", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private void StartTracking()
    {
        _pollTimer.Start();
        lblStatus.Text = $"Tracking window (handle: 0x{_hWnd:X})";
    }

    private void PollTimer_Tick(object? sender, EventArgs e)
    {
        if (_hWnd == IntPtr.Zero || !IsWindow(_hWnd))
        {
            _pollTimer.Stop();
            txtLeft.Text = txtTop.Text = txtWidth.Text = txtHeight.Text = "";
            lblStatus.Text = "Window closed or lost.";
            return;
        }

        if (GetWindowRect(_hWnd, out RECT rect))
        {
            int w = rect.Right - rect.Left;
            int h = rect.Bottom - rect.Top;
            txtLeft.Text = rect.Left.ToString();
            txtTop.Text = rect.Top.ToString();
            txtWidth.Text = w.ToString();
            txtHeight.Text = h.ToString();
        }
    }

    private void BtnSet_Click(object? sender, EventArgs e)
    {
        if (_hWnd == IntPtr.Zero || !IsWindow(_hWnd))
        {
            MessageBox.Show("No tracked window.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (GetWindowRect(_hWnd, out RECT rect))
        {
            _savedLeft = rect.Left;
            _savedTop = rect.Top;
            _savedWidth = rect.Right - rect.Left;
            _savedHeight = rect.Bottom - rect.Top;
            txtSavedLeft.Text = _savedLeft.ToString();
            txtSavedTop.Text = _savedTop.ToString();
            txtSavedWidth.Text = _savedWidth.ToString();
            txtSavedHeight.Text = _savedHeight.ToString();

            lblStatus.Text = "Position saved.";
        }
    }

    private void BtnMove_Click(object? sender, EventArgs e)
    {
        if (_hWnd == IntPtr.Zero || !IsWindow(_hWnd))
        {
            MessageBox.Show("No tracked window.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!int.TryParse(txtSavedLeft.Text, out int left) ||
            !int.TryParse(txtSavedTop.Text, out int top) ||
            !int.TryParse(txtSavedWidth.Text, out int width) ||
            !int.TryParse(txtSavedHeight.Text, out int height))
        {
            MessageBox.Show("Enter valid numbers for all saved position fields.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        MoveWindow(_hWnd, left, top, width, height, true);
        SetForegroundWindow(_hWnd);
        lblStatus.Text = $"Window moved to ({left}, {top}) size {width}x{height}.";
    }
}
