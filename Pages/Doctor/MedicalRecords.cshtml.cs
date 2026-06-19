using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace databaseProject.Pages.Doctor
{
    public class MedicalRecordsModel : PageModel
    {
        private readonly string _connectionString;

        public MedicalRecordsModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ClinicDB");
        }

        public class RecordItem
        {
            public int RecordID { get; set; }
            public string PatientName { get; set; }
        }
        public List<RecordItem> RecordsList { get; set; } = new List<RecordItem>();

        [BindProperty]
        public int NewPatientID { get; set; }

        [BindProperty]
        public string NewDate { get; set; }

        [BindProperty]
        public string NewDiagnosis { get; set; }

        public IActionResult OnGet()
        {
            int? doctorID = HttpContext.Session.GetInt32("DoctorID");
            if (doctorID == null) return RedirectToPage("/Index");

            string connectionString = _connectionString;
            SqlConnection connection = new SqlConnection(connectionString);

            try
            {
                connection.Open();

                string query = @"SELECT RecordID, FirstName, LastName 
                                 FROM MedicalRecords 
                                 INNER JOIN Patients ON MedicalRecords.PatientID = Patients.PatientID";

                SqlCommand cmd = new SqlCommand(query, connection);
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

        public IActionResult OnPost()
        {
            if (HttpContext.Session.GetInt32("DoctorID") == null) return RedirectToPage("/Index");

            string connectionString = _connectionString;
            SqlConnection connection = new SqlConnection(connectionString);

            try
            {
                connection.Open();

                string query = @"INSERT INTO MedicalRecords 
                                 (PatientID, Diagnosis, DateCreated, NumberOfPrescriptions, NumberOfAppointments) 
                                 VALUES (@pid, @diag, @date, 0, 0)";

                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@pid", NewPatientID);
                cmd.Parameters.AddWithValue("@diag", NewDiagnosis);
                cmd.Parameters.AddWithValue("@date", NewDate);

                cmd.ExecuteNonQuery();
                connection.Close();

                return RedirectToPage();
            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex.ToString());
                return Page();
            }
        }
    }
}
