using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SupportTicket.Domain.Entities;

namespace SupportTicket.Infrastructure.Persistence.Configurations;

public class TicketRatingConfiguration : IEntityTypeConfiguration<TicketRating>
{
    public void Configure(EntityTypeBuilder<TicketRating> builder)
    {
        builder.ToTable("TicketRatings");
        builder.HasKey(r => r.Id);
        builder.HasIndex(r => r.TicketId).IsUnique();
        builder.Property(r => r.Comment).HasMaxLength(1000);
    }
}
