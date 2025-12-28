using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace UserCrudApi.Data.Config
{
    public class DepartmentConfig : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.ToTable("Departments");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id).UseIdentityColumn();

            builder.Property(x => x.DepartmentName).IsRequired().HasMaxLength(250);

            builder.Property(x => x.Description).IsRequired(false).HasMaxLength(500);

            builder.HasData(
                new Department
                {
                    Id = 1 ,
                    DepartmentName = "ECE" ,
                    Description = "ECE Department" ,
                } ,
                new Department
                {
                    Id = 2 ,
                    DepartmentName = "CSE" ,
                    Description = "CSE Department" ,
                    
                }
            );
        }
    }
}
