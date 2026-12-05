namespace TeamFlow.Api.Dtos;

public class UpdateTaskRequest
{
    public string? Title {get; set;}
    public uint? Version { get; set; }
}