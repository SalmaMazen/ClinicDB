using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace databaseProject.Pages.Doctor
{
    public class prescriptiondetailsModel : PageModel
    {
        private readonly string _connectionString;

        public prescriptiondetailsModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ClinicDB");
        }

        public string PatientID { get; set; }
        public string PatientName { get; set; }
        public string Date { get; set; }
        public string Medication { get; set; }
        public string Dosage { get; set; }
        public string Instructions { get; set; }
        public string DoctorName { get; set; }
        public string RecordID { get; set; }

        public IActionResult OnGet(int id)
        {
            if (HttpContext.Session.GetInt32("DoctorID") == null) return RedirectToPage("/Index");

            string connectionString = _connectionString;
            SqlConnection connection = new SqlConnection(connectionString);

            try
            {
                connection.Open();

                string query = @"SELECT 
                                    P.PatientID, P.FirstName, P.LastName, 
                                    PR.DateIssued, PR.MedicationName, PR.Dosage, PR.Instructions,
                                    D.Fname, D.Lname,
                                     M.RecordID
                                 FROM Prescriptions PR
                                 INNER JOIN MedicalRecords M ON PR.RecordID = M.RecordID
                                 INNER JOIN Patients P ON M.PatientID = P.PatientID
                                 Inner JOIN Doctors D ON PR.DoctorID = D.DoctorID
                                 WHERE PR.PrescriptionID = @pid";

                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@pid", id);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    PatientID = reader["PatientID"].ToString();
                    PatientName = reader["FirstName"].ToString() + " " + reader["LastName"].ToString();

                    DateTime dt = Convert.ToDateTime(reader["DateIssued"]);
                    Date = dt.ToShortDateString();

                    Medication = reader["MedicationName"].ToString();
                    Dosage = reader["Dosage"].ToString();
                    Instructions = reader["Instructions"].ToString();
                    DoctorName = reader["Fname"].ToString() + " " + reader["Lname"].ToString();
                    RecordID = reader["RecordID"].ToString();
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
