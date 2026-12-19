using RenshyuuNihongoApi.Enums;
using RenshyuuNihongoApi.Models.Base;
using RenshyuuNihongoApi.Models.Shared;

namespace RenshyuuNihongoApi.Models.MockTest;

public class Question : BaseModel
{
    public Guid MondaiId { get; set; }
    public Guid? ParentId { get; set; }
    public string? Content { get; set; }
    public string[] Options { get; set; } = [];
    public int? CorrectOption { get; set; }
    public Media? Media { get; set; }
    public int SortOrder { get; set; }
    public List<Question> Children { get; set; } = [];
}