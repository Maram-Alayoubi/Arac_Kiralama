// Maram Alayoubi (modul 2)


using System;
using System.Linq;
using System.Windows.Forms;

namespace AracKiralama
{
    public partial class KiralamaForm : Form
    {
        private bool yenileniyor;

        private Arac SeciliArac => cmbArac.SelectedItem as Arac;

        public KiralamaForm()
        {
            InitializeComponent();
            Veri.OrnekKayitlariYukle();

            cmbArac.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSigorta.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSigorta.Items.Clear();
            cmbSigorta.Items.AddRange(new object[] { new TemelSigorta(), new GenisSigorta(), new TamKoruma() });
            cmbSigorta.SelectedIndex = 0;

            cmbGun.TextChanged += (s, e) => UcretiGoster();
            Yenile();
            AktifKiralamayiSec();
        }

        private void Yenile()
        {
            Arac seciliArac = SeciliArac;
            Kiralama seciliKiralama = lstKialamalar.SelectedItem as Kiralama;
            yenileniyor = true;

            cmbArac.DataSource = null;
            cmbArac.DataSource = Veri.Araclar.Listele();
            if (seciliArac != null)
                cmbArac.SelectedItem = seciliArac;

            lstKialamalar.DataSource = null;
            lstKialamalar.DataSource = Veri.Servis.Kiralamalar.Listele();
            if (seciliKiralama != null)
                lstKialamalar.SelectedItem = seciliKiralama;

            yenileniyor = false;
            UcretiGoster();
            BakimButonunuGuncelle();
        }

        private void AktifKiralamayiSec()
        {
            Kiralama aktif = Veri.Servis.Kiralamalar.Tumu
                .FirstOrDefault(k => k.Arac == SeciliArac && !k.IadeEdildi);

            if (aktif != null)
                lstKialamalar.SelectedItem = aktif;
        }

        private void BakimButonunuGuncelle()
        {
            btnBakim.Text = SeciliArac?.Durum == AracDurumu.Bakimda ? "Bakımdan Al" : "Bakıma Al";
        }

        private void UcretiGoster()
        {
            if (yenileniyor) return;

            if (SeciliArac != null &&
                cmbSigorta.SelectedItem is ISigortaPaketi sigorta &&
                int.TryParse(cmbGun.Text, out int gun) && gun > 0)
                lblToplamÜcret.Text = $"{SeciliArac.KiralamaUcreti(gun) + sigorta.Ucret(gun):N2} TL";
            else
                lblToplamÜcret.Text = "-";
        }

        private void IslemYap(Action islem, string basariMesaji)
        {
            try
            {
                islem();
                Veri.Kaydet();
                MessageBox.Show(basariMesaji);
            }
            catch (Exception ex) when (ex is AracMusaitDegilException || ex is ArgumentException)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                Yenile();
            }
        }

        private void btnKirala_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(cmbGun.Text, out int gun) || !int.TryParse(cmbKm.Text, out int km))
            {
                MessageBox.Show("Gün ve kilometre tam sayı olmalı.");
                return;
            }

            IslemYap(() =>
            {
                Veri.Servis.Kirala(SeciliArac, cmbMusteri.Text, gun,
                    cmbSigorta.SelectedItem as ISigortaPaketi, km);
                cmbKm.Text = "";
            }, "Araç kiralandı.");

            AktifKiralamayiSec();
        }

        private void btnIadeAl_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(cmbKm.Text, out int km))
            {
                MessageBox.Show("İade kilometresini girin.");
                return;
            }

            IslemYap(() =>
            {
                Veri.Servis.IadeAl(lstKialamalar.SelectedItem as Kiralama, km);
                cmbKm.Text = "";
            }, "Araç iade alındı.");
        }

        private void btnBakim_Click(object sender, EventArgs e)
        {
            IslemYap(() =>
            {
                if (SeciliArac?.Durum == AracDurumu.Bakimda)
                    Veri.Servis.BakimdanCikar(SeciliArac);
                else
                    Veri.Servis.BakimaAl(SeciliArac);
            }, "Bakım durumu güncellendi.");
        }

        private void cmbArac_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (yenileniyor) return;
            UcretiGoster();
            AktifKiralamayiSec();
            BakimButonunuGuncelle();
        }

        private void cmbGun_SelectedIndexChanged(object sender, EventArgs e) => UcretiGoster();

        private void cmbSigorta_SelectedIndexChanged(object sender, EventArgs e) => UcretiGoster();
    }
}