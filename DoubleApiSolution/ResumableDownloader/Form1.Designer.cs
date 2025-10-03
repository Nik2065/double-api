namespace ResumableDownloader
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            bClose = new Button();
            btnPause = new Button();
            btnStart = new Button();
            btnBrowse = new Button();
            txtUrl = new TextBox();
            txtSavePath = new TextBox();
            label1 = new Label();
            label2 = new Label();
            progressBar = new ProgressBar();
            lblStatus = new Label();
            SuspendLayout();
            // 
            // bClose
            // 
            bClose.Location = new Point(497, 283);
            bClose.Name = "bClose";
            bClose.Size = new Size(75, 23);
            bClose.TabIndex = 0;
            bClose.Text = "Закрыть";
            bClose.UseVisualStyleBackColor = true;
            bClose.Click += bClose_Click;
            // 
            // btnPause
            // 
            btnPause.Location = new Point(112, 108);
            btnPause.Name = "btnPause";
            btnPause.Size = new Size(75, 23);
            btnPause.TabIndex = 1;
            btnPause.Text = "Pause";
            btnPause.UseVisualStyleBackColor = true;
            btnPause.Click += btnPause_Click;
            // 
            // btnStart
            // 
            btnStart.Location = new Point(31, 108);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(75, 23);
            btnStart.TabIndex = 2;
            btnStart.Text = "Start";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // btnBrowse
            // 
            btnBrowse.Location = new Point(31, 195);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(75, 23);
            btnBrowse.TabIndex = 3;
            btnBrowse.Text = "Browse";
            btnBrowse.UseVisualStyleBackColor = true;
            btnBrowse.Click += btnBrowse_Click;
            // 
            // txtUrl
            // 
            txtUrl.Location = new Point(31, 36);
            txtUrl.Name = "txtUrl";
            txtUrl.Size = new Size(541, 23);
            txtUrl.TabIndex = 4;
            // 
            // txtSavePath
            // 
            txtSavePath.Location = new Point(31, 239);
            txtSavePath.Name = "txtSavePath";
            txtSavePath.Size = new Size(541, 23);
            txtSavePath.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(31, 221);
            label1.Name = "label1";
            label1.Size = new Size(97, 15);
            label1.TabIndex = 6;
            label1.Text = "Локальный путь";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(31, 18);
            label2.Name = "label2";
            label2.Size = new Size(96, 15);
            label2.TabIndex = 7;
            label2.Text = "Путь на сервере";
            // 
            // progressBar
            // 
            progressBar.Location = new Point(31, 65);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(541, 15);
            progressBar.TabIndex = 8;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(31, 148);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(52, 15);
            lblStatus.TabIndex = 9;
            lblStatus.Text = "lblStatus";
            lblStatus.Click += label3_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(603, 323);
            Controls.Add(lblStatus);
            Controls.Add(progressBar);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtSavePath);
            Controls.Add(txtUrl);
            Controls.Add(btnBrowse);
            Controls.Add(btnStart);
            Controls.Add(btnPause);
            Controls.Add(bClose);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button bClose;
        private Button btnPause;
        private Button btnStart;
        private Button btnBrowse;
        private TextBox txtUrl;
        private TextBox txtSavePath;
        private Label label1;
        private Label label2;
        private ProgressBar progressBar;
        private Label lblStatus;
    }
}
