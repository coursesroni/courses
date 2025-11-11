namespace MindTraining.Domain.Entities;

public class NewsletterSubscriber : BaseEntity
{
    private NewsletterSubscriber()
    {
        // EF Core
    }

    public NewsletterSubscriber(
        string email,
        DateTime subscribedOn,
        bool confirmed,
        string? confirmToken,
        string slug)
    {
        Email = email;
        SubscribedOn = subscribedOn;
        Confirmed = confirmed;
        ConfirmToken = confirmToken;
        Slug = slug;
    }

    public string Email { get; set; } = string.Empty;

    public DateTime SubscribedOn { get; set; }

    public bool Confirmed { get; set; }

    public string? ConfirmToken { get; set; }

    public void Confirm()
    {
        Confirmed = true;
        ConfirmToken = null;
        MarkUpdated();
    }
}

