using RenshyuuNihongoApi.DTOs.MockTest;

namespace RenshyuuNihongoApi.Services.MockTest;

public interface IMockTestService
{
    Task<IReadOnlyList<MockTestResponseDto>> FindAllAsync(CancellationToken cancellationToken);
    Task<MockTestResponseDto> FindByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<QuestionResponseDto>> FindAllQuestionAsync(CancellationToken cancellationToken);
    Task<QuestionResponseDto> FindQuestionByIdAsync(Guid id, CancellationToken cancellationToken);
}