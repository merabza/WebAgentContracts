namespace WebAgentContracts.WebAgentProjectsApiContracts.V1.Responses;

//Download Html-ის პასუხი: გაცვლის ფაილსაცავში ატვირთული არქივის სახელი და ძველი არქივების გასასუფთავებელი ნიღაბი
public sealed class HtmlArchiveFileParameters
{
    // ReSharper disable once ConvertToPrimaryConstructor
    public HtmlArchiveFileParameters(string name, string prefix, string dateMask, string suffix)
    {
        Name = name;
        Prefix = prefix;
        DateMask = dateMask;
        Suffix = suffix;
    }

    public string Name { get; set; }
    public string Prefix { get; set; }
    public string DateMask { get; set; }
    public string Suffix { get; set; }
}
