using Anthropic;
using ResumeTailor.Agents;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var apiKey = builder.Configuration["Anthropic:ApiKey"]
    ?? Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY")
    ?? throw new InvalidOperationException("Anthropic API key not configured. Set Anthropic:ApiKey in appsettings or ANTHROPIC_API_KEY environment variable.");

builder.Services.AddSingleton(new AnthropicClient { ApiKey = apiKey });
builder.Services.AddScoped<IResumeParserAgent, ResumeParserAgent>();
builder.Services.AddScoped<IJobDescriptionAgent, JobDescriptionAgent>();
builder.Services.AddScoped<ISkillMatcherAgent, SkillMatcherAgent>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseAuthorization();
app.MapControllers();
app.Run();
