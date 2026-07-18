using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GökArslan
{
    public partial class form_kayit : Form
    {
        public form_kayit()
        {
            InitializeComponent();
        }

        private void rbtn_TC_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtn_TC.Checked)
            {
                lbl_kimlikno.Text = "TC Kimlik Numarası:";
                txt_numara.MaxLength = 11;
                txt_numara.Text = ""; 
                cmb_uyruk.Items.Clear();
                cmb_uyruk.Items.Add("Türkiye");
                cmb_uyruk.SelectedIndex = 0;
                cmb_uyruk.Enabled = false;
            }
        }

        private void rbtn_pasaport_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtn_pasaport.Checked)
            {
                cmb_uyruk.Enabled = true;
                cmb_uyruk.Text = "";
                lbl_kimlikno.Text = "Pasaport Numarası:";
                txt_numara.MaxLength = 9;
                txt_numara.Text = "";

                cmb_uyruk.Items.Add("Almanya");
                cmb_uyruk.Items.Add("Bulgaristan");
            }
        }

        private void btn_kayitol_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_ad.Text) || string.IsNullOrWhiteSpace(txt_soyad.Text) || string.IsNullOrWhiteSpace(txt_numara.Text) || string.IsNullOrWhiteSpace(txt_sifre.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurunuz!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string sqlbaglanti = @"Server=LAPTOP-8SDHE1JI\BERATSQLSERVER; Database=GökArslan; Trusted_Connection=True;";

            using (SqlConnection baglanti = new SqlConnection(sqlbaglanti))
            {
                try
                {
                    baglanti.Open();

                    SqlCommand komut = new SqlCommand("YolcuKayit", baglanti);
                    komut.CommandType = CommandType.StoredProcedure;

                    komut.Parameters.AddWithValue("@Ad", txt_ad.Text);
                    komut.Parameters.AddWithValue("@Soyad", txt_soyad.Text);

                    string secilenkimlikturu = rbtn_TC.Checked ? "TC Kimlik" : "Pasaport";

                    komut.Parameters.AddWithValue("@KimlikTuru", secilenkimlikturu);
                    komut.Parameters.AddWithValue("KimlikNo", txt_numara.Text);
                    komut.Parameters.AddWithValue("@Uyruk", cmb_uyruk.SelectedItem.ToString());
                    komut.Parameters.AddWithValue("@Telefon", txt_telefon.Text);
                    komut.Parameters.AddWithValue("@Email", txt_mail.Text);
                    komut.Parameters.AddWithValue("@Sifre", txt_sifre.Text);

                    komut.ExecuteNonQuery();
                    MessageBox.Show("Kayıt işleminiz başarıyla tamamlandı! Giriş ekranına yönlendiriliyorsunuz", "Hoş Geldiniz", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                catch (Exception hata)
                {
                    MessageBox.Show(hata.Message, "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            form_giris girisform = new form_giris();
            girisform.Show();
            this.Hide();
        }
    }
}
