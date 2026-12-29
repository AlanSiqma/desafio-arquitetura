using Domain.Entities;
using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace MicroService.ControleLancamentos;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Lancamento> Lancamentos => Set<Lancamento>();

    public virtual DbSet<IdempotencyKey> IdempotencyKeys => Set<IdempotencyKey>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Lancamento>(entity =>
        {
            entity.ToTable("Lancamentos");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                .ValueGeneratedNever();

            entity.Property(x => x.Descricao)
                .HasMaxLength(255)
                .IsRequired();

            entity.Property(x => x.Valor)
                .HasPrecision(18, 2);

            entity.Property(x => x.TipoLancamento)
                .HasConversion<string>()
                .IsRequired();

            entity.Property(x => x.Categoria)
                .IsRequired();
        });

        modelBuilder.Entity<IdempotencyKey>(entity =>
        {
            entity.ToTable("IdempotencyKeys");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Key)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.RequestHash)
                .HasMaxLength(64)
                .IsRequired();

            entity.HasIndex(x => x.Key)
                .IsUnique();
        });

        modelBuilder.AddInboxStateEntity();
        modelBuilder.AddOutboxMessageEntity();
        modelBuilder.AddOutboxStateEntity();
    }
}
