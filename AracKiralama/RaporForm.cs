// Yazan: Israa ALMATAR - Modül 3
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace AracKiralama
{
    public partial class RaporForm : Form
    {
        public delegate bool AracFiltreDelegate(Arac arac);

        private readonly Dictionary<string, Arac> _plakaSozlugu = new Dictionary<string, Arac>();

        private IReadOnlyList<Arac> _araclar;
        private IReadOnlyList<Kiralama> _kiralamalar;

        public RaporForm()
        {
            InitializeComponent();
            Veri.OrnekKayitlariYukle();
            KontrolleriHazirla();
            VerileriYukle();
            SozluguDoldur();
            OlaylaraAboneOl();
            ListeyiGuncelle(_araclar);

            this.FormClosed += RaporForm_FormClosed;
        }

        private void KontrolleriHazirla()
        {
            cmbTurFiltre.Items.Clear();
            cmbTurFiltre.Items.AddRange(new object[] { "Tümü", "Otomobil", "Kamyonet" });
            cmbTurFiltre.SelectedIndex = 0;

            cmbSirala.Items.Clear();
            cmbSirala.Items.AddRange(new object[]
            {
                "Plaka (A-Z)",
                "Marka (A-Z)",
                "Ücret (Artan)",
                "Ücret (Azalan)"
            });
            cmbSirala.SelectedIndex = 0;
        }

        private void VerileriYukle()
        {
            _araclar = Veri.Araclar.Tumu;
            _kiralamalar = Veri.Servis.Kiralamalar.Tumu;
        }

        private void SozluguDoldur()
        {
            _plakaSozlugu.Clear();
            foreach (Arac arac in _araclar)
            {
                _plakaSozlugu[Veri.PlakaSade(arac.Plaka)] = arac;
            }
        }

        private void OlaylaraAboneOl()
        {
            Veri.Servis.AracIadeEdildi -= IadeOlunca;
            Veri.Servis.AracIadeEdildi += IadeOlunca;
        }

        private void OlayAboneliginiKaldir()
        {
            Veri.Servis.AracIadeEdildi -= IadeOlunca;
        }

        private void RaporForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            OlayAboneliginiKaldir();
        }


        private void IadeOlunca(Kiralama kiralama)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<Kiralama>(IadeOlunca), kiralama);
                return;
            }

            VerileriYukle();
            SozluguDoldur();

            rtbRapor.AppendText(
                $"[OLAY] Araç iade edildi -> Plaka: {kiralama.Arac.Plaka} ({DateTime.Now:HH:mm:ss}){Environment.NewLine}");

            btnFiltrele_Click(null, EventArgs.Empty);
        }

        private List<Arac> DelegateIleFiltrele(IEnumerable<Arac> kaynak, AracFiltreDelegate filtre)
        {
            List<Arac> sonuc = new List<Arac>();
            foreach (Arac arac in kaynak)
            {
                if (filtre == null || filtre(arac))
                {
                    sonuc.Add(arac);
                }
            }
            return sonuc;
        }

        private void btnFiltrele_Click(object sender, EventArgs e)
        {
            IEnumerable<Arac> adaylar = _araclar;

            string secilenTur = cmbTurFiltre.SelectedItem?.ToString() ?? "Tümü";
            if (secilenTur == "Otomobil")
                adaylar = adaylar.OfType<Otomobil>();
            else if (secilenTur == "Kamyonet")
                adaylar = adaylar.OfType<Kamyonet>();

            string aranan = txtArama.Text.Trim();
            AracFiltreDelegate aramaKosulu = a =>
                string.IsNullOrWhiteSpace(aranan) ||
                Veri.PlakaSade(a.Plaka).Contains(Veri.PlakaSade(aranan)) ||
                a.Marka.IndexOf(aranan, StringComparison.CurrentCultureIgnoreCase) >= 0;

            List<Arac> filtrelenmis = DelegateIleFiltrele(adaylar, aramaKosulu);

            string siralama = cmbSirala.SelectedItem?.ToString() ?? "Plaka (A-Z)";
            if (siralama == "Plaka (A-Z)")
                filtrelenmis = filtrelenmis.OrderBy(a => a.Plaka).ToList();
            else if (siralama == "Marka (A-Z)")
                filtrelenmis = filtrelenmis.OrderBy(a => a.Marka).ToList();
            else if (siralama == "Ücret (Artan)")
                filtrelenmis = filtrelenmis.OrderBy(a => a.GunlukUcret).ToList();
            else if (siralama == "Ücret (Azalan)")
                filtrelenmis = filtrelenmis.OrderByDescending(a => a.GunlukUcret).ToList();

            ListeyiGuncelle(filtrelenmis);
        }

        private void btnPlakaBul_Click(object sender, EventArgs e)
        {
            string plaka = txtPlakaHizli.Text.Trim();
            if (string.IsNullOrWhiteSpace(plaka))
            {
                MessageBox.Show("Lütfen bir plaka girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SozluguDoldur();

            if (_plakaSozlugu.TryGetValue(Veri.PlakaSade(plaka), out Arac bulunanArac))
            {
                MessageBox.Show($"Araç bulundu:\n{bulunanArac}", "Plaka Arama",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Bu plakaya ait araç bulunamadı.", "Sonuç Yok",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnRaporOlustur_Click(object sender, EventArgs e)
        {
            rtbRapor.Clear();

            var markaGruplari = _araclar
                .GroupBy(a => a.Marka)
                .Select(g => new { Marka = g.Key, Adet = g.Count() });

            rtbRapor.AppendText("--- MARKAYA GÖRE ARAÇ SAYISI ---" + Environment.NewLine);
            foreach (var grup in markaGruplari)
            {
                rtbRapor.AppendText($"- {grup.Marka}: {grup.Adet} araç{Environment.NewLine}");
            }

            rtbRapor.AppendText(Environment.NewLine + "--- EN ÇOK KİRALANAN ARAÇ ---" + Environment.NewLine);
            if (_kiralamalar.Count > 0)
            {
                var gruplar = _kiralamalar
                    .Where(k => k?.Arac != null)
                    .GroupBy(k => Veri.PlakaSade(k.Arac.Plaka))
                    .OrderByDescending(g => g.Count())
                    .ToList();

                int enYuksek = gruplar.First().Count();

                foreach (var grup in gruplar.Where(g => g.Count() == enYuksek))
                {
                    Arac arac = _plakaSozlugu.TryGetValue(grup.Key, out Arac sozlukAraci)
                        ? sozlukAraci
                        : _kiralamalar.First(k => Veri.PlakaSade(k.Arac.Plaka) == grup.Key).Arac;
                    
                    rtbRapor.AppendText(
                        $"- {arac.Plaka} ({arac.Marka} {arac.ModelYili}) ({enYuksek} kiralama){Environment.NewLine}");
                
                }
            }
            else
            {
                rtbRapor.AppendText("- Henüz kiralama yok." + Environment.NewLine);
            }

            decimal toplamGelir = _kiralamalar.Sum(k => k.ToplamUcret);
            rtbRapor.AppendText(Environment.NewLine + $"--- TOPLAM KİRA GELİRİ ---{Environment.NewLine}- {toplamGelir:N2} TL{Environment.NewLine}");

            var bakimdakiAraclar = _araclar.Where(a => a.Durum == AracDurumu.Bakimda).ToList();
            rtbRapor.AppendText(Environment.NewLine + "--- BAKIMDAKİ ARAÇLAR ---" + Environment.NewLine);
            if (bakimdakiAraclar.Count == 0)
            {
                rtbRapor.AppendText("- Şu an bakımda araç yok." + Environment.NewLine);
            }
            else
            {
                foreach (Arac bakimdaki in bakimdakiAraclar)
                {
                    rtbRapor.AppendText($"- {bakimdaki}{Environment.NewLine}");
                }
            }
        }

        private void ListeyiGuncelle(IEnumerable<Arac> araclar)
        {
            lstAraclar.Items.Clear();
            foreach (Arac arac in araclar)
            {
                lstAraclar.Items.Add(arac.ToString());
            }
        }

        private void txtArama_TextChanged(object sender, EventArgs e)
        {

        }
    }
}