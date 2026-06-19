using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace databaseProject.Pages.Patients
{
    public class PrescriptionsModel : PageModel
    {
        private readonly string _connectionString;

        public PrescriptionsModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ClinicDB");
        }

        public class PrescriptionInfo
        {
            public string DateIssued { get; set; }
            public int Id { get; set; }
        }

        public List<PrescriptionInfo> PrescriptionList { get; set; } = new List<PrescriptionInfo>();

        public IActionResult OnGet()
        {
            int? patientID = HttpContext.Session.GetInt32("PatientID");
            if (patientID == null) return RedirectToPage("/Login");

            string connectionString = _connectionString;

            SqlConnection connection = new SqlConnection(connectionString);
            
            try
            {
                connection.Open();
                string query = "SELECT PrescriptionID, DateIssued FROM Prescriptions WHERE PatientID = @pid";

                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@pid", patientID);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    PrescriptionInfo info = new PrescriptionInfo();

                    DateTime dt = Convert.ToDateTime(reader["DateIssued"]);
                    info.DateIssued = dt.ToShortDateString();

                    info.Id = (int)reader["PrescriptionID"];

                    PrescriptionList.Add(info);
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
