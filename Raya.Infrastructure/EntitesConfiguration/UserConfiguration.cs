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

            builder.Property(e => e.Email)
                .IsRequired()
                .HasMaxLength(30);
        }
    }
}
