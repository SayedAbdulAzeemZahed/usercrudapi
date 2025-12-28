using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace UserCrudApi.Data.Config
{
    public class EmployeeTypeConfig : IEntityTypeConfiguration<EmployeeType>
    {
        public void Configure(EntityTypeBuilder<EmployeeType> builder)
        {
            builder.ToTable("EmployeeTypes");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id).UseIdentityColumn();

            builder.Property(n => n.Name).IsRequired().HasMaxLength(250);
            builder.Property(n => n.Description).IsRequired().HasMaxLength(1500);

            builder.HasData(
               new EmployeeType
               {
                   Id = 1 ,
                   Name = "Developer" ,
                   Description="For Developers"
                   
               } ,
               new EmployeeType
               {
                   Id = 2 ,
                   Name = "Seion Developer" ,
                   Description = "for Seion Developer"
               } ,
               new EmployeeType
               {
                   Id = 3 ,
                   Name = "Supervisor" ,
                   Description = "for Supervisors"
               } ,
               new EmployeeType
               {
                   Id = 4 ,
                   Name = "Manager" ,
                   Description = "for Managers"
               }
           );
        }
    }
}
