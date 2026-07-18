using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GökArslan
{
    public partial class form_kurumgirispaneli : Form
    {
        string AktifYetki;
        string AktifKullanici;

        public form_kurumgirispaneli(string yetki, string kullaniciAdi)
        {
            InitializeComponent();

            AktifYetki = yetki;
            AktifKullanici = kullaniciAdi;

            YetkilendirmeAyarla(AktifYetki);
        }

        private void YetkilendirmeAyarla(string yetki)
        {
            btn_ucusprogrami.Visible = false;
            btn_yolculistesi.Visible = false;
            btn_checkin.Visible = false;
            btn_sistemyonetimi.Visible = false;

            if (yetki == "Pilot")
            {
                btn_ucusprogrami.Visible = true;
            }
            else if (yetki == "Kabin")
            {
                btn_ucusprogrami.Visible = true;
                btn_yolculistesi.Visible = true;
            }
            else if (yetki == "CheckIn")
            {
                btn_checkin.Visible = true;
                btn_yolculistesi.Visible = true;
            }
            else if (yetki == "Admin")
            {
                btn_yolculistesi.Visible = true;
                btn_ucusprogrami.Visible = true;
                btn_sistemyonetimi.Visible = true;
                btn_checkin.Visible = true;
            }
        }

        private void FormuPaneleGetir(Form altForm)
        {
            pnl_icerik.Controls.Clear();
            altForm.TopLevel = false;
            altForm.FormBorderStyle = FormBorderStyle.None;
            altForm.Dock = DockStyle.Fill;
            pnl_icerik.Controls.Add(altForm);
            altForm.Show();
        }

        private void form_kurumsalgirispaneli_Load(object sender, EventArgs e)
        {

        }

        private void btn_ucusprogrami_Click(object sender, EventArgs e)
        {
            form_ucusprogrami ucusekrani = new form_ucusprogrami();
            FormuPaneleGetir(ucusekrani);
        }
    }
}

