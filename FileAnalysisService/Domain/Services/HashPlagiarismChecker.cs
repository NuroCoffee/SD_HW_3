internal sealed class HashPlagiarismChecker : IPlagiarismChecker
{
    public bool Check(Work work, IEnumerable<Work> previousWorks) =>
        previousWorks.Any(w => work.FileHash == w.FileHash);
}