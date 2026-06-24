namespace YapayZekaCVAnalizi.Application.DTOs;

public sealed class DetailedScoresDto
{
    public Guid Id { get; set; }
    public int UniversityAndDepartment { get; set; }
    public int ForeignLanguages { get; set; }
    public int Projects { get; set; }
    public int Internships { get; set; }
    public int AiCompetency { get; set; }
}
