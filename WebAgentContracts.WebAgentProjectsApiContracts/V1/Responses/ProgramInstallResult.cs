namespace WebAgentContracts.WebAgentProjectsApiContracts.V1.Responses;

//პროგრამის (ან სერვისის) ინსტალაციის პასუხი: დაინსტალირებული ვერსია და AlreadyInstalled, როცა აუცილებელი
//დაინსტალირების გარეშე არქივის ვერსია უკვე დაინსტალირებული აღმოჩნდა და ინსტალაცია არ მოხდა (SupportTools#35)
public sealed class ProgramInstallResult
{
    // ReSharper disable once ConvertToPrimaryConstructor
    public ProgramInstallResult(string version, bool alreadyInstalled)
    {
        Version = version;
        AlreadyInstalled = alreadyInstalled;
    }

    public string Version { get; set; }
    public bool AlreadyInstalled { get; set; }
}
