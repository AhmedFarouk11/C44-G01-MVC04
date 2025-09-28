global using Ikea.Dal.Models.Department;

namespace Ikea.Dal.Configurations
{
    public class DepartmentConfugraion : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
           builder.ToTable("Departments");
            builder.Property(d => d.Id).UseIdentityColumn(10, 10);
            builder.Property(d => d.Name).HasColumnType("Varchar(20)");
            builder.Property(d => d.Code).HasColumnType("Varchar(20)");
           
        }
    }
}
