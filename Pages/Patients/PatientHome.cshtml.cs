using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace databaseProject.Pages.Patients
{
    public class PatientHomeModel : PageModel
    {
        private readonly string _connectionString;

        public PatientHomeModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ClinicDB");
        }

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public string BirthDate { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }

        public IActionResult OnGet()
        {

            int? patientID = HttpContext.Session.GetInt32("PatientID");
            if (patientID == null) return RedirectToPage("/Index");

            string connectionString = _connectionString;

            SqlConnection connection = new SqlConnection(connectionString);
        
            try
            {
                connection.Open();

                string query = "SELECT FirstName, LastName, Email, PhoneNumber, Address, Gender, BirthDate FROM Patients WHERE PatientID = @id";
                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@id", patientID); 

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    FirstName = reader["FirstName"].ToString();
                    LastName = reader["LastName"].ToString();
                    Email = reader["Email"].ToString();
                    PhoneNumber = reader["PhoneNumber"].ToString();
                    Address = reader["Address"].ToString();
                    Gender = reader["Gender"].ToString();
                    DateTime dbDate = Convert.ToDateTime(reader["BirthDate"]);
                    BirthDate = dbDate.ToShortDateString();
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
