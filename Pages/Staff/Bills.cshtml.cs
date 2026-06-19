using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace databaseProject.Pages.Staff
{
    public class BillsModel : PageModel
    {
        private readonly string _connectionString;

        public BillsModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ClinicDB");
        }

        public List<int> BillIds { get; set; } = new List<int>();

        public string? ErrorMessage { get; set; }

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
                    string query = "SELECT BillID FROM Bills";
                    SqlCommand cmd = new SqlCommand(query, connection);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        BillIds.Add((int)reader["BillID"]);
                    }
                }
                catch (SqlException ex)
                {
                    Console.WriteLine(ex.ToString());
                }
            }

            return Page();
        }

        public IActionResult OnPost(int patientID, int AppointmentID, string Paymentdate, decimal PaymentAmount, string PaymentMethod)
        {
            int? staffID = HttpContext.Session.GetInt32("StaffID");
            if (staffID == null) return RedirectToPage("/Index");

            if (patientID <= 0 || AppointmentID <= 0)
            {
                ErrorMessage = "Please enter valid Patient ID and Appointment ID.";
                OnGet();
                return Page();
            }

            if (string.IsNullOrWhiteSpace(Paymentdate) || string.IsNullOrWhiteSpace(PaymentMethod) || PaymentAmount <= 0)
            {
                ErrorMessage = "Please enter a valid payment date, method, and amount.";
                OnGet();
                return Page();
            }

            string connectionString = _connectionString;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string patientExistsQuery = "SELECT PatientID FROM Patients WHERE PatientID=@pid";
                    SqlCommand pCmd = new SqlCommand(patientExistsQuery, connection);
                    pCmd.Parameters.AddWithValue("@pid", patientID);
                    SqlDataReader pReader = pCmd.ExecuteReader();
                    if (!pReader.Read())
                    {
                        pReader.Close();
                        ErrorMessage = "Patient ID does not exist.";
                        OnGet();
                        return Page();
                    }

                    pReader.Close();

                    string apptExistsQuery = "SELECT AppointmentID FROM Appointments WHERE AppointmentID=@aid";
                    SqlCommand aCmd = new SqlCommand(apptExistsQuery, connection);
                    aCmd.Parameters.AddWithValue("@aid", AppointmentID);
                    SqlDataReader aReader = aCmd.ExecuteReader();
                    if (!aReader.Read())
                    {
                        aReader.Close();
                        ErrorMessage = "Appointment ID does not exist.";
                        OnGet();
                        return Page();
                    }

                    aReader.Close();

                    string query = @"INSERT INTO Bills (PaymentMethod, PaymentDate, PaymentAmount, PID, StID, AID)
                                 VALUES (@method, @date, @amount, @pid, @stid, @aid)";

                    SqlCommand cmd = new SqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@method", PaymentMethod);
                    cmd.Parameters.AddWithValue("@date", Paymentdate);
                    cmd.Parameters.AddWithValue("@amount", PaymentAmount);
                    cmd.Parameters.AddWithValue("@pid", patientID);
                    cmd.Parameters.AddWithValue("@stid", staffID);
                    cmd.Parameters.AddWithValue("@aid", AppointmentID);

                    cmd.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    Console.WriteLine(ex.ToString());
                    ErrorMessage = "Unable to create bill. Please verify the IDs and try again.";
                    OnGet();
                    return Page();
                }
            }

            return Page();
        }
    }
}
