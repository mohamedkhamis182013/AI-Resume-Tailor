 # AI Resume Tailor

  An AI-powered resume analyzer built with ASP.NET Core 8 and Claude AI.
  Upload your PDF resume and paste a job description — 3 specialized AI agents
  will analyze both and tell you exactly where you stand.

  ## How It Works

  The app uses a pipeline of 3 Claude AI agents:

  1. **Resume Parser Agent** — extracts text from your PDF resume and identifies all your skills
  2. **Job Description Agent** — analyzes the job posting and extracts all required skills
  3. **Skill Matcher Agent** — compares both skill sets using adaptive thinking to handle aliases
     (e.g. "JS" = "JavaScript", "k8s" = "Kubernetes") and returns a match report

  Agents 1 and 2 run in parallel to minimize wait time.

  ## Output

  - Matching skills (what you already have)
  - Missing skills (what you need to learn)
  - Match score (0–100)
  - AI-written summary of your fit for the role

  ## Tech Stack

  - ASP.NET Core 8 Web API
  - Anthropic C# SDK (`claude-opus-4-7` with adaptive thinking)
  - UglyToad.PdfPig for PDF text extraction
  - Vanilla HTML/CSS/JS frontend (no frameworks)

  ## Setup

  1. Get an API key from [console.anthropic.com](https://console.anthropic.com)
  2. Set it as an environment variable:
     set ANTHROPIC_API_KEY=your-key-here
  3. Run the app:
     dotnet run
  4. Open `http://localhost:{port}` in your browser
