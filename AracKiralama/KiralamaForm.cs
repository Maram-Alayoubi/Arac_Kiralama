using System;
using System.Windows.Forms;

namespace AracKiralama
{
    public partial class KiralamaForm : Form
    {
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
            this.Activated += (s, e) => Yenile();
            Yenile();
        }

        private void Yenile()
        {
            object seciliArac = cmbArac.SelectedItem;
            object seciliKiralama = lstKialamalar.SelectedItem;

            var araclar = Veri.Araclar.Listele();
            cmbArac.DataSource = null;
            cmbArac.DataSource = araclar;
            if (seciliArac is Arac arac && araclar.Contains(arac))
                cmbArac.SelectedItem = arac;

            var kiralamalar = Veri.Servis.Kiralamalar.Listele();
            lstKialamalar.DataSource = null;
            lstKialamalar.DataSource = kiralamalar;
            if (seciliKiralama is Kiralama kiralama && kiralamalar.Contains(kiralama))
                lstKialamalar.SelectedItem = kiralama;

            UcretiGoster();
        }

        private void UcretiGoster()
        {
            if (cmbArac.SelectedItem is Arac arac &&
                cmbSigorta.SelectedItem is ISigortaPaketi sigorta &&
                int.TryParse(cmbGun.Text, out int gun) && gun > 0)
            {
                decimal toplam = arac.KiralamaUcreti(gun) + sigorta.Ucret(gun);
                lblToplamÜcret.Text = $"{toplam:N2} TL";
            }
            else
            {
                lblToplamÜcret.Text = "-";
            }
        }

        private void btnKirala_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(cmbGun.Text, out int gun) || !int.TryParse(cmbKm.Text, out int km))
            {
                MessageBox.Show("Gün ve kilometre tam sayı olmalı.");
                return;
            }

            try
            {
                Veri.Servis.Kirala(cmbArac.SelectedItem as Arac, cmbMusteri.Text, gun,
                    cmbSigorta.SelectedItem as ISigortaPaketi, km);
                Veri.Kaydet();
                MessageBox.Show("Araç kiralandı.");
            }
            catch (AracMusaitDegilException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                Yenile();
            }
        }

        private void btnIadeAl_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(cmbKm.Text, out int km))
            {
                MessageBox.Show("İade kilometresini girin.");
                return;
            }

            try
            {
                Veri.Servis.IadeAl(lstKialamalar.SelectedItem as Kiralama, km);
                Veri.Kaydet();
                MessageBox.Show("Araç iade alındı.");
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                Yenile();
            }
        }

        private void btnBakim_Click(object sender, EventArgs e)
        {
            try
            {
                Arac arac = cmbArac.SelectedItem as Arac;

                if (arac != null && arac.Durum == AracDurumu.Bakimda)
                    Veri.Servis.BakimdanCikar(arac);
                else
                    Veri.Servis.BakimaAl(arac);

                Veri.Kaydet();
                MessageBox.Show("Bakım durumu güncellendi.");
            }
            catch (AracMusaitDegilException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                Yenile();
            }
        }

        private void cmbArac_SelectedIndexChanged(object sender, EventArgs e)
        {
            UcretiGoster();
        }

        private void cmbGun_SelectedIndexChanged(object sender, EventArgs e)
        {
            UcretiGoster();
        }

        private void cmbSigorta_SelectedIndexChanged(object sender, EventArgs e)
        {
            UcretiGoster();
        }

        private void lblToplamÜcret_Click(object sender, EventArgs e) { }
        private void cmbMusteri_SelectedIndexChanged(object sender, EventArgs e) { }
        private void cmbKm_SelectedIndexChanged(object sender, EventArgs e) { }
        private void lstKialamalar_SelectedIndexChanged(object sender, EventArgs e) { }
    }
}