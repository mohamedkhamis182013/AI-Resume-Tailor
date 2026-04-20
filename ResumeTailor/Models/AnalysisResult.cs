namespace ResumeTailor.Models;

public record AnalysisResponse(
    List<string> ResumeSkills,
    List<string> JobSkills,
    List<string> MatchingSkills,
    List<string> MissingSkills,
    int MatchScore,
    string Summary
);
