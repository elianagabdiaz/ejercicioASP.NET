using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using AppNetCore.Models;

namespace AppNetCore.Queries
{
    public class Users : BaseQuery
    {
        public Users() : base() { }


        public List<User> GetAll()
        {
            using (var db = GetConnection())
            {
                return db.Query<User>(@"SELECT * FROM [User]").ToList();
            }
        }

        public BaseResult Create(User user)
        {
            int rowsAffected = 0;

            using (var db = GetConnection())
            {
                rowsAffected = db.Execute(@"
                    INSERT INTO [User] (RoleID, Email, Age, Balance)
                    VALUES (@RoleID, @Email, @Age, @Balance)",
                    new
                    {
                        user.RoleID,
                        user.Email,
                        user.Age,
                        user.Balance
                    });
            }

            return new BaseResult
            {
                Success = rowsAffected > 0,
                Message = rowsAffected > 0 ? string.Empty : "No se pudo crear el registro."
            };
        }
    }
}
