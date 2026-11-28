using System.Collections.Generic;
using NotepadApp.Models;

namespace NotepadApp.Services
{
    /// <summary>
    /// Notları kalıcı olarak saklayan sınıfların sözleşmesi. Form yalnızca bu arayüzü kullanır;
    /// örneğin XML ile saklayan bir sınıf yazılırsa form kodu değişmez.
    /// </summary>
    public interface INotDeposu
    {
        /// <summary>Uygulamanın notları otomatik kaydettiği/yüklediği dosya.</summary>
        string VarsayilanDosyaYolu { get; }

        /// <summary>Dosya filtresi (Aç/Kaydet pencereleri için).</summary>
        string DosyaFiltresi { get; }

        /// <summary>
        /// Dosyadaki notları okur. Dosya yoksa NotDosyasiBulunamadiException,
        /// içerik bozuksa NotDosyasiBozukException fırlatır.
        /// </summary>
        List<Not> Yukle(string dosyaYolu);

        /// <summary>Notları dosyaya yazar. Hata olursa NotDosyasiException fırlatır.</summary>
        void Kaydet(string dosyaYolu, IEnumerable<Not> notlar);
    }
}
