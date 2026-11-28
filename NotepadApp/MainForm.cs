using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using NotepadApp.Models;
using NotepadApp.Services;

namespace NotepadApp
{
    /// <summary>
    /// Ana pencere. Notların kendisi NotDefteri'nde (List&lt;Not&gt;), dosya işlemleri
    /// INotDeposu'nda yapılır; form kullanıcı etkileşimini yönetir:
    /// listeleme, düzenleme, kaydetmeyi sorma ve hata mesajları.
    /// </summary>
    public partial class MainForm : Form
    {
        private static readonly Color KaydedildiRengi = Color.FromArgb(22, 163, 74);
        private static readonly Color KaydedilmediRengi = Color.FromArgb(217, 119, 6);
        private static readonly Color HataRengi = Color.FromArgb(220, 38, 38);

        private readonly NotDefteri defter = new NotDefteri();
        private readonly JsonNotDeposu depo = new JsonNotDeposu();

        // Düzenleyicide açık olan not (null: yeni not yazılıyor veya hiçbir not açık değil)
        private Guid? acikNotId;
        private bool yeniNotModu;
        private bool duzenleyiciKirli;   // Düzenleyicide kaydedilmemiş değişiklik var
        private bool dosyaKirli;         // Bellekteki notlar dosyaya henüz yazılmadı
        private bool dosyaKorumada;      // Dosya okunamadı; kullanıcı onay vermeden üzerine yazılmaz
        private bool yukleniyor;         // Programın kendi doldurduğu alanlar "değişiklik" sayılmasın
        private bool listeGuncelleniyor; // Liste yenilenirken seçim olayı yok sayılsın

        // Arama ve kategori filtresi (isteğe bağlı özellik)
        private const string TumKategoriler = "Tüm kategoriler";
        private string aramaMetni = string.Empty;
        private string kategoriFiltresi; // null: tüm kategoriler

        private string DosyaYolu => depo.VarsayilanDosyaYolu;

        public MainForm()
        {
            InitializeComponent();
            defter.Degisti += Defter_Degisti;
            lblAltBaslik.Text = "Notlar JSON dosyasında saklanır: " + DosyaYolu;
            RenkMenusunuOlustur();
            KategorileriYenile();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            DisktenYukle(acilis: true);
            IlkNotuAcVeyaYeniNot();
        }

        // ---------------------------------------------------------------
        //  Dosyadan yükleme
        // ---------------------------------------------------------------

        /// <summary>Varsayılan not dosyasını okur. Eksik ve bozuk dosya durumlarını kullanıcıya bildirir.</summary>
        private void DisktenYukle(bool acilis)
        {
            yukleniyor = true;
            try
            {
                List<Not> okunan = depo.Yukle(DosyaYolu);
                int atlanan = defter.Yukle(okunan);
                dosyaKirli = false;
                dosyaKorumada = false;
                Durum(defter.Sayi + " not yüklendi: " + DosyaYolu);
                if (atlanan > 0)
                    Uyari(atlanan + " not geçersiz veya tekrar ettiği için yüklenmedi (dosya elle değiştirilmiş olabilir).");
            }
            catch (NotDosyasiBulunamadiException)
            {
                defter.Yukle(Array.Empty<Not>());
                dosyaKirli = false;
                if (acilis)
                    Durum("İlk açılış: henüz not dosyası yok. İlk not kaydedilince oluşturulacak: " + DosyaYolu);
                else
                    Uyari("Not dosyası bulunamadı:\n" + DosyaYolu + "\n\nDosya silinmiş veya taşınmış olabilir. Boş not defteriyle devam ediliyor.");
            }
            catch (NotDosyasiBozukException ex)
            {
                BozukDosyayiYonet(ex);
            }
            catch (NotDosyasiException ex)
            {
                // Okuma izni yok, dosya kilitli vb.: dosyaya dokunmadan devam et
                defter.Yukle(Array.Empty<Not>());
                KorumaModunaGec();
                Hata(ex.Message + "\n\nVeri kaybını önlemek için bu dosyanın üzerine otomatik olarak yazılmayacak.");
            }
            finally
            {
                yukleniyor = false;
            }
            NotListesiniYenile();
            DurumGostergesiniGuncelle();
        }

