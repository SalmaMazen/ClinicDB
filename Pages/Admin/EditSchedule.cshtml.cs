using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace databaseProject.Pages
{
    public class EditScheduleModel : PageModel
    {
        private readonly string _connectionString;

        public EditScheduleModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ClinicDB");
        }

        public class UserOption
        {
            public int Id { get; set; }
            public string Name { get; set; } = "";
        }

        public List<UserOption> StaffOptions { get; set; } = new();
        public List<UserOption> DoctorOptions { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string UserType { get; set; } = "Staff";

        public string? SelectedUserName { get; set; }

        [BindProperty(SupportsGet = true)]
        public int UserId { get; set; }

        [BindProperty]
        public int StaffId { get; set; }

        [BindProperty]
        public int DoctorId { get; set; }

        [BindProperty]
        public string? ArrivalTime { get; set; }

        [BindProperty]
        public string? LeavingTime { get; set; }

        [BindProperty]
        public string? NumShifts { get; set; }

        public string? ErrorMessage { get; set; }

        public IActionResult OnGet()
        {
            int? staffID = HttpContext.Session.GetInt32("StaffID");
            if (staffID == null) return RedirectToPage("/Index");

            LoadUserOptions();

            if (UserId <= 0)
                return Page();

            return LoadSchedule(UserId);
        }

        public IActionResult OnPostChangeUserType()
        {
            int? staffID = HttpContext.Session.GetInt32("StaffID");
            if (staffID == null) return RedirectToPage("/Index");

            LoadUserOptions();

            UserId = 0;
            ArrivalTime = null;
            LeavingTime = null;
            NumShifts = null;
            SelectedUserName = null;

            return Page();
        }

        public IActionResult OnPostLoad()
        {
            int? staffID = HttpContext.Session.GetInt32("StaffID");
            if (staffID == null) return RedirectToPage("/Index");

            LoadUserOptions();

            UserId = UserType == "Doctor" ? DoctorId : StaffId;

            if (UserId <= 0)
            {
                ErrorMessage = "Please enter a valid User ID.";
                return Page();
            }

            return LoadSchedule(UserId);
        }

        public IActionResult OnPostUpdate()
        {
            int? staffID = HttpContext.Session.GetInt32("StaffID");
            if (staffID == null) return RedirectToPage("/Index");

            LoadUserOptions();

            UserId = UserType == "Doctor" ? DoctorId : StaffId;

            if (UserId <= 0)
            {
                ErrorMessage = "Please enter a valid User ID.";
                return Page();
            }

            if (string.IsNullOrWhiteSpace(ArrivalTime) || string.IsNullOrWhiteSpace(LeavingTime) || NumShifts is null)
            {
                ErrorMessage = "Please provide attendance time, departure time, and number of shifts.";
                return LoadSchedule(UserId);
            }

            string connectionString = _connectionString;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string update = UserType == "Doctor"
                        ? "UPDATE DoctorSchedules SET AttendanceTime=@att, DepartureTime=@dep, NumShifts=@num WHERE DoctorID=@id"
                        : "UPDATE StaffSchedules SET AttendanceTime=@att, DepartureTime=@dep, NumShifts=@num WHERE StaffID=@id";
                    SqlCommand cmd = new SqlCommand(update, connection);
                    cmd.Parameters.AddWithValue("@att", ArrivalTime);
                    cmd.Parameters.AddWithValue("@dep", LeavingTime);
                    cmd.Parameters.AddWithValue("@num", NumShifts);
                    cmd.Parameters.AddWithValue("@id", UserId);

                    int rows = cmd.ExecuteNonQuery();
                    if (rows == 0)
                    {
                        ErrorMessage = "Schedule not found for that User ID.";
                        return Page();
                    }
                }
                catch (SqlException ex)
                {
                    Console.WriteLine(ex.ToString());
                    ErrorMessage = "Unable to update schedule.";
                }
            }

            return LoadSchedule(UserId);
        }

        private IActionResult LoadSchedule(int userId)
        {
            StaffId = userId;
            DoctorId = userId;
            SelectedUserName = (UserType == "Doctor"
                    ? DoctorOptions.FirstOrDefault(s => s.Id == userId)?.Name
                    : StaffOptions.FirstOrDefault(s => s.Id == userId)?.Name);

            string connectionString = _connectionString;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string select = UserType == "Doctor"
                        ? "SELECT AttendanceTime, DepartureTime, NumShifts FROM DoctorSchedules WHERE DoctorID=@id"
                        : "SELECT AttendanceTime, DepartureTime, NumShifts FROM StaffSchedules WHERE StaffID=@id";

                    SqlCommand cmd = new SqlCommand(select, connection);
                    cmd.Parameters.AddWithValue("@id", userId);

                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        ArrivalTime = reader["AttendanceTime"]?.ToString();
                        LeavingTime = reader["DepartureTime"]?.ToString();
                        NumShifts = reader["NumShifts"]?.ToString();
                    }
                }
                catch (SqlException ex)
                {
                    Console.WriteLine(ex.ToString());
                    ErrorMessage = "Unable to load schedule.";
                }
            }

            return Page();
        }

        private void LoadUserOptions()
        {
            StaffOptions.Clear();
            DoctorOptions.Clear();
            string connectionString = _connectionString;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    const string staffQuery = "SELECT StaffID, FName, LName FROM ClinicStaff ORDER BY StaffID";
                    SqlCommand staffCmd = new SqlCommand(staffQuery, connection);
                    SqlDataReader staffReader = staffCmd.ExecuteReader();

                    while (staffReader.Read())
                    {
                        StaffOptions.Add(new UserOption
                        {
                            Id = Convert.ToInt32(staffReader["StaffID"]),
                            Name = staffReader["FName"].ToString() + " " + staffReader["LName"].ToString()
                        });
                    }

                    staffReader.Close();

                    const string doctorQuery = "SELECT DoctorID, FName, LName FROM Doctors ORDER BY DoctorID";
                    SqlCommand doctorCmd = new SqlCommand(doctorQuery, connection);
                    SqlDataReader doctorReader = doctorCmd.ExecuteReader();

                    while (doctorReader.Read())
                    {
                        DoctorOptions.Add(new UserOption
                        {
                            Id = Convert.ToInt32(doctorReader["DoctorID"]),
                            Name = "Dr. " + doctorReader["FName"].ToString() + " " + doctorReader["LName"].ToString()
                        });
                    }
                }
                catch (SqlException ex)
                {
                    Console.WriteLine(ex.ToString());
                }
            }
        }
    }
}