using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace databaseProject.Pages.Patients
{
    public class MedicalrecordModel : PageModel
    {
        private readonly string _connectionString;

        public MedicalrecordModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ClinicDB");
        }

        public string PatientID { get; set; }
        public string Diagnosis { get; set; }
        public string DateCreated { get; set; }
        public int NumPrescriptions { get; set; }
        public int NumAppointments { get; set; }
        public string Gender { get; set; }
        public string BirthDate { get; set; }
        public string PatientName { get; set; } 

        public IActionResult OnGet()
        {
            int? patientID = HttpContext.Session.GetInt32("PatientID");
            if (patientID == null) return RedirectToPage("/Index");

            string connectionString = _connectionString;

            SqlConnection connection = new SqlConnection(connectionString);
            
            try
            {
                connection.Open();

                string query = @"SELECT FirstName, LastName, Diagnosis, P.PatientID, DateCreated, NumberOfPrescriptions, NumberOfAppointments, Gender, BirthDate
                                    FROM MedicalRecords AS M INNER JOIN Patients AS P ON M.PatientID = P.PatientID
                                    WHERE P.PatientID = @id";

                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@id", patientID);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    PatientID = reader["PatientID"].ToString();
                    Diagnosis = reader["Diagnosis"].ToString();
                    PatientName = reader["FirstName"].ToString() + " " + reader["LastName"].ToString();

                    DateTime created = Convert.ToDateTime(reader["DateCreated"]);
                    DateCreated = created.ToShortDateString();

                    DateTime dob = Convert.ToDateTime(reader["BirthDate"]);
                    BirthDate = dob.ToShortDateString();

                    NumPrescriptions = (int)reader["NumberOfPrescriptions"];
                    NumAppointments = (int)reader["NumberOfAppointments"];

                    Gender = reader["Gender"].ToString();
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
