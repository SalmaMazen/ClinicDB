using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace databaseProject.Pages.Doctor
{
    public class ScheduleModel : PageModel
    {
        private readonly string _connectionString;

        public ScheduleModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ClinicDB");
        }

        public string ArrivalTime { get; set; }
        public string LeavingTime { get; set; }
        public string NumShifts { get; set; }

        public IActionResult OnGet()
        {
            int? doctorID = HttpContext.Session.GetInt32("DoctorID");
            if (doctorID == null) return RedirectToPage("/Index");

            string connectionString = _connectionString;
            SqlConnection connection = new SqlConnection(connectionString);

            try
            {
                connection.Open();
                string querySchedule = "SELECT AttendanceTime, DepartureTime, NumShifts FROM DoctorSchedules WHERE DoctorID = @did";
                SqlCommand cmd = new SqlCommand(querySchedule, connection);
                cmd.Parameters.AddWithValue("@did", doctorID);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    ArrivalTime = reader["AttendanceTime"].ToString();
                    LeavingTime = reader["DepartureTime"].ToString();
                    NumShifts = reader["NumShifts"].ToString();

                }
                reader.Close();
                connection.Close();
            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex.ToString());
            }

            return Page();
        }
    }
}
