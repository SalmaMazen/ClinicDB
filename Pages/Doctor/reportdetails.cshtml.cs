using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace databaseProject.Pages.Doctor
{
    public class reportdetailsModel : PageModel
    {
        private readonly string _connectionString;

        public reportdetailsModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ClinicDB");
        }

        public int ReportID { get; set; }
        public int StaffID { get; set; }
        public string ReportType { get; set; }
        public string DateCreated { get; set; }
        public string Purpose { get; set; }
        public string Description { get; set; }

        public IActionResult OnGet(int id)
        {
            if (HttpContext.Session.GetInt32("DoctorID") == null) return RedirectToPage("/Index");

            string connectionString = _connectionString;
            SqlConnection connection = new SqlConnection(connectionString);

            try
            {
                connection.Open();

                string query = @"SELECT ReportID, StID, RType, DateCreated, Purpose, Description 
                                 FROM Reports
                                 WHERE ReportID = @rid";

                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@rid", id);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    ReportID = (int)reader["ReportID"];
                    StaffID = (int)reader["StID"]; 
                    ReportType = reader["RType"].ToString();

                    DateTime dt = Convert.ToDateTime(reader["DateCreated"]);
                    DateCreated = dt.ToShortDateString();

                    Purpose = reader["Purpose"].ToString();
                    Description = reader["Description"].ToString();
                }

                reader.Close();
                connection.Close();
            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex.ToString());
            }

            return Page();
        }
    }
}
