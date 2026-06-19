using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace databaseProject.Pages.Doctor
{
    public class AppointmentsModel : PageModel
    {
        private readonly string _connectionString;

        public AppointmentsModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ClinicDB");
        }

        public class AppointmentInfo
        {
            public int Id { get; set; }
            public string Date { get; set; }
        }

        public List<AppointmentInfo> AppointmentList { get; set; } = new List<AppointmentInfo>();

        public IActionResult OnGet()
        {
            int? doctorID = HttpContext.Session.GetInt32("DoctorID");
            if (doctorID == null) return RedirectToPage("/Index");

            string connectionString = _connectionString;

            SqlConnection connection = new SqlConnection(connectionString);
            try
            {
                connection.Open();

                string query = "SELECT AppointmentID, ADate FROM Appointments WHERE DID = @did";

                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@did", doctorID);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    AppointmentInfo info = new AppointmentInfo();
                    info.Id = (int)reader["AppointmentID"];

                    DateTime dt = Convert.ToDateTime(reader["ADate"]);
                    info.Date = dt.ToShortDateString();

                    AppointmentList.Add(info);
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex.ToString());
            }

            return Page();
        }
    }
}
