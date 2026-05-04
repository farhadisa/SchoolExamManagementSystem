using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;
using SchoolExam.WebUI.Dtos.ExamDtos;
using System.Text;

namespace SchoolExam.WebUI.Pages
{
    public class UpdateExamModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public UpdateExamModel(
            IHttpClientFactory httpClientFactory)
        {
            _httpClient =
                httpClientFactory.CreateClient();
        }

        [BindProperty]
        public UpdateExamDto UpdateExamDto { get; set; }

        public string ErrorMessage { get; set; }

        // GET
        public async Task OnGetAsync(
            string lessonCode,
            int studentId,
            DateTime examDate)
        {
            var response =
                await _httpClient.GetAsync(

                    $"https://localhost:7261/api/Exam/" +

                    $"GetExam?" +

                    $"lessonCode={lessonCode}" +

                    $"&studentId={studentId}" +

                    $"&examDate={examDate:yyyy-MM-dd}"

                );

            if (response.IsSuccessStatusCode)
            {
                var jsonData =
                    await response.Content
                    .ReadAsStringAsync();

                UpdateExamDto =
                    JsonConvert.DeserializeObject
                    <UpdateExamDto>(jsonData);
            }
        }

        // UPDATE
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var jsonData =
                JsonConvert.SerializeObject(
                    UpdateExamDto);

            StringContent stringContent =
                new StringContent(
                    jsonData,
                    Encoding.UTF8,
                    "application/json");

            var response =
                await _httpClient.PutAsync(
                    "https://localhost:7261/api/Exam",
                    stringContent);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToPage("/Exam");
            }

            ErrorMessage =
                await response.Content
                .ReadAsStringAsync();

            return Page();
        }
    }
}