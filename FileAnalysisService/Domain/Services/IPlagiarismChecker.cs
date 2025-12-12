internal interface IPlagiarismChecker
{
    public bool Check(Work work, IEnumerable<Work> previousWorks);
}