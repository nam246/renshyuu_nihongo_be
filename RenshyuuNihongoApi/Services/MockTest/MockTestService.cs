using Microsoft.EntityFrameworkCore;
using RenshyuuNihongoApi.Data;
using RenshyuuNihongoApi.DTOs.MockTest;
using RenshyuuNihongoApi.Models.MockTest;

namespace RenshyuuNihongoApi.Services.MockTest;

public class MockTestService : IMockTestService
{
    private readonly AppDbContext _dbContext;
    private readonly ILogger<MockTestService> _logger;

    public MockTestService(AppDbContext dbContext, ILogger<MockTestService> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<IReadOnlyList<MockTestResponseDto>> FindAllAsync(CancellationToken cancellationToken)
    {
        var mockTests = await _dbContext.MockTests
            .AsNoTracking()
            .Include(test => test.Sections)
                .ThenInclude(section => section.Mondai)
                    .ThenInclude(mondai => mondai.Media)
            .Include(test => test.Sections)
                .ThenInclude(section => section.Mondai)
                    .ThenInclude(mondai => mondai.Questions)
                        .ThenInclude(question => question.Media)
            .OrderBy(test => test.Level)
            .ToListAsync(cancellationToken);

        return mockTests.Select(MapMockTest).ToList();
    }

    public async Task<MockTestResponseDto> FindByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var mockTest = await _dbContext.MockTests
            .AsNoTracking()
            .Include(test => test.Sections)
                .ThenInclude(section => section.Mondai)
                    .ThenInclude(mondai => mondai.Media)
            .Include(test => test.Sections)
                .ThenInclude(section => section.Mondai)
                    .ThenInclude(mondai => mondai.Questions)
                        .ThenInclude(question => question.Media)
            .SingleOrDefaultAsync(test => test.Id == id, cancellationToken);

        if (mockTest is null)
        {
            _logger.LogWarning("Mock test with Id {Id} not found", id);
            throw new KeyNotFoundException($"Mock test with Id {id} not found");
        }

        return MapMockTest(mockTest);
    }

    public async Task<IReadOnlyList<QuestionResponseDto>> FindAllQuestionAsync(
        CancellationToken cancellationToken)
    {
        var questions = await _dbContext.Questions
            .AsNoTracking()
            .Include(question => question.Media)
            .OrderBy(question => question.MondaiId)
            .ThenBy(question => question.SortOrder)
            .ToListAsync(cancellationToken);

        return MapQuestions(questions.Where(question => question.ParentId is null), questions);
    }

    public async Task<QuestionResponseDto> FindQuestionByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var question = await _dbContext.Questions
            .AsNoTracking()
            .Include(item => item.Media)
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (question is null)
        {
            _logger.LogWarning("Question with Id {Id} not found", id);
            throw new KeyNotFoundException($"Question with Id {id} not found");
        }

        var questions = await _dbContext.Questions
            .AsNoTracking()
            .Include(item => item.Media)
            .Where(item => item.MondaiId == question.MondaiId)
            .OrderBy(item => item.SortOrder)
            .ToListAsync(cancellationToken);

        return MapQuestion(question, questions.ToLookup(item => item.ParentId));
    }

    private static MockTestResponseDto MapMockTest(
        RenshyuuNihongoApi.Models.MockTest.MockTest mockTest) =>
        new()
        {
            Id = mockTest.Id,
            Level = mockTest.Level,
            CreatedAt = mockTest.CreatedAt,
            UpdatedAt = mockTest.UpdatedAt,
            TestSections = mockTest.Sections
                .OrderBy(section => section.SortOrder)
                .Select(section => new TestSectionResponseDto
                {
                    Id = section.Id,
                    Title = section.Title,
                    SortOrder = section.SortOrder,
                    Mondai = section.Mondai
                        .OrderBy(mondai => mondai.SortOrder)
                        .Select(mondai => new MondaiResponseDto
                        {
                            Id = mondai.Id,
                            Instruction = mondai.Instruction,
                            MediaId = mondai.MediaId,
                            Media = mondai.Media is null ? null : MapMedia(mondai.Media),
                            SortOrder = mondai.SortOrder,
                            Questions = MapQuestions(
                                mondai.Questions.Where(question => question.ParentId is null),
                                mondai.Questions)
                        })
                        .ToList()
                })
                .ToList()
        };

    private static List<QuestionResponseDto> MapQuestions(
        IEnumerable<Question> roots,
        IEnumerable<Question> questions)
    {
        var lookup = questions.ToLookup(question => question.ParentId);
        return roots
            .OrderBy(question => question.SortOrder)
            .Select(question => MapQuestion(question, lookup))
            .ToList();
    }

    private static QuestionResponseDto MapQuestion(
        Question question,
        ILookup<Guid?, Question> childrenByParent) =>
        new()
        {
            Id = question.Id,
            MondaiId = question.MondaiId,
            ParentId = question.ParentId,
            Content = question.Content,
            Options = question.Options,
            MediaId = question.Media?.Id,
            Media = question.Media is null ? null : MapMedia(question.Media),
            SortOrder = question.SortOrder,
            Children = childrenByParent[question.Id]
                .OrderBy(child => child.SortOrder)
                .Select(child => MapQuestion(child, childrenByParent))
                .ToList()
        };

    private static MediaResponseDto MapMedia(RenshyuuNihongoApi.Models.Shared.Media media) =>
        new()
        {
            Id = media.Id,
            Url = media.Url,
            Name = media.Name,
            MimeType = media.MimeType
        };
}
