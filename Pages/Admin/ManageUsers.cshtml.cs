using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using databaseProject.Helpers;

namespace databaseProject.Pages
{
    public class ManageUsersModel : PageModel
    {
        private readonly string _connectionString;

        public ManageUsersModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ClinicDB");
        }

        [BindProperty]
        public string Role { get; set; } = "Doctor";

        [BindProperty]
        public int UserId { get; set; }

        [BindProperty]
        public string? FirstName { get; set; }

        [BindProperty]
        public string? LastName { get; set; }

        [BindProperty]
        public string? Email { get; set; }

        [BindProperty]
        public string? Username { get; set; }

        [BindProperty]
        public bool IsAdmin { get; set; }
        public string? ErrorMessage { get; set; }

        [BindProperty]
        public string? NewFirstName { get; set; }
        [BindProperty]
        public string? NewLastName { get; set; }
        [BindProperty]
        public string? NewHiringDate { get; set; }
        [BindProperty]
        public string? NewEmail { get; set; }
        [BindProperty]
        public string? NewUsername { get; set; }
        [BindProperty]
        public string? NewPassword { get; set; }
        [BindProperty]
        public string? NewSpeciality { get; set; }
        [BindProperty]
        public string? NewPhoneNumber { get; set; }
        [BindProperty]
        public string? NewAddress { get; set; }

        public IActionResult OnGet()
        {
            int? staffID = HttpContext.Session.GetInt32("StaffID");
            if (staffID == null) return RedirectToPage("/Index");
            return Page();
        }

