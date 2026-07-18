namespace GökArslan
{
    partial class form_kurumgirispaneli
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(form_kurumgirispaneli));
            this.pnl_icerik = new System.Windows.Forms.Panel();
            this.pnl_menu = new System.Windows.Forms.Panel();
            this.btn_ucusprogrami = new System.Windows.Forms.Button();
            this.btn_yolculistesi = new System.Windows.Forms.Button();
            this.btn_checkin = new System.Windows.Forms.Button();
            this.btn_sistemyonetimi = new System.Windows.Forms.Button();
            this.pnl_menu.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_icerik
            // 
            this.pnl_icerik.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnl_icerik.Location = new System.Drawing.Point(240, 0);
            this.pnl_icerik.Name = "pnl_icerik";
            this.pnl_icerik.Size = new System.Drawing.Size(960, 720);
            this.pnl_icerik.TabIndex = 2;
            // 
            // pnl_menu
            // 
            this.pnl_menu.Controls.Add(this.btn_sistemyonetimi);
            this.pnl_menu.Controls.Add(this.btn_checkin);
            this.pnl_menu.Controls.Add(this.btn_yolculistesi);
            this.pnl_menu.Controls.Add(this.btn_ucusprogrami);
            this.pnl_menu.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnl_menu.Location = new System.Drawing.Point(0, 0);
            this.pnl_menu.Name = "pnl_menu";
            this.pnl_menu.Size = new System.Drawing.Size(234, 720);
            this.pnl_menu.TabIndex = 3;
            // 
            // btn_ucusprogrami
            // 
            this.btn_ucusprogrami.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_ucusprogrami.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_ucusprogrami.Location = new System.Drawing.Point(0, 0);
            this.btn_ucusprogrami.Name = "btn_ucusprogrami";
            this.btn_ucusprogrami.Size = new System.Drawing.Size(234, 32);
            this.btn_ucusprogrami.TabIndex = 0;
            this.btn_ucusprogrami.Text = "Uçuş Programı";
            this.btn_ucusprogrami.UseVisualStyleBackColor = true;
            this.btn_ucusprogrami.Click += new System.EventHandler(this.btn_ucusprogrami_Click);
            // 
            // btn_yolculistesi
            // 
            this.btn_yolculistesi.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_yolculistesi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_yolculistesi.Location = new System.Drawing.Point(0, 32);
            this.btn_yolculistesi.Name = "btn_yolculistesi";
            this.btn_yolculistesi.Size = new System.Drawing.Size(234, 32);
            this.btn_yolculistesi.TabIndex = 1;
            this.btn_yolculistesi.Text = "Yolcu Listesi";
            this.btn_yolculistesi.UseVisualStyleBackColor = true;
            // 
            // btn_checkin
            // 
            this.btn_checkin.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_checkin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_checkin.Location = new System.Drawing.Point(0, 64);
            this.btn_checkin.Name = "btn_checkin";
            this.btn_checkin.Size = new System.Drawing.Size(234, 32);
            this.btn_checkin.TabIndex = 2;
            this.btn_checkin.Text = "Check-In İşlemleri";
            this.btn_checkin.UseVisualStyleBackColor = true;
            // 
            // btn_sistemyonetimi
            // 
            this.btn_sistemyonetimi.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_sistemyonetimi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_sistemyonetimi.Location = new System.Drawing.Point(0, 96);
            this.btn_sistemyonetimi.Name = "btn_sistemyonetimi";
            this.btn_sistemyonetimi.Size = new System.Drawing.Size(234, 32);
            this.btn_sistemyonetimi.TabIndex = 3;
            this.btn_sistemyonetimi.Text = "Sistem Yönetimi";
            this.btn_sistemyonetimi.UseVisualStyleBackColor = true;
            // 
            // form_kurumgirispaneli
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1200, 720);
            this.Controls.Add(this.pnl_menu);
            this.Controls.Add(this.pnl_icerik);
            this.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "form_kurumgirispaneli";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "form_kurumgirispaneli";
            this.pnl_menu.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel pnl_icerik;
        private System.Windows.Forms.Panel pnl_menu;
        private System.Windows.Forms.Button btn_ucusprogrami;
        private System.Windows.Forms.Button btn_sistemyonetimi;
        private System.Windows.Forms.Button btn_checkin;
        private System.Windows.Forms.Button btn_yolculistesi;
    }
}