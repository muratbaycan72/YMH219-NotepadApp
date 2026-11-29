using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace YMH219_NotepadApp
{
    // Dosya işlemlerinden sorumlu sınıf. Formdan bağımsızdır.
    public class NotDeposu
    {
        private static readonly JsonSerializerOptions Ayarlar = new()
        {
            WriteIndented = true,
            // Türkçe karakterler dosyada okunaklı kalır.
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
        };

        private readonly string _dosyaYolu;

        public NotDeposu(string dosyaYolu)
        {
            _dosyaYolu = dosyaYolu;
        }

        // Dosya yoksa boş liste döner. Dosya bozuksa yedekler ve uyarı verir.
        // Okuma veya yedekleme hatası çağırana iletilir.
        public List<Not> Yukle(out string? uyari)
        {
            uyari = null;

            if (!File.Exists(_dosyaYolu))
                return new List<Not>();

            string json = File.ReadAllText(_dosyaYolu, Encoding.UTF8);

            try
            {
                List<Not?>? okunan = JsonSerializer.Deserialize<List<Not?>>(json, Ayarlar);

                if (okunan == null || okunan.Contains(null))
                    throw new JsonException("Not listesi geçersiz.");

                return okunan.OfType<Not>().ToList();
            }
            catch (JsonException)
            {
                string yedek = $"{_dosyaYolu}.{DateTime.Now:yyyyMMdd_HHmmssfff}.bozuk";
                File.Copy(_dosyaYolu, yedek);
                uyari = "Not dosyası bozuk olduğu için okunamadı.\nYedeği: " + yedek;
                return new List<Not>();
            }
        }

        // Önce geçici dosyaya yazar, sonra asıl dosyanın yerine koyar.
        // Böylece yazma yarıda kalırsa eski dosya bozulmaz.
        public void Kaydet(List<Not> notlar)
        {
            string? klasor = Path.GetDirectoryName(_dosyaYolu);
            if (!string.IsNullOrEmpty(klasor))
                Directory.CreateDirectory(klasor);

            string geciciYol = _dosyaYolu + ".tmp";
            string json = JsonSerializer.Serialize(notlar, Ayarlar);

            File.WriteAllText(geciciYol, json, Encoding.UTF8);
            File.Move(geciciYol, _dosyaYolu, true);
        }

        // Tek bir notu düz metin dosyasına yazar.
        public void DisaAktar(Not kayit, string hedefYol)
        {
            using StreamWriter yazici = new(hedefYol, false, Encoding.UTF8);
            yazici.WriteLine(kayit.Baslik);
            yazici.WriteLine($"Oluşturma: {kayit.OlusturmaTarihi:dd.MM.yyyy HH:mm}");
            yazici.WriteLine($"Düzenleme: {kayit.DuzenlemeTarihi:dd.MM.yyyy HH:mm}");
            yazici.WriteLine();
            yazici.WriteLine(kayit.Icerik.ReplaceLineEndings());
        }
    }
}
