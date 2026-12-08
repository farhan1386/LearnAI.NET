using LearnAI.Data.Context;
using LearnAI.Data.Interfaces;

namespace LearnAI.Data.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly LearnAIDbContext _context;

        public UnitOfWork(
            LearnAIDbContext context,
            ICurriculumWeekRepository curriculumWeeks,
            ICurriculumDayRepository curriculumDays,
            ICurriculumSectionRepository curriculumSections,
            ICurriculumItemRepository curriculumItems,
            IUserItemProgressRepository userProgress,
            IUserRepository users)
        {
            _context = context;
            CurriculumWeeks = curriculumWeeks;
            CurriculumDays = curriculumDays;
            CurriculumSections = curriculumSections;
            CurriculumItems = curriculumItems;
            UserProgress = userProgress;
            Users = users;
        }

        public ICurriculumWeekRepository CurriculumWeeks { get; }
        public ICurriculumDayRepository CurriculumDays { get; }
        public ICurriculumSectionRepository CurriculumSections { get; }
        public ICurriculumItemRepository CurriculumItems { get; }
        public IUserItemProgressRepository UserProgress { get; }
        public IUserRepository Users { get; }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
