using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using databaseProject.Helpers;


namespace databaseProject.Pages.Patients
{
    public class EditPatientProfileModel : PageModel
    {
        private readonly string _connectionString;

        public EditPatientProfileModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ClinicDB");
        }

        [BindProperty]
        public string Phone { get; set; }
        [BindProperty]
        public string Email { get; set; }
        [BindProperty]  
        public string Address { get; set; }
        [BindProperty]  
        public string Username { get; set; }
        [BindProperty]  
        public string NewPassword { get; set; }


        public IActionResult OnGet()
        {
            int? patientID = HttpContext.Session.GetInt32("PatientID");
            if (patientID == null) return RedirectToPage("/Index");

            string connectionString = _connectionString;
            SqlConnection connection = new SqlConnection(connectionString);
            
            connection.Open();
            string query = "SELECT PhoneNumber, Email, Address, Username FROM Patients WHERE PatientID = @id";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@id", patientID);

            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                Phone = reader["PhoneNumber"].ToString();
                Email = reader["Email"].ToString();
                Address = reader["Address"].ToString();
                Username = reader["Username"].ToString();
            }
            
            return Page();
        }

        public IActionResult OnPost()
        {
            int? patientID = HttpContext.Session.GetInt32("PatientID");
            if (patientID == null) return RedirectToPage("/Index");

            string connectionString = _connectionString;
            SqlConnection connection = new SqlConnection(connectionString);
            
            try
            {
                connection.Open();

                string query = @"UPDATE Patients 
                                    SET PhoneNumber = @phone, 
                                        Email = @email, 
                                        Address = @addr, 
                                        Username = @user 
                                    WHERE PatientID = @id";

                SqlCommand cmd = new SqlCommand(query, connection);
               
                cmd.Parameters.AddWithValue("@phone", Phone);
                cmd.Parameters.AddWithValue("@email", Email);
                cmd.Parameters.AddWithValue("@addr", Address);
                cmd.Parameters.AddWithValue("@user", Username);
                cmd.Parameters.AddWithValue("@id", patientID);
                cmd.ExecuteNonQuery();

                if (!string.IsNullOrEmpty(NewPassword))
                {
                    string hashedPassword = PasswordHasher.Hash(NewPassword);

                    string passQuery = "UPDATE Patients SET PasswordHash = @pwd WHERE PatientID = @id";
                    SqlCommand passCmd = new SqlCommand(passQuery, connection);
                    passCmd.Parameters.AddWithValue("@pwd", hashedPassword);
                    passCmd.Parameters.AddWithValue("@id", patientID);
                    passCmd.ExecuteNonQuery();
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
