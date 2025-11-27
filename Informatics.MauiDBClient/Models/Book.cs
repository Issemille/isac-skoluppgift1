using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Informatics.MauiDBClient.Models;

[Table("Book", Schema = "Library")]
public class Book
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("BookID")]
    public int Id { get; set; }

    [Required]
    [MaxLength(20)]
    [Column("BookCode")]
    public string BookCode { get; set; }

    [Required]
    [MaxLength(200)]
    [Column("Title")]
    public string Title { get; set; }

    [Required]
    [MaxLength(150)]
    [Column("Author")]
    public string Author { get; set; }

    [Column("PublishedYear")]
    public short? PublishedYear { get; set; }

    [Required]
    [Column("AvailableCopies")]
    public int AvailableCopies { get; set; }

    [NotMapped]
    public virtual ICollection<Loan> Loans { get; set; } = new List<Loan>();
}
