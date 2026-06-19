using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace databaseProject.Pages.Staff
{
    public class reportdetailsModel : PageModel
    {
        private readonly string _connectionString;

        public reportdetailsModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ClinicDB");
        }

        public int ReportID { get; set; }
        public int StaffID { get; set; }
        public string? ReportType { get; set; }
        public string? DateCreated { get; set; }
        public string? Purpose { get; set; }
        public string? Description { get; set; }

        public IActionResult OnGet(int id)
        {
            int? staffID = HttpContext.Session.GetInt32("StaffID");
            if (staffID == null) return RedirectToPage("/Index");

            ReportID = id;
            string connectionString = _connectionString;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT ReportID, StID, RType, DateCreated, Purpose, Description FROM Reports WHERE ReportID = @id";
                    SqlCommand cmd = new SqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@id", id);

                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        StaffID = (int)reader["StID"];
                        ReportType = reader["RType"].ToString();
                        DateCreated = Convert.ToDateTime(reader["DateCreated"]).ToString("yyyy-MM-dd");
                        Purpose = reader["Purpose"].ToString();
                        Description = reader["Description"].ToString();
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
