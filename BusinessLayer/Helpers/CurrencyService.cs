using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;
using System.Text.Json;

namespace BusinessLayer.Helpers
{
    public class CurrencyService
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public CurrencyService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        public async Task<decimal> GetUsdRateAsync()
        {
            var client = _httpClientFactory.CreateClient();
            // Örnek bir ücretsiz API (Senin için en hızlı test yolu)
            var response = await client.GetAsync("https://api.exchangerate-api.com/v4/latest/TRY");

            if (response.IsSuccessStatusCode)
            {
                var jsonData = await response.Content.ReadAsStringAsync();
                using var document = JsonDocument.Parse(jsonData);
                // TRY bazlı geldiği için USD kurunu ters orantıyla alıyoruz
                var rates = document.RootElement.GetProperty("rates");
                decimal usdRate = 1 / rates.GetProperty("USD").GetDecimal();
                return Math.Round(usdRate, 2);
            }
            return 0;
        }
    }
}
