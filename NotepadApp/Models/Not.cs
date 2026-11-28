using System;
using System.Globalization;
using System.Text.Json.Serialization;

namespace NotepadApp.Models
{
    /// <summary>
    /// Tek bir not: başlık, içerik, kategori ve tarihler.
    ///
    /// Kapsülleme: özellikler dışarıdan doğrudan değiştirilemez (private set). Not yalnızca
    /// yapıcı metot ve Guncelle() ile değişir; böylece başlık doğrulaması ve düzenleme tarihinin
    /// güncellenmesi hiçbir zaman atlanamaz.
    ///
    /// Serileştirme: System.Text.Json, [JsonInclude] sayesinde private set özelliklerini de
    /// yazıp okuyabilir; [JsonConstructor] ile işaretli parametresiz yapıcı yalnızca JSON'dan
    /// yükleme sırasında kullanılır.
    /// </summary>
    public sealed class Not
    {
        public const int MaksBaslikUzunlugu = 100;
        public const int MaksKategoriUzunlugu = 40;

        private static readonly CompareInfo TurkceKarsilastirma = CultureInfo.GetCultureInfo("tr-TR").CompareInfo;

        [JsonInclude] public Guid Id { get; private set; }
        [JsonInclude] public string Baslik { get; private set; }

        /// <summary>Düz metin içerik (arama ve .txt dışa aktarma için).</summary>
        [JsonInclude] public string Icerik { get; private set; }

        /// <summary>Biçimlendirilmiş içerik (RichTextBox'ın RTF metni). Biçim yoksa null olabilir.</summary>
        [JsonInclude] public string IcerikRtf { get; private set; }

        [JsonInclude] public string Kategori { get; private set; }
        [JsonInclude] public DateTime OlusturmaTarihi { get; private set; }
        [JsonInclude] public DateTime DuzenlemeTarihi { get; private set; }

        /// <summary>Yalnızca JSON'dan yükleme için.</summary>
        [JsonConstructor]
        private Not()
        {
        }

        /// <summary>Yeni bir not oluşturur. Başlık geçersizse ArgumentException fırlatır.</summary>
        public Not(string baslik, string icerik, string icerikRtf, string kategori)
        {
            Id = Guid.NewGuid();
            Ata(baslik, icerik, icerikRtf, kategori);
            OlusturmaTarihi = DateTime.Now;
            DuzenlemeTarihi = OlusturmaTarihi;
        }

        /// <summary>
        /// Notu günceller ve düzenleme tarihini yeniler. Hiçbir alan değişmediyse
        /// tarihe dokunmaz ve false döner.
        /// </summary>
        public bool Guncelle(string baslik, string icerik, string icerikRtf, string kategori)
        {
            string yeniBaslik = baslik?.Trim();
            string yeniKategori = KategoriDuzenle(kategori);
            string yeniIcerik = icerik ?? string.Empty;

            if (yeniBaslik == Baslik && yeniIcerik == Icerik && icerikRtf == IcerikRtf && yeniKategori == Kategori)
                return false;

            Ata(baslik, icerik, icerikRtf, kategori);
            DuzenlemeTarihi = DateTime.Now;
            return true;
        }

        private void Ata(string baslik, string icerik, string icerikRtf, string kategori)
        {
            string hata = BaslikDogrula(baslik);
            if (hata != null) throw new ArgumentException(hata, nameof(baslik));

            Baslik = baslik.Trim();
            Icerik = icerik ?? string.Empty;
            IcerikRtf = string.IsNullOrEmpty(icerikRtf) ? null : icerikRtf;
            Kategori = KategoriDuzenle(kategori);
        }

        /// <summary>Başlığı doğrular. Geçersizse hata metni, geçerliyse null döner.</summary>
        public static string BaslikDogrula(string baslik)
        {
            if (string.IsNullOrWhiteSpace(baslik))
                return "Not başlığı boş olamaz.";
            if (baslik.Trim().Length > MaksBaslikUzunlugu)
                return "Not başlığı en fazla " + MaksBaslikUzunlugu + " karakter olabilir.";
            return null;
        }

        private static string KategoriDuzenle(string kategori)
        {
            if (string.IsNullOrWhiteSpace(kategori)) return string.Empty;
            string k = kategori.Trim();
            return k.Length > MaksKategoriUzunlugu ? k.Substring(0, MaksKategoriUzunlugu) : k;
        }

        /// <summary>
        /// JSON'dan yüklenen notun tutarlı olup olmadığını kontrol eder (elle düzenlenmiş
        /// veya bozulmuş dosyalara karşı). Geçersiz notlar yüklenmez.
        /// </summary>
        public bool GecerliMi()
        {
            return Id != Guid.Empty && BaslikDogrula(Baslik) == null && Icerik != null && Kategori != null;
        }

        /// <summary>Başlık veya içerikte aranan metin geçiyor mu? (Türkçe büyük/küçük harf duyarsız: "İ/i", "I/ı")</summary>
        public bool Eslesir(string aranan)
        {
            if (string.IsNullOrWhiteSpace(aranan)) return true;
            aranan = aranan.Trim();
            return TurkceKarsilastirma.IndexOf(Baslik, aranan, CompareOptions.IgnoreCase) >= 0
                || TurkceKarsilastirma.IndexOf(Icerik, aranan, CompareOptions.IgnoreCase) >= 0;
        }

        /// <summary>Listede gösterilecek kısa içerik önizlemesi (tek satır).</summary>
        public string Ozet(int uzunluk)
        {
            string tekSatir = Icerik.Replace("\r", " ").Replace("\n", " ").Trim();
            return tekSatir.Length <= uzunluk ? tekSatir : tekSatir.Substring(0, uzunluk).TrimEnd() + "…";
        }

        public override string ToString() => Baslik;
    }
}
