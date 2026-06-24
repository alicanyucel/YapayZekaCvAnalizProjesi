namespace YapayZekaCVAnalizi.Application.Models
{
    public sealed class CvAnalysisResponse
    {
        public string Status { get; init; } = "success";
        public int ProcessedCVCount { get; init; }
        public List<CvCandidateResult> TopCandidates { get; init; } = [];
    }

    public sealed class CvCandidateResult
    {
        public int Rank { get; init; }
        public string CandidateName { get; init; } = string.Empty;
        public string PdfFileName { get; init; } = string.Empty;
        public DetailedScores DetailedScores { get; init; } = new();
        public double AverageScore { get; init; }
        public string ShortEvaluation { get; init; } = string.Empty;
    }

    public sealed class DetailedScores
    {
        public int UniversityAndDepartment { get; init; }
        public int ForeignLanguages { get; init; }
        public int Projects { get; init; }
        public int Internships { get; init; }
        public int AiCompetency { get; init; }
    }

    public sealed class CvAnalysisInputFile
    {
        public CvAnalysisInputFile(string fileName, byte[] content)
        {
            FileName = fileName;
            Content = content;
        }

        public string FileName { get; }
        public byte[] Content { get; }
    }
}
