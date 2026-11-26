namespace BusinessCardProject.Client.Shared.session
{
    public record SessionInfo(string TokenId, DateTimeOffset CreatedAt, DateTimeOffset ExpiresAt, string UserAgent);
}