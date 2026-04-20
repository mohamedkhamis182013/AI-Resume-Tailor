using System.Text;
using System.Text.Json;
using Anthropic;
using Anthropic.Models.Messages;
using UglyToad.PdfPig;

namespace ResumeTailor.Agents;

public interface IResumeParserAgent
{
    Task<List<string>> ExtractSkillsAsync(byte[] pdfBytes);
}

public class ResumeParserAgent(AnthropicClient client) : IResumeParserAgent
{
    public async Task<List<string>> ExtractSkillsAsync(byte[] pdfBytes)
    {
        var resumeText = ExtractTextFromPdf(pdfBytes);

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
                        Extract all technical and professional skills from this resume.
                        Include programming languages, frameworks, tools, technologies, methodologies, and domain expertise.

                        Resume:
                        {{resumeText}}

                        Return ONLY a JSON object in this exact format (no markdown, no explanation):
                        {"skills": ["skill1", "skill2", "skill3"]}
                        """
                }
            ]
        });

        var json = GetTextContent(response);
        return ParseSkillsJson(json);
    }

    private static string ExtractTextFromPdf(byte[] pdfBytes)
    {
        using var document = PdfDocument.Open(pdfBytes);
        var sb = new StringBuilder();
        foreach (var page in document.GetPages())
        {
            foreach (var word in page.GetWords())
                sb.Append(word.Text).Append(' ');
            sb.AppendLine();
        }
        return sb.ToString();
    }

    private static string GetTextContent(Message response) =>
        response.Content.Select(b => b.Value).OfType<TextBlock>().FirstOrDefault()?.Text
        ?? throw new InvalidOperationException("No text response from Claude");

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
