using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

public class AutoLoginService
{
    delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

    [DllImport("user32.dll")]
    static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

    [DllImport("user32.dll")]
    static extern bool IsWindowVisible(IntPtr hWnd);

    [DllImport("user32.dll")]
    static extern IntPtr GetWindow(IntPtr hWnd, uint uCmd);

    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

    [DllImport("user32.dll")]
    static extern bool SetForegroundWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    static extern bool GetWindowRect(IntPtr hWnd, out RECT rect);

    [DllImport("user32.dll")]
    static extern bool PrintWindow(IntPtr hWnd, IntPtr hdcBlt, uint nFlags);

    [DllImport("user32.dll")]
    static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);

    [DllImport("user32.dll")]
    static extern bool SetCursorPos(int x, int y);

    [DllImport("user32.dll")]
    static extern bool GetCursorPos(out POINT point);

    [DllImport("user32.dll")]
    static extern void mouse_event(uint dwFlags, int dx, int dy, int dwData, UIntPtr dwExtraInfo);

    [StructLayout(LayoutKind.Sequential)]
    struct RECT
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;
    }

    [StructLayout(LayoutKind.Sequential)]
    struct POINT
    {
        public int X;
        public int Y;
    }

    const uint GW_OWNER = 4;
    const uint KEYEVENTF_KEYUP = 0x0002;
    const byte VK_CONTROL = 0x11;
    const byte VK_V = 0x56;
    const uint PW_RENDERFULLCONTENT = 0x2;
    const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
    const uint MOUSEEVENTF_LEFTUP = 0x0004;

    // Relative position of the password field inside the Pearl Abyss login
    // window, measured from a reference screenshot of that window (1453x804).
    const double PasswordFieldXRatio = 680.0 / 1453.0;
    const double PasswordFieldYRatio = 272.0 / 804.0;

    const int SettleMaxWaitMs = 10000;
    const int SettlePollIntervalMs = 250;
    const int SettleStableFramesNeeded = 5;
    const double SettleDiffThreshold = 1.0;
    // Measured against the real Pearl Abyss window: the "Actualizando"
    // (patch-check) screen that appears before the login form sits stable
    // around stddev ~15.2 for well over a second; the real login form (with
    // the email/password fields rendered) sits around ~21.0. The threshold
    // must clear the patch-check screen so we don't click/paste into it.
    const double SettleMinContentStdDev = 18.0;
    const int SettleFallbackDelayMs = 5000;

    readonly AppLogger _logger;

    public AutoLoginService(AppLogger logger)
    {
        _logger = logger;
    }

    public bool TryPastePassword(string windowTitleHint, int timeoutMs)
    {
        if (string.IsNullOrEmpty(windowTitleHint))
        {
            _logger.Warn("PA_WINDOW_HINT vacio, no se puede detectar la ventana de PAPatcher automaticamente.");
            return false;
        }

        DateTime deadline = DateTime.Now.AddMilliseconds(timeoutMs);

        while (DateTime.Now < deadline)
        {
            IntPtr hwnd = FindVisibleWindowByTitle(windowTitleHint);

            if (hwnd != IntPtr.Zero)
            {
                SetForegroundWindow(hwnd);
                WaitForWindowToSettle(hwnd);
                ClickPasswordField(hwnd);
                Thread.Sleep(150);
                SendCtrlV();

                _logger.Info("Password pegada automaticamente en la ventana de PAPatcher.");
                return true;
            }

            Thread.Sleep(300);
        }

        _logger.Warn("No se encontro la ventana de PAPatcher a tiempo. Pega la password manualmente (Ctrl+V).");
        return false;
    }

    void WaitForWindowToSettle(IntPtr hwnd)
    {
        RECT rect;
        if (!GetWindowRect(hwnd, out rect))
        {
            Thread.Sleep(SettleFallbackDelayMs);
            return;
        }

        int width = rect.Right - rect.Left;
        int height = rect.Bottom - rect.Top;

        if (width <= 0 || height <= 0)
        {
            Thread.Sleep(SettleFallbackDelayMs);
            return;
        }

        DateTime deadline = DateTime.Now.AddMilliseconds(SettleMaxWaitMs);
        byte[] previous = null;
        int stableCount = 0;

        while (DateTime.Now < deadline)
        {
            byte[] current;

            try
            {
                current = CaptureSignature(hwnd, width, height);
            }
            catch (Exception ex)
            {
                _logger.Warn(string.Format("No se pudo capturar la ventana para detectar estabilidad: {0}", ex.Message));
                Thread.Sleep(SettleFallbackDelayMs);
                return;
            }

            bool hasRealContent = ComputeStdDev(current) >= SettleMinContentStdDev;

            if (hasRealContent && previous != null && SignaturesSimilar(previous, current))
            {
                stableCount++;
            }
            else
            {
                stableCount = 0;
            }

            previous = current;

            if (stableCount >= SettleStableFramesNeeded)
            {
                return;
            }

            Thread.Sleep(SettlePollIntervalMs);
        }
    }

    byte[] CaptureSignature(IntPtr hwnd, int width, int height)
    {
        using (Bitmap full = new Bitmap(width, height, PixelFormat.Format32bppArgb))
        {
            using (Graphics g = Graphics.FromImage(full))
            {
                IntPtr hdc = g.GetHdc();
                try
                {
                    PrintWindow(hwnd, hdc, PW_RENDERFULLCONTENT);
                }
                finally
                {
                    g.ReleaseHdc(hdc);
                }
            }

            using (Bitmap small = new Bitmap(64, 36, PixelFormat.Format32bppArgb))
            {
                using (Graphics g2 = Graphics.FromImage(small))
                {
                    g2.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.Bilinear;
                    g2.DrawImage(full, 0, 0, 64, 36);
                }

                BitmapData data = small.LockBits(
                    new Rectangle(0, 0, 64, 36),
                    ImageLockMode.ReadOnly,
                    PixelFormat.Format32bppArgb);

                try
                {
                    int byteCount = data.Stride * small.Height;
                    byte[] bytes = new byte[byteCount];
                    Marshal.Copy(data.Scan0, bytes, 0, byteCount);
                    return bytes;
                }
                finally
                {
                    small.UnlockBits(data);
                }
            }
        }
    }

    // Standard deviation of the B/G/R bytes only (skips the alpha byte of
    // every BGRA pixel, which is constant and would otherwise dilute the
    // signal - a solid alpha=255 next to near-black RGB looks "varied" if
    // alpha is included, even though the image itself is a blank frame).
    double ComputeStdDev(byte[] signature)
    {
        if (signature.Length == 0)
        {
            return 0;
        }

        double sum = 0;
        int count = 0;
        for (int i = 0; i < signature.Length; i++)
        {
            if (i % 4 == 3)
            {
                continue;
            }

            sum += signature[i];
            count++;
        }

        if (count == 0)
        {
            return 0;
        }

        double mean = sum / count;

        double sqDiffSum = 0;
        for (int i = 0; i < signature.Length; i++)
        {
            if (i % 4 == 3)
            {
                continue;
            }

            double diff = signature[i] - mean;
            sqDiffSum += diff * diff;
        }

        return Math.Sqrt(sqDiffSum / count);
    }

    bool SignaturesSimilar(byte[] a, byte[] b)
    {
        if (a.Length != b.Length)
        {
            return false;
        }

        long totalDiff = 0;
        for (int i = 0; i < a.Length; i++)
        {
            totalDiff += Math.Abs(a[i] - b[i]);
        }

        double avgDiff = (double)totalDiff / a.Length;
        return avgDiff < SettleDiffThreshold;
    }

    IntPtr FindVisibleWindowByTitle(string hint)
    {
        IntPtr result = IntPtr.Zero;

        EnumWindows((hWnd, lParam) =>
        {
            if (!IsWindowVisible(hWnd) || GetWindow(hWnd, GW_OWNER) != IntPtr.Zero)
            {
                return true;
            }

            StringBuilder sb = new StringBuilder(256);
            GetWindowText(hWnd, sb, sb.Capacity);

            if (sb.ToString().IndexOf(hint, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                result = hWnd;
                return false;
            }

            return true;
        }, IntPtr.Zero);

        return result;
    }

    void ClickPasswordField(IntPtr hwnd)
    {
        RECT rect;
        if (!GetWindowRect(hwnd, out rect))
        {
            return;
        }

        int width = rect.Right - rect.Left;
        int height = rect.Bottom - rect.Top;

        if (width <= 0 || height <= 0)
        {
            return;
        }

        int x = rect.Left + (int)(width * PasswordFieldXRatio);
        int y = rect.Top + (int)(height * PasswordFieldYRatio);

        POINT originalPos;
        bool hasOriginalPos = GetCursorPos(out originalPos);

        SetCursorPos(x, y);
        mouse_event(MOUSEEVENTF_LEFTDOWN, 0, 0, 0, UIntPtr.Zero);
        mouse_event(MOUSEEVENTF_LEFTUP, 0, 0, 0, UIntPtr.Zero);

        if (hasOriginalPos)
        {
            SetCursorPos(originalPos.X, originalPos.Y);
        }
    }

    void SendCtrlV()
    {
        keybd_event(VK_CONTROL, 0, 0, UIntPtr.Zero);
        keybd_event(VK_V, 0, 0, UIntPtr.Zero);
        keybd_event(VK_V, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
        keybd_event(VK_CONTROL, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
    }
}
