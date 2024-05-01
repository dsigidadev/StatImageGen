namespace StatImageGen.Api.Core.Domain;

public class UserTemplates
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public long TemplateId { get; set; }
    public Template? Template { get; set; }
    public bool Current { get; set; }

    public void IsCurrent(bool value) => Current = value;

    public static UserTemplates Create(long userId, long templateId, bool current)
    {
        return new UserTemplates()
        {
            TemplateId = templateId,
            UserId = userId,
            Current = current
        };
    }
}
