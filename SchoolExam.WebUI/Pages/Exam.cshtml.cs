using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;
using SchoolExam.WebUI.Dtos.ExamDtos;
using SchoolExam.WebUI.Dtos.StudentDtos;
using System.Text;

namespace SchoolExam.WebUI.Pages
{
    public class ExamModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public ExamModel(
            IHttpClientFactory httpClientFactory)
        {
            _httpClient =
                httpClientFactory.CreateClient();
        }

        // TABLE
        public List<ResultExamDto> Exams { get; set; }

        // DROPDOWN
        public List<ResultStudentDto> Students { get; set; }

        // FORM
        [BindProperty]
        public CreateExamDto CreateExamDto { get; set; }

        public string ErrorMessage { get; set; }

        // PAGE LOAD
        public async Task OnGetAsync()
        {
            await LoadExams();

            await LoadStudents();
        }

        // ADD
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadExams();

                await LoadStudents();

                return Page();
            }

            var jsonData =
                JsonConvert.SerializeObject(
                    CreateExamDto);

            StringContent stringContent =
                new StringContent(
                    jsonData,
                    Encoding.UTF8,
                    "application/json");

            var response =
                await _httpClient.PostAsync(
                    "https://localhost:7261/api/Exam",
                    stringContent);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToPage();
            }

            ErrorMessage =
                await response.Content.ReadAsStringAsync();

            await LoadExams();

            await LoadStudents();

            return Page();
        }

        // DELETE
        public async Task<IActionResult> OnGetDeleteAsync(
            string lessonCode,
            int studentId,
            DateTime examDate)
        {
            await _httpClient.DeleteAsync(

                $"https://localhost:7261/api/Exam?" +

                $"lessonCode={lessonCode}" +

                $"&studentId={studentId}" +

                $"&examDate={examDate:yyyy-MM-dd}"

            );

            return RedirectToPage();
        }

        // EXAM LIST
        private async Task LoadExams()
        {
            Exams = new List<ResultExamDto>();

            var response =
                await _httpClient.GetAsync(
                    "https://localhost:7261/api/Exam");

            if (response.IsSuccessStatusCode)
            {
                var jsonData =
                    await response.Content.ReadAsStringAsync();

                Exams =
                    JsonConvert.DeserializeObject
                    <List<ResultExamDto>>(jsonData);
            }
        }

        // STUDENT LIST
        private async Task LoadStudents()
        {
            Students =
                new List<ResultStudentDto>();

            var response =
                await _httpClient.GetAsync(
                    "https://localhost:7261/api/Student");

            if (response.IsSuccessStatusCode)
            {
                var jsonData =
                    await response.Content.ReadAsStringAsync();

                Students =
                    JsonConvert.DeserializeObject
                    <List<ResultStudentDto>>(jsonData);
            }
        }
    }
}