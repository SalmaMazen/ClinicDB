using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using databaseProject.Helpers;

namespace databaseProject.Pages
{
    public class IndexModel : PageModel
    {
        private readonly string _connectionString;

        public IndexModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ClinicDB");
        }

        public string ErrorMessage { get; set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            string username = Request.Form["username"];
            string password = Request.Form["password"];
            string role = Request.Form["user"]; 



            string hashedPassword = PasswordHasher.Hash(password);

            string connectionString = _connectionString;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "";

                    if (role == "Patient")
                    {
                        query = "SELECT PatientID FROM Patients WHERE Username = @Username AND PasswordHash = @Pwd";
                    }
                    else if (role == "Doctor")
                    {
                        query = "SELECT DoctorID FROM Doctors WHERE Username = @Username AND PasswordHash = @Pwd";
                    }
                    else if (role == "Staff")
                    {
                        query = "SELECT StaffID, IsAdmin FROM ClinicStaff WHERE Username = @Username AND PasswordHash = @Pwd";
                    }
                    else
                    {
                        ErrorMessage = "Please select a user role.";
                        return Page();
                    }

                    SqlCommand cmd = new SqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@Pwd", hashedPassword); 

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.HasRows) 
                    {
                        reader.Read();

                        if (role == "Patient")
                        {
                            int pId = (int)reader["PatientID"];
                            HttpContext.Session.SetInt32("PatientID", pId);
                            return RedirectToPage("/Patients/PatientHome");
                        }
                        if (role == "Doctor")
                        {
                            int dId = (int)reader["DoctorID"];
                            HttpContext.Session.SetInt32("DoctorID", dId);
                            return RedirectToPage("/Doctor/DoctorHome");
                        }

                        bool isAdmin = (bool)reader["IsAdmin"];
                        int sId = (int)reader["StaffID"];
                        HttpContext.Session.SetInt32("StaffID", sId);

                        if (isAdmin)
                        {
                            return RedirectToPage("/Admin/AdminHome"); 
                        }
                        else
                        {
                            return RedirectToPage("/Staff/StaffHome"); 
                        }
                    }
                    else
                    {
                        ErrorMessage = "Invalid Email or Password.";
                        return Page();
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
}
