using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace databaseProject.Pages.Staff
{
    public class AppointmentsModel : PageModel
    {
        private readonly string _connectionString;

        public AppointmentsModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ClinicDB");
        }

        public List<AppointmentInfo> AppointmentList { get; set; } = new List<AppointmentInfo>();

        public string? ErrorMessage { get; set; }

        public class AppointmentInfo
        {
            public int AppointmentID { get; set; }
            public string? Date { get; set; }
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
                    string query = "SELECT AppointmentID, ADate FROM Appointments";
                    SqlCommand cmd = new SqlCommand(query, connection);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        AppointmentList.Add(new AppointmentInfo
                        {
                            AppointmentID = (int)reader["AppointmentID"],
                            Date = Convert.ToDateTime(reader["ADate"]).ToString("yyyy-MM-dd")
                        });
                    }
                }
                catch (SqlException ex)
                {
                    Console.WriteLine(ex.ToString());
                }
            }

            return Page();
        }

        public IActionResult OnPost(int patientID, string AppointmentTime, string Appointmentdate, int DoctorID, int EquipmentID)
        {
            int? staffID = HttpContext.Session.GetInt32("StaffID");
            if (staffID == null) return RedirectToPage("/Index");

            string connectionString = _connectionString;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string checkQuery = "SELECT COUNT(*) FROM Appointments WHERE DID = @did AND ADate = @date AND ATime = @time";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, connection);
                    checkCmd.Parameters.AddWithValue("@did", DoctorID);
                    checkCmd.Parameters.AddWithValue("@date", Appointmentdate);
                    checkCmd.Parameters.AddWithValue("@time", AppointmentTime);

                    int conflictCount = (int)checkCmd.ExecuteScalar();

                    if (conflictCount > 0)
                    {
                        ErrorMessage = "This doctor is already booked for that date and time.";
                        OnGet(); 
                        return Page();
                    }

                    string insertQuery = @"INSERT INTO Appointments (PID, DID, RID, ADate, ATime, AStatus) 
                                   OUTPUT INSERTED.AppointmentID 
                                   VALUES (@pid, @did, (SELECT RecordID FROM MedicalRecords WHERE PatientID = @pid), @date, @time, 'Scheduled')";

                    SqlCommand cmd = new SqlCommand(insertQuery, connection);
                    cmd.Parameters.AddWithValue("@pid", patientID);
                    cmd.Parameters.AddWithValue("@did", DoctorID);
                    cmd.Parameters.AddWithValue("@date", Appointmentdate);
                    cmd.Parameters.AddWithValue("@time", AppointmentTime);

                    int newApptID = (int)cmd.ExecuteScalar(); 

                    if (EquipmentID > 0)
                    {
                        string equipQuery = "INSERT INTO Appointment_Equipment (EID, AID) VALUES (@eid, @aid)";
                        SqlCommand cmdEq = new SqlCommand(equipQuery, connection);
                        cmdEq.Parameters.AddWithValue("@eid", EquipmentID);
                        cmdEq.Parameters.AddWithValue("@aid", newApptID);
                        cmdEq.ExecuteNonQuery();
                    }
                }
                catch (SqlException ex)
                {
                    Console.WriteLine(ex.ToString());
                    ErrorMessage = "Database error: " + ex.Message;
                    OnGet();
                    return Page();
                }
            }
            return Page();
        }
    }
}