        /// <summary>
        /// Bozuk not dosyası: kullanıcıya yedekten yükleme veya boş başlama seçeneği sunulur.
        /// Her durumda bozuk dosya silinmez, kenara alınır.
        /// </summary>
        private void BozukDosyayiYonet(NotDosyasiBozukException ex)
        {
            string yedek = depo.YedekDosyaYolu;
            bool yedekVar = File.Exists(yedek);

            string soru = ex.Message + "\n\nBozuk dosya silinmeden kenara alınacak.\n\n" +
                          (yedekVar
                              ? "Evet: Son yedekten (.bak) geri yükle\nHayır: Boş not defteriyle başla\nİptal: Dosyaya dokunma"
                              : "Tamam: Boş not defteriyle başla\nİptal: Dosyaya dokunma");
            DialogResult cevap = MessageBox.Show(this, soru, "Not dosyası bozuk",
                yedekVar ? MessageBoxButtons.YesNoCancel : MessageBoxButtons.OKCancel, MessageBoxIcon.Error);

            if (cevap == DialogResult.Cancel)
            {
                defter.Yukle(Array.Empty<Not>());
                KorumaModunaGec();
                Durum("Not dosyası bozuk; dosyaya dokunulmadı. Kaydederseniz üzerine yazılır.");
                return;
            }

            try
            {
                string kenar = depo.BozukDosyayiKenaraAl(DosyaYolu);
                Durum("Bozuk dosya kenara alındı: " + kenar);
            }
            catch (NotDosyasiException kenarHatasi)
            {
                defter.Yukle(Array.Empty<Not>());
                KorumaModunaGec();
                Hata(kenarHatasi.Message);
                return;
            }

            if (cevap == DialogResult.Yes)
            {
                try
                {
                    int atlanan = defter.Yukle(depo.Yukle(yedek));
                    dosyaKirli = true; // Asıl dosya yedekten yeniden oluşturulacak
                    KaydetDosyaya();
                    Bilgi(defter.Sayi + " not yedekten geri yüklendi." + (atlanan > 0 ? " " + atlanan + " geçersiz not atlandı." : ""));
                }
                catch (NotDosyasiException yedekHatasi)
                {
                    defter.Yukle(Array.Empty<Not>());
                    Hata("Yedek dosya da okunamadı:\n" + yedekHatasi.Message + "\n\nBoş not defteriyle devam ediliyor.");
                }
            }
            else
            {
                defter.Yukle(Array.Empty<Not>());
                dosyaKirli = false;
            }
        }

        private void KorumaModunaGec()
        {
            dosyaKorumada = true;
            mnuOtomatikKaydet.Checked = false;
        }

        // ---------------------------------------------------------------
        //  Dosyaya kaydetme
        // ---------------------------------------------------------------

