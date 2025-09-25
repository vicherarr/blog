using Portfolio.Api.Domain.Entities;
using Portfolio.Contracts;

namespace Portfolio.Api.Extensions;

public static class MappingExtensions
{
    public static ProjectDto ToDto(this Project project) => new(
        project.Id,
        project.Slug,
        project.Title,
        project.Summary,
        project.CaseStudyMarkdown,
        project.CaseStudyHtml,
        project.CoverImageUrl,
        project.Gallery.Select(g => g.Url).ToList(),
        project.TechStack.Select(t => t.Value).ToList(),
        project.Role,
        project.Duration,
        project.Outcomes,
        project.Metrics.ToDictionary(m => m.Key, m => m.Value),
        project.Links.ToDictionary(l => l.Key, l => l.Value),
        project.PublishedAt,
        project.Status);

    public static PostDto ToDto(this Post post) => new(
        post.Id,
        post.Slug,
        post.Title,
        post.Summary,
        post.ContentMarkdown,
        post.ContentHtml,
        post.CoverImageUrl,
        post.Tags.Select(t => t.Value).ToList(),
        post.PublishedAt,
        post.Status,
        post.ReadingTime);

    public static TalkDto ToDto(this Talk talk) => new(
        talk.Id,
        talk.Title,
        talk.Event,
        talk.Date,
        talk.Location,
        talk.SlideUrl,
        talk.VideoUrl);

    public static TestimonialDto ToDto(this Testimonial testimonial) => new(
        testimonial.Id,
        testimonial.AuthorName,
        testimonial.AuthorRole,
        testimonial.AvatarUrl,
        testimonial.Quote,
        testimonial.Link);

    public static SkillDto ToDto(this Skill skill) => new(
        skill.Id,
        skill.Name,
        skill.Area,
        skill.Level,
        skill.Years);

    public static TimelineItemDto ToDto(this TimelineItem item) => new(
        item.Id,
        item.Type,
        item.Title,
        item.Org,
        item.Start,
        item.End,
        item.Description);
}
