internal sealed class WorkRepository : IWorkRepository
{
    private readonly AppDbContext _dbContext;
    public WorkRepository(AppDbContext dbContext) => _dbContext = dbContext;
    public void Add(Work work)
    {
        _dbContext.Works.Add(work);
        _dbContext.SaveChanges();
    }
    public IEnumerable<Work> GetPrevious(int workNum, DateTime time) => 
        _dbContext.Works.Where(c => c.WorkNum == workNum && c.SubmissionTime < time).ToList();
    public IEnumerable<Work> GetAllByWorkNum(int workNum) =>
        _dbContext.Works.Where(c => c.WorkNum == workNum).ToList();
}