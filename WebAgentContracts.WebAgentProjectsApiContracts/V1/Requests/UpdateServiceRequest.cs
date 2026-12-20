using System.Collections.Generic;

namespace WebAgentContracts.WebAgentProjectsApiContracts.V1.Requests;

public sealed class UpdateServiceRequest
{
    public string? ProjectName { get; set; }
    public string? EnvironmentName { get; set; }
    public string? ServiceUserName { get; set; }
    public string? AppSettingsFileName { get; set; }
    public string? ProgramArchiveDateMask { get; set; }
    public string? ProgramArchiveExtension { get; set; }
    public string? ParametersFileDateMask { get; set; }
    public string? ParametersFileExtension { get; set; }
    public string? ServiceDescriptionSignature { get; set; }
    public string? ProjectDescription { get; set; }

    //firewall-ში გასახსნელი პორტები (SupportTools-ის ServerInfo-ს OpenPort); null ან ცარიელი სია ნიშნავს, რომ
    //არაფერი იხსნება
    public List<int>? PortsToOpen { get; set; }

    //პროგრამის არქივის სახელის ნაწილი (ServerInfo-ს SpaEnvMode); null ან ცარიელი ნიშნავს, რომ სახელში არ შედის
    public string? SpaEnvMode { get; set; }

    //აუცილებელი დაინსტალირება: false-ისას, თუ ბოლო ვერსია უკვე დაინსტალირებულია, ინსტალაცია არ ხდება და ბრუნდება
    //შეცდომა LatestVersionAlreadyInstalled
    public bool ForceInstall { get; set; }
}
