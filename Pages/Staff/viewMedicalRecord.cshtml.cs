using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace databaseProject.Pages.Staff
{
    public class viewMedicalRecordModel : PageModel
    {
        private readonly string _connectionString;

        public viewMedicalRecordModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ClinicDB");
        }

        public int RecordID { get; set; }
        public int PatientID { get; set; }
        public string? PatientName { get; set; }
        public string? Diagnosis { get; set; }
        public string? DateCreated { get; set; }
        public int NumPrescriptions { get; set; }
        public int NumAppointments { get; set; }
        public string? Gender { get; set; }
        public string? BirthDate { get; set; }
        public List<AppointmentInfo> PatientAppointments { get; set; } = new List<AppointmentInfo>();

        public class AppointmentInfo
        {
            public int AppointmentID { get; set; }
            public string? Date { get; set; }
        }

        public IActionResult OnGet(int id)
        {
            int? staffID = HttpContext.Session.GetInt32("StaffID");
            if (staffID == null) return RedirectToPage("/Index");

            RecordID = id;
            string connectionString = _connectionString;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string queryRecord = "SELECT M.PatientID, P.FirstName, P.LastName, M.Diagnosis, M.DateCreated, M.NumberOfPrescriptions, M.NumberOfAppointments, P.Gender, P.BirthDate FROM MedicalRecords M JOIN Patients P ON M.PatientID = P.PatientID WHERE M.RecordID = @rid";
                    SqlCommand cmdRec = new SqlCommand(queryRecord, connection);
                    cmdRec.Parameters.AddWithValue("@rid", id);
                    SqlDataReader reader = cmdRec.ExecuteReader();
                    if (reader.Read())
                    {
                        PatientID = (int)reader["PatientID"];
                        PatientName = reader["FirstName"] + " " + reader["LastName"];
                        Diagnosis = reader["Diagnosis"].ToString();
                        DateCreated = Convert.ToDateTime(reader["DateCreated"]).ToString("yyyy-MM-dd");
                        NumPrescriptions = (int)reader["NumberOfPrescriptions"];
                        NumAppointments = (int)reader["NumberOfAppointments"];
                        Gender = reader["Gender"].ToString();
                        BirthDate = Convert.ToDateTime(reader["BirthDate"]).ToString("yyyy-MM-dd");
                    }

                    reader.Close();

                    if (PatientID > 0)
                    {
                        string queryAppts = "SELECT AppointmentID, ADate FROM Appointments WHERE PID = @pid";
                        SqlCommand cmdAppt = new SqlCommand(queryAppts, connection);
                        cmdAppt.Parameters.AddWithValue("@pid", PatientID);

                        SqlDataReader apptReader = cmdAppt.ExecuteReader();
                        while (apptReader.Read())
                        {
                            PatientAppointments.Add(new AppointmentInfo
                            {
                                AppointmentID = (int)apptReader["AppointmentID"],
                                Date = Convert.ToDateTime(apptReader["ADate"]).ToString("yyyy-MM-dd")
                            });
                        }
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
