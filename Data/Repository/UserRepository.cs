
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;
namespace UserCrudApi.Data.Repository
{
    public class UserRepository : CommonRepository<User>, IUserRepository
    {
        private readonly UserDBContext _dbContext;
        public UserRepository(UserDBContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

    }
}
