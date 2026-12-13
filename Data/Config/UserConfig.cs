using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace UserCrudApi.Data.Config
{
    public class UserConfig : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("users");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                   .UseIdentityColumn();

            builder.Property(x => x.Name)
                   .IsRequired()
                   .HasMaxLength(128);

            builder.Property(x => x.Email)
                   .IsRequired()
                   .HasMaxLength(250);

            builder.Property(x => x.Address)
                   .HasMaxLength(500);

            builder.HasData(
                new User
                {
                    Id = 1 ,
                    Name = "Ahmad" ,
                    Email = "ahmad@example.com" ,
                    Address = "Halle"
                } ,
                new User
                {
                    Id = 2 ,
                    Name = "Nil" ,
                    Email = "nil@example.com" ,
                    Address = "Kabul"
                }
            );

            builder.HasOne(n => n.Department).WithMany(n => n.Users)
                .HasForeignKey(n => n.DepartmentId).HasConstraintName("FK_Users_Department");
        }
    }
}