        /// <summary>Tüm notları JSON dosyasına yazar. Başarılıysa true.</summary>
        private bool KaydetDosyaya()
        {
            if (dosyaKorumada)
            {
                DialogResult onay = MessageBox.Show(this,
                    "Not dosyası açılışta okunamamıştı. Kaydederseniz bu dosyanın üzerine yazılacak:\n" + DosyaYolu + "\n\nDevam edilsin mi?",
                    "Üzerine yazma onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (onay != DialogResult.Yes) return false;
                dosyaKorumada = false;
            }

            try
            {
                depo.Kaydet(DosyaYolu, defter.Notlar);
                dosyaKirli = false;
                Durum("Kaydedildi (" + DateTime.Now.ToString("HH:mm:ss") + "): " + defter.Sayi + " not → " + DosyaYolu);
                return true;
            }
            catch (NotDosyasiException ex)
            {
                dosyaKirli = true;
                Hata(ex.Message);
                return false;
            }
            finally
            {
                DurumGostergesiniGuncelle();
            }
        }

        /// <summary>NotDefteri her değiştiğinde: liste yenilenir, otomatik kaydetme açıksa dosyaya yazılır.</summary>
        private void Defter_Degisti(object sender, NotDefteriDegistiEventArgs e)
        {
            NotListesiniYenile();
            KategorileriYenile();
            if (yukleniyor) return; // Dosyadan okurken tekrar yazmaya gerek yok

            if (mnuOtomatikKaydet.Checked && !dosyaKorumada)
                KaydetDosyaya();
            else
                dosyaKirli = true;
            DurumGostergesiniGuncelle();
        }

        // ---------------------------------------------------------------
        //  Not listesi
        // ---------------------------------------------------------------

        private void NotListesiniYenile()
        {
            listeGuncelleniyor = true;
            lstNotlar.BeginUpdate();
            try
            {
                lstNotlar.Items.Clear();
                foreach (Not not in GorunenNotlar())
                    lstNotlar.Items.Add(not);

                lstNotlar.SelectedIndex = -1;
                if (acikNotId.HasValue)
                {
                    for (int i = 0; i < lstNotlar.Items.Count; i++)
                    {
                        if (((Not)lstNotlar.Items[i]).Id == acikNotId.Value)
                        {
                            lstNotlar.SelectedIndex = i;
                            break;
                        }
                    }
                }
            }
            finally
            {
                lstNotlar.EndUpdate();
                listeGuncelleniyor = false;
            }
            bool filtreli = !string.IsNullOrWhiteSpace(aramaMetni) || kategoriFiltresi != null;
            tsslNotSayisi.Text = !filtreli ? defter.Sayi + " not"
                : lstNotlar.Items.Count == 0 ? "Aramaya uyan not yok (toplam " + defter.Sayi + ")"
                : lstNotlar.Items.Count + " / " + defter.Sayi + " not gösteriliyor";
        }

        /// <summary>Arama ve kategori filtresine uyan notlar (en son düzenlenen üstte).</summary>
        private IReadOnlyList<Not> GorunenNotlar() => defter.Filtrele(aramaMetni, kategoriFiltresi);

        /// <summary>Düzenleyicideki ve filtredeki kategori listelerini notlardaki kategorilerle günceller.</summary>
        private void KategorileriYenile()
        {
            IReadOnlyList<string> kategoriler = defter.Kategoriler();

            string yazilan = cmbKategori.Text;
            bool onceki = yukleniyor;
            yukleniyor = true;
            cmbKategori.BeginUpdate();
            cmbKategori.Items.Clear();
            foreach (string k in kategoriler)
                cmbKategori.Items.Add(k);
            cmbKategori.EndUpdate();
            cmbKategori.Text = yazilan;
            yukleniyor = onceki;

            // Filtre listesi: seçili kategori artık yoksa "Tüm kategoriler"e dön
            listeGuncelleniyor = true;
            cmbKategoriFiltre.BeginUpdate();
            cmbKategoriFiltre.Items.Clear();
            cmbKategoriFiltre.Items.Add(TumKategoriler);
            foreach (string k in kategoriler)
                cmbKategoriFiltre.Items.Add(k);
            int secim = kategoriFiltresi == null ? 0 : cmbKategoriFiltre.Items.IndexOf(kategoriFiltresi);
            if (secim < 0)
            {
                secim = 0;
                kategoriFiltresi = null;
            }
            cmbKategoriFiltre.SelectedIndex = secim;
            cmbKategoriFiltre.EndUpdate();
            listeGuncelleniyor = false;
        }

        private void TxtAra_TextChanged(object sender, EventArgs e)
        {
            aramaMetni = txtAra.Text;
            NotListesiniYenile();
        }

        private void CmbKategoriFiltre_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listeGuncelleniyor) return;
            kategoriFiltresi = cmbKategoriFiltre.SelectedIndex <= 0 ? null : cmbKategoriFiltre.SelectedItem as string;
            NotListesiniYenile();
        }

