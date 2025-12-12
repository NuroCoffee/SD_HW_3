internal sealed class AnalyzeWorkHandler
{
    private readonly IWorkRepository _works;
    private readonly IFileHashProvider _hashProvider;
    private readonly IPlagiarismChecker _checker;
    public AnalyzeWorkHandler(IWorkRepository works, IFileHashProvider hashProvider, IPlagiarismChecker checker)
    {
        _works = works;
        _hashProvider = hashProvider;
        _checker = checker;
    }
    public AnalyzeWorkResult Handle(AnalyzeWorkRequest request)
    {
        var work = Work.Create(studentName: request.StudentName,
                               workNum: request.WorkNum,
                               filePath: request.FilePath,
                               fileHash: _hashProvider.GetFileHash(request.FilePath));
        var previousWorks = _works.GetPrevious(work.WorkNum, work.SubmissionTime);
        bool isPlagiarism = _checker.Check(work, previousWorks);
        work.SetPlagiarismResult(isPlagiarism);
        work.MarkAsCompleted();
        string text = String.Join(" ", File.ReadAllText(Path.Combine("uploads", request.FilePath))
            .Replace("\r", " ")
            .Replace("\n", " ")
            .Replace("\t", " ")
            .Split(' ', StringSplitOptions.RemoveEmptyEntries))
            .Trim();
        if (!string.IsNullOrEmpty(text)) work.SetCloudUrl($"https://quickchart.io/wordcloud?text={text}");
        else work.SetCloudUrl($"https://quickchart.io/wordcloud?text=Nothing here!");
        _works.Add(work);
        return new AnalyzeWorkResult(work.Id, work.IsPlagiarism, work.CloudUrl);
    }
}