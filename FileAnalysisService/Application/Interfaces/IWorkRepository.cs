using Microsoft.EntityFrameworkCore.Query.Internal;

internal interface IWorkRepository
{
    public void Add(Work work);
    public IEnumerable<Work> GetPrevious(int workNum, DateTime time);
    public IEnumerable<Work> GetAllByWorkNum(int workNum);
}