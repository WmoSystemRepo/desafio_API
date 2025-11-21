using CreditosConstituidos.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CreditosConstituidos.Infrastructure.Data.Configurations;

public class CreditoConfiguration : IEntityTypeConfiguration<Credito>
{
    public void Configure(EntityTypeBuilder<Credito> builder)
    {
        builder.ToTable("credito");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(c => c.NumeroCredito)
            .HasColumnName("numero_credito")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(c => c.NumeroNfse)
            .HasColumnName("numero_nfse")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(c => c.DataConstituicao)
            .HasColumnName("data_constituicao")
            .IsRequired();

        builder.Property(c => c.ValorIssqn)
            .HasColumnName("valor_issqn")
            .HasColumnType("DECIMAL(15, 2)")
            .IsRequired();

        builder.Property(c => c.TipoCredito)
            .HasColumnName("tipo_credito")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(c => c.SimplesNacional)
            .HasColumnName("simples_nacional")
            .IsRequired();

        builder.Property(c => c.Aliquota)
            .HasColumnName("aliquota")
            .HasColumnType("DECIMAL(5, 2)")
            .IsRequired();

        builder.Property(c => c.ValorFaturado)
            .HasColumnName("valor_faturado")
            .HasColumnType("DECIMAL(15, 2)")
            .IsRequired();

        builder.Property(c => c.ValorDeducao)
            .HasColumnName("valor_deducao")
            .HasColumnType("DECIMAL(15, 2)")
            .IsRequired();

        builder.Property(c => c.BaseCalculo)
            .HasColumnName("base_calculo")
            .HasColumnType("DECIMAL(15, 2)")
            .IsRequired();

        builder.HasIndex(c => c.NumeroCredito)
            .IsUnique()
            .HasDatabaseName("IX_credito_numero_credito");

        builder.HasIndex(c => c.NumeroNfse)
            .HasDatabaseName("IX_credito_numero_nfse");
    }
}
