using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using databaseProject.Helpers;

namespace databaseProject.Pages
{
    public class SignupModel : PageModel
    {
        private readonly string _connectionString;

        public SignupModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ClinicDB");
        }

        [BindProperty]
        public string FirstName { get; set; }
        [BindProperty]
        public string LastName { get; set; }
        [BindProperty]
        public string BirthDate { get; set; }
        [BindProperty]
        public string Gender { get; set; }
        [BindProperty]
        public string Email { get; set; }
        [BindProperty]
        public string Username { get; set; }
        [BindProperty]
        public string Password { get; set; }
        [BindProperty]
        public string PhoneNumber { get; set; }
        [BindProperty]
        public string Address { get; set; }

        public IActionResult OnPost()
        {
            string connectionString = _connectionString;

            SqlConnection connection = new SqlConnection(connectionString);
            
            try
            {
                connection.Open();
                string hashedPassword = PasswordHasher.Hash(Password);
                string query = @"INSERT INTO Patients 
                                    (FirstName, LastName, BirthDate, Gender, Email, Username, PasswordHash, PhoneNumber, Address) 
                                    VALUES 
                                    (@fname, @lname, @dob, @gender, @email, @user, @pass, @phone, @addr)";

                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@fname", FirstName);
                cmd.Parameters.AddWithValue("@lname", LastName);
                cmd.Parameters.AddWithValue("@dob", BirthDate);
                cmd.Parameters.AddWithValue("@gender", Gender);
                cmd.Parameters.AddWithValue("@email", Email);
                cmd.Parameters.AddWithValue("@user", Username);
                cmd.Parameters.AddWithValue("@pass", hashedPassword);
                cmd.Parameters.AddWithValue("@phone", PhoneNumber);
                cmd.Parameters.AddWithValue("@addr", Address);

                cmd.ExecuteNonQuery();

                return RedirectToPage("/Index");
            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return Page();
        }
    }
}