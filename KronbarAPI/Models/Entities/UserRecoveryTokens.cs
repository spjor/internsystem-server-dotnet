using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KronbarAPI.Models.Entities
{
    [Table("UserRecoveryTokens")]
    public class UserRecoveryTokens
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [Column(TypeName = "char(8)")]
        public string UserPhone { get; set; }

        [Required]
        [MaxLength(255)]
        public string Token { get; set; }

        [Required]
        [MaxLength(50)]
        public string Purpose { get; set; }

        [Required]
        public DateTime Expiration { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        
    }
}