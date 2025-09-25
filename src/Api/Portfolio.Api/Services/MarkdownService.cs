using Ganss.Xss;
using Markdig;

namespace Portfolio.Api.Services;

public class MarkdownService
{
    private readonly IHtmlSanitizer _sanitizer;
    private readonly MarkdownPipeline _pipeline;

    public MarkdownService(IHtmlSanitizer sanitizer)
    {
        _sanitizer = sanitizer;
        _pipeline = new MarkdownPipelineBuilder()
            .UseAdvancedExtensions()
            .Build();
    }

    public (string html, int readingTimeMinutes) Convert(string markdown)
    {
        var html = Markdig.Markdown.ToHtml(markdown ?? string.Empty, _pipeline);
        html = _sanitizer.Sanitize(html);
        var wordCount = string.IsNullOrWhiteSpace(markdown) ? 0 : markdown.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
        var readingTime = Math.Max(1, (int)Math.Ceiling(wordCount / 200d));
        return (html, readingTime);
    }
}
