using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;
using SchoolExam.DtoLayer.StudentDto;
using SchoolExam.WebUI.Dtos.StudentDtos;
using System.Text;

namespace SchoolExam.WebUI.Pages
{
    public class UpdateStudentModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public UpdateStudentModel(
            IHttpClientFactory httpClientFactory)
        {
            _httpClient =
                httpClientFactory.CreateClient();
        }

        [BindProperty]
        public UpdateStudentDto UpdateStudentDto { get; set; }

        public string ErrorMessage { get; set; }

        // INPUTLARI DOLDURUR

        public async Task OnGetAsync(int id)
        {
            var response =
                await _httpClient.GetAsync($"https://localhost:7261/api/Student/{id}");

            if (response.IsSuccessStatusCode)
            {
                var jsonData =
                    await response.Content.ReadAsStringAsync();

                UpdateStudentDto =
                    JsonConvert.DeserializeObject<UpdateStudentDto>(jsonData);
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
                    UpdateStudentDto);

            StringContent stringContent =
                new StringContent(
                    jsonData,
                    Encoding.UTF8,
                    "application/json");

            var response =
                await _httpClient.PutAsync(
                    "https://localhost:7261/api/Student",
                    stringContent);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToPage("/Student");
            }

            ErrorMessage =
                await response.Content
                .ReadAsStringAsync();

            return Page();
        }
    }
}