        public IActionResult OnPostAdd()
        {
            int? staffID = HttpContext.Session.GetInt32("StaffID");
            if (staffID == null) return RedirectToPage("/Index");

            if (Role != "Doctor" && Role != "Staff")
            {
                ErrorMessage = "Role must be Doctor or Staff.";
                return Page();
            }

            if (string.IsNullOrWhiteSpace(NewFirstName) || string.IsNullOrWhiteSpace(NewLastName)
                || string.IsNullOrWhiteSpace(NewEmail) || string.IsNullOrWhiteSpace(NewUsername)
                || string.IsNullOrWhiteSpace(NewPassword))
            {
                ErrorMessage = "First name, last name, email, username and password are required.";
                return Page();
            }

            string connectionString = _connectionString;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string hashedPassword = PasswordHasher.Hash(NewPassword);

                    if (Role == "Doctor")
                    {
                        string query = @"INSERT INTO Doctors (FName, LName, HiringDate, Email, Speciality, Username, PasswordHash, Phone)
                                         VALUES (@fn,@ln,@date,@email,@spec,@user,@pass,@phone)";
                        using (var cmd = new SqlCommand(query, connection))
                        {
                            cmd.Parameters.AddWithValue("@fn", NewFirstName);
                            cmd.Parameters.AddWithValue("@ln", NewLastName);
                            cmd.Parameters.AddWithValue("@date", (object)NewHiringDate ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@email", NewEmail);
                            cmd.Parameters.AddWithValue("@spec", (object)NewSpeciality ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@user", NewUsername);
                            cmd.Parameters.AddWithValue("@pass", hashedPassword);
                            cmd.Parameters.AddWithValue("@phone", (object)NewPhoneNumber ?? DBNull.Value);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else 
                    {
                        string query = @"INSERT INTO ClinicStaff (FName, LName, HiringDate, Email, Username, PasswordHash, Phone, IsAdmin)
                     VALUES (@fn, @ln, @hdate, @email, @user, @pass, @phone, @isAdmin)";

                        using (var cmd = new SqlCommand(query, connection))
                        {
                            cmd.Parameters.AddWithValue("@fn", NewFirstName);
                            cmd.Parameters.AddWithValue("@ln", NewLastName);
                            cmd.Parameters.AddWithValue("@hdate", (object)NewHiringDate ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@email", NewEmail);
                            cmd.Parameters.AddWithValue("@user", NewUsername);
                            cmd.Parameters.AddWithValue("@pass", hashedPassword);
                            cmd.Parameters.AddWithValue("@phone", (object)NewPhoneNumber ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@isAdmin", 0);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
                catch (SqlException ex)
                {
                    Console.WriteLine(ex.ToString());
                    ErrorMessage = "Unable to create user. Please check inputs and try again.";
                    return Page();
                }
            }

            NewFirstName = NewLastName = NewHiringDate = NewEmail = NewUsername = NewPassword = NewPhoneNumber = NewSpeciality = null;

            return Page();
        }

        public IActionResult OnPostLoad()
        {
            int? staffID = HttpContext.Session.GetInt32("StaffID");
            if (staffID == null) return RedirectToPage("/Index");

            if (Role != "Doctor" && Role != "Staff")
            {
                ErrorMessage = "Role must be Doctor or Staff.";
                return Page();
            }

            if (UserId <= 0)
            {
                ErrorMessage = "Please enter a valid User ID.";
                return Page();
            }

            string connectionString = _connectionString;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    if (Role == "Doctor")
                    {
                        string query = "SELECT FName, LName, Email, Username FROM Doctors WHERE DoctorID=@id";
                        SqlCommand cmd = new SqlCommand(query, connection);
                        cmd.Parameters.AddWithValue("@id", UserId);
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (!reader.Read())
                        {
                            ErrorMessage = "Doctor not found.";
                            return Page();
                        }

                        FirstName = reader["FName"]?.ToString();
                        LastName = reader["LName"]?.ToString();
                        Email = reader["Email"]?.ToString();
                        Username = reader["Username"]?.ToString();
                        IsAdmin = false;
                    }
                    else
                    {
                        string query = "SELECT FName, LName, Email, Username, IsAdmin FROM ClinicStaff WHERE StaffID=@id";
                        SqlCommand cmd = new SqlCommand(query, connection);
                        cmd.Parameters.AddWithValue("@id", UserId);
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (!reader.Read())
                        {
                            ErrorMessage = "Staff member not found.";
                            return Page();
                        }

                        FirstName = reader["FName"]?.ToString();
                        LastName = reader["LName"]?.ToString();
                        Email = reader["Email"]?.ToString();
                        Username = reader["Username"]?.ToString();
                        IsAdmin = reader["IsAdmin"] != DBNull.Value && Convert.ToBoolean(reader["IsAdmin"]);
                    }
                }
                catch (SqlException ex)
                {
                    Console.WriteLine(ex.ToString());
                    ErrorMessage = "Unable to load user.";
                }
            }

            return Page();
        }

        public IActionResult OnPostUpdate()
        {
            int? staffID = HttpContext.Session.GetInt32("StaffID");
            if (staffID == null) return RedirectToPage("/Index");

            if (Role != "Doctor" && Role != "Staff")
            {
                ErrorMessage = "Role must be Doctor or Staff.";
                return Page();
            }

            if (UserId <= 0)
            {
                ErrorMessage = "Please enter a valid User ID.";
                return Page();
            }

            if (string.IsNullOrWhiteSpace(FirstName) || string.IsNullOrWhiteSpace(LastName)
                || string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Username))
            {
                ErrorMessage = "First name, last name, email and username are required.";
                return Page();
            }

            string connectionString = _connectionString;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    if (Role == "Doctor")
                    {
                        string query = "UPDATE Doctors SET FName=@fn, LName=@ln, Email=@em, Username=@un WHERE DoctorID=@id";
                        SqlCommand cmd = new SqlCommand(query, connection);
                        cmd.Parameters.AddWithValue("@fn", FirstName);
                        cmd.Parameters.AddWithValue("@ln", LastName);
                        cmd.Parameters.AddWithValue("@em", Email);
                        cmd.Parameters.AddWithValue("@un", Username);
                        cmd.Parameters.AddWithValue("@id", UserId);
                        int rows = cmd.ExecuteNonQuery();
                        if (rows == 0)
                        {
                            ErrorMessage = "Doctor not found.";
                            return Page();
                        }

                        if (!string.IsNullOrEmpty(NewPassword))
                        {
                            string hashedPassword = PasswordHasher.Hash(NewPassword);

                            string passQuery = "UPDATE Doctors SET PasswordHash=@pwd WHERE DoctorID=@id";
                            SqlCommand passCmd = new SqlCommand(passQuery, connection);
                            passCmd.Parameters.AddWithValue("@pwd", hashedPassword);
                            passCmd.Parameters.AddWithValue("@id", UserId);
                            passCmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        string query = "UPDATE ClinicStaff SET FName=@fn, LName=@ln, Email=@em, Username=@un, IsAdmin=@isAdmin WHERE StaffID=@id";
                        SqlCommand cmd = new SqlCommand(query, connection);
                        cmd.Parameters.AddWithValue("@fn", FirstName);
                        cmd.Parameters.AddWithValue("@ln", LastName);
                        cmd.Parameters.AddWithValue("@em", Email);
                        cmd.Parameters.AddWithValue("@un", Username);
                        cmd.Parameters.AddWithValue("@isAdmin", IsAdmin);
                        cmd.Parameters.AddWithValue("@id", UserId);
                        int rows = cmd.ExecuteNonQuery();
                        if (rows == 0)
                        {
                            ErrorMessage = "Staff member not found.";
                            return Page();
                        }

                        if (!string.IsNullOrEmpty(NewPassword))
                        {
                            string hashedPassword = PasswordHasher.Hash(NewPassword);

                            string passQuery = "UPDATE ClinicStaff SET PasswordHash=@pwd WHERE StaffID=@id";
                            SqlCommand passCmd = new SqlCommand(passQuery, connection);
                            passCmd.Parameters.AddWithValue("@pwd", hashedPassword);
                            passCmd.Parameters.AddWithValue("@id", UserId);
                            passCmd.ExecuteNonQuery();
                        }
                    }
                }
                catch (SqlException ex)
                {
                    Console.WriteLine(ex.ToString());
                    ErrorMessage = "Unable to update user. Please check inputs and try again.";
                }
            }

            NewPassword = null;

            return Page();
        }
        public IActionResult OnPostDelete()
        {
            int? staffID = HttpContext.Session.GetInt32("StaffID");
            if (staffID == null) return RedirectToPage("/Index");

            string connectionString = _connectionString;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "";

                    if (Role == "Doctor")
                    {
                        query = "UPDATE Doctors SET Username = NULL, PasswordHash = NULL WHERE DoctorID = @id";
                    }
                    else if (Role == "Staff")
                    {
                        query = "UPDATE ClinicStaff SET Username = NULL, PasswordHash = NULL WHERE StaffID = @id";
                    }

                    SqlCommand cmd = new SqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@id", UserId);

                    cmd.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    Console.WriteLine(ex.ToString());
                    ErrorMessage = "Error deleting user credentials.";
                }
            }
            return Page();
        }
    }
}