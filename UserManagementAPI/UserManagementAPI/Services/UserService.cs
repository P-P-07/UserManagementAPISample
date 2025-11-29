//This will act as an in-memory store for now (later you can swap with a database).
using System.ComponentModel.DataAnnotations;
using UserManagementAPI.Models;

namespace UserManagementAPI.Services
{
    public class UserService
    {
        private readonly List<User> _users = new();
        private int _nextId = 1;

        // ✅ Performance: Add pagination support
        public (IEnumerable<User> Users, int TotalCount) GetPaged(int page, int pageSize)
        {
            if (page <= 0) page = 1;
            if (pageSize <= 0) pageSize = 20;

            var totalCount = _users.Count;
            var users = _users
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return (users, totalCount);
        }

        public IEnumerable<User> GetAll() => _users;

        public User? GetById(int id) => _users.FirstOrDefault(u => u.Id == id);

        // ✅ Validation + Error handling
        public User Create(User user)
        {
            ValidateUser(user);

            user.Id = _nextId++;
            _users.Add(user);
            return user;
        }

        public bool Update(int id, User updatedUser)
        {
            var existing = GetById(id);
            if (existing is null) return false;

            ValidateUser(updatedUser);

            existing.FirstName = updatedUser.FirstName;
            existing.LastName = updatedUser.LastName;
            existing.Email = updatedUser.Email;
            existing.Department = updatedUser.Department;
            return true;
        }

        public bool Delete(int id)
        {
            var existing = GetById(id);
            if (existing is null) return false;

            _users.Remove(existing);
            return true;
        }

        // 🔒 Centralized validation logic
        private void ValidateUser(User user)
        {
            if (string.IsNullOrWhiteSpace(user.FirstName))
                throw new ArgumentException("First name is required");

            if (string.IsNullOrWhiteSpace(user.LastName))
                throw new ArgumentException("Last name is required");

            if (string.IsNullOrWhiteSpace(user.Email))
                throw new ArgumentException("Email is required");

            var emailAttr = new EmailAddressAttribute();
            if (!emailAttr.IsValid(user.Email))
                throw new ArgumentException("Invalid email format");
        }
    }
}
