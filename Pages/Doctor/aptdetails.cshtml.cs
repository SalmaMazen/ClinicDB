using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace databaseProject.Pages.Doctor
{
    public class aptdetailsModel : PageModel
    {
        private readonly string _connectionString;

        public aptdetailsModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ClinicDB");
        }

        public string PatientID { get; set; }
        public string PatientName { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
        public string Status { get; set; }
        public string DoctorName { get; set; }
        public string EquipmentName { get; set; } = "None";
        public string RecordID { get; set; }

        public IActionResult OnGet(int id)
        {
            if (HttpContext.Session.GetInt32("DoctorID") == null) return RedirectToPage("/Index");

            string connectionString = _connectionString;

            SqlConnection connection = new SqlConnection(connectionString);
            
            try
            {
                connection.Open();

                string query1 = @"SELECT Patients.PatientID, FirstName, LastName, ADate, ATime, AStatus, RID 
                                    FROM Appointments 
                                    INNER JOIN Patients ON Appointments.PID = Patients.PatientID
                                    WHERE AppointmentID = @aid";

                SqlCommand cmd1 = new SqlCommand(query1, connection);
                cmd1.Parameters.AddWithValue("@aid", id);

                SqlDataReader reader1 = cmd1.ExecuteReader();
                while (reader1.Read())
                {
                    PatientID = reader1["PatientID"].ToString();
                    PatientName = reader1["FirstName"].ToString() + " " + reader1["LastName"].ToString();

                    DateTime dt = Convert.ToDateTime(reader1["ADate"]);
                    Date = dt.ToShortDateString();

                    Time = reader1["ATime"].ToString();
                    Status = reader1["AStatus"].ToString();
                    RecordID = reader1["RID"].ToString();
                    
                }
                reader1.Close();

                string query2 = @"SELECT Fname, Lname 
                                    FROM Doctors 
                                    WHERE DoctorID = (SELECT DID FROM Appointments WHERE AppointmentID = @aid)";

                SqlCommand cmd2 = new SqlCommand(query2, connection);
                cmd2.Parameters.AddWithValue("@aid", id);

                SqlDataReader reader2 = cmd2.ExecuteReader();
                while (reader2.Read())
                    DoctorName = reader2["Fname"].ToString() + " " + reader2["Lname"].ToString();
                
                reader2.Close();

                string query3 = @"SELECT EName 
                                    FROM Equipment 
                                    WHERE EquipmentID = (SELECT EID FROM Appointment_Equipment WHERE AID = @aid)";

                SqlCommand cmd3 = new SqlCommand(query3, connection);
                cmd3.Parameters.AddWithValue("@aid", id);

                object equipmentResult = cmd3.ExecuteScalar();
                if (equipmentResult != null)
                    EquipmentName = equipmentResult.ToString();
                
            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return Page();
        }

    }
    
}
