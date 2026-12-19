using RenshyuuNihongoApi.Enums;
using RenshyuuNihongoApi.Models.Base;

namespace RenshyuuNihongoApi.Models.MockTest;

public class MockTest : BaseModel
{
    public Level Level { get; set; }
    public List<TestSection> Sections { get; set; } = [];
}
