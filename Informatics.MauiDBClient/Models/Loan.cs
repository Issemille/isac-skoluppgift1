using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Informatics.MauiDBClient.Models;

[Table("Loan", Schema = "Library")]
public class Loan
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("LoanID")]
    public int Id { get; set; }

    [Required]
    [MaxLength(20)]
    [Column("LoanNumber")]
    public string LoanNumber { get; set; }

    [Required]
    [Column("MemberID")]
    public int MemberId { get; set; }

    [Required]
    [Column("BookID")]
    public int BookId { get; set; }

    [Required]
    [Column("LoanDate")]
    public DateTime LoanDate { get; set; }

    [Required]
    [Column("DueDate")]
    public DateTime DueDate { get; set; }

    [ForeignKey("MemberId")]
    public virtual Member Member { get; set; }

    [NotMapped]
    public string? MemberName { get; set; }

    [NotMapped]
    public string? BookTitle { get; set; }
}
