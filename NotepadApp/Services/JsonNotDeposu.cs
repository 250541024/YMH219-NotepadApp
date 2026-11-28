using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using NotepadApp.Models;

namespace NotepadApp.Services
{
    /// <summary>
    /// Notları System.Text.Json ile serileştirip bir JSON dosyasında saklar.
    ///
    /// Dosya biçimi:
    /// {
    ///   "Surum": 1,
    ///   "KayitTarihi": "2026-11-28T14:30:00",
    ///   "Notlar": [ { "Id": "...", "Baslik": "...", "Icerik": "...", ... } ]
    /// }
    ///
    /// Güvenli kayıt: veri önce geçici dosyaya yazılır, sonra asıl dosyanın yerine konur;
    /// eski dosya ".bak" yedeği olarak kalır. Böylece yazma yarıda kesilse bile notlar kaybolmaz.
    /// </summary>
    public sealed class JsonNotDeposu : INotDeposu
    {
        public const int DosyaSurumu = 1;

        private static readonly JsonSerializerOptions Secenekler = new JsonSerializerOptions
        {
            WriteIndented = true,
            // Türkçe karakterler dosyada "ş" yerine "ş" olarak, okunabilir şekilde yazılır
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        public JsonNotDeposu()
        {
            string klasor = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "YMH219-NotepadApp");
            VarsayilanDosyaYolu = Path.Combine(klasor, "notlar.json");
        }

        public JsonNotDeposu(string varsayilanDosyaYolu)
        {
            VarsayilanDosyaYolu = varsayilanDosyaYolu;
        }

        public string VarsayilanDosyaYolu { get; }
        public string DosyaFiltresi => "Not defteri JSON dosyası (*.json)|*.json";

        /// <summary>Varsayılan dosyanın yedeği (bir önceki başarılı kayıt).</summary>
        public string YedekDosyaYolu => VarsayilanDosyaYolu + ".bak";

        // ---------------------------------------------------------------
        //  Yükleme
        // ---------------------------------------------------------------

        public List<Not> Yukle(string dosyaYolu)
        {
            if (!File.Exists(dosyaYolu))
                throw new NotDosyasiBulunamadiException(dosyaYolu);

            string json;
            try
            {
                using (var okuyucu = new StreamReader(dosyaYolu, Encoding.UTF8))
                    json = okuyucu.ReadToEnd();
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                throw new NotDosyasiException("Not dosyası okunamadı: " + ex.Message, dosyaYolu, ex);
            }

            if (string.IsNullOrWhiteSpace(json))
                throw new NotDosyasiBozukException(dosyaYolu, "Dosya boş.");

            NotDosyasi dosya;
            try
            {
                dosya = JsonSerializer.Deserialize<NotDosyasi>(json, Secenekler);
            }
            catch (JsonException ex)
            {
                string konum = ex.LineNumber.HasValue ? " (satır " + (ex.LineNumber + 1) + ")" : "";
                throw new NotDosyasiBozukException(dosyaYolu, "JSON biçimi geçersiz" + konum + ".", ex);
            }

            if (dosya?.Notlar == null)
                throw new NotDosyasiBozukException(dosyaYolu, "Dosyada \"Notlar\" listesi yok.");
            if (dosya.Surum > DosyaSurumu)
                throw new NotDosyasiBozukException(dosyaYolu, "Dosya bu uygulamanın daha yeni bir sürümüyle kaydedilmiş (sürüm " + dosya.Surum + ").");

            return dosya.Notlar;
        }

        // ---------------------------------------------------------------
        //  Kaydetme
        // ---------------------------------------------------------------

        public void Kaydet(string dosyaYolu, IEnumerable<Not> notlar)
        {
            var dosya = new NotDosyasi
            {
                Surum = DosyaSurumu,
                KayitTarihi = DateTime.Now,
                Notlar = notlar?.ToList() ?? new List<Not>()
            };
            string json = JsonSerializer.Serialize(dosya, Secenekler);
            string geciciDosya = dosyaYolu + ".tmp";

            try
            {
                string klasor = Path.GetDirectoryName(Path.GetFullPath(dosyaYolu));
                Directory.CreateDirectory(klasor);

                using (var yazici = new StreamWriter(geciciDosya, false, new UTF8Encoding(false)))
                    yazici.Write(json);

                if (File.Exists(dosyaYolu))
                    File.Replace(geciciDosya, dosyaYolu, dosyaYolu + ".bak"); // eski dosya yedek olur
                else
                    File.Move(geciciDosya, dosyaYolu);
            }
            catch (UnauthorizedAccessException ex)
            {
                GeciciDosyayiSil(geciciDosya);
                throw new NotDosyasiException("Notlar kaydedilemedi: bu konuma yazma izniniz yok.\n" + dosyaYolu, dosyaYolu, ex);
            }
            catch (IOException ex)
            {
                GeciciDosyayiSil(geciciDosya);
                throw new NotDosyasiException("Notlar kaydedilemedi (dosya başka bir programda açık olabilir):\n" +
                                              dosyaYolu + "\n\n" + ex.Message, dosyaYolu, ex);
            }
        }

        // ---------------------------------------------------------------
        //  Bozuk dosya kurtarma
        // ---------------------------------------------------------------

        /// <summary>
        /// Bozuk dosyayı silmeden kenara alır (ör. notlar.bozuk-20261128-143000.json) ve yeni adını döndürür.
        /// Kullanıcı isterse içeriği elle kurtarabilir.
        /// </summary>
        public string BozukDosyayiKenaraAl(string dosyaYolu)
        {
            string klasor = Path.GetDirectoryName(dosyaYolu);
            string ad = Path.GetFileNameWithoutExtension(dosyaYolu) + ".bozuk-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".json";
            string yeniYol = Path.Combine(klasor, ad);
            try
            {
                File.Move(dosyaYolu, yeniYol);
                return yeniYol;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                throw new NotDosyasiException("Bozuk dosya kenara alınamadı: " + ex.Message, dosyaYolu, ex);
            }
        }

        private static void GeciciDosyayiSil(string yol)
        {
            try { if (File.Exists(yol)) File.Delete(yol); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        /// <summary>Dosyanın kök nesnesi (sürüm bilgisi ileride biçim değişirse uyumluluk için).</summary>
        private sealed class NotDosyasi
        {
            public int Surum { get; set; }
            public DateTime KayitTarihi { get; set; }
            public List<Not> Notlar { get; set; }
        }
    }
}
