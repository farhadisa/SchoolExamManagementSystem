using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;
using SchoolExam.DtoLayer.StudentDto;
using System.Text;
using System.Text.Json.Serialization;

namespace SchoolExam.WebUI.Pages
{
    public class StudentModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public StudentModel(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
        }

        // TABLE ÜÇÜN
        public List<ResultStudentDto> Students { get; set; }

        // FORM ÜÇÜN
        [BindProperty]
        public CreateStudentDto CreateStudentDto { get; set; }

        // LIST
        public async Task OnGetAsync()
        {
            var response = await _httpClient.GetAsync("https://localhost:7261/api/Student");

            if (response.IsSuccessStatusCode)
            {
                var jsonData = await response.Content.ReadAsStringAsync();

                Students = JsonConvert.DeserializeObject<List<ResultStudentDto>>(jsonData);
            }
        }

        // ADD
        public async Task<IActionResult> OnPostAsync()
        {
            var jsonData = JsonConvert.SerializeObject(CreateStudentDto);

            StringContent stringContent =
                new StringContent(
                    jsonData,
                    Encoding.UTF8,
                    "application/json");

            var response = await _httpClient.PostAsync("https://localhost:7261/api/Student", stringContent);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToPage();
            }

            // ERROR 
            var errorMessage =
                await response.Content.ReadAsStringAsync();

            Console.WriteLine(errorMessage);

            // TABLE boş gəlməsin
            Students = new List<ResultStudentDto>();

            var studentResponse = await _httpClient.GetAsync("https://localhost:7261/api/Student");

            if (studentResponse.IsSuccessStatusCode)
            {
                var studentJsonData = await studentResponse.Content.ReadAsStringAsync();

                Students = JsonConvert.DeserializeObject<List<ResultStudentDto>>(studentJsonData);
            }

            return Page();
        }

        // DELETE
        public async Task<IActionResult> OnGetDeleteAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"https://localhost:7261/api/Student/{id}");

            if (response.IsSuccessStatusCode)
            {
                return RedirectToPage();
            }

            var errorMessage = await response.Content.ReadAsStringAsync();

            Console.WriteLine(errorMessage);

            return Page();
        }
    }
}