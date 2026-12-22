namespace WebAgentContracts.WebAgentProjectsApiContracts.V1.Requests;

public sealed class TurnOnMaintenancePageRequest
{
    //საიტის დომენი (მაგ. app.grammar.ge), nginx-ის კონფიგურაციის ფაილის სახელი {SiteDomain}.conf
    public string? SiteDomain { get; set; }

    //დროებითი გვერდის (index.html) სრული ტექსტი. გვერდი ერთი ფაილია: სტილები და სურათები თვითონ უნდა ჰქონდეს
    public string? PageContent { get; set; }
}
