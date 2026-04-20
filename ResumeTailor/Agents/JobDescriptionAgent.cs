using System.Text.Json;
using Anthropic;
using Anthropic.Models.Messages;

namespace ResumeTailor.Agents;

public interface IJobDescriptionAgent
{
    Task<List<string>> ExtractSkillsAsync(string jobDescription);
}

public class JobDescriptionAgent(AnthropicClient client) : IJobDescriptionAgent
{
    public async Task<List<string>> ExtractSkillsAsync(string jobDescription)
    {
        var response = await client.Messages.Create(new MessageCreateParams
        {
            Model = "claude-opus-4-7",
            MaxTokens = 1024,
            Messages =
            [
                new()
                {
                    Role = Role.User,
                    Content = $$"""
                        Extract all required and preferred skills from this job description.
                        Include technical skills, programming languages, frameworks, tools, certifications, and experience requirements.

                        Job Description:
                        {{jobDescription}}

                        Return ONLY a JSON object in this exact format (no markdown, no explanation):
                        {"skills": ["skill1", "skill2", "skill3"]}
                        """
                }
            ]
        });

        var json = response.Content.Select(b => b.Value).OfType<TextBlock>().FirstOrDefault()?.Text
            ?? throw new InvalidOperationException("No text response from Claude");

        return ParseSkillsJson(json);
    }

    private static List<string> ParseSkillsJson(string json)
    {
        var cleaned = StripMarkdownFences(json);
        var doc = JsonSerializer.Deserialize<JsonElement>(cleaned);
        return doc.GetProperty("skills").EnumerateArray()
            .Select(e => e.GetString()!)
            .Where(s => !string.IsNullOrWhiteSpace(s))
            .ToList();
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
