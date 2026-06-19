using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace databaseProject.Pages.Patients
{
    public class MyappointmentsModel : PageModel
    {
        private readonly string _connectionString;

        public MyappointmentsModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ClinicDB");
        }

        public class AppointmentInfo
        {
            public string Date { get; set; }
            public int Id { get; set; }
        }
        public List<AppointmentInfo> AppointmentList { get; set; } = new List<AppointmentInfo>();

        public IActionResult OnGet()
        {
            int? patientID = HttpContext.Session.GetInt32("PatientID");
            if (patientID == null) return RedirectToPage("/Index");

            string connectionString = _connectionString;

            SqlConnection connection = new SqlConnection(connectionString);
            
            try
            {
                connection.Open();
                string query = "SELECT ADate, AppointmentID FROM Appointments WHERE PID = @pid";

                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@pid", patientID);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    AppointmentInfo info = new AppointmentInfo();

                    DateTime dt = Convert.ToDateTime(reader["ADate"]);
                    info.Date = dt.ToShortDateString(); 

                    info.Id = (int)reader["AppointmentID"];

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
