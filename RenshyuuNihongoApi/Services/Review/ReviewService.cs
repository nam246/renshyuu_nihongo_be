using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using RenshyuuNihongoApi.Data;
using RenshyuuNihongoApi.DTOs;
using RenshyuuNihongoApi.DTOs.Review;
using ReviewModel = RenshyuuNihongoApi.Models.Shared.Review;

namespace RenshyuuNihongoApi.Services.Review;

public class ReviewService : IReviewService
{
    private const int MaxPageSize = 100;
    private readonly AppDbContext _context;
    private readonly ILogger<ReviewService> _logger;

    public ReviewService(AppDbContext context, ILogger<ReviewService> logger)
    {
        _context = context;
        _logger = logger;
    }

    private static readonly Expression<Func<ReviewModel, ReviewResponseDto>> ToResponse =
        b => new ReviewResponseDto
        {
            Id = b.Id,
            UserId = b.UserId,
            Vocabulary = b.Vocabulary == null
                ? null
                : new VocabularyResponseDto
                {
                    Id = b.Vocabulary.Id,
                    Word = b.Vocabulary.Word,
                    Kana = b.Vocabulary.Kana,
                    Romaji = b.Vocabulary.Romaji,
                    Meaning = b.Vocabulary.Meaning,
                    WordType = b.Vocabulary.WordType,
                    Level = b.Vocabulary.Level,
                    LessonId = b.Vocabulary.LessonId,
                    CreatedAt = b.Vocabulary.CreatedAt,
                    UpdatedAt = b.Vocabulary.UpdatedAt
                },
            Grammar = b.Grammar == null
                ? null
                : new GrammarResponseDto
                {
                    Id = b.Grammar.Id,
                    Pattern = b.Grammar.Pattern,
                    Structure = b.Grammar.Structure,
                    Meaning = b.Grammar.Meaning,
                    Explanation = b.Grammar.Explanation,
                    Notes = b.Grammar.Notes.Select(n => (string?)n.Description).ToList(),
                    Level = b.Grammar.Level,
                    LessonId = b.Grammar.LessonId,
                    CreatedAt = b.Grammar.CreatedAt,
                    UpdatedAt = b.Grammar.UpdatedAt
                },
            Kanji = b.Kanji == null
                ? null
                : new KanjiResponseDto
                {
                    Id = b.Kanji.Id,
                    Character = b.Kanji.Character,
                    SinoVi = b.Kanji.SinoVi,
                    OnYomi = b.Kanji.OnYomi,
                    KunYomi = b.Kanji.KunYomi,
                    Meaning = b.Kanji.Meaning,
                    Level = b.Kanji.Level,
                    StrokeCount = b.Kanji.StrokeCount,
                    LessonId = b.Kanji.LessonId,
                    CreatedAt = b.Kanji.CreatedAt,
                    UpdatedAt = b.Kanji.UpdatedAt
                }
        };

    public Task<PagedResultDto<ReviewResponseDto>> FindAllAsync(
        Guid userId,
        QueryParams queryParams,
        CancellationToken cancellationToken)
    {
        var query = _context.Reviews
            .AsNoTracking()
            .Where(b => b.UserId == userId);

        return FindPagedAsync(query, queryParams, cancellationToken);
    }

    public Task<PagedResultDto<ReviewResponseDto>> FindReviewedVocabularyAsync(
        Guid userId,
        QueryParams queryParams,
        CancellationToken cancellationToken)
    {
        var query = _context.Reviews
            .AsNoTracking()
            .Where(b => b.UserId == userId && b.VocabularyId != null);

        return FindPagedAsync(query, queryParams, cancellationToken);
    }

    public Task<PagedResultDto<ReviewResponseDto>> FindReviewedGrammarAsync(
        Guid userId,
        QueryParams queryParams,
        CancellationToken cancellationToken)
    {
        var query = _context.Reviews
            .AsNoTracking()
            .Where(b => b.UserId == userId && b.GrammarId != null);

        return FindPagedAsync(query, queryParams, cancellationToken);
    }

    public Task<PagedResultDto<ReviewResponseDto>> FindReviewedKanjiAsync(
        Guid userId,
        QueryParams queryParams,
        CancellationToken cancellationToken)
    {
        var query = _context.Reviews
            .AsNoTracking()
            .Where(b => b.UserId == userId && b.KanjiId != null);

        return FindPagedAsync(query, queryParams, cancellationToken);
    }

    public async Task<ReviewResponseDto> SaveVocabularyAsync(
        Guid userId,
        Guid vocabularyId,
        CancellationToken cancellationToken)
    {
        await EnsureUserExistsAsync(userId, cancellationToken);

        if (!await _context.Vocabularies.AnyAsync(v => v.Id == vocabularyId, cancellationToken))
        {
            throw new KeyNotFoundException($"Vocabulary with id {vocabularyId} not found");
        }

        if (await _context.Reviews.AnyAsync(
                b => b.UserId == userId && b.VocabularyId == vocabularyId,
                cancellationToken))
        {
            throw new InvalidOperationException($"Vocabulary with id {vocabularyId} is already bookmarked");
        }

        return await CreateReviewAsync(
            new ReviewModel { UserId = userId, VocabularyId = vocabularyId },
            cancellationToken);
    }

