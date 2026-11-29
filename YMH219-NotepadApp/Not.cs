namespace YMH219_NotepadApp
{
    // Tek bir notu temsil eden sınıf.
    public class Not
    {
        private string _baslik = "";
        private string _icerik = "";

        // JSON'da değer null gelirse boş metne çevrilir.
        public string Baslik
        {
            get => _baslik;
            set => _baslik = value ?? "";
        }

        public string Icerik
        {
            get => _icerik;
            set => _icerik = value ?? "";
        }

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
        public DateTime DuzenlemeTarihi { get; set; } = DateTime.Now;

        // Düzenlemede oluşturma tarihi korunur, düzenleme tarihi yenilenir.
        public void Guncelle(string baslik, string icerik)
        {
            Baslik = baslik;
            Icerik = icerik;
            DuzenlemeTarihi = DateTime.Now;
        }

        // ListBox, nesneyi ekranda bu metinle gösterir.
        public override string ToString() => Baslik;
    }
}
