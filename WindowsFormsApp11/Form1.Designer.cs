using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp11
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private Button btnHideCursor;
        private Button btnSwap;
        private Button btnRestore;
        private RadioButton rbRussian;
        private RadioButton rbEnglish;
        private Label lblLang;
        private Button btnSendKeys;
        private Button btnToggleCaps;
        private Button btnToggleNum;
        private Button btnToggleScroll;
        private TextBox txtContext;
        private Timer timer1;
        private Label lblCaps;
        private Label lblNum;
        private Label lblScroll;
        private Button btnScreenshot;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.btnHideCursor = new System.Windows.Forms.Button();
            this.btnSwap = new System.Windows.Forms.Button();
            this.btnRestore = new System.Windows.Forms.Button();
            this.rbRussian = new System.Windows.Forms.RadioButton();
            this.rbEnglish = new System.Windows.Forms.RadioButton();
            this.lblLang = new System.Windows.Forms.Label();
            this.btnSendKeys = new System.Windows.Forms.Button();
            this.btnToggleCaps = new System.Windows.Forms.Button();
            this.btnToggleNum = new System.Windows.Forms.Button();
            this.btnToggleScroll = new System.Windows.Forms.Button();
            this.txtContext = new System.Windows.Forms.TextBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.lblCaps = new System.Windows.Forms.Label();
            this.lblNum = new System.Windows.Forms.Label();
            this.lblScroll = new System.Windows.Forms.Label();
            this.btnScreenshot = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnHideCursor
            // 
            this.btnHideCursor.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHideCursor.Location = new System.Drawing.Point(12, 12);
            this.btnHideCursor.Name = "btnHideCursor";
            this.btnHideCursor.Size = new System.Drawing.Size(160, 30);
            this.btnHideCursor.TabIndex = 0;
            this.btnHideCursor.Text = "Скрыть указатель";
            this.btnHideCursor.UseVisualStyleBackColor = true;
            this.btnHideCursor.MouseEnter += new System.EventHandler(this.btnHideCursor_MouseEnter);
            this.btnHideCursor.MouseLeave += new System.EventHandler(this.btnHideCursor_MouseLeave);
            // 
            // btnSwap
            // 
            this.btnSwap.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSwap.Location = new System.Drawing.Point(12, 48);
            this.btnSwap.Name = "btnSwap";
            this.btnSwap.Size = new System.Drawing.Size(75, 30);
            this.btnSwap.TabIndex = 1;
            this.btnSwap.Text = "Поменять";
            this.btnSwap.UseVisualStyleBackColor = true;
            this.btnSwap.Click += new System.EventHandler(this.btnSwap_Click);
            // 
            // btnRestore
            // 
            this.btnRestore.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRestore.Location = new System.Drawing.Point(93, 48);
            this.btnRestore.Name = "btnRestore";
            this.btnRestore.Size = new System.Drawing.Size(79, 30);
            this.btnRestore.TabIndex = 2;
            this.btnRestore.Text = "Восстановить";
            this.btnRestore.UseVisualStyleBackColor = true;
            this.btnRestore.Click += new System.EventHandler(this.btnRestore_Click);
            // 
            // rbRussian
            // 
            this.rbRussian.AutoSize = true;
            this.rbRussian.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbRussian.Location = new System.Drawing.Point(12, 84);
            this.rbRussian.Name = "rbRussian";
            this.rbRussian.Size = new System.Drawing.Size(67, 17);
            this.rbRussian.TabIndex = 3;
            this.rbRussian.TabStop = true;
            this.rbRussian.Text = "Русский";
            this.rbRussian.UseVisualStyleBackColor = true;
            this.rbRussian.CheckedChanged += new System.EventHandler(this.rbRussian_CheckedChanged);
            // 
            // rbEnglish
            // 
            this.rbEnglish.AutoSize = true;
            this.rbEnglish.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbEnglish.Location = new System.Drawing.Point(12, 117);
            this.rbEnglish.Name = "rbEnglish";
            this.rbEnglish.Size = new System.Drawing.Size(85, 17);
            this.rbEnglish.TabIndex = 4;
            this.rbEnglish.TabStop = true;
            this.rbEnglish.Text = "Английский";
            this.rbEnglish.UseVisualStyleBackColor = true;
            this.rbEnglish.CheckedChanged += new System.EventHandler(this.rbEnglish_CheckedChanged);
            // 
            // lblLang
            // 
            this.lblLang.AutoSize = true;
            this.lblLang.BackColor = System.Drawing.Color.Transparent;
            this.lblLang.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblLang.ForeColor = System.Drawing.Color.MediumBlue;
            this.lblLang.Location = new System.Drawing.Point(119, 95);
            this.lblLang.Name = "lblLang";
            this.lblLang.Size = new System.Drawing.Size(43, 25);
            this.lblLang.TabIndex = 5;
            this.lblLang.Text = "EN";
            // 
            // btnSendKeys
            // 
            this.btnSendKeys.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSendKeys.Location = new System.Drawing.Point(12, 142);
            this.btnSendKeys.Name = "btnSendKeys";
            this.btnSendKeys.Size = new System.Drawing.Size(160, 30);
            this.btnSendKeys.TabIndex = 6;
            this.btnSendKeys.Text = "Отправить в Блокнот";
            this.btnSendKeys.UseVisualStyleBackColor = true;
            this.btnSendKeys.Click += new System.EventHandler(this.btnSendKeys_Click);
            // 
            // btnToggleCaps
            // 
            this.btnToggleCaps.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToggleCaps.Location = new System.Drawing.Point(12, 178);
            this.btnToggleCaps.Name = "btnToggleCaps";
            this.btnToggleCaps.Size = new System.Drawing.Size(50, 30);
            this.btnToggleCaps.TabIndex = 7;
            this.btnToggleCaps.Text = "Caps";
            this.btnToggleCaps.UseVisualStyleBackColor = true;
            this.btnToggleCaps.Click += new System.EventHandler(this.btnToggleCaps_Click);
            // 
            // btnToggleNum
            // 
            this.btnToggleNum.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToggleNum.Location = new System.Drawing.Point(68, 178);
            this.btnToggleNum.Name = "btnToggleNum";
            this.btnToggleNum.Size = new System.Drawing.Size(50, 30);
            this.btnToggleNum.TabIndex = 8;
            this.btnToggleNum.Text = "Num";
            this.btnToggleNum.UseVisualStyleBackColor = true;
            this.btnToggleNum.Click += new System.EventHandler(this.btnToggleNum_Click);
            // 
            // btnToggleScroll
            // 
            this.btnToggleScroll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToggleScroll.Location = new System.Drawing.Point(124, 178);
            this.btnToggleScroll.Name = "btnToggleScroll";
            this.btnToggleScroll.Size = new System.Drawing.Size(48, 30);
            this.btnToggleScroll.TabIndex = 9;
            this.btnToggleScroll.Text = "Scrl";
            this.btnToggleScroll.UseVisualStyleBackColor = true;
            this.btnToggleScroll.Click += new System.EventHandler(this.btnToggleScroll_Click);
            // 
            // txtContext
            // 
            this.txtContext.Location = new System.Drawing.Point(190, 12);
            this.txtContext.Multiline = true;
            this.txtContext.Name = "txtContext";
            this.txtContext.Size = new System.Drawing.Size(300, 196);
            this.txtContext.TabIndex = 10;
            this.txtContext.MouseUp += new System.Windows.Forms.MouseEventHandler(this.txtContext_MouseUp);
            // 
            // lblCaps
            // 
            this.lblCaps.AutoSize = true;
            this.lblCaps.Location = new System.Drawing.Point(12, 223);
            this.lblCaps.Name = "lblCaps";
            this.lblCaps.Size = new System.Drawing.Size(58, 13);
            this.lblCaps.TabIndex = 11;
            this.lblCaps.Text = "CapsLock:";
            // 
            // lblNum
            // 
            this.lblNum.AutoSize = true;
            this.lblNum.Location = new System.Drawing.Point(187, 223);
            this.lblNum.Name = "lblNum";
            this.lblNum.Size = new System.Drawing.Size(56, 13);
            this.lblNum.TabIndex = 12;
            this.lblNum.Text = "NumLock:";
            // 
            // lblScroll
            // 
            this.lblScroll.AutoSize = true;
            this.lblScroll.Location = new System.Drawing.Point(387, 223);
            this.lblScroll.Name = "lblScroll";
            this.lblScroll.Size = new System.Drawing.Size(60, 13);
            this.lblScroll.TabIndex = 13;
            this.lblScroll.Text = "ScrollLock:";
            // 
            // btnScreenshot
            // 
            this.btnScreenshot.Location = new System.Drawing.Point(12, 260);
            this.btnScreenshot.Name = "btnScreenshot";
            this.btnScreenshot.Size = new System.Drawing.Size(160, 30);
            this.btnScreenshot.TabIndex = 14;
            this.btnScreenshot.Text = "Сделать скриншот";
            this.btnScreenshot.UseVisualStyleBackColor = true;
            this.btnScreenshot.Click += new System.EventHandler(this.btnScreenshot_Click);
            // 
            // Form1
            // 
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(502, 245);
            this.Controls.Add(this.btnScreenshot);
            this.Controls.Add(this.lblScroll);
            this.Controls.Add(this.lblNum);
            this.Controls.Add(this.lblCaps);
            this.Controls.Add(this.txtContext);
            this.Controls.Add(this.btnToggleScroll);
            this.Controls.Add(this.btnToggleNum);
            this.Controls.Add(this.btnToggleCaps);
            this.Controls.Add(this.btnSendKeys);
            this.Controls.Add(this.lblLang);
            this.Controls.Add(this.rbEnglish);
            this.Controls.Add(this.rbRussian);
            this.Controls.Add(this.btnRestore);
            this.Controls.Add(this.btnSwap);
            this.Controls.Add(this.btnHideCursor);
            this.Cursor = System.Windows.Forms.Cursors.Default;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Практическая работа №11";
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}