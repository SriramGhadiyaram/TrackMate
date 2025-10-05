using SQLite;
using ServiceTrack.Models;

namespace ServiceTrack.Data
{
    public class Database
    {
        private readonly SQLiteAsyncConnection _db;

        public Database(string dbPath)
        {
            _db = new SQLiteAsyncConnection(dbPath);

            // Create tables
            _db.CreateTableAsync<User>().Wait();
            _db.CreateTableAsync<Service>().Wait();
            _db.CreateTableAsync<ServiceRequest>().Wait();
        }

        // =====================
        // USER TABLE OPERATIONS
        // =====================
        // Login using phone number and password
        public Task<User> GetUserByPhoneAndPasswordAsync(string phone, string password)
        {
            return _db.Table<User>()
                .Where(u => u.Phone == phone && u.Password == password)
                .FirstOrDefaultAsync();
        }

        // Check if user already exists
        public Task<User> GetUserByPhoneAsync(string phone)
        {
            return _db.Table<User>()
                .Where(u => u.Phone == phone)
                .FirstOrDefaultAsync();
        }

        public Task<int> SaveUserAsync(User user)
        {
            if (user.Id != 0)
                return _db.UpdateAsync(user);
            else
                return _db.InsertAsync(user);
        }

        public Task<User> GetUserAsync(string username, string password)
        {
            return _db.Table<User>()
                .Where(u => u.Username == username && u.Password == password)
                .FirstOrDefaultAsync();
        }

        public Task<List<User>> GetAllUsersAsync()
        {
            return _db.Table<User>().ToListAsync();
        }

        // =====================
        // SERVICE TABLE OPERATIONS
        // =====================

        public Task<List<Service>> GetServicesAsync()
        {
            return _db.Table<Service>().ToListAsync();
        }

        public Task<int> SaveServiceAsync(Service service)
        {
            if (service.Id != 0)
                return _db.UpdateAsync(service);
            else
                return _db.InsertAsync(service);
        }

        public Task<int> DeleteServiceAsync(Service service)
        {
            return _db.DeleteAsync(service);
        }

        // =====================
        // SERVICE REQUEST TABLE OPERATIONS
        // =====================

        public Task<int> SaveRequestAsync(ServiceRequest request)
        {
            if (request.Id != 0)
                return _db.UpdateAsync(request);
            else
                return _db.InsertAsync(request);
        }

        public Task<List<ServiceRequest>> GetRequestsAsync()
        {
            return _db.Table<ServiceRequest>().ToListAsync();
        }

        public Task<List<ServiceRequest>> GetRequestsByUserAsync(int userId)
        {
            return _db.Table<ServiceRequest>()
                      .Where(r => r.UserId == userId)
                      .ToListAsync();
        }

        public Task<int> DeleteRequestAsync(ServiceRequest request)
        {
            return _db.DeleteAsync(request);
        }
    }
}
