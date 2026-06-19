using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace databaseProject.Pages.Patients
{
    public class BillDetailsModel : PageModel
    {
        private readonly string _connectionString;

        public BillDetailsModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ClinicDB");
        }

        public string PatientName { get; set; }
        public string PaymentDate { get; set; }
        public string Amount { get; set; }
        public string PaymentMethod { get; set; }
        public int AppointmentID { get; set; }

        public IActionResult OnGet(int id)
        {
            if (HttpContext.Session.GetInt32("PatientID") == null) return RedirectToPage("/Index");

            string connectionString = _connectionString;

            SqlConnection connection = new SqlConnection(connectionString);

            try
            {
                connection.Open();

                string query = @"SELECT FirstName, LastName, PaymentDate, PaymentAmount, PaymentMethod, AID
                                    FROM Bills AS BL 
                                    INNER JOIN Patients AS Pa ON BL.PID = Pa.PatientID
                                    WHERE BillID = @bid";

                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@bid", id);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    PatientName = reader["FirstName"].ToString() + " " + reader["LastName"].ToString();

                    DateTime dt = Convert.ToDateTime(reader["PaymentDate"]);
                    PaymentDate = dt.ToShortDateString();
                    Amount = reader["PaymentAmount"].ToString();
                    PaymentMethod = reader["PaymentMethod"].ToString();
                    AppointmentID = (int)reader["AID"];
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

