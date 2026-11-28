using System;
using System.Collections.Generic;
using System.Linq;

namespace NotepadApp.Models
{
    /// <summary>NotDefteri'nde yapılan işlemin türü.</summary>
    public enum NotIslemi
    {
        Eklendi,
        Guncellendi,
        Silindi,
        Yuklendi
    }

    /// <summary>NotDefteri.Degisti olayı ile gönderilen bilgi.</summary>
    public class NotDefteriDegistiEventArgs : EventArgs
    {
        public NotIslemi Islem { get; }

        /// <summary>İşlemin yapıldığı not (Yuklendi işleminde null).</summary>
        public Not Not { get; }

        public NotDefteriDegistiEventArgs(NotIslemi islem, Not not)
        {
            Islem = islem;
            Not = not;
        }
    }

    /// <summary>
    /// Notların koleksiyonunu (List&lt;Not&gt;) yönetir: ekleme, güncelleme, silme, arama.
    /// Liste dışarıya yalnızca salt okunur verilir; değişiklikler bu sınıfın metotlarıyla yapılır
    /// ve her değişiklikte Degisti olayı tetiklenir (arayüz ve otomatik kaydetme bu olayı dinler).
    /// Bu sınıf dosya işlemi yapmaz; kalıcılık INotDeposu'nun işidir.
    /// </summary>
    public sealed class NotDefteri
    {
        private readonly List<Not> notlar = new List<Not>();

        public IReadOnlyList<Not> Notlar => notlar.AsReadOnly();
        public int Sayi => notlar.Count;

        public event EventHandler<NotDefteriDegistiEventArgs> Degisti;

        public Not Ekle(string baslik, string icerik, string icerikRtf, string kategori)
        {
            var not = new Not(baslik, icerik, icerikRtf, kategori);
            notlar.Add(not);
            Degisti?.Invoke(this, new NotDefteriDegistiEventArgs(NotIslemi.Eklendi, not));
            return not;
        }

        /// <summary>Notu günceller. Not bulunamazsa KeyNotFoundException; değişiklik yoksa false döner.</summary>
        public bool Guncelle(Guid id, string baslik, string icerik, string icerikRtf, string kategori)
        {
            Not not = Bul(id) ?? throw new KeyNotFoundException("Güncellenecek not bulunamadı.");
            if (!not.Guncelle(baslik, icerik, icerikRtf, kategori))
                return false;

            Degisti?.Invoke(this, new NotDefteriDegistiEventArgs(NotIslemi.Guncellendi, not));
            return true;
        }

        public bool Sil(Guid id)
        {
            Not not = Bul(id);
            if (not == null || !notlar.Remove(not))
                return false;

            Degisti?.Invoke(this, new NotDefteriDegistiEventArgs(NotIslemi.Silindi, not));
            return true;
        }

        public Not Bul(Guid id) => notlar.FirstOrDefault(n => n.Id == id);

        /// <summary>
        /// Dosyadan okunan notlarla koleksiyonu baştan doldurur. Geçersiz notlar ve aynı Id'ye
        /// sahip tekrarlar atlanır. Atlanan not sayısını döndürür.
        /// </summary>
        public int Yukle(IEnumerable<Not> yuklenen)
        {
            notlar.Clear();
            int atlanan = 0;
            var gorulenIdler = new HashSet<Guid>();

            foreach (Not not in yuklenen ?? Enumerable.Empty<Not>())
            {
                if (not == null || !not.GecerliMi() || !gorulenIdler.Add(not.Id))
                {
                    atlanan++;
                    continue;
                }
                notlar.Add(not);
            }

            Degisti?.Invoke(this, new NotDefteriDegistiEventArgs(NotIslemi.Yuklendi, null));
            return atlanan;
        }

        /// <summary>
        /// Başka bir dosyadan okunan notları mevcut notlara ekler (içe aktarma). Zaten var olan
        /// (aynı Id) veya geçersiz notlar eklenmez. Eklenen not sayısını döndürür.
        /// </summary>
        public int Birlestir(IEnumerable<Not> eklenecek)
        {
            int eklenen = 0;
            foreach (Not not in eklenecek ?? Enumerable.Empty<Not>())
            {
                if (not == null || !not.GecerliMi() || Bul(not.Id) != null)
                    continue;
                notlar.Add(not);
                eklenen++;
            }

            if (eklenen > 0)
                Degisti?.Invoke(this, new NotDefteriDegistiEventArgs(NotIslemi.Yuklendi, null));
            return eklenen;
        }

        /// <summary>
        /// Aranan metne (başlık/içerik) ve kategoriye göre süzülmüş notlar; en son düzenlenen üstte.
        /// kategori null veya boşsa tüm kategoriler.
        /// </summary>
        public IReadOnlyList<Not> Filtrele(string aranan, string kategori)
        {
            return notlar
                .Where(n => n.Eslesir(aranan))
                .Where(n => string.IsNullOrEmpty(kategori) ||
                            string.Equals(n.Kategori, kategori, StringComparison.CurrentCultureIgnoreCase))
                .OrderByDescending(n => n.DuzenlemeTarihi)
                .ToList();
        }

        /// <summary>Kullanılan kategoriler (boş olmayan, alfabetik, tekrarsız).</summary>
        public IReadOnlyList<string> Kategoriler()
        {
            return notlar
                .Select(n => n.Kategori)
                .Where(k => !string.IsNullOrEmpty(k))
                .Distinct(StringComparer.CurrentCultureIgnoreCase)
                .OrderBy(k => k, StringComparer.CurrentCultureIgnoreCase)
                .ToList();
        }
    }
}
