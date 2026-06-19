using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace databaseProject.Pages.Staff
{
    public class deletepatientModel : PageModel
    {
        private readonly string _connectionString;

        public deletepatientModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ClinicDB");
        }

        [BindProperty]
        public int PatientId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string ErrorMessage { get; set; }

        public IActionResult OnGet()
        {
            if (HttpContext.Session.GetInt32("StaffID") == null) return RedirectToPage("/Index");
            return Page();
        }

        public IActionResult OnPostLoad()
        {
            if (PatientId <= 0)
            {
                ErrorMessage = "Please enter a valid Patient ID.";
                return Page();
            }

            string connectionString = _connectionString;
            SqlConnection connection = new SqlConnection(connectionString);

            try
            {
                connection.Open();
                string query = "SELECT FirstName, LastName, Email FROM Patients WHERE PatientID = @id";

                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@id", PatientId);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    FullName = reader["FirstName"].ToString() + " " + reader["LastName"].ToString();
                    Email = reader["Email"].ToString();

                }
                else
                {
                    ErrorMessage = "Patient not found.";
                }

                connection.Close();
            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex.ToString());
                ErrorMessage = "Error loading patient.";
            }

            return Page();
        }

        public IActionResult OnPostDelete()
        {
            if (PatientId <= 0)
            {
                ErrorMessage = "Please load a valid Patient ID first.";
                return Page();
            }

            string connectionString = _connectionString;
            SqlConnection connection = new SqlConnection(connectionString);

            try
            {
                connection.Open();

                string query = "UPDATE Patients SET Username = NULL, PasswordHash = NULL WHERE PatientID = @id";

                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@id", PatientId);

                cmd.ExecuteNonQuery();
                connection.Close();
            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex.ToString());
                ErrorMessage = "Error deleting patient credentials.";
            }

            return Page();
        }
    }
}
