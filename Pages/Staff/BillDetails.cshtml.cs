using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace databaseProject.Pages.Staff
{
    public class BillDetailsModel : PageModel
    {
        private readonly string _connectionString;

        public BillDetailsModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ClinicDB");
        }

        public string? PatientName { get; set; }
        public string? Date { get; set; }
        public decimal Amount { get; set; }
        public string? PaymentMethod { get; set; }
        public int AppointmentID { get; set; }

        public IActionResult OnGet(int id)
        {
            int? staffID = HttpContext.Session.GetInt32("StaffID");
            if (staffID == null) return RedirectToPage("/Index");

            string connectionString = _connectionString;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT P.FirstName, P.LastName, B.PaymentDate, B.PaymentAmount, B.PaymentMethod, B.AID FROM Bills B JOIN Patients P ON B.PID = P.PatientID WHERE B.BillID = @id";
                    SqlCommand cmd = new SqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@id", id);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        PatientName = reader["FirstName"] + " " + reader["LastName"];
                        Date = Convert.ToDateTime(reader["PaymentDate"]).ToString("yyyy-MM-dd");
                        Amount = Convert.ToDecimal(reader["PaymentAmount"]);
                        PaymentMethod = reader["PaymentMethod"].ToString();
                        AppointmentID = (int)reader["AID"];
                    }
                }
                catch (SqlException ex)
                {
                    Console.WriteLine(ex.ToString());
                }
            }

            return Page();
        }        
        
    }
}
