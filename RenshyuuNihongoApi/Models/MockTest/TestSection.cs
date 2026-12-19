using RenshyuuNihongoApi.Models.Base;

namespace RenshyuuNihongoApi.Models.MockTest;

public class TestSection:  BaseModel
{
    public Guid MockTestId { get; set; }
    public required string Title { get; set; }
    public int SortOrder { get; set; }
    public List<Mondai> Mondai { get; set; } = [];
}