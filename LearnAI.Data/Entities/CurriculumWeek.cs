using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LearnAI.Data.Entities
{
    [Table("t_curriculum_weeks")]
    public class CurriculumWeek : BaseModel
    {
        [Column("f_week_key")]
        [MaxLength(20)]
        public required string WeekKey { get; set; }

        [Column("f_title")]
        [MaxLength(150)]
        public required string Title { get; set; }

        [Column("f_sort_order")]
        public int SortOrder { get; set; }

        public ICollection<CurriculumDay>? Days { get; set; }
    }

    [Table("t_curriculum_days")]
    public class CurriculumDay : BaseModel
    {
        [Column("f_week_uid")]
        public Guid WeekUid { get; set; }

        [ForeignKey(nameof(WeekUid))]
        public CurriculumWeek? Week { get; set; }

        [Column("f_day_num")]
        [MaxLength(20)]
        public required string DayNum { get; set; }

        [Column("f_day_title")]
        [MaxLength(150)]
        public required string DayTitle { get; set; }

        [Column("f_sort_order")]
        public int SortOrder { get; set; }

        public ICollection<CurriculumSection>? Sections { get; set; }
    }

    [Table("t_curriculum_sections")]
    public class CurriculumSection : BaseModel
    {
        [Column("f_day_uid")]
        public Guid DayUid { get; set; }

        [ForeignKey(nameof(DayUid))]
        public CurriculumDay? Day { get; set; }

        [Column("f_title")]
        [MaxLength(50)]
        public required string Title { get; set; }

        [Column("f_icon")]
        [MaxLength(20)]
        public required string Icon { get; set; }

        [Column("f_text_color")]
        [MaxLength(50)]
        public required string TextColor { get; set; }

        [Column("f_sort_order")]
        public int SortOrder { get; set; }

        public ICollection<CurriculumItem>? Items { get; set; }
    }

    [Table("t_curriculum_items")]
    public class CurriculumItem : BaseModel
    {
        [Column("f_section_uid")]
        public Guid SectionUid { get; set; }

        [ForeignKey(nameof(SectionUid))]
        public CurriculumSection? Section { get; set; }

        [Column("f_label")]
        [MaxLength(250)]
        public required string Label { get; set; }

        [Column("f_answer")]
        public string? Answer { get; set; }

        [Column("f_sort_order")]
        public int SortOrder { get; set; }
    }

    [Table("t_user_item_progress")]
    public class UserItemProgress : BaseModel
    {
        [Column("f_user_uid")]
        public Guid? UserUid { get; set; }

        [ForeignKey(nameof(UserUid))]
        public AppUserModel? User { get; set; }

        [Column("f_user_key")]
        [MaxLength(100)]
        public required string UserKey { get; set; }

        [Column("f_item_uid")]
        public Guid ItemUid { get; set; }

        [ForeignKey(nameof(ItemUid))]
        public CurriculumItem? Item { get; set; }

        [Column("f_is_completed")]
        public bool IsCompleted { get; set; }

        [Column("f_completed_at")]
        public DateTime? CompletedAt { get; set; }
    }
}