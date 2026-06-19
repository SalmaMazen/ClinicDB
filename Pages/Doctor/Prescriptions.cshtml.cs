using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace databaseProject.Pages.Doctor
{
    public class PrescriptionsModel : PageModel
    {
        private readonly string _connectionString;

        public PrescriptionsModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ClinicDB");
        }

        public class PrescriptionItem
        {
            public int PrescriptionID { get; set; }
            public string DateIssued { get; set; }
        }

        public List<PrescriptionItem> PrescriptionList { get; set; } = new List<PrescriptionItem>();
        public string? ErrorMessage { get; set; }

        [BindProperty]
        public int RecordID { get; set; }

        [BindProperty]
        public string Medication { get; set; }

        [BindProperty]
        public string? Dosage { get; set; } 

        [BindProperty]
        public string? Instructions { get; set; } 

        [BindProperty]
        public DateTime DateIssued { get; set; }

        public IActionResult OnGet()
        {
            if (HttpContext.Session.GetInt32("DoctorID") == null) return RedirectToPage("/Index");

            string connectionString = _connectionString;
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "SELECT PrescriptionID, DateIssued FROM Prescriptions";
                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            PrescriptionItem item = new PrescriptionItem();
                            item.PrescriptionID = reader.GetInt32(reader.GetOrdinal("PrescriptionID"));

                            if (!reader.IsDBNull(reader.GetOrdinal("DateIssued")))
                            {
                                DateTime dt = reader.GetDateTime(reader.GetOrdinal("DateIssued"));
                                item.DateIssued = dt.ToShortDateString();
                            }

                            PrescriptionList.Add(item);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex.ToString());
            }

            return Page();
        }

        public IActionResult OnPost()
        {
            int? doctorID = HttpContext.Session.GetInt32("DoctorID");
            if (doctorID == null) return RedirectToPage("/Index");

            if (RecordID <= 0 || string.IsNullOrWhiteSpace(Medication) || DateIssued == default)
            {
                ErrorMessage = "Record ID, medication, and a valid date are required.";
                OnGet(); 
                return Page();
            }

            string connectionString = _connectionString;
            using (var conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string checkQuery = "SELECT COUNT(*) FROM MedicalRecords WHERE RecordID = @rid";
                    using (var checkCmd = new SqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@rid", RecordID);
                        int count = (int)checkCmd.ExecuteScalar();

                        if (count == 0)
                        {
                            ErrorMessage = "Medical Record ID not found. Please verify the ID.";
                            OnGet();
                            return Page();
                        }
                    }

                    string query = @"INSERT INTO Prescriptions 
                                     (DoctorID, RecordID, MedicationName, Dosage, Instructions, DateIssued, PatientID) 
                                     VALUES (@did, @rid, @med, @dose, @instr, @date, (SELECT PatientID FROM MedicalRecords where RecordID = @rid))";

                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@did", doctorID);
                        cmd.Parameters.AddWithValue("@rid", RecordID);
                        cmd.Parameters.AddWithValue("@med", Medication);
                        cmd.Parameters.AddWithValue("@dose", (object)Dosage ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@instr", (object)Instructions ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@date", DateIssued);

                        cmd.ExecuteNonQuery();
                    }

                    string updateQuery = "UPDATE MedicalRecords SET NumberOfPrescriptions = NumberOfPrescriptions + 1 WHERE RecordID = @rid";
                    using (var updateCmd = new SqlCommand(updateQuery, conn))
                    {
                        updateCmd.Parameters.AddWithValue("@rid", RecordID);
                        updateCmd.ExecuteNonQuery();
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