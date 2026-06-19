using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using databaseProject.Helpers;

namespace databaseProject.Pages.Doctor
{
    public class EditDrProfileModel : PageModel
    {
        private readonly string _connectionString;

        public EditDrProfileModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ClinicDB");
        }

        [BindProperty]
        public string PhoneNumber { get; set; }

        [BindProperty]
        public string Email { get; set; }

        [BindProperty]
        public string Username { get; set; }

        [BindProperty]
        public string NewPassword { get; set; }

        public IActionResult OnGet()
        {
            int? doctorID = HttpContext.Session.GetInt32("DoctorID");
            if (doctorID == null) return RedirectToPage("/Index");

            string connectionString = _connectionString;

            SqlConnection connection = new SqlConnection(connectionString);

            try
            {
                connection.Open();
                string query = "SELECT Phone, Email, Username FROM Doctors WHERE DoctorID = @did";

                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@did", doctorID);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    PhoneNumber = reader["Phone"].ToString();
                    Email = reader["Email"].ToString();
                    Username = reader["Username"].ToString();
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return Page();
        }
        
        public IActionResult OnPost()
        {
            int? doctorID = HttpContext.Session.GetInt32("DoctorID");
            if (doctorID == null) return RedirectToPage("/Index");

            string connectionString = _connectionString;

            SqlConnection connection = new SqlConnection(connectionString);
            try
            {
            connection.Open();

                string query = @"UPDATE Doctors 
                                SET Phone = @phone, 
                                    Email = @email, 
                                    Username = @user 
                                WHERE DoctorID = @did";

                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@phone", PhoneNumber);
                cmd.Parameters.AddWithValue("@email", Email);
                cmd.Parameters.AddWithValue("@user", Username);
                cmd.Parameters.AddWithValue("@did", doctorID);

                cmd.ExecuteNonQuery();

                if (!string.IsNullOrEmpty(NewPassword))
                {
                    string hashedPassword = PasswordHasher.Hash(NewPassword);

                    string passQuery = "UPDATE Doctors SET PasswordHash = @pwd WHERE DoctorID = @did";
                    SqlCommand passCmd = new SqlCommand(passQuery, connection);
                    passCmd.Parameters.AddWithValue("@pwd", hashedPassword);
                    passCmd.Parameters.AddWithValue("@did", doctorID);
                    passCmd.ExecuteNonQuery();
                }

                return RedirectToPage("/Doctor/DoctorHome");
            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex.ToString());
                return Page();
            }
        }
    }
}
