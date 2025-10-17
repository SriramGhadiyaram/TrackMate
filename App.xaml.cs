using ServiceTrack.Data;
using ServiceTrack.Models;

namespace ServiceTrack;

public partial class App : Application
{
    // Database instance
    public static Database Database { get; private set; }

    // Currently logged-in user
    public static User CurrentUser { get; set; }
    public static string LoggedInPhone { get; set; } // Store logged-in user's phone

    public App()
    {
        InitializeComponent();

        // Initialize SQLite DB
        string dbPath = Path.Combine(FileSystem.AppDataDirectory, "services.db3");
        Database = new Database(dbPath);

        // ===========================
        // Seed dummy users (only once)
        // ===========================
        // Check if users exist before seeding 
        Task.Run(async () =>
        {
            var users = await Database.GetAllUsersAsync();
            if (!users.Any(u => u.Username == "admin"))
            {
                await Database.SaveUserAsync(new User
                {
                    Username = "admin",
                    Password = "1234",
                    Role = "Admin"
                });
            }

            if (!users.Any(u => u.Username == "cust"))
            {
                await Database.SaveUserAsync(new User
                {
                    Username = "cust",
                    Password = "1234",
                    Role = "Customer"
                });
            }
        }).Wait();

        // ===========================
        // Seed dummy service requests (optional for testing)
        // ===========================
        Task.Run(async () =>
        {// Example: assuming you already seeded users
            var cust1 = await Database.GetUserAsync("cust", "1234");
            var cust2 = await Database.GetUserAsync("john", "abcd");

            if (cust1 != null)
            {
                await Database.SaveRequestAsync(new Models.ServiceRequest
                {
                    Title = "AC Repair",
                    Description = "Air conditioner not cooling",
                    Status = "Pending",
                    UserId = cust1.Id
                });
            }

            if (cust2 != null)
            {
                await Database.SaveRequestAsync(new Models.ServiceRequest
                {
                    Title = "Plumbing",
                    Description = "Kitchen sink leakage",
                    Status = "In Progress",
                    UserId = cust2.Id
                });
        }
        }).Wait();

        // ===========================
        // Start the app with LoginPage
        // ===========================
        MainPage = new NavigationPage(new LoginPage());
    }
}
