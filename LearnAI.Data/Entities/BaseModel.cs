using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LearnAI.Data.Entities
{
    public class BaseModel
    {
        [Key]
        [Column("f_uid")]
        public Guid Uid { get; set; }

        [Column("f_iid")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Iid { get; set; }

        [Column("f_create_date")]
        public DateTime? CreateDate { get; set; }

        [Column("f_create_by")]
        public Guid? CreateBy { get; set; }

        [Column("f_update_date")]
        public DateTime? UpdateDate { get; set; }

        [Column("f_update_by")]
        public Guid? UpdateBy { get; set; }

        [Column("f_delete_date")]
        public DateTime? DeleteDate { get; set; }

        [Column("f_delete_by")]
        public Guid? DeleteBy { get; set; }

        [Column("f_is_active")]
        public bool IsActive { get; set; }
    }
}
