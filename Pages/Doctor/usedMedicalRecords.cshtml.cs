using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace databaseProject.Pages.Doctor
{
    public class usedMedicalRecordsModel : PageModel
    {
        private readonly string _connectionString;

        public usedMedicalRecordsModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ClinicDB");
        }

        public int ReportID { get; set; }

        public class RecordItem
        {
            public int RecordID { get; set; }
            public string PatientName { get; set; }
        }

        public List<RecordItem> RecordsList { get; set; } = new List<RecordItem>();

        public IActionResult OnGet(int id)
        {
            if (HttpContext.Session.GetInt32("DoctorID") == null) return RedirectToPage("/Index");

            ReportID = id;

            string connectionString = _connectionString;
            SqlConnection connection = new SqlConnection(connectionString);

            try
            {
                connection.Open();

                string query = @"SELECT M.RecordID, P.FirstName, P.LastName
                                 FROM MedicalRecords M
                                 INNER JOIN Patients P ON M.PatientID = P.PatientID
                                 WHERE M.RecordID IN (
                                     SELECT RecordID
                                     FROM RecordUsedReport 
                                     WHERE ReportID = @rid)";

                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@rid", ReportID);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    RecordItem item = new RecordItem();
                    item.RecordID = (int)reader["RecordID"];
                    item.PatientName = reader["FirstName"].ToString() + " " + reader["LastName"].ToString();

                    RecordsList.Add(item);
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
