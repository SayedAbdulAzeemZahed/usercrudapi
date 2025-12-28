namespace UserCrudApi.Data
{
    public class EmployeeRoleMapping
    {
        public int Id { get; set; }
        public int  EmployeeId { get; set; }
        public int RoleId { get; set; }

        public Employee Employee { get; set; }
        public Role Role { get; set; }
    }
}
