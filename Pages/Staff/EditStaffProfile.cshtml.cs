using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using databaseProject.Helpers;

namespace databaseProject.Pages.Staff
{
    public class EditStaffProfileModel : PageModel
    {
        private readonly string _connectionString;

        public EditStaffProfileModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ClinicDB");
        }

        [BindProperty]
        public string? Phone { get; set; }

        [BindProperty]
        public string? Email { get; set; }

        [BindProperty]
        public string? Username { get; set; }

        [BindProperty]
        public string? NewPassword { get; set; }

        public string? ErrorMessage { get; set; }

        public IActionResult OnGet()
        {
            int? staffID = HttpContext.Session.GetInt32("StaffID");
            if (staffID == null) return RedirectToPage("/Index");

            string connectionString = _connectionString;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT Phone, Email, Username FROM ClinicStaff WHERE StaffID = @id";
                    SqlCommand cmd = new SqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@id", staffID);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        Phone = reader["Phone"]?.ToString();
                        Email = reader["Email"]?.ToString();
                        Username = reader["Username"]?.ToString();
                    }
                }
                catch (SqlException ex)
                {
                    Console.WriteLine(ex.ToString());
                    ErrorMessage = "Unable to load profile information.";
                }
            }

            return Page();
        }

        public IActionResult OnPost()
        {
            int? staffID = HttpContext.Session.GetInt32("StaffID");
            if (staffID == null) return RedirectToPage("/Index");

            string connectionString = _connectionString;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string query = "UPDATE ClinicStaff SET Phone=@phone, Email=@email, Username=@user WHERE StaffID=@id";
                    SqlCommand cmd = new SqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@phone", Phone);
                    cmd.Parameters.AddWithValue("@email", Email);
                    cmd.Parameters.AddWithValue("@user", Username);
                    cmd.Parameters.AddWithValue("@id", staffID);
                    cmd.ExecuteNonQuery();

                    if (!string.IsNullOrEmpty(NewPassword))
                    {
                        string hashedPassword = PasswordHasher.Hash(NewPassword);

                        string passQuery = "UPDATE ClinicStaff SET PasswordHash=@pwd WHERE StaffID=@id";
                        SqlCommand passCmd = new SqlCommand(passQuery, connection);
                        passCmd.Parameters.AddWithValue("@pwd", hashedPassword);
                        passCmd.Parameters.AddWithValue("@id", staffID);
                        passCmd.ExecuteNonQuery();
                    }
                }
                catch (SqlException ex)
                {
                    Console.WriteLine(ex.ToString());
                    ErrorMessage = "Unable to update profile. Please try again.";
                    return Page();
                }
            }
            return Page();
        }
    }
}
