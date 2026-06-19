using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace databaseProject.Pages.Doctor
{
    public class DoctorHomeModel : PageModel
    {
        private readonly string _connectionString;

        public DoctorHomeModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ClinicDB");
        }

        public string DoctorName { get; set; }
        public string Speciality { get; set; }
        public string Email { get; set; }
        public string Phone{ get; set; }

        public IActionResult OnGet()
        {
        int? doctorID = HttpContext.Session.GetInt32("DoctorID");
        if (doctorID == null) return RedirectToPage("/Index");

        string connectionString = _connectionString;

        SqlConnection connection = new SqlConnection(connectionString);
            try
            {
                connection.Open();
         
                string query = "SELECT Fname, Lname, Speciality, Email, Phone FROM Doctors WHERE DoctorID = @did";

                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@did", doctorID);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    DoctorName = reader["Fname"].ToString() + " " + reader["Lname"].ToString();

                    Speciality = reader["Speciality"].ToString();

                    Email = reader["Email"].ToString();
                    Phone = reader["Phone"].ToString();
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
