using RenshyuuNihongoApi.Models.Base;

namespace RenshyuuNihongoApi.Models.Shared;

public class Media : BaseModel
{
    public string Url { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
    public string MimeType { get; set; } = string.Empty;
    public int Size { get; set; }
}