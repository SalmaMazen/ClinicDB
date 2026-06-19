using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace databaseProject.Pages.Staff
{
    public class aptdetailsModel : PageModel
    {
        private readonly string _connectionString;

        public aptdetailsModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ClinicDB");
        }

        public int PatientID { get; set; }
        public string? PatientName { get; set; }
        public string? Date { get; set; }
        public string? Time { get; set; }
        public string? Status { get; set; }
        public string? DoctorName { get; set; }
        public string? EquipmentName { get; set; }
        public int RecordID { get; set; }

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

                    string queryAppt = "SELECT A.PID, P.FirstName, P.LastName, A.ADate, A.ATime, A.AStatus, A.RID FROM Appointments A JOIN Patients P ON A.PID = P.PatientID WHERE A.AppointmentID = @id";
                    SqlCommand cmd = new SqlCommand(queryAppt, connection);
                    cmd.Parameters.AddWithValue("@id", id);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        PatientID = (int)reader["PID"];
                        PatientName = reader["FirstName"] + " " + reader["LastName"];
                        Date = Convert.ToDateTime(reader["ADate"]).ToString("yyyy-MM-dd");
                        Time = reader["ATime"].ToString();
                        Status = reader["AStatus"].ToString();
                        RecordID = (int)reader["RID"];
                    }
                    reader.Close();

                    string queryDoc = "SELECT FName, LName FROM Doctors WHERE DoctorID = (SELECT DID FROM Appointments WHERE AppointmentID = @id)";
                    SqlCommand cmdDoc = new SqlCommand(queryDoc, connection);
                    cmdDoc.Parameters.AddWithValue("@id", id);
                    SqlDataReader docReader = cmdDoc.ExecuteReader();
                    if (docReader.Read())
                    {
                        DoctorName = "Dr. " + docReader["FName"] + " " + docReader["LName"];
                    }
                    docReader.Close();

                    string queryEquip = "SELECT EName FROM Equipment WHERE EquipmentID = (SELECT EID FROM Appointment_Equipment WHERE AID = @id)";
                    SqlCommand cmdEq = new SqlCommand(queryEquip, connection);
                    cmdEq.Parameters.AddWithValue("@id", id);
                    var result = cmdEq.ExecuteScalar();
                    EquipmentName = result != null ? result.ToString() : "None";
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
