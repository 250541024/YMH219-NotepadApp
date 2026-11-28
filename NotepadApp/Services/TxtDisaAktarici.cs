using System;
using System.IO;
using System.Linq;
using System.Text;
using NotepadApp.Models;

namespace NotepadApp.Services
{
    /// <summary>
    /// Bir notu düz metin (.txt) dosyası olarak dışa aktarır. Biçimlendirme (kalın, italik vb.)
    /// düz metinde taşınamayacağı için notun düz metin içeriği yazılır.
    /// </summary>
    public static class TxtDisaAktarici
    {
        public const string DosyaFiltresi = "Metin dosyası (*.txt)|*.txt";

        public static void DisariAktar(Not not, string dosyaYolu)
        {
            if (not == null) throw new ArgumentNullException(nameof(not));

            try
            {
                // UTF-8 + BOM: Not Defteri'nde Türkçe karakterler doğru görünür
                using (var yazici = new StreamWriter(dosyaYolu, false, new UTF8Encoding(true)))
                {
                    yazici.WriteLine(not.Baslik);
                    yazici.WriteLine(new string('=', Math.Min(Math.Max(not.Baslik.Length, 10), 80)));
                    if (!string.IsNullOrEmpty(not.Kategori))
                        yazici.WriteLine("Kategori         : " + not.Kategori);
                    yazici.WriteLine("Oluşturma tarihi : " + not.OlusturmaTarihi.ToString("dd.MM.yyyy HH:mm"));
                    yazici.WriteLine("Düzenleme tarihi : " + not.DuzenlemeTarihi.ToString("dd.MM.yyyy HH:mm"));
                    yazici.WriteLine();
                    // RichTextBox satır sonlarını "\n" olarak tutar; Windows için "\r\n"
                    yazici.Write(not.Icerik.Replace("\r\n", "\n").Replace("\n", Environment.NewLine));
                    yazici.WriteLine();
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new NotDosyasiException("Not dışa aktarılamadı: bu konuma yazma izniniz yok.\n" + dosyaYolu, dosyaYolu, ex);
            }
            catch (IOException ex)
            {
                throw new NotDosyasiException("Not dışa aktarılamadı: " + ex.Message, dosyaYolu, ex);
            }
        }

        /// <summary>Not başlığından geçerli bir dosya adı üretir, ör. "Not_Alışveriş listesi.txt".</summary>
        public static string OnerilenDosyaAdi(Not not)
        {
            char[] gecersiz = Path.GetInvalidFileNameChars();
            string ad = new string(not.Baslik.Select(c => gecersiz.Contains(c) ? '_' : c).ToArray()).Trim();
            if (ad.Length > 60) ad = ad.Substring(0, 60).Trim();
            return "Not_" + (ad.Length == 0 ? "adsiz" : ad) + ".txt";
        }
    }
}
