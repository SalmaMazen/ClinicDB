using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace databaseProject.Pages.Staff
{
    public class usedMedicalRecordsModel : PageModel
    {
        private readonly string _connectionString;

        public usedMedicalRecordsModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ClinicDB");
        }

        public int ReportID { get; set; }
        public List<RecordItem> UsedRecords { get; set; } = new List<RecordItem>();

        public class RecordItem
        {
            public int RecordID { get; set; }
            public string? PatientName { get; set; }
        }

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
                    string query = "SELECT RUR.RecordID, P.FirstName, P.LastName FROM RecordUsedReport RUR JOIN MedicalRecords MR ON RUR.RecordID = MR.RecordID JOIN Patients P ON MR.PatientID = P.PatientID WHERE RUR.ReportID = @repid";
                    SqlCommand cmd = new SqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@repid", id);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        UsedRecords.Add(new RecordItem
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
