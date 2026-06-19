using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace databaseProject.Pages.Admin
{
    public class ScheduleModel : PageModel
    {
        private readonly string _connectionString;

        public ScheduleModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ClinicDB");
        }

        public string? ArrivalTime { get; set; }
        public string? LeavingTime { get; set; }
        public string? NumShifts { get; set; }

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
                    string query = "SELECT AttendanceTime, DepartureTime, NumShifts FROM StaffSchedules WHERE StaffID = @id";
                    SqlCommand cmd = new SqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@id", staffID);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        ArrivalTime = DateTime.Parse(reader["AttendanceTime"].ToString()!).ToString("hh:mm tt");
                        LeavingTime = DateTime.Parse(reader["DepartureTime"].ToString()!).ToString("hh:mm tt");
                        NumShifts = reader["NumShifts"].ToString();
                    }
                }
                catch (SqlException ex)
                {
                    Console.WriteLine(ex.ToString());
                    ArrivalTime = null;
                    LeavingTime = null;
                    NumShifts = null;
                }
            }

            return Page();
        }
    }
}
