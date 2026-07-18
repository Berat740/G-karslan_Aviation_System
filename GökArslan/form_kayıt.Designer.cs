namespace GökArslan
{
    partial class form_kayit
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(form_kayit));
            this.rbtn_pasaport = new System.Windows.Forms.RadioButton();
            this.rbtn_TC = new System.Windows.Forms.RadioButton();
            this.lbl_Ad = new System.Windows.Forms.Label();
            this.lbl_soyad = new System.Windows.Forms.Label();
            this.lbl_uyruk = new System.Windows.Forms.Label();
            this.lbl_telefon = new System.Windows.Forms.Label();
            this.lbl_mail = new System.Windows.Forms.Label();
            this.lbl_sifre = new System.Windows.Forms.Label();
            this.txt_ad = new System.Windows.Forms.TextBox();
            this.txt_soyad = new System.Windows.Forms.TextBox();
            this.txt_telefon = new System.Windows.Forms.TextBox();
            this.txt_mail = new System.Windows.Forms.TextBox();
            this.txt_sifre = new System.Windows.Forms.TextBox();
            this.cmb_uyruk = new System.Windows.Forms.ComboBox();
            this.btn_kayitol = new System.Windows.Forms.Button();
            this.lbl_numara = new System.Windows.Forms.Label();
            this.txt_numara = new System.Windows.Forms.TextBox();
            this.lbl_kimlikno = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // rbtn_pasaport
            // 
            this.rbtn_pasaport.AutoSize = true;
            this.rbtn_pasaport.Location = new System.Drawing.Point(295, 73);
            this.rbtn_pasaport.Name = "rbtn_pasaport";
            this.rbtn_pasaport.Size = new System.Drawing.Size(99, 24);
            this.rbtn_pasaport.TabIndex = 4;
            this.rbtn_pasaport.TabStop = true;
            this.rbtn_pasaport.Text = "Pasaport";
            this.rbtn_pasaport.UseVisualStyleBackColor = true;
            this.rbtn_pasaport.CheckedChanged += new System.EventHandler(this.rbtn_pasaport_CheckedChanged);
            // 
            // rbtn_TC
            // 
            this.rbtn_TC.AutoSize = true;
            this.rbtn_TC.Location = new System.Drawing.Point(214, 73);
            this.rbtn_TC.Name = "rbtn_TC";
            this.rbtn_TC.Size = new System.Drawing.Size(54, 24);
            this.rbtn_TC.TabIndex = 3;
            this.rbtn_TC.TabStop = true;
            this.rbtn_TC.Text = "TC";
            this.rbtn_TC.UseVisualStyleBackColor = true;
            this.rbtn_TC.CheckedChanged += new System.EventHandler(this.rbtn_TC_CheckedChanged);
            // 
            // lbl_Ad
            // 
            this.lbl_Ad.AutoSize = true;
            this.lbl_Ad.Location = new System.Drawing.Point(172, 119);
            this.lbl_Ad.Name = "lbl_Ad";
            this.lbl_Ad.Size = new System.Drawing.Size(37, 20);
            this.lbl_Ad.TabIndex = 5;
            this.lbl_Ad.Text = "Ad:";
            // 
            // lbl_soyad
            // 
            this.lbl_soyad.AutoSize = true;
            this.lbl_soyad.Location = new System.Drawing.Point(147, 159);
            this.lbl_soyad.Name = "lbl_soyad";
            this.lbl_soyad.Size = new System.Drawing.Size(62, 20);
            this.lbl_soyad.TabIndex = 6;
            this.lbl_soyad.Text = "Soyad:";
            // 
            // lbl_uyruk
            // 
            this.lbl_uyruk.AutoSize = true;
            this.lbl_uyruk.Location = new System.Drawing.Point(147, 199);
            this.lbl_uyruk.Name = "lbl_uyruk";
            this.lbl_uyruk.Size = new System.Drawing.Size(63, 20);
            this.lbl_uyruk.TabIndex = 7;
            this.lbl_uyruk.Text = "Uyruk:";
            // 
            // lbl_telefon
            // 
            this.lbl_telefon.AutoSize = true;
            this.lbl_telefon.Location = new System.Drawing.Point(139, 282);
            this.lbl_telefon.Name = "lbl_telefon";
            this.lbl_telefon.Size = new System.Drawing.Size(70, 20);
            this.lbl_telefon.TabIndex = 8;
            this.lbl_telefon.Text = "Telefon:";
            // 
            // lbl_mail
            // 
            this.lbl_mail.AutoSize = true;
            this.lbl_mail.Location = new System.Drawing.Point(150, 322);
            this.lbl_mail.Name = "lbl_mail";
            this.lbl_mail.Size = new System.Drawing.Size(59, 20);
            this.lbl_mail.TabIndex = 9;
            this.lbl_mail.Text = "Email:";
            // 
            // lbl_sifre
            // 
            this.lbl_sifre.AutoSize = true;
            this.lbl_sifre.Location = new System.Drawing.Point(159, 362);
            this.lbl_sifre.Name = "lbl_sifre";
            this.lbl_sifre.Size = new System.Drawing.Size(50, 20);
            this.lbl_sifre.TabIndex = 10;
            this.lbl_sifre.Text = "Şifre:";
            // 
            // txt_ad
            // 
            this.txt_ad.Location = new System.Drawing.Point(214, 116);
            this.txt_ad.Name = "txt_ad";
            this.txt_ad.Size = new System.Drawing.Size(180, 28);
            this.txt_ad.TabIndex = 11;
            // 
            // txt_soyad
            // 
            this.txt_soyad.Location = new System.Drawing.Point(214, 156);
            this.txt_soyad.Name = "txt_soyad";
            this.txt_soyad.Size = new System.Drawing.Size(180, 28);
            this.txt_soyad.TabIndex = 13;
            // 
            // txt_telefon
            // 
            this.txt_telefon.Location = new System.Drawing.Point(214, 279);
            this.txt_telefon.Name = "txt_telefon";
            this.txt_telefon.Size = new System.Drawing.Size(180, 28);
            this.txt_telefon.TabIndex = 14;
            // 
            // txt_mail
            // 
            this.txt_mail.Location = new System.Drawing.Point(214, 319);
            this.txt_mail.Name = "txt_mail";
            this.txt_mail.Size = new System.Drawing.Size(180, 28);
            this.txt_mail.TabIndex = 15;
            // 
            // txt_sifre
            // 
            this.txt_sifre.Location = new System.Drawing.Point(214, 359);
            this.txt_sifre.Name = "txt_sifre";
            this.txt_sifre.Size = new System.Drawing.Size(180, 28);
            this.txt_sifre.TabIndex = 16;
            // 
            // cmb_uyruk
            // 
            this.cmb_uyruk.FormattingEnabled = true;
            this.cmb_uyruk.Items.AddRange(new object[] {
            "Türkiye\t",
            "Almanya",
            "Bulgaristan",
            "İspanya",
            ""});
            this.cmb_uyruk.Location = new System.Drawing.Point(214, 196);
            this.cmb_uyruk.Name = "cmb_uyruk";
            this.cmb_uyruk.Size = new System.Drawing.Size(180, 28);
            this.cmb_uyruk.TabIndex = 17;
            // 
            // btn_kayitol
            // 
            this.btn_kayitol.Location = new System.Drawing.Point(214, 404);
            this.btn_kayitol.Name = "btn_kayitol";
            this.btn_kayitol.Size = new System.Drawing.Size(180, 28);
            this.btn_kayitol.TabIndex = 18;
            this.btn_kayitol.Text = "KAYIT OL";
            this.btn_kayitol.UseVisualStyleBackColor = true;
            this.btn_kayitol.Click += new System.EventHandler(this.btn_kayitol_Click);
            // 
            // lbl_numara
            // 
            this.lbl_numara.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_numara.Location = new System.Drawing.Point(-319, 154);
            this.lbl_numara.Name = "lbl_numara";
            this.lbl_numara.Size = new System.Drawing.Size(177, 25);
            this.lbl_numara.TabIndex = 19;
            this.lbl_numara.Text = "TC Kimlik Numarası:";
            this.lbl_numara.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txt_numara
            // 
            this.txt_numara.Location = new System.Drawing.Point(214, 238);
            this.txt_numara.Name = "txt_numara";
            this.txt_numara.Size = new System.Drawing.Size(180, 28);
            this.txt_numara.TabIndex = 20;
            // 
            // lbl_kimlikno
            // 
            this.lbl_kimlikno.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_kimlikno.Location = new System.Drawing.Point(33, 239);
            this.lbl_kimlikno.Name = "lbl_kimlikno";
            this.lbl_kimlikno.Size = new System.Drawing.Size(177, 25);
            this.lbl_kimlikno.TabIndex = 21;
            this.lbl_kimlikno.Text = "TC Kimlik Numarası:";
            this.lbl_kimlikno.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // form_kayit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(520, 520);
            this.Controls.Add(this.lbl_kimlikno);
            this.Controls.Add(this.txt_numara);
            this.Controls.Add(this.lbl_numara);
            this.Controls.Add(this.btn_kayitol);
            this.Controls.Add(this.cmb_uyruk);
            this.Controls.Add(this.txt_sifre);
            this.Controls.Add(this.txt_mail);
            this.Controls.Add(this.txt_telefon);
            this.Controls.Add(this.txt_soyad);
            this.Controls.Add(this.txt_ad);
            this.Controls.Add(this.lbl_sifre);
            this.Controls.Add(this.lbl_mail);
            this.Controls.Add(this.lbl_telefon);
            this.Controls.Add(this.lbl_uyruk);
            this.Controls.Add(this.lbl_soyad);
            this.Controls.Add(this.lbl_Ad);
            this.Controls.Add(this.rbtn_pasaport);
            this.Controls.Add(this.rbtn_TC);
            this.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "form_kayit";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GökArslan-Kayıt";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RadioButton rbtn_pasaport;
        private System.Windows.Forms.RadioButton rbtn_TC;
        private System.Windows.Forms.Label lbl_Ad;
        private System.Windows.Forms.Label lbl_soyad;
        private System.Windows.Forms.Label lbl_uyruk;
        private System.Windows.Forms.Label lbl_telefon;
        private System.Windows.Forms.Label lbl_mail;
        private System.Windows.Forms.Label lbl_sifre;
        private System.Windows.Forms.TextBox txt_ad;
        private System.Windows.Forms.TextBox txt_soyad;
        private System.Windows.Forms.TextBox txt_telefon;
        private System.Windows.Forms.TextBox txt_mail;
        private System.Windows.Forms.TextBox txt_sifre;
        private System.Windows.Forms.ComboBox cmb_uyruk;
        private System.Windows.Forms.Button btn_kayitol;
        private System.Windows.Forms.Label lbl_numara;
        private System.Windows.Forms.TextBox txt_numara;
        private System.Windows.Forms.Label lbl_kimlikno;
    }
}