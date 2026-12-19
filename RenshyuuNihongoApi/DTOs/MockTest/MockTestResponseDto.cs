using RenshyuuNihongoApi.Enums;

namespace RenshyuuNihongoApi.DTOs.MockTest;

/// <summary>A mock test and its sections, without answer keys.</summary>
public class MockTestResponseDto
{
    public Guid Id { get; set; }
    public Level Level { get; set; }
    public ICollection<TestSectionResponseDto> TestSections { get; set; } = [];
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

/// <summary>A section within a mock test.</summary>
public class TestSectionResponseDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public ICollection<MondaiResponseDto> Mondai { get; set; } = [];
}

/// <summary>A question group and its questions.</summary>
public class MondaiResponseDto
{
    public Guid Id { get; set; }
    public string Instruction { get; set; } = string.Empty;
    public Guid MediaId { get; set; }
    public MediaResponseDto? Media { get; set; }
    public int SortOrder { get; set; }
    public List<QuestionResponseDto> Questions { get; set; } = [];
}

/// <summary>A question without its correct answer.</summary>
public class QuestionResponseDto
{
    public Guid Id { get; set; }
    public Guid MondaiId { get; set; }
    public Guid? ParentId { get; set; }
    public string? Content { get; set; }
    public string[] Options { get; set; } = [];
    public Guid? MediaId { get; set; }
    public MediaResponseDto? Media { get; set; }
    public int SortOrder { get; set; }
    public List<QuestionResponseDto> Children { get; set; } = [];
}

/// <summary>Public media metadata.</summary>
public class MediaResponseDto
{
    public Guid Id { get; set; }
    public string Url { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string MimeType { get; set; } = string.Empty;
}