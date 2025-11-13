namespace VPN_Client
{
    partial class Main
    {
        /// <summary>
        /// Wymagana zmienna projektanta.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Wyczyść wszystkie używane zasoby.
        /// </summary>
        /// <param name="disposing">prawda, jeżeli zarządzane zasoby powinny zostać zlikwidowane; Fałsz w przeciwnym wypadku.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Kod generowany przez Projektanta formularzy systemu Windows

        /// <summary>
        /// Metoda wymagana do obsługi projektanta — nie należy modyfikować
        /// jej zawartości w edytorze kodu.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Main));
            this.buttonsPanel = new System.Windows.Forms.Panel();
            this.configButton = new System.Windows.Forms.Button();
            this.minimizeForm = new System.Windows.Forms.Button();
            this.logoPanel = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.programIcon = new System.Windows.Forms.NotifyIcon(this.components);
            this.iconMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.connectToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toogleConnectionButton = new System.Windows.Forms.Button();
            this.statusLabel = new System.Windows.Forms.Label();
            this.statePicture = new System.Windows.Forms.PictureBox();
            this.author = new System.Windows.Forms.Label();
            this.buttonsPanel.SuspendLayout();
            this.logoPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.iconMenuStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.statePicture)).BeginInit();
            this.SuspendLayout();
            // 
            // buttonsPanel
            // 
            this.buttonsPanel.Controls.Add(this.configButton);
            this.buttonsPanel.Controls.Add(this.minimizeForm);
            this.buttonsPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.buttonsPanel.Location = new System.Drawing.Point(0, 0);
            this.buttonsPanel.Name = "buttonsPanel";
            this.buttonsPanel.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.buttonsPanel.Size = new System.Drawing.Size(292, 36);
            this.buttonsPanel.TabIndex = 0;
            // 
            // configButton
            // 
            this.configButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.configButton.Dock = System.Windows.Forms.DockStyle.Right;
            this.configButton.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.configButton.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.configButton.ForeColor = System.Drawing.SystemColors.Control;
            this.configButton.Location = new System.Drawing.Point(190, 5);
            this.configButton.Name = "configButton";
            this.configButton.Size = new System.Drawing.Size(63, 26);
            this.configButton.TabIndex = 2;
            this.configButton.Text = "Config";
            this.configButton.UseVisualStyleBackColor = false;
            this.configButton.Click += new System.EventHandler(this.configButton_Click);
            // 
            // minimizeForm
            // 
            this.minimizeForm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.minimizeForm.Dock = System.Windows.Forms.DockStyle.Right;
            this.minimizeForm.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.minimizeForm.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.minimizeForm.ForeColor = System.Drawing.SystemColors.Control;
            this.minimizeForm.Location = new System.Drawing.Point(253, 5);
            this.minimizeForm.Name = "minimizeForm";
            this.minimizeForm.Size = new System.Drawing.Size(29, 26);
            this.minimizeForm.TabIndex = 0;
            this.minimizeForm.Text = "_";
            this.minimizeForm.UseVisualStyleBackColor = false;
            this.minimizeForm.Click += new System.EventHandler(this.minimizeForm_Click);
            // 
            // logoPanel
            // 
            this.logoPanel.Controls.Add(this.pictureBox1);
            this.logoPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.logoPanel.Location = new System.Drawing.Point(0, 36);
            this.logoPanel.Name = "logoPanel";
            this.logoPanel.Size = new System.Drawing.Size(292, 100);
            this.logoPanel.TabIndex = 1;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Image = global::VPN_Client.Properties.Resources.logo;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(292, 100);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // programIcon
            // 
            this.programIcon.ContextMenuStrip = this.iconMenuStrip;
            this.programIcon.Icon = ((System.Drawing.Icon)(resources.GetObject("programIcon.Icon")));
            this.programIcon.Text = "VPN";
            this.programIcon.Visible = true;
            this.programIcon.Click += new System.EventHandler(this.programIcon_Click);
            // 
            // iconMenuStrip
            // 
            this.iconMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.connectToolStripMenuItem,
            this.exitToolStripMenuItem});
            this.iconMenuStrip.Name = "iconMenuStrip";
            this.iconMenuStrip.Size = new System.Drawing.Size(120, 48);
            // 
            // connectToolStripMenuItem
            // 
            this.connectToolStripMenuItem.Name = "connectToolStripMenuItem";
            this.connectToolStripMenuItem.Size = new System.Drawing.Size(119, 22);
            this.connectToolStripMenuItem.Text = "Connect";
            this.connectToolStripMenuItem.Click += new System.EventHandler(this.toogleConnectionButton_Click);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(119, 22);
            this.exitToolStripMenuItem.Text = "Exit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // toogleConnectionButton
            // 
            this.toogleConnectionButton.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.toogleConnectionButton.Location = new System.Drawing.Point(80, 371);
            this.toogleConnectionButton.Name = "toogleConnectionButton";
            this.toogleConnectionButton.Size = new System.Drawing.Size(130, 23);
            this.toogleConnectionButton.TabIndex = 3;
            this.toogleConnectionButton.Text = "Connect VPN";
            this.toogleConnectionButton.UseVisualStyleBackColor = true;
            this.toogleConnectionButton.Click += new System.EventHandler(this.toogleConnectionButton_Click);
            // 
            // statusLabel
            // 
            this.statusLabel.AutoSize = true;
            this.statusLabel.Location = new System.Drawing.Point(92, 346);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(109, 13);
            this.statusLabel.TabIndex = 4;
            this.statusLabel.Text = "Status: Disconnected";
            // 
            // statePicture
            // 
            this.statePicture.Image = global::VPN_Client.Properties.Resources.close;
            this.statePicture.Location = new System.Drawing.Point(80, 166);
            this.statePicture.Name = "statePicture";
            this.statePicture.Size = new System.Drawing.Size(130, 126);
            this.statePicture.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.statePicture.TabIndex = 5;
            this.statePicture.TabStop = false;
            // 
            // author
            // 
            this.author.AutoSize = true;
            this.author.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.author.Location = new System.Drawing.Point(89, 429);
            this.author.Name = "author";
            this.author.Size = new System.Drawing.Size(112, 13);
            this.author.TabIndex = 6;
            this.author.Text = "@mlodszy-programista";
            this.author.Click += new System.EventHandler(this.author_Click);
            // 
            // Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(34)))), ((int)(((byte)(34)))));
            this.ClientSize = new System.Drawing.Size(292, 451);
            this.Controls.Add(this.author);
            this.Controls.Add(this.statePicture);
            this.Controls.Add(this.statusLabel);
            this.Controls.Add(this.toogleConnectionButton);
            this.Controls.Add(this.logoPanel);
            this.Controls.Add(this.buttonsPanel);
            this.ForeColor = System.Drawing.SystemColors.Control;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Main";
            this.Opacity = 0.89999997615814209D;
            this.ShowInTaskbar = false;
            this.Text = "VPN";
            this.Load += new System.EventHandler(this.Main_Load);
            this.buttonsPanel.ResumeLayout(false);
            this.logoPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.iconMenuStrip.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.statePicture)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel buttonsPanel;
        private System.Windows.Forms.Panel logoPanel;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button minimizeForm;
        private System.Windows.Forms.NotifyIcon programIcon;
        private System.Windows.Forms.ContextMenuStrip iconMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem connectToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.Button toogleConnectionButton;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.Button configButton;
        private System.Windows.Forms.PictureBox statePicture;
        private System.Windows.Forms.Label author;
    }
}

