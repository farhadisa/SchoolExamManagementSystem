using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;
using SchoolExam.WebUI.Dtos.LessonDtos;
using System.Text;

namespace SchoolExam.WebUI.Pages
{
    public class UpdateLessonModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public UpdateLessonModel(
            IHttpClientFactory httpClientFactory)
        {
            _httpClient =
                httpClientFactory.CreateClient();
        }

        [BindProperty]
        public UpdateLessonDto UpdateLessonDto { get; set; }

        public string ErrorMessage { get; set; }

        // GET
        public async Task OnGetAsync(string lessonCode)
        {
            var response =
                await _httpClient.GetAsync(
                    $"https://localhost:7261/api/Lesson/GetLesson?lessonCode={lessonCode}");

            if (response.IsSuccessStatusCode)
            {
                var jsonData =
                    await response.Content.ReadAsStringAsync();

                UpdateLessonDto =
                    JsonConvert.DeserializeObject<UpdateLessonDto>(jsonData);
            }
        }

        // UPDATE
        public async Task<IActionResult> OnPostAsync()
        {
            var jsonData =
                JsonConvert.SerializeObject(UpdateLessonDto);

            StringContent stringContent =
                new StringContent(
                    jsonData,
                    Encoding.UTF8,
                    "application/json");

            var response =
                await _httpClient.PutAsync(
                    "https://localhost:7261/api/Lesson",
                    stringContent);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToPage("/Lesson");
            }

            ErrorMessage =
                await response.Content.ReadAsStringAsync();

            return Page();
        }
    }
}