using System;

namespace NotepadApp.Services
{
    /// <summary>
    /// Not dosyası okunurken/yazılırken oluşan hataların temel sınıfı.
    /// Message, kullanıcıya doğrudan gösterilebilecek anlaşılır bir Türkçe açıklamadır.
    /// </summary>
    public class NotDosyasiException : Exception
    {
        public string DosyaYolu { get; }

        public NotDosyasiException(string message, string dosyaYolu, Exception innerException = null)
            : base(message, innerException)
        {
            DosyaYolu = dosyaYolu;
        }
    }

    /// <summary>Okunmak istenen not dosyası yok.</summary>
    public class NotDosyasiBulunamadiException : NotDosyasiException
    {
        public NotDosyasiBulunamadiException(string dosyaYolu)
            : base("Not dosyası bulunamadı:\n" + dosyaYolu, dosyaYolu)
        {
        }
    }

    /// <summary>Not dosyası var ama içeriği geçerli bir not dosyası değil (bozuk/eksik JSON).</summary>
    public class NotDosyasiBozukException : NotDosyasiException
    {
        public NotDosyasiBozukException(string dosyaYolu, string ayrinti, Exception innerException = null)
            : base("Not dosyası okunamadı; dosya bozuk veya geçerli bir not dosyası değil.\n" + dosyaYolu +
                   (string.IsNullOrEmpty(ayrinti) ? "" : "\n\nAyrıntı: " + ayrinti), dosyaYolu, innerException)
        {
        }
    }
}
