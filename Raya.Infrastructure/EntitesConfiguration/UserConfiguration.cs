namespace Raya.Infrastructure.EntitesConfiguration
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(I => I.Id);              

            builder.Property(un=> un.Username)
                .IsRequired()
                .HasMaxLength(30);

            builder.Property(l => l.Location)
                .HasMaxLength(30);

            builder.Property(p => p.Phone)
                .IsRequired()
                .HasMaxLength(15);

            builder.Property(e => e.Email)
                .IsRequired()
                .HasMaxLength(30);

            builder.Property(r => r.Role)
                .HasMaxLength(30);
        }
    }
}
