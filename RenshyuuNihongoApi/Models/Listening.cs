using RenshyuuNihongoApi.Enums;
using RenshyuuNihongoApi.Models.Base;
using RenshyuuNihongoApi.Models.Shared;
using RenshyuuNihongoApi.Models.MockTest;

namespace RenshyuuNihongoApi.Models;

public class Listening : BaseModel
{
    public Level Level { get; set; }
    public Source Source { get; set; }
    public ICollection<Question> Questions { get; set; } = new List<Question>();
    public ICollection<Media> Medias { get; set; } = new List<Media>();
}