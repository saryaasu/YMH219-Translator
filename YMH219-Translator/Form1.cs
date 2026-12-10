using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace YMH219_Translator
{
    public partial class Form1 : Form
    {
        private readonly CeviriServisi _ceviriServisi = new CeviriServisi();
        private readonly List<CeviriKaydi> _gecmis = new List<CeviriKaydi>();

        private readonly ComboBox _cmbKaynakDil = new ComboBox();
        private readonly ComboBox _cmbHedefDil = new ComboBox();
        private readonly Button _btnDilDegistir = new Button();
        private readonly TextBox _txtKaynak = new TextBox();
        private readonly TextBox _txtSonuc = new TextBox();
        private readonly Button _btnCevir = new Button();
        private readonly Button _btnTemizle = new Button();
        private readonly Button _btnGecmisKaydet = new Button();
        private readonly ListBox _lstGecmis = new ListBox();
        private readonly Label _lblDurum = new Label();

        public Form1()
        {
            Text = "YMH219 - Çok Dilli Sözlük ve Çeviri Uygulaması";
            ClientSize = new Size(900, 560);
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(820, 500);

            ArayuzuOlustur();
            DilleriYukle();
            DurumGuncelle("Hazır. Kaynak ve hedef dili seçip çevrilecek metni girin.", Color.DarkSlateBlue);
        }

        private void ArayuzuOlustur()
        {
            var lblKaynakDil = new Label { Text = "Kaynak Dil:", Location = new Point(16, 16), Size = new Size(100, 22) };
            _cmbKaynakDil.SetBounds(16, 40, 180, 28);
            _cmbKaynakDil.DropDownStyle = ComboBoxStyle.DropDownList;

            _btnDilDegistir.Text = "⇄";
            _btnDilDegistir.SetBounds(204, 39, 42, 30);
            _btnDilDegistir.Click += BtnDilDegistir_Click;

            var lblHedefDil = new Label { Text = "Hedef Dil:", Location = new Point(254, 16), Size = new Size(100, 22) };
            _cmbHedefDil.SetBounds(254, 40, 180, 28);
            _cmbHedefDil.DropDownStyle = ComboBoxStyle.DropDownList;

            var lblKaynak = new Label { Text = "Çevrilecek Metin:", Location = new Point(16, 80), Size = new Size(200, 22) };
            _txtKaynak.SetBounds(16, 104, 520, 140);
            _txtKaynak.Multiline = true;
            _txtKaynak.ScrollBars = ScrollBars.Vertical;
            _txtKaynak.Font = new Font("Segoe UI", 10.5f);

            _btnCevir.Text = "Çevir";
            _btnCevir.SetBounds(16, 254, 140, 36);
            _btnCevir.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            _btnCevir.Click += BtnCevir_Click;

            _btnTemizle.Text = "Temizle";
            _btnTemizle.SetBounds(166, 254, 110, 36);
            _btnTemizle.Click += BtnTemizle_Click;

            var lblSonuc = new Label { Text = "Çeviri Sonucu:", Location = new Point(16, 302), Size = new Size(200, 22) };
            _txtSonuc.SetBounds(16, 326, 520, 140);
            _txtSonuc.Multiline = true;
            _txtSonuc.ReadOnly = true;
            _txtSonuc.ScrollBars = ScrollBars.Vertical;
            _txtSonuc.BackColor = Color.White;
            _txtSonuc.Font = new Font("Segoe UI", 10.5f);

            var lblGecmis = new Label { Text = "Çeviri Geçmişi:", Location = new Point(554, 16), Size = new Size(200, 22) };
            _lstGecmis.SetBounds(554, 40, 330, 382);
            _lstGecmis.SelectedIndexChanged += LstGecmis_SelectedIndexChanged;

            _btnGecmisKaydet.Text = "Geçmişi Kaydet (.txt)";
            _btnGecmisKaydet.SetBounds(554, 430, 330, 36);
            _btnGecmisKaydet.Click += BtnGecmisKaydet_Click;

            _lblDurum.SetBounds(16, 482, 868, 56);
            _lblDurum.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);

            Controls.AddRange(new Control[]
            {
                lblKaynakDil, _cmbKaynakDil, _btnDilDegistir, lblHedefDil, _cmbHedefDil,
                lblKaynak, _txtKaynak, _btnCevir, _btnTemizle, lblSonuc, _txtSonuc,
                lblGecmis, _lstGecmis, _btnGecmisKaydet, _lblDurum
            });
        }

        private void DilleriYukle()
        {
            _cmbKaynakDil.DataSource = new List<DilSecenegi>(CeviriServisi.Diller);
            _cmbKaynakDil.DisplayMember = nameof(DilSecenegi.Ad);
            _cmbKaynakDil.ValueMember = nameof(DilSecenegi.Kod);
            _cmbKaynakDil.SelectedIndex = 0; // Türkçe

            _cmbHedefDil.DataSource = new List<DilSecenegi>(CeviriServisi.Diller);
            _cmbHedefDil.DisplayMember = nameof(DilSecenegi.Ad);
            _cmbHedefDil.ValueMember = nameof(DilSecenegi.Kod);
            _cmbHedefDil.SelectedIndex = 1; // İngilizce
        }

        private void BtnDilDegistir_Click(object? sender, EventArgs e)
        {
            int kaynakIdx = _cmbKaynakDil.SelectedIndex;
            _cmbKaynakDil.SelectedIndex = _cmbHedefDil.SelectedIndex;
            _cmbHedefDil.SelectedIndex = kaynakIdx;
        }

        private async void BtnCevir_Click(object? sender, EventArgs e)
        {
            if (_cmbKaynakDil.SelectedItem is not DilSecenegi kaynak ||
                _cmbHedefDil.SelectedItem is not DilSecenegi hedef)
            {
                DurumGuncelle("Lütfen geçerli kaynak ve hedef dil seçin.", Color.Firebrick);
                return;
            }

            try
            {
                _btnCevir.Enabled = false;
                _txtSonuc.Clear();
                DurumGuncelle("Çeviri isteği gönderiliyor, lütfen bekleyin...", Color.DarkOrange);

                string ceviri = await _ceviriServisi.CevirAsync(_txtKaynak.Text, kaynak.Kod, hedef.Kod);
                _txtSonuc.Text = ceviri;

                var kayit = new CeviriKaydi(
                    DateTime.Now,
                    kaynak.Ad,
                    hedef.Ad,
                    _txtKaynak.Text.Trim(),
                    ceviri);

                _gecmis.Insert(0, kayit);
                _lstGecmis.Items.Insert(0, $"[{kayit.Zaman:HH:mm}] {kayit.KaynakDil} → {kayit.HedefDil}: {kayit.CevrilenMetin}");

                DurumGuncelle($"Çeviri tamamlandı ({kaynak.Ad} → {hedef.Ad}).", Color.DarkGreen);
            }
            catch (HttpRequestException)
            {
                DurumGuncelle("Ağ bağlantısı hatası: İnternet bağlantınızı veya çeviri servisini kontrol edin.", Color.Firebrick);
                MessageBox.Show(
                    "Çeviri servisine bağlanılamadı. İnternet bağlantınızı kontrol edip tekrar deneyin.",
                    "Bağlantı Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (TaskCanceledException)
            {
                DurumGuncelle("İstek zaman aşımına uğradı. Lütfen tekrar deneyin.", Color.Firebrick);
                MessageBox.Show(
                    "Çeviri isteği zaman aşımına uğradı.",
                    "Zaman Aşımı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                DurumGuncelle($"Uyarı: {ex.Message}", Color.Firebrick);
                MessageBox.Show(ex.Message, "Bilgilendirme", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                _btnCevir.Enabled = true;
            }
        }

        private void BtnTemizle_Click(object? sender, EventArgs e)
        {
            _txtKaynak.Clear();
            _txtSonuc.Clear();
            DurumGuncelle("Metin alanları temizlendi.", Color.DarkSlateBlue);
        }

        private void LstGecmis_SelectedIndexChanged(object? sender, EventArgs e)
        {
            int idx = _lstGecmis.SelectedIndex;
            if (idx < 0 || idx >= _gecmis.Count)
                return;

            CeviriKaydi secilen = _gecmis[idx];
            _txtKaynak.Text = secilen.KaynakMetin;
            _txtSonuc.Text = secilen.CevrilenMetin;
            DurumGuncelle($"{secilen.Zaman:dd.MM.yyyy HH:mm} tarihli kayıt yüklendi.", Color.DarkSlateBlue);
        }

        private void BtnGecmisKaydet_Click(object? sender, EventArgs e)
        {
            if (_gecmis.Count == 0)
            {
                MessageBox.Show("Kaydedilecek çeviri geçmişi bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Title = "Çeviri Geçmişini Kaydet",
                Filter = "Metin Dosyası (*.txt)|*.txt",
                FileName = "ceviri_gecmisi.txt"
            };

            if (sfd.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                var sb = new StringBuilder();
                foreach (var k in _gecmis)
                {
                    sb.AppendLine($"Tarih: {k.Zaman:yyyy-MM-dd HH:mm:ss}");
                    sb.AppendLine($"Yön: {k.KaynakDil} -> {k.HedefDil}");
                    sb.AppendLine($"Kaynak: {k.KaynakMetin}");
                    sb.AppendLine($"Çeviri: {k.CevrilenMetin}");
                    sb.AppendLine(new string('-', 40));
                }

                File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                DurumGuncelle($"Geçmiş '{Path.GetFileName(sfd.FileName)}' dosyasına kaydedildi.", Color.DarkGreen);
            }
            catch (Exception ex)
            {
                DurumGuncelle($"Kaydetme hatası: {ex.Message}", Color.Firebrick);
                MessageBox.Show(ex.Message, "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DurumGuncelle(string mesaj, Color renk)
        {
            _lblDurum.Text = $"Durum: {mesaj}";
            _lblDurum.ForeColor = renk;
        }
    }
}