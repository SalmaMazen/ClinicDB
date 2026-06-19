using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace databaseProject.Pages.Staff
{
    public class StaffHomeModel : PageModel
    {
        private readonly string _connectionString;

        public StaffHomeModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ClinicDB");
        }

        public string? StaffName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? HiringDate { get; set; }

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
                    string query = "SELECT FName, LName, Email, Phone, HiringDate FROM ClinicStaff WHERE StaffID = @id";
                    SqlCommand cmd = new SqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@id", staffID);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        StaffName = reader["FName"].ToString() + " " + reader["LName"].ToString();
                        Email = reader["Email"].ToString();
                        Phone = reader["Phone"].ToString();
                        HiringDate = Convert.ToDateTime(reader["HiringDate"]).ToString("yyyy-MM-dd");
                    }
                }
                catch (SqlException ex)
                {
                    Console.WriteLine(ex.ToString());
                }
            }
            return Page();
        }
    }
}
