using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LearnAI.Data.Entities
{
    [Table("t_users")]
    public class AppUserModel : BaseModel
    {
        [Column("f_fname")]
        [MaxLength(100)]
        public required string FirstName { get; set; }

        [Column("f_lname")]
        [MaxLength(100)]
        public required string LastName { get; set; }

        [Column("f_email")]
        [MaxLength(256)]
        public required string Email { get; set; }

        [Column("f_password_hash")]
        public required string PasswordHash { get; set; }

        [Column("f_phone")]
        [MaxLength(20)]
        public required string Phone { get; set; }
    }
}