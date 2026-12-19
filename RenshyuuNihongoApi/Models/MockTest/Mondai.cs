using RenshyuuNihongoApi.Models.Base;
using RenshyuuNihongoApi.Models.Shared;

namespace RenshyuuNihongoApi.Models.MockTest;

public class Mondai : BaseModel
{
    public Guid TestSectionId { get; set; }
    public required string Instruction { get; set; }
    public Guid MediaId { get; set; }
    public Media Media { get; set; } = null!;
    public int SortOrder { get; set; }
    public List<Question> Questions { get; set; } = [];
}