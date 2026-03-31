using System;
using Mta_Project.Database;
using Mta_Project.UsersMta;

namespace Mta_Project.Database
{
    public interface IUserRepository
    {
        UsersEntity Create(UsersEntity user);
        UsersEntity GetByEmail(string email);
        UsersEntity GetById(int id);
    }
}