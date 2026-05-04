using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;
using SchoolExam.DtoLayer.LessonDto;
using System.Text;

namespace SchoolExam.WebUI.Pages
{
    public class LessonModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public LessonModel(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
        }

        public List<ResultLessonDto> Lessons { get; set; }

        [BindProperty]
        public CreateLessonDto CreateLessonDto { get; set; }

        public string ErrorMessage { get; set; }

        // LIST
        public async Task OnGetAsync()
        {
            await LoadLessons();
        }

        // ADD
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadLessons();
                return Page();
            }

            var jsonData =
                JsonConvert.SerializeObject(CreateLessonDto);

            StringContent stringContent =
                new StringContent(
                    jsonData,
                    Encoding.UTF8,
                    "application/json");

            var response =
                await _httpClient.PostAsync(
                    "https://localhost:7261/api/Lesson",
                    stringContent);

            // UGURLUDURSA
            if (response.IsSuccessStatusCode)
            {
                return RedirectToPage();
            }

            // ERROR
            ErrorMessage =
                await response.Content.ReadAsStringAsync();

            Console.WriteLine(ErrorMessage);

            // TABLE YENIDEN DOLSUN
            await LoadLessons();

            return Page();
        }

        // DELETE
        public async Task<IActionResult> OnGetDeleteAsync(string lessonCode)
        {
            await _httpClient.DeleteAsync(
                $"https://localhost:7261/api/Lesson/{lessonCode}");

            return RedirectToPage();
        }

        // LOAD LESSONS
        private async Task LoadLessons()
        {
            Lessons = new List<ResultLessonDto>();

            var response =
                await _httpClient.GetAsync(
                    "https://localhost:7261/api/Lesson");

            if (response.IsSuccessStatusCode)
            {
                var jsonData =
                    await response.Content.ReadAsStringAsync();

                Lessons =
                    JsonConvert.DeserializeObject<List<ResultLessonDto>>
                    (jsonData);
            }
        }
    }
}