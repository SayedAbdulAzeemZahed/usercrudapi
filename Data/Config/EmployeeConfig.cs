using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace UserCrudApi.Data.Config
{
    public class EmployeeConfig : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.ToTable("Employees");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id).UseIdentityColumn();

            builder.Property(n => n.Employeename).IsRequired().HasMaxLength(128);

            builder.Property(n => n.Password).IsRequired();
            builder.Property(n => n.PasswordSalt).IsRequired();
            builder.Property(n => n.IsActive).IsRequired();
            builder.Property(n => n.IsDeleted).IsRequired();
            builder.Property(n => n.CreatedDate).IsRequired();
            builder.Property(n => n.EmployeeTypeId).IsRequired();

            builder.HasOne(n => n.EmployeeType).WithMany(n => n.Employees)
               .HasForeignKey(n => n.EmployeeTypeId).HasConstraintName("FK_Employees_EmployeeTypes");
        }
    }
}
