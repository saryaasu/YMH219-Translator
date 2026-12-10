using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace YMH219_Translator
{
    public record DilSecenegi(string Ad, string Kod);

    public record CeviriKaydi(
        DateTime Zaman,
        string KaynakDil,
        string HedefDil,
        string KaynakMetin,
        string CevrilenMetin);

    public class CeviriServisi
    {
        private static readonly HttpClient Http = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(15)
        };

        public static readonly IReadOnlyList<DilSecenegi> Diller = new List<DilSecenegi>
        {
            new("Türkçe", "tr"),
            new("İngilizce", "en"),
            new("Almanca", "de"),
            new("Fransızca", "fr"),
            new("İspanyolca", "es"),
            new("İtalyanca", "it"),
            new("Arapça", "ar"),
            new("Rusça", "ru"),
            new("Japonca", "ja")
        };

        public async Task<string> CevirAsync(
            string metin,
            string kaynakKod,
            string hedefKod,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(metin))
                throw new ArgumentException("Lütfen çevrilecek bir metin girin.");

            if (kaynakKod == hedefKod)
                throw new InvalidOperationException("Kaynak dil ile hedef dil aynı olamaz.");

            string url =
                $"https://api.mymemory.translated.net/get?q={Uri.EscapeDataString(metin.Trim())}&langpair={Uri.EscapeDataString(kaynakKod)}|{Uri.EscapeDataString(hedefKod)}";

            using HttpResponseMessage response = await Http.GetAsync(url, cancellationToken).ConfigureAwait(false);
            response.EnsureSuccessStatusCode();

            string json = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            using JsonDocument doc = JsonDocument.Parse(json);

            JsonElement root = doc.RootElement;
            if (root.TryGetProperty("responseData", out JsonElement data) &&
                data.TryGetProperty("translatedText", out JsonElement translated))
            {
                string sonuc = translated.GetString() ?? string.Empty;
                if (string.IsNullOrWhiteSpace(sonuc))
                    throw new InvalidOperationException("Servisten boş çeviri yanıtı döndü.");

                return sonuc;
            }

            throw new InvalidOperationException("Çeviri yanıtı beklenen JSON formatında değil.");
        }
    }
}