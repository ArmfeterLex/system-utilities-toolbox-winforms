using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using System.Globalization;
using System.Drawing;
using System.IO;

namespace WindowsFormsApp11
{
    public partial class Form1 : Form
    {
        [DllImport("user32.dll")]
        private static extern bool SwapMouseButton(bool fSwap);

        [DllImport("user32.dll")]
        private static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);

        [DllImport("user32.dll")]
        private static extern bool GetLastInputInfo(ref LASTINPUTINFO plii);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        private const byte VK_CAPITAL = 0x14;
        private const byte VK_NUMLOCK = 0x90;
        private const byte VK_SCROLL = 0x91;
        private const uint KEYEVENTF_EXTENDEDKEY = 0x0001;
        private const uint KEYEVENTF_KEYUP = 0x0002;

        [StructLayout(LayoutKind.Sequential)]
        private struct LASTINPUTINFO
        {
            public uint cbSize;
            public uint dwTime;
        }

        public Form1()
        {
            InitializeComponent();
            timer1.Interval = 1000;
            timer1.Tick += Timer1_Tick;
            timer1.Start();
            UpdateLocksStatus();
            UpdateLanguageLabel();
        }

        private void btnHideCursor_MouseEnter(object sender, EventArgs e)
        {
            Cursor.Hide();
        }

        private void btnHideCursor_MouseLeave(object sender, EventArgs e)
        {
            Cursor.Show();
        }

        private void btnSwap_Click(object sender, EventArgs e)
        {
            SwapMouseButton(true);
        }

        private void btnRestore_Click(object sender, EventArgs e)
        {
            SwapMouseButton(false);
        }

        private void rbRussian_CheckedChanged(object sender, EventArgs e)
        {
            if (rbRussian.Checked)
            {
                try
                {
                    InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(new CultureInfo("ru-RU"));
                    UpdateLanguageLabel();
                }
                catch { }
            }
        }

        private void rbEnglish_CheckedChanged(object sender, EventArgs e)
        {
            if (rbEnglish.Checked)
            {
                try
                {
                    InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(new CultureInfo("en-US"));
                    UpdateLanguageLabel();
                }
                catch { }
            }
        }

        private void btnSendKeys_Click(object sender, EventArgs e)
        {
            Process note = Process.Start("notepad.exe");
            if (note == null)
            {
                MessageBox.Show("Не удалось запустить Блокнот.");
                return;
            }

            if (!note.WaitForInputIdle(5000))
            {
                MessageBox.Show("Блокнот не ответил. Попробуйте снова.");
                note.Kill();
                return;
            }

            IntPtr h = FindWindow("Notepad", null);

            if (h == IntPtr.Zero)
            {
                string[] titles = { "Блокнот", "Notepad", "Блокнот -", "Notepad -", "Untitled - Notepad", "Безымянный - Блокнот" };
                foreach (string title in titles)
                {
                    h = FindWindow(null, title);
                    if (h != IntPtr.Zero) break;
                }
            }

            if (h == IntPtr.Zero)
            {
                MessageBox.Show("Не удалось найти окно Блокнота. Попробуйте открыть его вручную и повторить.");
                note.Kill();
                return;
            }

            SetForegroundWindow(h);

            string textToSend = txtContext.Text;
            if (string.IsNullOrEmpty(textToSend))
            {
                SendKeys.SendWait("Пустое поле! Ничего не отправлено.");
            }
            else
            {
                SendKeys.SendWait(textToSend);
            }
        }

        private void btnToggleCaps_Click(object sender, EventArgs e)
        {
            keybd_event(VK_CAPITAL, 0x45, KEYEVENTF_EXTENDEDKEY, UIntPtr.Zero);
            keybd_event(VK_CAPITAL, 0x45, KEYEVENTF_EXTENDEDKEY | KEYEVENTF_KEYUP, UIntPtr.Zero);
            UpdateLocksStatus();
        }

        private void btnToggleNum_Click(object sender, EventArgs e)
        {
            keybd_event(VK_NUMLOCK, 0x45, KEYEVENTF_EXTENDEDKEY, UIntPtr.Zero);
            keybd_event(VK_NUMLOCK, 0x45, KEYEVENTF_EXTENDEDKEY | KEYEVENTF_KEYUP, UIntPtr.Zero);
            UpdateLocksStatus();
        }

        private void btnToggleScroll_Click(object sender, EventArgs e)
        {
            keybd_event(VK_SCROLL, 0x45, KEYEVENTF_EXTENDEDKEY, UIntPtr.Zero);
            keybd_event(VK_SCROLL, 0x45, KEYEVENTF_EXTENDEDKEY | KEYEVENTF_KEYUP, UIntPtr.Zero);
            UpdateLocksStatus();
        }

        private void UpdateLocksStatus()
        {
            lblCaps.Text = "CapsLock: " + (Control.IsKeyLocked(Keys.CapsLock) ? "Выкл" : "Вкл");
            lblNum.Text = "NumLock: " + (Control.IsKeyLocked(Keys.NumLock) ? "Выкл" : "Вкл");
            lblScroll.Text = "ScrollLock: " + (Control.IsKeyLocked(Keys.Scroll) ? "Выкл" : "Вкл");
        }

        private void UpdateLanguageLabel()
        {
            string langCode = InputLanguage.CurrentInputLanguage.Culture.TwoLetterISOLanguageName.ToUpper();
            string displayLang = langCode == "RU" ? "RU" : "EN";
            lblLang.Text = displayLang;
            lblLang.BackColor = Color.LightBlue;
            lblLang.ForeColor = Color.Black;
        }

        private void Timer1_Tick(object sender, EventArgs e)
        {
            LASTINPUTINFO lastInput = new LASTINPUTINFO();
            lastInput.cbSize = (uint)Marshal.SizeOf(lastInput);
            if (GetLastInputInfo(ref lastInput))
            {
                uint idleTime = (uint)(Environment.TickCount - (int)lastInput.dwTime);
                int seconds = (int)(idleTime / 1000);
                this.Text = "Бездействие: " + seconds + " сек";
            }
        }

        private void txtContext_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                ContextMenuStrip cms = txtContext.ContextMenuStrip;
                if (cms != null)
                {
                    cms.Show(txtContext, e.Location);
                }
            }
        }

        private void btnScreenshot_Click(object sender, EventArgs e)
        {
            Rectangle bounds = Screen.PrimaryScreen.Bounds;
            using (Bitmap bitmap = new Bitmap(bounds.Width, bounds.Height))
            {
                using (Graphics g = Graphics.FromImage(bitmap))
                {
                    g.CopyFromScreen(Point.Empty, Point.Empty, bounds.Size);
                }

                string fileName = $"Screenshot_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.png";
                string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), fileName);
                bitmap.Save(path, System.Drawing.Imaging.ImageFormat.Png);
                MessageBox.Show($"Скриншот сохранён на рабочем столе:\n{fileName}", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}