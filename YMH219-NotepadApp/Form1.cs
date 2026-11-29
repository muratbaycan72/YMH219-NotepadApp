namespace YMH219_NotepadApp
{
    // Kullanıcı etkileşimini yöneten ana form.
    public partial class Form1 : Form
    {
        private readonly NotDeposu _depo;
        private List<Not> _notlar = new();
        private Not? _aktifNot;          // Ekranda açık olan not (yeni notta null)
        private bool _degisiklikVar;     // Kutularda kaydedilmemiş değişiklik var mı?
        private bool _diskeYazilmadi;    // Son dosya yazma işlemi başarısız mı oldu?
        private bool _yukleniyor;        // Kod kontrolleri doldururken olayları yok sayar

        public Form1()
        {
            InitializeComponent();

            // %AppData%\YMH219-NotepadApp\notlar.json
            string yol = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "YMH219-NotepadApp",
                "notlar.json");

            _depo = new NotDeposu(yol);
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            try
            {
                _notlar = _depo.Yukle(out string? uyari);

                if (uyari != null)
                    MessageBox.Show(uyari, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // Okunamayan dosyanın üzerine yazmamak için uygulama kapatılır.
                HataGoster("Notlar yüklenemedi. Uygulama kapatılacak.", ex);
                Close();
                return;
            }

            ListeyiYenile(null);
            NotuGoster(null);
            DurumYaz($"{_notlar.Count} not yüklendi.");
        }

        private void lstNotlar_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_yukleniyor) return;

            Not? secilen = lstNotlar.SelectedItem as Not;
            if (secilen == _aktifNot) return;

            if (!DegisikliktenVazgecilsinMi())
            {
                Sec(_aktifNot);   // Eski seçime geri dön
                return;
            }

            NotuGoster(secilen);
        }

        private void MetinDegisti(object? sender, EventArgs e)
        {
            if (!_yukleniyor)
                _degisiklikVar = true;
        }

        private void btnYeni_Click(object? sender, EventArgs e)
        {
            if (!DegisikliktenVazgecilsinMi()) return;

            Sec(null);
            NotuGoster(null);
            txtBaslik.Focus();
            DurumYaz("Yeni not: başlık ve içeriği yazıp Kaydet'e basın.");
        }

        private void btnKaydet_Click(object? sender, EventArgs e)
        {
            string baslik = txtBaslik.Text.Trim();

            if (baslik.Length == 0)
            {
                MessageBox.Show("Başlık boş olamaz.", "Eksik bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtBaslik.Focus();
                return;
            }

            Not kayit;
            string mesaj;

            if (_aktifNot == null)
            {
                kayit = new Not { Baslik = baslik, Icerik = rtbIcerik.Text };
                _notlar.Add(kayit);
                mesaj = "Not eklendi.";
            }
            else
            {
                kayit = _aktifNot;
                kayit.Guncelle(baslik, rtbIcerik.Text);
                mesaj = "Not güncellendi.";
            }

            ListeyiYenile(kayit);
            NotuGoster(kayit);
            DosyayaKaydet(mesaj);
        }

        private void btnSil_Click(object? sender, EventArgs e)
        {
            if (_aktifNot == null) return;

            DialogResult cevap = MessageBox.Show(
                $"\"{_aktifNot.Baslik}\" silinsin mi?", "Silme onayı",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap != DialogResult.Yes) return;

            _notlar.Remove(_aktifNot);
            ListeyiYenile(null);
            NotuGoster(null);
            DosyayaKaydet("Not silindi.");
        }

        private void btnDisaAktar_Click(object? sender, EventArgs e)
        {
            if (_aktifNot == null) return;

            if (_degisiklikVar)
            {
                MessageBox.Show("Dışa aktarmadan önce değişiklikleri kaydedin.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using SaveFileDialog pencere = new()
            {
                Filter = "Metin dosyası (*.txt)|*.txt",
                DefaultExt = "txt",
                // Dosya adında kullanılamayan karakterler "_" yapılır.
                FileName = string.Join("_", _aktifNot.Baslik.Split(Path.GetInvalidFileNameChars()))
            };

            if (pencere.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                _depo.DisaAktar(_aktifNot, pencere.FileName);
                DurumYaz("Not dışa aktarıldı: " + pencere.FileName);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                HataGoster("Not dışa aktarılamadı.", ex);
            }
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (!DegisikliktenVazgecilsinMi())
            {
                e.Cancel = true;
                return;
            }

            if (_diskeYazilmadi && !DosyayaKaydet("Notlar kaydedildi."))
            {
                DialogResult cevap = MessageBox.Show(
                    "Notlar dosyaya yazılamadı. Yine de çıkılsın mı?", "Uyarı",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                e.Cancel = cevap != DialogResult.Yes;
            }
        }

        // ---------- Yardımcı metotlar ----------

        private bool DosyayaKaydet(string basariMesaji)
        {
            try
            {
                _depo.Kaydet(_notlar);
                _diskeYazilmadi = false;
                DurumYaz(basariMesaji);
                return true;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                _diskeYazilmadi = true;
                DurumYaz("Kaydetme başarısız.");
                HataGoster("Notlar dosyaya kaydedilemedi.", ex);
                return false;
            }
        }

        private void ListeyiYenile(Not? secilecek)
        {
            _yukleniyor = true;
            lstNotlar.BeginUpdate();
            lstNotlar.Items.Clear();
            lstNotlar.Items.AddRange(_notlar.ToArray());
            lstNotlar.EndUpdate();
            _yukleniyor = false;

            Sec(secilecek);
        }

        private void Sec(Not? kayit)
        {
            _yukleniyor = true;

            if (kayit == null)
                lstNotlar.ClearSelected();
            else
                lstNotlar.SelectedItem = kayit;

            _yukleniyor = false;
        }

        private void NotuGoster(Not? kayit)
        {
            _yukleniyor = true;
            _aktifNot = kayit;
            txtBaslik.Text = kayit?.Baslik ?? "";
            rtbIcerik.Text = kayit?.Icerik ?? "";
            lblTarih.Text = kayit == null
                ? "Yeni not"
                : $"Oluşturma: {kayit.OlusturmaTarihi:dd.MM.yyyy HH:mm}    " +
                  $"Düzenleme: {kayit.DuzenlemeTarihi:dd.MM.yyyy HH:mm}";
            btnSil.Enabled = kayit != null;
            btnDisaAktar.Enabled = kayit != null;
            _degisiklikVar = false;
            _yukleniyor = false;
        }

        private bool DegisikliktenVazgecilsinMi()
        {
            if (!_degisiklikVar) return true;

            return MessageBox.Show(
                "Kaydedilmemiş değişiklikler kaybolacak. Devam edilsin mi?", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes;
        }

        private void DurumYaz(string mesaj) => lblDurum.Text = mesaj;

        private void HataGoster(string mesaj, Exception ex)
        {
            MessageBox.Show($"{mesaj}\n\nAyrıntı: {ex.Message}", "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
