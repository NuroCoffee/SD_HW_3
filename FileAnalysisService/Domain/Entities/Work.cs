internal sealed class Work
{
    public int Id { get; private init;}
    public string StudentName { get; private init; }
    public int WorkNum { get; private init; }
    public string FilePath { get; private init; }
    public FileHash FileHash { get; private init; }
    public DateTime SubmissionTime { get; private init; }
    public Status Status { get; private set; }
    public bool? IsPlagiarism { get; private set; }
    public DateTime? AnalyzedAt { get; private set; }
    public string? CloudUrl { get; private set; }
    private Work() { }
    public static Work Create(string studentName, int workNum, string filePath, FileHash fileHash) =>
        new Work() { Id = 0, WorkNum = workNum, StudentName = studentName, FilePath = filePath, FileHash = fileHash,
                     SubmissionTime = DateTime.Now, Status = Status.Submitted, IsPlagiarism = null, AnalyzedAt = null, CloudUrl = null };

    public void MarkAsProcessing() => Status = Status.Processing;
    public void MarkAsCompleted() => Status = Status.Completed;
    public void MarkAsFailed() => Status = Status.Failed;

    public void SetPlagiarismResult(bool isPlagiarism) 
    { 
        IsPlagiarism = isPlagiarism;
        AnalyzedAt = DateTime.Now;
    }

    public void SetCloudUrl(string cloudUrl) => CloudUrl = cloudUrl;
}