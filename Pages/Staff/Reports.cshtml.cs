using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using System.Linq;
using Microsoft.Extensions.Configuration;

namespace databaseProject.Pages.Staff
{
    public class ReportsModel : PageModel
    {
        private readonly string _connectionString;

        public ReportsModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ClinicDB");
        }

        public List<int> ReportIds { get; set; } = new List<int>();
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
                    string query = "SELECT ReportID FROM Reports";
                    SqlCommand cmd = new SqlCommand(query, connection);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        ReportIds.Add((int)reader["ReportID"]);
                    }
                }
                catch (SqlException ex)
                {
                    Console.WriteLine(ex.ToString());
                }
            }

            return Page();
        }

        public IActionResult OnPost(string ReportType, string dateCreated, string Purpose, string Description, string RecordIDs)
        {
            int? staffID = HttpContext.Session.GetInt32("StaffID");
            if (staffID == null) return RedirectToPage("/Index");

            if (string.IsNullOrWhiteSpace(ReportType) || string.IsNullOrWhiteSpace(dateCreated))
            {
                ErrorMessage = "Report type and date created are required.";
                OnGet();
                return Page();
            }

            var ids = new List<int>();
            if (!string.IsNullOrWhiteSpace(RecordIDs))
            {
                var parts = RecordIDs.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                foreach (var p in parts)
                {
                    if (int.TryParse(p.Trim(), out var n)) ids.Add(n);
                    else
                    {
                        ErrorMessage = "One or more Record IDs are not valid numbers.";
                        OnGet();
                        return Page();
                    }
                }
            }

            string connectionString = _connectionString;
            using (var conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    var insertReport = "INSERT INTO Reports (StID, RType, DateCreated, Purpose, Description) OUTPUT INSERTED.ReportID VALUES (@stid,@type,@date,@purp,@desc)";
                    var cmd = new SqlCommand(insertReport, conn);
                    cmd.Parameters.AddWithValue("@stid", staffID);
                    cmd.Parameters.AddWithValue("@type", ReportType);
                    cmd.Parameters.AddWithValue("@date", dateCreated);
                    cmd.Parameters.AddWithValue("@purp", Purpose);
                    cmd.Parameters.AddWithValue("@desc", Description);

                    var newIdObj = cmd.ExecuteScalar();
                    int newReportId = Convert.ToInt32(newIdObj);

                    foreach (var rid in ids)
                    {
                        var insertLink = new SqlCommand("INSERT INTO RecordUsedReport (ReportID, RecordID) VALUES (@rep,@rec)", conn);
                        insertLink.Parameters.AddWithValue("@rep", newReportId);
                        insertLink.Parameters.AddWithValue("@rec", rid);
                        insertLink.ExecuteNonQuery();
                    }
                }
                catch (SqlException ex)
                {
                    Console.WriteLine(ex.ToString());
                    ErrorMessage = "Unable to create report. Please verify inputs and try again.";
                    OnGet();
                    return Page();
                }
            }

            return Page();
        }
    }
}
