using Microsoft.AspNetCore.Mvc;
using ResumeTailor.Agents;
using ResumeTailor.Models;

namespace ResumeTailor.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ResumeTailorController(
    IResumeParserAgent resumeParser,
    IJobDescriptionAgent jobDescriptionAgent,
    ISkillMatcherAgent skillMatcher) : ControllerBase
{
    [HttpPost("analyze")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(AnalysisResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Analyze(
        IFormFile resumeFile,
        [FromForm] string jobDescription)
    {
        if (resumeFile is null || resumeFile.Length == 0)
            return BadRequest("Resume PDF file is required.");

        if (string.IsNullOrWhiteSpace(jobDescription))
            return BadRequest("Job description is required.");

        if (!resumeFile.ContentType.Equals("application/pdf", StringComparison.OrdinalIgnoreCase)
            && !resumeFile.FileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
            return BadRequest("Resume must be a PDF file.");

        using var ms = new MemoryStream();
        await resumeFile.CopyToAsync(ms);
        var pdfBytes = ms.ToArray();

        // Run both extraction agents in parallel
        var resumeSkillsTask = resumeParser.ExtractSkillsAsync(pdfBytes);
        var jobSkillsTask = jobDescriptionAgent.ExtractSkillsAsync(jobDescription);
        await Task.WhenAll(resumeSkillsTask, jobSkillsTask);

        var result = await skillMatcher.MatchSkillsAsync(
            await resumeSkillsTask,
            await jobSkillsTask);

        return Ok(result);
    }
}
