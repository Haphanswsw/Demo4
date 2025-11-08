using FPolyLibraryWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace FPolyLibraryWeb.Pages.Book
{
    public class ODataResponse<T>
    {
        public List<T> Value { get; set; } = new List<T>();
    }
    public class IndexModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public List<BookDTO> Books { get; set; } = new List<BookDTO>();
        public bool IsAdmin { get; set; }
        public string? ErrorMessage { get; set; }

        public IndexModel(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            // Check if user is logged in
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToPage("/Login/Login");
            }

            // Check if user is admin (Role = 1 for admin)
            var role = HttpContext.Session.GetInt32("Role");
            IsAdmin = role == 0;

            try
            {
                var client = _httpClientFactory.CreateClient();
                var apiBaseUrl = _configuration["ApiSettings:BaseUrl"];

                var response = await client.GetAsync($"{apiBaseUrl}/odata/Books");

                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();

                    // OLD: Direct deserialization to List<BookDTO>
                    // Books = JsonSerializer.Deserialize<List<BookDTO>>(responseContent, new JsonSerializerOptions
                    // {
                    //     PropertyNameCaseInsensitive = true
                    // }) ?? new List<BookDTO>();

                    // FIXED: Deserialize OData response with "value" property
                    var odataResponse = JsonSerializer.Deserialize<ODataResponse<BookDTO>>(responseContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    Books = odataResponse?.Value ?? new List<BookDTO>();

                }
                else
                {
                    ErrorMessage = "Failed to load books";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"An error occurred: {ex.Message}";
            }

            return Page();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            // Check if user is logged in and is admin
            var userId = HttpContext.Session.GetInt32("UserId");
            var role = HttpContext.Session.GetInt32("Role");

            if (userId == null)
            {
                return RedirectToPage("/Login/Login");
            }

            if (role != 0)
            {
                return Forbid();
            }

            try
            {
                var client = _httpClientFactory.CreateClient();
                var apiBaseUrl = _configuration["ApiSettings:BaseUrl"];

                var response = await client.DeleteAsync($"{apiBaseUrl}/odata/Books({id})");

                if (!response.IsSuccessStatusCode)
                {
                    ErrorMessage = "Failed to delete book";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"An error occurred: {ex.Message}";
            }

            return RedirectToPage();
        }

        public IActionResult OnPostLogout()
        {
            HttpContext.Session.Clear();
            return RedirectToPage("/Login/Login");
        }
    }
}
