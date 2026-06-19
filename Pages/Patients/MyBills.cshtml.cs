using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace databaseProject.Pages.Patients
{
    public class MyBillsModel : PageModel
    {
        private readonly string _connectionString;

        public MyBillsModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ClinicDB");
        }

        public class BillInfo
        {
            public int Id { get; set; }
        }

        public List<BillInfo> BillList { get; set; } = new List<BillInfo>();

        public IActionResult OnGet()
        {

            int? patientID = HttpContext.Session.GetInt32("PatientID");
            if (patientID == null) return RedirectToPage("/Index");
            
            string connectionString = _connectionString;

            SqlConnection connection = new SqlConnection(connectionString);
            try
            {
                connection.Open();

                string query = "SELECT BillID FROM Bills WHERE PID = @pid";

                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@pid", patientID);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    BillInfo info = new BillInfo();
                    info.Id = (int)reader["BillID"];

                    BillList.Add(info);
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
