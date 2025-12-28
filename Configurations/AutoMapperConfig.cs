using AutoMapper;
using UserCrudApi.Data;
using UserCrudApi.Models;

namespace UserCrudApi.Configurations
{
    public class AutoMapperConfig : Profile
    {
        public AutoMapperConfig() 
        {
            CreateMap<UserDTO , User>().ReverseMap();
            CreateMap<RoleDTO , Role>().ReverseMap();
            CreateMap<RolePrivilegeDTO , RolePrivilege>().ReverseMap();
           // CreateMap<EmployeeDTO , Employee>().ReverseMap();
            //CreateMap<User , UserDTO>();
            //CreateMap<UserDTO , User>();
        }
    }
}
