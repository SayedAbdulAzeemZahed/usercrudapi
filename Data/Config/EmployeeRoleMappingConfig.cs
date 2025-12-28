using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace UserCrudApi.Data.Config
{
    public class EmployeeRoleMappingConfig : IEntityTypeConfiguration<EmployeeRoleMapping>
    {
        public void Configure(EntityTypeBuilder<EmployeeRoleMapping> builder)
        {
            builder.ToTable("EmployeeRoleMappings");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id).UseIdentityColumn();
            builder.HasIndex(n => new { n.EmployeeId , n.RoleId } , "UK_EmployeeRoleMapping").IsUnique();
            builder.Property(n => n.EmployeeId) .IsRequired();
            builder.Property(n => n.RoleId).IsRequired();

            builder.HasOne(n => n.Role).WithMany(n => n.EmployeeRoleMapping)
                .HasForeignKey(n => n.RoleId).HasConstraintName("FK_EmployeeRoleMapping_Role");

            builder.HasOne(n => n.Employee).WithMany(n => n.EmployeeRoleMapping)
                .HasForeignKey(n => n.EmployeeId).HasConstraintName("FK_EmployeeRoleMapping_Employee");

        }
    }
}
