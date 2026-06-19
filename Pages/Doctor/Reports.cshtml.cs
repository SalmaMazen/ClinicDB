using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace databaseProject.Pages.Doctor
{
    public class ReportsModel : PageModel
    {
        private readonly string _connectionString;

        public ReportsModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ClinicDB");
        }

        public class ReportItem
        {
            public int ReportID { get; set; }
            public string Date { get; set; }
        }

        public List<ReportItem> ReportsList { get; set; } = new List<ReportItem>();

        public IActionResult OnGet()
        {
            if (HttpContext.Session.GetInt32("DoctorID") == null) return RedirectToPage("/Index");
            int? doctorID = HttpContext.Session.GetInt32("DoctorID");

            string connectionString = _connectionString;
            SqlConnection connection = new SqlConnection(connectionString);

            try
            {
                connection.Open();

                string query = "SELECT ReportID, DateCreated FROM Reports";
                SqlCommand cmd = new SqlCommand(query, connection);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    ReportItem item = new ReportItem();
                    item.ReportID = (int)reader["ReportID"];

                    DateTime dt = Convert.ToDateTime(reader["DateCreated"]);
                    item.Date = dt.ToShortDateString();

                    ReportsList.Add(item);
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
