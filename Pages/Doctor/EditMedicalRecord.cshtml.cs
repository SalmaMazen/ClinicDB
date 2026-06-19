using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;



namespace databaseProject.Pages.Doctor
{
    public class EditMedicalRecordModel : PageModel
    {
        private readonly string _connectionString;

        public EditMedicalRecordModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ClinicDB");
        }

        public int RecordID { get; set; }
        public int PatientID { get; set; }
        public string PatientName { get; set; }
        public string DateCreated { get; set; }
        public int NumPrescriptions { get; set; }
        public int NumAppointments { get; set; }
        public string Gender { get; set; }
        public string BirthDate { get; set; }

        [BindProperty]
        public string DiagnosisText { get; set; }

        public class AppointmentInfo
        {
            public int Id { get; set; }
            public string Date { get; set; }
        }
        public List<AppointmentInfo> AppointmentList { get; set; } = new List<AppointmentInfo>();

        public IActionResult OnGet(int id)
        {
            if (HttpContext.Session.GetInt32("DoctorID") == null) return RedirectToPage("/Index");

            RecordID = id;
            string connectionString = _connectionString;
            SqlConnection connection = new SqlConnection(connectionString);

            try
            {
                connection.Open();

                string queryRecord = @"SELECT R.PatientID, R.Diagnosis, R.DateCreated, 
                                              R.NumberOfPrescriptions, R.NumberOfAppointments, 
                                              P.FirstName, P.LastName, P.Gender, P.BirthDate
                                       FROM MedicalRecords R 
                                       INNER JOIN Patients P ON R.PatientID = P.PatientID 
                                       WHERE RecordID = @rid";

                SqlCommand cmd = new SqlCommand(queryRecord, connection);
                cmd.Parameters.AddWithValue("@rid", RecordID);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    PatientID = (int)reader["PatientID"];
                    DiagnosisText = reader["Diagnosis"].ToString();
                    PatientName = reader["FirstName"].ToString() + " " + reader["LastName"].ToString();

                    DateTime created = Convert.ToDateTime(reader["DateCreated"]);
                    DateCreated = created.ToShortDateString();

                    NumPrescriptions = (int)reader["NumberOfPrescriptions"];
                    NumAppointments = (int)reader["NumberOfAppointments"];
                    Gender = reader["Gender"].ToString();

                    DateTime dob = Convert.ToDateTime(reader["BirthDate"]);
                    BirthDate = dob.ToShortDateString();
                }
                reader.Close();

                string queryApts = "SELECT AppointmentID, ADate FROM Appointments WHERE PID = @pid";
                SqlCommand cmdApts = new SqlCommand(queryApts, connection);
                cmdApts.Parameters.AddWithValue("@pid", PatientID);

                SqlDataReader readerApts = cmdApts.ExecuteReader();

                while (readerApts.Read())
                {
                    AppointmentInfo info = new AppointmentInfo();
                    info.Id = (int)readerApts["AppointmentID"];
                    DateTime aptDate = Convert.ToDateTime(readerApts["ADate"]);
                    info.Date = aptDate.ToShortDateString();

                    AppointmentList.Add(info);
                }
                readerApts.Close();
                connection.Close();
            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex.ToString());
            }

            return Page();
        }

        public IActionResult OnPost(int id)
        {
            if (HttpContext.Session.GetInt32("DoctorID") == null) return RedirectToPage("/Index");

            string connectionString = _connectionString;
            SqlConnection connection = new SqlConnection(connectionString);

            try
            {
                connection.Open();

                string query = "UPDATE MedicalRecords SET Diagnosis = @newDiag WHERE RecordID = @rid";
                SqlCommand cmd = new SqlCommand(query, connection);

                cmd.Parameters.AddWithValue("@newDiag", DiagnosisText);
                cmd.Parameters.AddWithValue("@rid", id);

                cmd.ExecuteNonQuery();
                connection.Close();

                return RedirectToPage(new { id = id });
            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return Page();
        }
    }
}
