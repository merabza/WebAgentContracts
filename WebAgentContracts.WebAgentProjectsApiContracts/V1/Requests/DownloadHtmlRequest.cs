namespace WebAgentContracts.WebAgentProjectsApiContracts.V1.Requests;

//Download Html: სერვერზე HtmlDeployFolder-ის შიგთავსი zip-დება და გაცვლის ფაილსაცავში იტვირთება
public sealed class DownloadHtmlRequest
{
    public string? ProjectName { get; set; }
    public string? EnvironmentName { get; set; }

    //სერვერზე ფოლდერი, რომლის შიგთავსიც უნდა დაარქივდეს (მაგ. /home/corpora/public_html)
    public string? HtmlDeployFolder { get; set; }
    public string? ArchiveDateMask { get; set; }
    public string? ArchiveExtension { get; set; }
    public string? UploadTempExtension { get; set; }
}
