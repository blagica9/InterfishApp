using Interfish.Domain.Domain;

namespace Interfish.Domain;

public class EmailMessage : BaseEntity
{
    public string? MailTo { get; set; }
    public string? Subject { get; set; }
    public string? Content { get; set; }
    public Boolean Status { get; set; }
}
