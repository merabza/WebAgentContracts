namespace WebAgentContracts.WebAgentProjectsApiContracts.V1.Requests;

public sealed class UpdateHtmlRequest
{
    public string? ProjectName { get; set; }
    public string? EnvironmentName { get; set; }

    //სერვერზე ფოლდერი, რომელშიც html ფაილები სრული სარკით გაიშლება (მაგ. /home/corpora/public_html)
    public string? HtmlDeployFolder { get; set; }
    public string? ArchiveDateMask { get; set; }
    public string? ArchiveExtension { get; set; }
}
