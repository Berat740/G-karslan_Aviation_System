namespace GökArslan
{
    partial class form_giris
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(form_giris));
            this.label1 = new System.Windows.Forms.Label();
            this.rbtn_TC = new System.Windows.Forms.RadioButton();
            this.rbtn_pasaport = new System.Windows.Forms.RadioButton();
            this.lbl_no = new System.Windows.Forms.Label();
            this.lb_sifre = new System.Windows.Forms.Label();
            this.txt_numara = new System.Windows.Forms.TextBox();
            this.txt_sifre = new System.Windows.Forms.TextBox();
            this.btn_giris = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 7.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(314, 213);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "Kayıt Ol";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // rbtn_TC
            // 
            this.rbtn_TC.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.rbtn_TC.AutoSize = true;
            this.rbtn_TC.Location = new System.Drawing.Point(28, 234);
            this.rbtn_TC.Name = "rbtn_TC";
            this.rbtn_TC.Size = new System.Drawing.Size(54, 24);
            this.rbtn_TC.TabIndex = 1;
            this.rbtn_TC.TabStop = true;
            this.rbtn_TC.Text = "TC";
            this.rbtn_TC.UseVisualStyleBackColor = true;
            this.rbtn_TC.CheckedChanged += new System.EventHandler(this.dbtn_TC_CheckedChanged);
            // 
            // rbtn_pasaport
            // 
            this.rbtn_pasaport.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.rbtn_pasaport.AutoSize = true;
            this.rbtn_pasaport.Location = new System.Drawing.Point(88, 234);
            this.rbtn_pasaport.Name = "rbtn_pasaport";
            this.rbtn_pasaport.Size = new System.Drawing.Size(99, 24);
            this.rbtn_pasaport.TabIndex = 2;
            this.rbtn_pasaport.TabStop = true;
            this.rbtn_pasaport.Text = "Pasaport";
            this.rbtn_pasaport.UseVisualStyleBackColor = true;
            this.rbtn_pasaport.CheckedChanged += new System.EventHandler(this.rbtn_pasaport_CheckedChanged);
            // 
            // lbl_no
            // 
            this.lbl_no.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_no.Location = new System.Drawing.Point(-16, 154);
            this.lbl_no.Name = "lbl_no";
            this.lbl_no.Size = new System.Drawing.Size(200, 31);
            this.lbl_no.TabIndex = 3;
            this.lbl_no.Text = "TC Kimlik Numarası:";
            this.lbl_no.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lb_sifre
            // 
            this.lb_sifre.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lb_sifre.Location = new System.Drawing.Point(133, 185);
            this.lb_sifre.Name = "lb_sifre";
            this.lb_sifre.Size = new System.Drawing.Size(50, 20);
            this.lb_sifre.TabIndex = 4;
            this.lb_sifre.Text = "Şifre:";
            // 
            // txt_numara
            // 
            this.txt_numara.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txt_numara.Location = new System.Drawing.Point(193, 151);
            this.txt_numara.Name = "txt_numara";
            this.txt_numara.Size = new System.Drawing.Size(174, 28);
            this.txt_numara.TabIndex = 5;
            // 
            // txt_sifre
            // 
            this.txt_sifre.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txt_sifre.Location = new System.Drawing.Point(193, 182);
            this.txt_sifre.Name = "txt_sifre";
            this.txt_sifre.Size = new System.Drawing.Size(174, 28);
            this.txt_sifre.TabIndex = 6;
            // 
            // btn_giris
            // 
            this.btn_giris.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btn_giris.Location = new System.Drawing.Point(193, 231);
            this.btn_giris.Name = "btn_giris";
            this.btn_giris.Size = new System.Drawing.Size(174, 31);
            this.btn_giris.TabIndex = 7;
            this.btn_giris.Text = "GİRİŞ YAP";
            this.btn_giris.UseVisualStyleBackColor = true;
            this.btn_giris.Click += new System.EventHandler(this.btn_giris_Click);
            // 
            // form_giris
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(420, 420);
            this.Controls.Add(this.btn_giris);
            this.Controls.Add(this.txt_sifre);
            this.Controls.Add(this.txt_numara);
            this.Controls.Add(this.lb_sifre);
            this.Controls.Add(this.lbl_no);
            this.Controls.Add(this.rbtn_pasaport);
            this.Controls.Add(this.rbtn_TC);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "form_giris";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GökArslan-Giriş";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RadioButton rbtn_TC;
        private System.Windows.Forms.RadioButton rbtn_pasaport;
        private System.Windows.Forms.Label lbl_no;
        private System.Windows.Forms.Label lb_sifre;
        private System.Windows.Forms.TextBox txt_numara;
        private System.Windows.Forms.TextBox txt_sifre;
        private System.Windows.Forms.Button btn_giris;
    }
}

