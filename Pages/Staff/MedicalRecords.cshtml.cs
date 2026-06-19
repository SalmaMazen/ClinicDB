using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace databaseProject.Pages.Staff
{
    public class MedicalRecordsModel : PageModel
    {
        private readonly string _connectionString;

        public MedicalRecordsModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ClinicDB");
        }

        public List<RecordItem> RecordList { get; set; } = new List<RecordItem>();

        public class RecordItem
        {
            public int RecordID { get; set; }
            public string? PatientName { get; set; }
        }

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
                    string query = "SELECT M.RecordID, P.FirstName, P.LastName FROM MedicalRecords M JOIN Patients P ON M.PatientID = P.PatientID";
                    SqlCommand cmd = new SqlCommand(query, connection);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        RecordList.Add(new RecordItem
                        {
                            RecordID = (int)reader["RecordID"],
                            PatientName = reader["FirstName"] + " " + reader["LastName"]
                        });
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
