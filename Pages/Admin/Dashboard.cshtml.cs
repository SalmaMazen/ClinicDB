using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace databaseProject.Pages
{
    public class DashboardModel : PageModel
    {
        private readonly string _connectionString;

        public DashboardModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ClinicDB");
        }

        public int TotalPatients { get; set; }
        public decimal TotalRevenue { get; set; }

        public List<DoctorAppointmentCount> AppointmentsPerDoctor { get; set; } = new();

        public string? ErrorMessage { get; set; }

        public class DoctorAppointmentCount
        {
            public int DoctorID { get; set; }
            public string DoctorName { get; set; } = "";
            public int Count { get; set; }
        }

        public IActionResult OnGet()
        {
            int? staffID = HttpContext.Session.GetInt32("StaffID");
            if (staffID == null) return RedirectToPage("/Index");

            string connectionString = _connectionString;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string countPatients = "SELECT COUNT(*) FROM Patients";
                    SqlCommand pCmd = new SqlCommand(countPatients, connection);
                    TotalPatients = Convert.ToInt32(pCmd.ExecuteScalar());

                    string sumBills = "SELECT ISNULL(SUM(CAST(PaymentAmount AS decimal(18,2))), 0) FROM Bills";
                    SqlCommand bCmd = new SqlCommand(sumBills, connection);
                    TotalRevenue = Convert.ToDecimal(bCmd.ExecuteScalar());

                    string perDoctorQuery = "SELECT D.DoctorID, D.FName, D.LName, COUNT(A.AppointmentID) AS ApptCount FROM Doctors D LEFT JOIN Appointments A ON A.DID = D.DoctorID GROUP BY D.DoctorID, D.FName, D.LName ORDER BY ApptCount DESC, D.DoctorID";

                    SqlCommand cmd = new SqlCommand(perDoctorQuery, connection);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        AppointmentsPerDoctor.Add(new DoctorAppointmentCount
                        {
                            DoctorID = Convert.ToInt32(reader["DoctorID"]),
                            DoctorName = "Dr. " + reader["FName"].ToString() + " " + reader["LName"].ToString(),
                            Count = Convert.ToInt32(reader["ApptCount"])
                        });
                    }
                }
                catch (SqlException ex)
                {
                    Console.WriteLine(ex.ToString());
                    ErrorMessage = "Unable to load dashboard data.";
                }
            }

            return Page();
        }
    }
}
