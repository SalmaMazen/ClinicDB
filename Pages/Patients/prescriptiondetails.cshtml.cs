using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;


namespace databaseProject.Pages.Patients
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

        public IActionResult OnGet(int id)
        {
            if (HttpContext.Session.GetInt32("PatientID") == null) return RedirectToPage("/Index");

            string connectionString = _connectionString;

            SqlConnection connection = new SqlConnection(connectionString);
            
            try
            {
                connection.Open();

                string query1 = @"SELECT Pa.PatientID, FirstName, LastName, MedicationName, Dosage, Instructions, DateIssued
                                    FROM Prescriptions AS P 
                                    INNER JOIN Patients AS Pa ON P.PatientID = Pa.PatientID 
                                    WHERE PrescriptionID = @pid";

                SqlCommand cmd1 = new SqlCommand(query1, connection);
                cmd1.Parameters.AddWithValue("@pid", id);

                SqlDataReader reader1 = cmd1.ExecuteReader();
                while (reader1.Read())
                {
                    PatientID = reader1["PatientID"].ToString();
                    PatientName = reader1["FirstName"].ToString() + " " + reader1["LastName"].ToString();
                    Medication = reader1["MedicationName"].ToString();
                    Dosage = reader1["Dosage"].ToString();
                    Instructions = reader1["Instructions"].ToString();

                    DateTime dt = Convert.ToDateTime(reader1["DateIssued"]);
                    Date = dt.ToShortDateString();
                }
                reader1.Close();

                string query2 = @"SELECT Fname, Lname 
                                    FROM Doctors 
                                    WHERE DoctorID = (SELECT DoctorID FROM Prescriptions WHERE PrescriptionID = @pid)";

                SqlCommand cmd2 = new SqlCommand(query2, connection);
                cmd2.Parameters.AddWithValue("@pid", id);

                SqlDataReader reader2 = cmd2.ExecuteReader();
                while (reader2.Read())
                    DoctorName = reader2["Fname"].ToString() + " " + reader2["Lname"].ToString();
              
                reader2.Close();
            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return Page();
        }
    }
}
