using RenshyuuNihongoApi.DTOs;
using RenshyuuNihongoApi.DTOs.Review;

namespace RenshyuuNihongoApi.Services.Review;

public interface IReviewService
{
    Task<PagedResultDto<ReviewResponseDto>> FindAllAsync(
        Guid userId,
        QueryParams queryParams,
        CancellationToken cancellationToken);

    Task<PagedResultDto<ReviewResponseDto>> FindReviewedVocabularyAsync(
        Guid userId,
        QueryParams queryParams,
        CancellationToken cancellationToken);

    Task<PagedResultDto<ReviewResponseDto>> FindReviewedGrammarAsync(
        Guid userId,
        QueryParams queryParams,
        CancellationToken cancellationToken);

    Task<PagedResultDto<ReviewResponseDto>> FindReviewedKanjiAsync(
        Guid userId,
        QueryParams queryParams,
        CancellationToken cancellationToken);

    Task<ReviewResponseDto> SaveVocabularyAsync(
        Guid userId,
        Guid vocabularyId,
        CancellationToken cancellationToken);

    Task<ReviewResponseDto> SaveGrammarAsync(
        Guid userId,
        Guid grammarId,
        CancellationToken cancellationToken);

    Task<ReviewResponseDto> SaveKanjiAsync(
        Guid userId,
        Guid kanjiId,
        CancellationToken cancellationToken);

    Task<bool> UnsaveAsync(
        Guid userId,
        Guid bookmarkId,
        CancellationToken cancellationToken);

    Task<bool> UnsaveVocabularyAsync(
        Guid userId,
        Guid vocabularyId,
        CancellationToken cancellationToken);

    Task<bool> UnsaveGrammarAsync(
        Guid userId,
        Guid grammarId,
        CancellationToken cancellationToken);

    Task<bool> UnsaveKanjiAsync(
        Guid userId,
        Guid kanjiId,
        CancellationToken cancellationToken);
}
