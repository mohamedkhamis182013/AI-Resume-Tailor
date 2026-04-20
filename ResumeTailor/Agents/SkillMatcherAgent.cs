using System.Text.Json;
using Anthropic;
using Anthropic.Models.Messages;
using ResumeTailor.Models;

namespace ResumeTailor.Agents;

public interface ISkillMatcherAgent
{
    Task<AnalysisResponse> MatchSkillsAsync(List<string> resumeSkills, List<string> jobSkills);
}

public class SkillMatcherAgent(AnthropicClient client) : ISkillMatcherAgent
{
    public async Task<AnalysisResponse> MatchSkillsAsync(List<string> resumeSkills, List<string> jobSkills)
    {
        var resumeJson = JsonSerializer.Serialize(resumeSkills);
        var jobJson = JsonSerializer.Serialize(jobSkills);

        var response = await client.Messages.Create(new MessageCreateParams
        {
            Model = "claude-opus-4-7",
            MaxTokens = 2048,
            // Adaptive thinking helps with nuanced skill matching (e.g. "React" matching "React.js")
            Thinking = new ThinkingConfigAdaptive(),
            Messages =
            [
                new()
                {
                    Role = Role.User,
                    Content = $$"""
                        Compare these resume skills against job requirements. Consider skill aliases and related technologies as matches (e.g., "JS" matches "JavaScript", "k8s" matches "Kubernetes").

                        Resume Skills:
                        {{resumeJson}}

                        Job Required Skills:
                        {{jobJson}}

                        Return ONLY a JSON object in this exact format (no markdown, no explanation):
                        {
                          "matching_skills": ["skills present in both, using the job description's terminology"],
                          "missing_skills": ["skills required by job but absent from resume"],
                          "match_score": 0,
                          "summary": "assessment here"
                        }
                        """
                }
            ]
        });

        // Skip ThinkingBlocks; take only the TextBlock
        var json = response.Content.Select(b => b.Value).OfType<TextBlock>().FirstOrDefault()?.Text
            ?? throw new InvalidOperationException("No text response from Claude");

        return ParseMatchResult(json, resumeSkills, jobSkills);
    }

    private static AnalysisResponse ParseMatchResult(string json, List<string> resumeSkills, List<string> jobSkills)
    {
        var cleaned = StripMarkdownFences(json);
        var doc = JsonSerializer.Deserialize<JsonElement>(cleaned);

        var matching = doc.GetProperty("matching_skills").EnumerateArray()
            .Select(e => e.GetString()!).Where(s => !string.IsNullOrWhiteSpace(s)).ToList();

        var missing = doc.GetProperty("missing_skills").EnumerateArray()
            .Select(e => e.GetString()!).Where(s => !string.IsNullOrWhiteSpace(s)).ToList();

        var score = doc.GetProperty("match_score").GetInt32();
        var summary = doc.GetProperty("summary").GetString() ?? string.Empty;

        return new AnalysisResponse(resumeSkills, jobSkills, matching, missing, score, summary);
    }

    private static string StripMarkdownFences(string text)
    {
        var trimmed = text.Trim();
        if (!trimmed.StartsWith("```")) return trimmed;
        var start = trimmed.IndexOf('\n') + 1;
        var end = trimmed.LastIndexOf("```");
        return trimmed[start..end].Trim();
    }
}
