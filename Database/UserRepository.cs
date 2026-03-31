using System;
using Mta_Project.UsersMta;

namespace Mta_Project.Database
{

    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;
        public UserRepository(AppDbContext context)
        {
            _context = context;
        }
        public UsersEntity Create(UsersEntity user)
        {
            _context._UsersMTA.Add(user);
            user.Id = _context.SaveChanges();

            return user;
        }

        public UsersEntity GetByEmail(string email)
        {
            return _context._UsersMTA.FirstOrDefault(u => u.Email == email);

        }
        public UsersEntity GetById(int id)
        {
            return _context._UsersMTA.FirstOrDefault(u => u.Id == id); ;

        }
    }
}