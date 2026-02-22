using System;
using MTA_BackEnd.UsersMta;
using MTA_BackEnd.Database;

namespace MTA_BackEnd.Database
{
    public interface IUserRepository
    {
        UsersEntity Create(UsersEntity user);
        UsersEntity GetByEmail(string email);
        UsersEntity GetById(int id);
    }
}