    public async Task<ReviewResponseDto> SaveGrammarAsync(
        Guid userId,
        Guid grammarId,
        CancellationToken cancellationToken)
    {
        await EnsureUserExistsAsync(userId, cancellationToken);

        if (!await _context.Grammars.AnyAsync(g => g.Id == grammarId, cancellationToken))
        {
            throw new KeyNotFoundException($"Grammar with id {grammarId} not found");
        }

        if (await _context.Reviews.AnyAsync(
                b => b.UserId == userId && b.GrammarId == grammarId,
                cancellationToken))
        {
            throw new InvalidOperationException($"Grammar with id {grammarId} is already bookmarked");
        }

        return await CreateReviewAsync(
            new ReviewModel { UserId = userId, GrammarId = grammarId },
            cancellationToken);
    }

    public async Task<ReviewResponseDto> SaveKanjiAsync(
        Guid userId,
        Guid kanjiId,
        CancellationToken cancellationToken)
    {
        await EnsureUserExistsAsync(userId, cancellationToken);

        if (!await _context.Kanjis.AnyAsync(k => k.Id == kanjiId, cancellationToken))
        {
            throw new KeyNotFoundException($"Kanji with id {kanjiId} not found");
        }

        if (await _context.Reviews.AnyAsync(
                b => b.UserId == userId && b.KanjiId == kanjiId,
                cancellationToken))
        {
            throw new InvalidOperationException($"Kanji with id {kanjiId} is already bookmarked");
        }

        return await CreateReviewAsync(
            new ReviewModel { UserId = userId, KanjiId = kanjiId },
            cancellationToken);
    }

    public async Task<bool> UnsaveAsync(
        Guid userId,
        Guid bookmarkId,
        CancellationToken cancellationToken)
    {
        var rowsAffected = await _context.Reviews
            .Where(b => b.UserId == userId && b.Id == bookmarkId)
            .ExecuteDeleteAsync(cancellationToken);

        return rowsAffected > 0;
    }

    public async Task<bool> UnsaveVocabularyAsync(
        Guid userId,
        Guid vocabularyId,
        CancellationToken cancellationToken)
    {
        var rowsAffected = await _context.Reviews
            .Where(b => b.UserId == userId && b.VocabularyId == vocabularyId)
            .ExecuteDeleteAsync(cancellationToken);

        return rowsAffected > 0;
    }

    public async Task<bool> UnsaveGrammarAsync(
        Guid userId,
        Guid grammarId,
        CancellationToken cancellationToken)
    {
        var rowsAffected = await _context.Reviews
            .Where(b => b.UserId == userId && b.GrammarId == grammarId)
            .ExecuteDeleteAsync(cancellationToken);

        return rowsAffected > 0;
    }

    public async Task<bool> UnsaveKanjiAsync(
        Guid userId,
        Guid kanjiId,
        CancellationToken cancellationToken)
    {
        var rowsAffected = await _context.Reviews
            .Where(b => b.UserId == userId && b.KanjiId == kanjiId)
            .ExecuteDeleteAsync(cancellationToken);

        return rowsAffected > 0;
    }

    private async Task<PagedResultDto<ReviewResponseDto>> FindPagedAsync(
        IQueryable<ReviewModel> query,
        QueryParams queryParams,
        CancellationToken cancellationToken)
    {
        var pageNumber = Math.Max(queryParams.PageNumber, 1);
        var pageSize = Math.Clamp(queryParams.PageSize, 1, MaxPageSize);

        var totalCount = await query.CountAsync(cancellationToken);

        var bookmarks = await query
            .OrderBy(b => b.CreatedAt)
            .ThenBy(b => b.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(ToResponse)
            .ToListAsync(cancellationToken);

        return new PagedResultDto<ReviewResponseDto>
        {
            Items = bookmarks,
            TotalCount = totalCount
        };
    }

    private async Task EnsureUserExistsAsync(Guid userId, CancellationToken cancellationToken)
    {
        if (!await _context.Users.AnyAsync(u => u.Id == userId, cancellationToken))
        {
            throw new KeyNotFoundException($"User with id {userId} not found");
        }
    }

    private async Task<ReviewResponseDto> CreateReviewAsync(
        ReviewModel review,
        CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        review.Id = Guid.NewGuid();
        review.CreatedAt = now;
        review.UpdatedAt = now;

        await _context.Reviews.AddAsync(review, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Created bookmark {ReviewId} for user {UserId}", review.Id, review.UserId);

        return await _context.Reviews
            .AsNoTracking()
            .Where(b => b.Id == review.Id)
            .Select(ToResponse)
            .FirstAsync(cancellationToken);
    }
}