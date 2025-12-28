namespace UserCrudApi.Data
{
    public class Employee
    {
        public int Id { get; set; }
        public string  Employeename { get; set; }
        public string Password { get; set; }
        public string PasswordSalt { get; set; }
        public int EmployeeTypeId { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
        public virtual EmployeeType EmployeeType { get; set; }
        public virtual ICollection<EmployeeRoleMapping> EmployeeRoleMapping { get; set; }
    }
}
