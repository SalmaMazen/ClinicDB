using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace databaseProject.Pages.Doctor
{
    public class EquipmentModel : PageModel
    {
        private readonly string _connectionString;

        public EquipmentModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ClinicDB");
        }

        public class EquipmentItem
        {
            public int EquipmentID { get; set; }
            public string Description { get; set; } 
            public string Status { get; set; }
        }

        public List<EquipmentItem> EquipmentList { get; set; } = new List<EquipmentItem>();

        [BindProperty]
        public int SelectedEquipmentId { get; set; }

        [BindProperty]
        public string NewStatus { get; set; }

        public IActionResult OnGet()
        {
            int? doctorID = HttpContext.Session.GetInt32("DoctorID");
            if (doctorID == null) return RedirectToPage("/Index");

            string connectionString = _connectionString;
            SqlConnection connection = new SqlConnection(connectionString);

            try
            {
                connection.Open();

                string query = @"SELECT EName, EquipmentID, Estatus
                                 FROM Equipment
                                 WHERE EquipmentID IN (SELECT EID
                                                       FROM Doctor_Equipment
                                                       WHERE DID = @did)";
                
                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@did", doctorID);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    EquipmentItem item = new EquipmentItem();
                    item.EquipmentID = (int)reader["EquipmentID"];
                    item.Description = reader["EName"].ToString();
                    item.Status = reader["Estatus"].ToString();

                    EquipmentList.Add(item);
                }

                reader.Close();
                connection.Close();
            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex.ToString());
            }

            return Page();
        }

        public IActionResult OnPost()
        {
            if (HttpContext.Session.GetInt32("DoctorID") == null) return RedirectToPage("/Index");

            string connectionString = _connectionString;
            SqlConnection connection = new SqlConnection(connectionString);

            try
            {
                connection.Open();

                string query = "UPDATE Equipment SET Estatus = @status WHERE EquipmentID = @id";
                SqlCommand cmd = new SqlCommand(query, connection);

                cmd.Parameters.AddWithValue("@status", NewStatus);
                cmd.Parameters.AddWithValue("@id", SelectedEquipmentId);

                cmd.ExecuteNonQuery();
                connection.Close();

            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex.ToString());
            }

            return Page();
        }
    }
}
