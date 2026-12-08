namespace LearnAI.Data.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        ICurriculumWeekRepository CurriculumWeeks { get; }
        ICurriculumDayRepository CurriculumDays { get; }
        ICurriculumSectionRepository CurriculumSections { get; }
        ICurriculumItemRepository CurriculumItems { get; }
        IUserItemProgressRepository UserProgress { get; }
        IUserRepository Users { get; }

        Task<int> SaveChangesAsync();
    }
}