        private void LstNotlar_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listeGuncelleniyor) return;
            if (!(lstNotlar.SelectedItem is Not secilen)) return;
            if (acikNotId == secilen.Id && !yeniNotModu) return;

            if (!DegisiklikleriSor())
            {
                NotListesiniYenile(); // Seçimi açık nota geri al
                return;
            }
            NotuAc(secilen);
        }

        private void LstNotlar_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                e.Handled = true;
                BtnSil_Click(sender, e);
            }
        }

        /// <summary>Her not iki satırda çizilir: kalın başlık; altında kategori, tarih ve içerik özeti.</summary>
        private void LstNotlar_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= lstNotlar.Items.Count) return;
            var not = (Not)lstNotlar.Items[e.Index];
            bool secili = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            Color arka = secili ? Color.FromArgb(219, 234, 254) : (e.Index % 2 == 0 ? Color.White : Color.FromArgb(248, 250, 252));
            using (var firca = new SolidBrush(arka))
                e.Graphics.FillRectangle(firca, e.Bounds);
            if (secili)
            {
                using (var cizgi = new SolidBrush(Color.FromArgb(37, 99, 235)))
                    e.Graphics.FillRectangle(cizgi, e.Bounds.X, e.Bounds.Y, 4, e.Bounds.Height);
            }

            int x = e.Bounds.X + 10;
            int genislik = e.Bounds.Width - 16;
            using (var kalin = new Font(lstNotlar.Font, FontStyle.Bold))
            {
                TextRenderer.DrawText(e.Graphics, not.Baslik, kalin,
                    new Rectangle(x, e.Bounds.Y + 5, genislik, 20), Color.FromArgb(15, 23, 42),
                    TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            }

            string ikinciSatir = (string.IsNullOrEmpty(not.Kategori) ? "" : "[" + not.Kategori + "]  ") +
                                 not.DuzenlemeTarihi.ToString("dd.MM.yyyy HH:mm") +
                                 (not.Icerik.Length > 0 ? "  ·  " + not.Ozet(60) : "");
            using (var kucuk = new Font(lstNotlar.Font.FontFamily, 8.25F))
            {
                TextRenderer.DrawText(e.Graphics, ikinciSatir, kucuk,
                    new Rectangle(x, e.Bounds.Y + 27, genislik, 18), Color.FromArgb(100, 116, 139),
                    TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            }

            using (var ayirac = new Pen(Color.FromArgb(226, 232, 240)))
                e.Graphics.DrawLine(ayirac, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);
        }

        // ---------------------------------------------------------------
        //  Düzenleyici
        // ---------------------------------------------------------------

        private void IlkNotuAcVeyaYeniNot()
        {
            IReadOnlyList<Not> notlar = GorunenNotlar();
            if (notlar.Count > 0) NotuAc(notlar[0]);
            else YeniNotBaslat();
        }

        private void NotuAc(Not not)
        {
            yukleniyor = true;
            try
            {
                txtBaslik.Text = not.Baslik;
                cmbKategori.Text = not.Kategori;
                IcerigiYaz(not);
            }
            finally
            {
                yukleniyor = false;
            }

            acikNotId = not.Id;
            yeniNotModu = false;
            duzenleyiciKirli = false;
            TarihleriGoster(not);
            NotListesiniYenile();
            DuzenleyiciDurumunuGuncelle();
        }

        /// <summary>Biçimli içerik (RTF) varsa onu, yoksa düz metni yükler.</summary>
        private void IcerigiYaz(Not not)
        {
            if (!string.IsNullOrEmpty(not.IcerikRtf))
            {
                try
                {
                    rtbIcerik.Rtf = not.IcerikRtf;
                    return;
                }
                catch (ArgumentException)
                {
                    // RTF bozuksa düz metin kullanılır; not kaybolmaz
                }
            }
            rtbIcerik.Text = not.Icerik;
        }

        private void YeniNotBaslat()
        {
            yukleniyor = true;
            try
            {
                txtBaslik.Clear();
                cmbKategori.Text = string.Empty;
                rtbIcerik.Clear();
            }
            finally
            {
                yukleniyor = false;
            }

            acikNotId = null;
            yeniNotModu = true;
            duzenleyiciKirli = false;
            lblTarihler.Text = "Yeni not: başlık ve içerik yazıp \"Kaydet\"e basın.";
            NotListesiniYenile();
            DuzenleyiciDurumunuGuncelle();
            txtBaslik.Focus();
        }

        private void TarihleriGoster(Not not)
        {
            lblTarihler.Text = "Oluşturma: " + not.OlusturmaTarihi.ToString("dd.MM.yyyy HH:mm:ss") +
                               "     ·     Son düzenleme: " + not.DuzenlemeTarihi.ToString("dd.MM.yyyy HH:mm:ss");
        }

        private void Duzenleyici_Degisti(object sender, EventArgs e)
        {
            if (yukleniyor || (!yeniNotModu && acikNotId == null)) return;
            if (!duzenleyiciKirli)
            {
                duzenleyiciKirli = true;
                DuzenleyiciDurumunuGuncelle();
            }
        }

        /// <summary>
        /// Düzenleyicideki kaydedilmemiş değişiklikler için kullanıcıya sorar.
        /// Devam edilebilirse true (kaydedildi veya vazgeçildi), kullanıcı iptal ettiyse false.
        /// </summary>
        private bool DegisiklikleriSor()
        {
            if (!duzenleyiciKirli) return true;

            string ad = string.IsNullOrWhiteSpace(txtBaslik.Text) ? "yeni not" : "\"" + txtBaslik.Text.Trim() + "\"";
            DialogResult cevap = MessageBox.Show(this, ad + " notundaki değişiklikler kaydedilsin mi?",
                "Kaydedilmemiş değişiklik", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

            if (cevap == DialogResult.Cancel) return false;
            if (cevap == DialogResult.Yes) return NotuKaydet();

            duzenleyiciKirli = false; // Değişikliklerden vazgeçildi
            return true;
        }

        /// <summary>Düzenleyicideki notu NotDefteri'ne kaydeder (yeni ise ekler). Başarılıysa true.</summary>
        private bool NotuKaydet()
        {
            if (!yeniNotModu && acikNotId == null) return true;

            string hata = Not.BaslikDogrula(txtBaslik.Text);
            if (hata != null)
            {
                Uyari(hata);
                txtBaslik.Focus();
                return false;
            }

            try
            {
                if (yeniNotModu)
                {
                    Not yeni = defter.Ekle(txtBaslik.Text, rtbIcerik.Text, rtbIcerik.Rtf, cmbKategori.Text);
                    acikNotId = yeni.Id;
                    yeniNotModu = false;
                    Durum("Yeni not eklendi: " + yeni.Baslik);
                }
                else if (defter.Guncelle(acikNotId.Value, txtBaslik.Text, rtbIcerik.Text, rtbIcerik.Rtf, cmbKategori.Text))
                {
                    Durum("Not güncellendi: " + txtBaslik.Text.Trim());
                }
            }
            catch (KeyNotFoundException)
            {
                Hata("Not bulunamadı; başka bir işlemle silinmiş olabilir.");
                return false;
            }

            duzenleyiciKirli = false;
            Not acik = defter.Bul(acikNotId.Value);
            if (acik != null) TarihleriGoster(acik);
            NotListesiniYenile();
            DuzenleyiciDurumunuGuncelle();
            return true;
        }

        private void DuzenleyiciDurumunuGuncelle()
        {
            bool acik = yeniNotModu || acikNotId != null;
            txtBaslik.Enabled = acik;
            cmbKategori.Enabled = acik;
            rtbIcerik.Enabled = acik;
            tsBicim.Enabled = acik;
            btnKaydet.Enabled = acik;
            btnVazgec.Enabled = acik && duzenleyiciKirli;
            btnTxt.Enabled = acikNotId != null;
            btnSil.Enabled = acik;
            mnuDisaAktarTxt.Enabled = acikNotId != null;

            lblDuzenleyiciDurum.Text = duzenleyiciKirli ? "●  Kaydedilmemiş değişiklik" : "";
            DurumGostergesiniGuncelle();
        }

        /// <summary>Başlıktaki gösterge ve pencere başlığı: notlar dosyaya kaydedildi mi?</summary>
        private void DurumGostergesiniGuncelle()
        {
            if (dosyaKorumada)
            {
                lblDurum.Text = "⚠  DOSYA OKUNAMADI";
                lblDurum.BackColor = HataRengi;
            }
            else if (dosyaKirli || duzenleyiciKirli)
            {
                lblDurum.Text = "●  KAYDEDİLMEMİŞ DEĞİŞİKLİK";
                lblDurum.BackColor = KaydedilmediRengi;
            }
            else
            {
                lblDurum.Text = mnuOtomatikKaydet.Checked ? "●  KAYDEDİLDİ (otomatik)" : "●  KAYDEDİLDİ";
                lblDurum.BackColor = KaydedildiRengi;
            }
            Text = "Not Defteri" + (dosyaKirli || duzenleyiciKirli ? " *" : "");
        }

        // ---------------------------------------------------------------
        //  Zengin metin biçimlendirme (isteğe bağlı özellik)
        // ---------------------------------------------------------------

        private static readonly (string Ad, Color Renk)[] YaziRenkleri =
        {
            ("Siyah", Color.FromArgb(15, 23, 42)),
            ("Kırmızı", Color.FromArgb(220, 38, 38)),
            ("Mavi", Color.FromArgb(37, 99, 235)),
            ("Yeşil", Color.FromArgb(22, 163, 74)),
            ("Turuncu", Color.FromArgb(234, 88, 12)),
            ("Mor", Color.FromArgb(126, 34, 206))
        };

        private void RenkMenusunuOlustur()
        {
            foreach (var (ad, renk) in YaziRenkleri)
            {
                var ornek = new Bitmap(14, 14);
                using (Graphics g = Graphics.FromImage(ornek))
                using (var firca = new SolidBrush(renk))
                    g.FillRectangle(firca, 0, 0, 14, 14);

                var oge = new ToolStripMenuItem(ad, ornek) { Tag = renk };
                oge.Click += (s, e) => BicimUygula(() => rtbIcerik.SelectionColor = (Color)((ToolStripMenuItem)s).Tag, odaktanSonraTekrarla: true);
                tsdRenk.DropDownItems.Add(oge);
            }
        }

        private void TsbKalin_Click(object sender, EventArgs e) => YaziStiliniDegistir(FontStyle.Bold);
        private void TsbItalik_Click(object sender, EventArgs e) => YaziStiliniDegistir(FontStyle.Italic);
        private void TsbAltiCizili_Click(object sender, EventArgs e) => YaziStiliniDegistir(FontStyle.Underline);
        private void TsbUstuCizili_Click(object sender, EventArgs e) => YaziStiliniDegistir(FontStyle.Strikeout);
        private void TsbMadde_Click(object sender, EventArgs e) => BicimUygula(() => rtbIcerik.SelectionBullet = !rtbIcerik.SelectionBullet);

        private void TsbBicimTemizle_Click(object sender, EventArgs e)
        {
            BicimUygula(() =>
            {
                rtbIcerik.SelectionFont = rtbIcerik.Font;
                rtbIcerik.SelectionColor = rtbIcerik.ForeColor;
                rtbIcerik.SelectionBullet = false;
            });
        }

        /// <summary>Seçili metnin kalın/italik/altı çizili/üstü çizili özelliğini açıp kapatır.</summary>
        private void YaziStiliniDegistir(FontStyle stil)
        {
            BicimUygula(() =>
            {
                // Seçim farklı yazı tipleri içeriyorsa SelectionFont null olur; o zaman varsayılan yazı tipi esas alınır
                Font mevcut = rtbIcerik.SelectionFont ?? rtbIcerik.Font;
                rtbIcerik.SelectionFont = new Font(mevcut, mevcut.Style ^ stil);
            });
        }

        /// <summary>
        /// Biçimi uygular. Biçim değişikliği metni değiştirmediği için "kaydedilmemiş değişiklik" elle işaretlenir.
        /// </summary>
        /// <param name="odaktanSonraTekrarla">
        /// Açılır menüden (ör. yazı rengi) seçilen biçimler için true. Menü odağı düzenleyiciden alır;
        /// imleç boş bir konumdaysa RichTextBox "sonra yazılacak metnin" biçimini odak dönünce unutur.
        /// Bu yüzden odak geri verildikten sonra biçim bir kez daha uygulanır. Yalnızca aynı değeri
        /// tekrar atayan işlemler için kullanılır (kalın/italik gibi aç-kapa işlemlerinde değil).
        /// </param>
        private void BicimUygula(Action islem, bool odaktanSonraTekrarla = false)
        {
            if (!rtbIcerik.Enabled) return;
            islem();
            Duzenleyici_Degisti(rtbIcerik, EventArgs.Empty);
            BicimDugmeleriniGuncelle();

            // Odak, açılır menü tamamen kapandıktan sonra düzenleyiciye verilir ki kullanıcı hemen yazabilsin
            BeginInvoke(new Action(() =>
            {
                rtbIcerik.Focus();
                if (odaktanSonraTekrarla) islem();
            }));
        }

        private void RtbIcerik_SelectionChanged(object sender, EventArgs e) => BicimDugmeleriniGuncelle();

        /// <summary>İmlecin bulunduğu metnin biçimine göre araç çubuğu düğmeleri basılı/kalkık gösterilir.</summary>
        private void BicimDugmeleriniGuncelle()
        {
            Font f = rtbIcerik.SelectionFont;
            tsbKalin.Checked = f != null && f.Bold;
            tsbItalik.Checked = f != null && f.Italic;
            tsbAltiCizili.Checked = f != null && f.Underline;
            tsbUstuCizili.Checked = f != null && f.Strikeout;
            tsbMadde.Checked = rtbIcerik.SelectionBullet;
        }

        /// <summary>Ctrl+B / Ctrl+I / Ctrl+U kısayolları.</summary>
        private void RtbIcerik_KeyDown(object sender, KeyEventArgs e)
        {
            if (!e.Control || e.Alt || e.Shift) return;
            FontStyle? stil = e.KeyCode == Keys.B ? FontStyle.Bold
                            : e.KeyCode == Keys.I ? FontStyle.Italic
                            : e.KeyCode == Keys.U ? FontStyle.Underline
                            : (FontStyle?)null;
            if (stil == null) return;

            YaziStiliniDegistir(stil.Value);
            e.Handled = true;
            e.SuppressKeyPress = true;
        }

        // ---------------------------------------------------------------
        //  Düğmeler ve menü
        // ---------------------------------------------------------------

        private void BtnYeni_Click(object sender, EventArgs e)
        {
            if (DegisiklikleriSor()) YeniNotBaslat();
        }

        /// <summary>Kaydet (Ctrl+S): düzenleyicideki notu kaydeder ve tüm notları dosyaya yazar.</summary>
        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            if (!NotuKaydet()) return;
            if (dosyaKirli || !File.Exists(DosyaYolu))
                KaydetDosyaya();
        }

        private void MnuKaydet_Click(object sender, EventArgs e)
        {
            BtnKaydet_Click(sender, e);
        }

        private void BtnVazgec_Click(object sender, EventArgs e)
        {
            if (!duzenleyiciKirli) return;
            duzenleyiciKirli = false;
            Not acik = acikNotId.HasValue ? defter.Bul(acikNotId.Value) : null;
            if (acik != null) NotuAc(acik);
            else YeniNotBaslat();
            Durum("Değişikliklerden vazgeçildi.");
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (yeniNotModu)
            {
                // Henüz kaydedilmemiş yeni not: yalnızca düzenleyici temizlenir
                if (DegisiklikleriSor()) IlkNotuAcVeyaYeniNot();
                return;
            }

            Not not = acikNotId.HasValue ? defter.Bul(acikNotId.Value) : null;
            if (not == null) return;

            DialogResult onay = MessageBox.Show(this,
                "\"" + not.Baslik + "\" notu silinsin mi?" +
                (mnuOtomatikKaydet.Checked ? "\n\nNot dosyadan da hemen silinir; bu işlem geri alınamaz." : ""),
                "Notu Sil", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (onay != DialogResult.Yes) return;

            duzenleyiciKirli = false;
            acikNotId = null;
            defter.Sil(not.Id);
            Durum("Not silindi: " + not.Baslik);
            IlkNotuAcVeyaYeniNot();
        }

        /// <summary>Açık notu düz metin (.txt) dosyası olarak dışa aktarır.</summary>
        private void BtnTxt_Click(object sender, EventArgs e)
        {
            if (acikNotId == null)
            {
                Uyari("Dışa aktarmak için önce bir notu kaydedin veya listeden seçin.");
                return;
            }
            if (duzenleyiciKirli)
            {
                DialogResult cevap = MessageBox.Show(this, "Dışa aktarmadan önce değişiklikler kaydedilsin mi?",
                    "Kaydedilmemiş değişiklik", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (cevap == DialogResult.Cancel) return;
                if (cevap == DialogResult.Yes && !NotuKaydet()) return;
            }

            Not not = defter.Bul(acikNotId.Value);
            if (not == null) return;

            using (var pencere = new SaveFileDialog())
            {
                pencere.Title = "Notu .txt olarak dışa aktar";
                pencere.Filter = TxtDisaAktarici.DosyaFiltresi;
                pencere.FileName = TxtDisaAktarici.OnerilenDosyaAdi(not);
                pencere.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                if (pencere.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    TxtDisaAktarici.DisariAktar(not, pencere.FileName);
                    Durum("Not dışa aktarıldı: " + pencere.FileName);
                    Bilgi("\"" + not.Baslik + "\" notu dışa aktarıldı:\n" + pencere.FileName);
                }
                catch (NotDosyasiException ex)
                {
                    Hata(ex.Message);
                }
            }
        }

        private void MnuYenidenYukle_Click(object sender, EventArgs e)
        {
            if (!DegisiklikleriSor()) return;
            if (dosyaKirli &&
                MessageBox.Show(this, "Dosyaya kaydedilmemiş değişiklikler kaybolacak. Diskten yeniden yüklensin mi?",
                    "Yeniden yükle", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            duzenleyiciKirli = false;
            acikNotId = null;
            DisktenYukle(acilis: false);
            IlkNotuAcVeyaYeniNot();
        }

        /// <summary>Başka bir JSON not dosyasındaki notları mevcut notlara ekler.</summary>
        private void MnuIceAktar_Click(object sender, EventArgs e)
        {
            using (var pencere = new OpenFileDialog())
            {
                pencere.Title = "İçe aktarılacak not dosyasını seçin";
                pencere.Filter = depo.DosyaFiltresi;
                pencere.CheckFileExists = false; // Bulunamayan dosyayı uygulamanın kendisi bildirir
                if (pencere.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    List<Not> okunan = depo.Yukle(pencere.FileName);
                    int eklenen = defter.Birlestir(okunan);
                    int atlanan = okunan.Count - eklenen;
                    Bilgi(eklenen + " not içe aktarıldı." + (atlanan > 0 ? "\n" + atlanan + " not zaten var olduğu veya geçersiz olduğu için atlandı." : ""));
                }
                catch (NotDosyasiException ex)
                {
                    Hata(ex.Message);
                }
            }
        }

        /// <summary>Tüm notları seçilen bir JSON dosyasına yedek olarak yazar.</summary>
        private void MnuDisaAktarJson_Click(object sender, EventArgs e)
        {
            using (var pencere = new SaveFileDialog())
            {
                pencere.Title = "Tüm notları dışa aktar";
                pencere.Filter = depo.DosyaFiltresi;
                pencere.FileName = "NotDefteri_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".json";
                pencere.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                if (pencere.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    depo.Kaydet(pencere.FileName, defter.Notlar);
                    Bilgi(defter.Sayi + " not dışa aktarıldı:\n" + pencere.FileName);
                }
                catch (NotDosyasiException ex)
                {
                    Hata(ex.Message);
                }
            }
        }

        private void MnuOtomatikKaydet_CheckedChanged(object sender, EventArgs e)
        {
            if (mnuOtomatikKaydet.Checked && dosyaKirli && !dosyaKorumada)
                KaydetDosyaya();
            DurumGostergesiniGuncelle();
        }

        private void MnuKlasoruAc_Click(object sender, EventArgs e)
        {
            try
            {
                string klasor = Path.GetDirectoryName(DosyaYolu);
                Directory.CreateDirectory(klasor);
                Process.Start(new ProcessStartInfo("explorer.exe", "\"" + klasor + "\"") { UseShellExecute = true });
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is System.ComponentModel.Win32Exception)
            {
                Hata("Klasör açılamadı: " + ex.Message);
            }
        }

        private void MnuCikis_Click(object sender, EventArgs e)
        {
            Close();
        }

        /// <summary>Kapatırken kaydedilmemiş not veya dosyaya yazılmamış değişiklik varsa sorulur.</summary>
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!DegisiklikleriSor())
            {
                e.Cancel = true;
                return;
            }

            if (!dosyaKirli) return;

            DialogResult cevap = MessageBox.Show(this, "Notlarda dosyaya kaydedilmemiş değişiklikler var. Kaydedilsin mi?",
                "Not Defteri", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);
            if (cevap == DialogResult.Cancel || (cevap == DialogResult.Yes && !KaydetDosyaya()))
                e.Cancel = true;
        }

        // ---------------------------------------------------------------
        //  Mesaj yardımcıları
        // ---------------------------------------------------------------

        private void Durum(string metin) => tsslDurum.Text = metin.Replace("\n", " ");

        private void Bilgi(string metin) =>
            MessageBox.Show(this, metin, "Not Defteri", MessageBoxButtons.OK, MessageBoxIcon.Information);

        private void Uyari(string metin) =>
            MessageBox.Show(this, metin, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        private void Hata(string metin)
        {
            Durum(metin);
            MessageBox.Show(this, metin, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
