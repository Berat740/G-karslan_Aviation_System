using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GökArslan
{
    public partial class form_giris : Form
    {
        public form_giris()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

            form_kayit kayıtformgecis = new form_kayit();
            kayıtformgecis.Show();
            this.Hide();
        }

        private void rbtn_pasaport_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtn_pasaport.Checked)
            {
                lbl_no.Text = "Pasaport Numarası:";
                txt_numara.MaxLength = 9;
                txt_numara.Text = "";
            }

        }

        private void dbtn_TC_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtn_TC.Checked)
            {
                lbl_no.Text = "TC Kimlik Numarası:";
                txt_numara.MaxLength = 11;
                txt_numara.Text = "";
            }
        }

        private void btn_giris_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_numara.Text) || string.IsNullOrWhiteSpace(txt_sifre.Text))
            {
                MessageBox.Show("Lütfen Kimlik/Pasaport numarası ve şifre alanlarını doldurunuz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string sqlbaglanti = @"Server=LAPTOP-8SDHE1JI\BERATSQLSERVER   ; Database=GökArslan; Trusted_Connection=True;";

            using (SqlConnection baglanti = new SqlConnection(sqlbaglanti))
            {
                try
                {
                    baglanti.Open();
                    string sorgu = "Select YetkiTuru from SistemKullanicisi where KullaniciAdi = @KimlikNo and Sifre = @Sifre";
                    SqlCommand komut = new SqlCommand(sorgu, baglanti);
                    komut.Parameters.AddWithValue("@KimlikNo", txt_numara.Text);
                    komut.Parameters.AddWithValue("@Sifre", txt_sifre.Text);

                    object yetkidurumu = komut.ExecuteScalar();

                    if (yetkidurumu != null)
                    {
                        string yetki = yetkidurumu.ToString();

                        if (yetki == "Yolcu")
                        {
                            form_yolcupaneli yolcupaneli = new form_yolcupaneli();
                            yolcupaneli.Show();
                            this.Hide();
                            MessageBox.Show("Hoş Geldniz", "GökArslan", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else if (yetki == "Admin" || yetki == "Personel")
                        {
                            form_kurumgirispaneli kurumgirisi = new form_kurumgirispaneli(yetki, txt_numara.Text);
                            kurumgirisi.Show();
                            this.Hide();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Hatalı Kimlik/Pasaport numarası veya şifre! Lütfen tekrar deneyiniz.", "Giriş Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception hata)
                {
                    MessageBox.Show("Bağlantı hatası: " + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }





    }
}








  