using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

public class TranslateRequest
{
    public string Text { get; set; }
    public string ToLanguage { get; set; }
}

public class AzureTranslateResponse
{
    public List<TranslationItem> Translations { get; set; }
}

public class TranslationItem
{
    public string Text { get; set; }
    public string To { get; set; }
}

namespace Translator.Controllers
{
    public class TranslatorController : Controller
    {
        private readonly TranslateService _translateService;

        public TranslatorController(TranslateService translateService)
        {
            _translateService = translateService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Translate([FromForm] TranslateRequest info)
        {
            if (!string.IsNullOrEmpty(info.Text) && !string.IsNullOrEmpty(info.ToLanguage))
            {
                string rawJson = await _translateService.TranslateText(info.Text, info.ToLanguage);

                try
                {
                    var azureResponse = JsonConvert.DeserializeObject<List<AzureTranslateResponse>>(rawJson);

                    var translatedText = azureResponse?[0]?.Translations?[0]?.Text;

                    ViewBag.Result = translatedText ?? "Не удалось извлечь перевод";
                }
                catch
                {
                    ViewBag.Result = "Ошибка при обработке ответа: " + rawJson;
                }
            }

            return View("Index");
        }
    }
}
