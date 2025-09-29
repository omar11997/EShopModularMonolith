using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ordering.Orders.Models;

namespace Ordering.Data.Configurations
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.HasKey(o => o.Id);

            builder.Property(o => o.CustomerId);

            builder.HasIndex(o => o.OrderName)
                .IsUnique();

            builder.Property(o => o.OrderName)
                .IsRequired()
                .HasMaxLength(100);

            builder.HasMany(o => o.Item)
                .WithOne()
                .HasForeignKey(i => i.OrderId);

            builder.ComplexProperty(o => o.ShippingAddress, shippingBuilder =>
            {
                

                shippingBuilder.Property(s => s.FirstName)
                    .HasMaxLength(50)
                    .IsRequired();

                shippingBuilder.Property(s => s.LastName)
                    .HasMaxLength(50)
                    .IsRequired();

                shippingBuilder.Property(s => s.EmailAddress)
                    .HasMaxLength(50);


                shippingBuilder.Property(s => s.AddressLine)
                    .HasMaxLength(180)
                    .IsRequired();

                shippingBuilder.Property(s => s.Country)
                    .HasMaxLength(50);

                shippingBuilder.Property(s => s.State)
                    .HasMaxLength(50);

                shippingBuilder.Property(s => s.ZipCode)
                    .HasMaxLength(5)
                    .IsRequired();

            });

            builder.ComplexProperty(o => o.BillingAddress, billingBuilder =>
            {
                billingBuilder.Property(s => s.FirstName)
                    .HasMaxLength(50)
                    .IsRequired();

                billingBuilder.Property(s => s.LastName)
                    .HasMaxLength(50)
                    .IsRequired();

                billingBuilder.Property(s => s.EmailAddress)
                    .HasMaxLength(50);


                billingBuilder.Property(s => s.AddressLine)
                    .HasMaxLength(180)
                    .IsRequired();

                billingBuilder.Property(s => s.Country)
                    .HasMaxLength(50);

                billingBuilder.Property(s => s.State)
                    .HasMaxLength(50);

                billingBuilder.Property(s => s.ZipCode)
                    .HasMaxLength(5)
                    .IsRequired();

            });

            builder.ComplexProperty(o => o.Payment, paymentBuilder =>
            {
                paymentBuilder.Property(p => p.CardName)
                    .HasMaxLength(50);
                   

                paymentBuilder.Property(p => p.CardNumber)
                    .HasMaxLength(16)
                    .IsRequired();

                paymentBuilder.Property(p => p.Expiration)
                    .HasMaxLength(5);


                paymentBuilder.Property(p => p.Cvv)
                    .HasMaxLength(3);

                paymentBuilder.Property(p => p.PaymentMethod);
            });
        }
    }
}
