namespace WebAgentContracts.WebAgentProjectsApiContracts.V1.Requests;

public sealed class ProjectUpdateRequest
{
    public string? ProjectName { get; set; }
    public string? EnvironmentName { get; set; }
    public string? ProgramArchiveDateMask { get; set; }
    public string? ProgramArchiveExtension { get; set; }
    public string? ParametersFileDateMask { get; set; }
    public string? ParametersFileExtension { get; set; }

    //პროგრამის არქივის სახელის ნაწილი (ServerInfo-ს SpaEnvMode); null ან ცარიელი ნიშნავს, რომ სახელში არ შედის
    public string? SpaEnvMode { get; set; }

    //აუცილებელი დაინსტალირება: false-ისას, თუ ბოლო ვერსია უკვე დაინსტალირებულია, ინსტალაცია არ ხდება და ბრუნდება
    //შეცდომა LatestVersionAlreadyInstalled
    public bool ForceInstall { get; set; }
}
