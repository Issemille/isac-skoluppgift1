using Microsoft.EntityFrameworkCore;
using Informatics.MauiDBClient.Models;

namespace Informatics.MauiDBClient.Contexts;

public class LibraryContext : DbContext
{
    public DbSet<Member> Members { get; set; }
    public DbSet<Loan> Loans { get; set; }
    public DbSet<Book> Books { get; set; }

    public LibraryContext(DbContextOptions<LibraryContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

        modelBuilder.Entity<Member>().ToTable("Member", "Library");
        modelBuilder.Entity<Loan>().ToTable("Loan", "Library");
        modelBuilder.Entity<Book>().ToTable("Book", "Library");

        modelBuilder.Entity<Loan>()
            .HasOne(l => l.Member)
            .WithMany(m => m.Loans)
            .HasForeignKey(l => l.MemberId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Loan>()
            .HasCheckConstraint("CK_Loan_Due", "[DueDate] >= [LoanDate]");

        base.OnModelCreating(modelBuilder);
    }
}
