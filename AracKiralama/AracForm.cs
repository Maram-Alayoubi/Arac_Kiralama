
// Emine Elbekkur ( Modul 1)

using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace AracKiralama
{
    public partial class AracForm : Form
    {
        public AracForm()
        {
            InitializeComponent();
            Veri.OrnekKayitlariYukle();

            cmbTur.Items.Clear();  //cmbBox (araç tipi) açılır listesindeki eski ögeleri siler.Böylece tekraralanmazlar
            cmbTur.Items.Add("Otomobil");
            cmbTur.Items.Add("Kamyonet");
            cmbTur.DropDownStyle = ComboBoxStyle.DropDownList;//yalnızce menüden seçim yapılmasına izin verir
            cmbTur.SelectedIndexChanged += (s, e) => txtEk.Enabled = cmbTur.Text == "Kamyonet";//kamyonet seçilirse txtEk hanesinin açılmasına izin verir
            cmbTur.SelectedIndex = 0;  //varsayılan olarak ilk elemanı(yani otomobili) seçer
            txtEk.Enabled = false;  //txtEk hanesini varsayılan olarak kapatır, çünkü varsayılan olarak "otomobil"seçili

            lstAraclar.SelectedIndexChanged += (s, e) => SeciliAraciGoster(); //bir araca tıkladığında SeciliAraciGoster() metodu çağrılır 
            ListeyiYenile();  //alttaki ListeyiYenile() metodunu çağırır , arayüz açılır açılmaz araçların çıkması için
        }

        private void ListeyiYenile()
        {
            var liste = Veri.Araclar.Listele();
            liste.Sort();
            lstAraclar.DataSource = null;
            lstAraclar.DataSource = liste;
        }

        private void SeciliAraciGoster()
        {
            if (!(lstAraclar.SelectedItem is Arac arac)) return;

            cmbTur.SelectedItem = arac is Kamyonet ? "Kamyonet" : "Otomobil";
            txtPlaka.Text = arac.Plaka;
            txtMarka.Text = arac.Marka;
            txtYil.Text = arac.ModelYili.ToString();
            txtUcret.Text = arac.GunlukUcret.ToString();
            txtEk.Text = (arac as Kamyonet)?.KapasiteKg.ToString() ?? "";
        }

        private bool OkuVeDogrula(out Arac arac)
        {
            arac = null;
            bool kamyonet = cmbTur.Text == "Kamyonet";
            int kapasite = 0;

            if (!int.TryParse(txtYil.Text, out int yil) ||
                !decimal.TryParse(txtUcret.Text.Trim(), NumberStyles.AllowDecimalPoint,
                    CultureInfo.CurrentCulture, out decimal ucret) ||
                (kamyonet && !int.TryParse(txtEk.Text, out kapasite)))
            {
                MessageBox.Show("Yıl, ücret ve kapasite sayı olmalı. Ücrette binlik ayırıcı kullanmayın.");
                return false;
            }

            try
            {
                if (kamyonet)
                    arac = new Kamyonet(txtPlaka.Text, txtMarka.Text, yil, ucret, kapasite);
                else
                    arac = new Otomobil(txtPlaka.Text, txtMarka.Text, yil, ucret);
                return true;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }

        private bool PlakaKullaniliyor(string plaka, Arac haric)
        {
            return Veri.Araclar.Tumu.Any(a => a != haric &&
                Veri.PlakaSade(a.Plaka) == Veri.PlakaSade(plaka));
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!OkuVeDogrula(out Arac yeni)) return;

            if (PlakaKullaniliyor(yeni.Plaka, null))
            {
                MessageBox.Show("Bu plaka zaten kayıtlı.");
                return;
            }

            Veri.Araclar.Ekle(yeni);
            Veri.Kaydet();
            ListeyiYenile();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (!(lstAraclar.SelectedItem is Arac secili))
            {
                MessageBox.Show("Lütfen listeden bir araç seçin.");
                return;
            }

            if (!OkuVeDogrula(out Arac guncel)) return;

            if (guncel.GetType() != secili.GetType())
            {
                MessageBox.Show("Aracın türü değiştirilemez.");
                return;
            }

            if (PlakaKullaniliyor(guncel.Plaka, secili))
            {
                MessageBox.Show("Bu plaka başka bir araçta kayıtlı.");
                return;
            }

            secili.Plaka = guncel.Plaka;
            secili.Marka = guncel.Marka;
            secili.ModelYili = guncel.ModelYili;
            secili.GunlukUcret = guncel.GunlukUcret;

            if (secili is Kamyonet kamyonet)
                kamyonet.KapasiteKg = ((Kamyonet)guncel).KapasiteKg;

            Veri.Kaydet();
            ListeyiYenile();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (!(lstAraclar.SelectedItem is Arac secili))
            {
                MessageBox.Show("Lütfen silinecek bir araç seçin.");
                return;
            }

            if (Veri.Servis.Kiralamalar.Tumu.Any(k => k.Arac == secili))
            {
                MessageBox.Show("Kiralama kaydı olan araç silinemez.");
                return;
            }

            Veri.Araclar.Sil(secili);
            Veri.Kaydet();
            ListeyiYenile();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}