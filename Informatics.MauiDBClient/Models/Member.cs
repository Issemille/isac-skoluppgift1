using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Informatics.MauiDBClient.Models;

[Table("Member", Schema = "Library")]
public class Member
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("MemberID")]
    public int Id { get; set; }

    [Required]
    [MaxLength(20)]
    [Column("MemberNo")]
    public string MemberNo { get; set; }

    [Required]
    [MaxLength(150)]
    [Column("FullName")]
    public string FullName { get; set; }

    [Required]
    [MaxLength(255)]
    [Column("Email")]
    public string Email { get; set; }

    [MaxLength(30)]
    [Column("Phone")]
    public string? Phone { get; set; }

    public virtual ICollection<Loan> Loans { get; set; } = new List<Loan>();
}
