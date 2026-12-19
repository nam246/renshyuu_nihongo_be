using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using RenshyuuNihongoApi.Data;
using RenshyuuNihongoApi.DTOs;
using RenshyuuNihongoApi.Models;

namespace RenshyuuNihongoApi.Services.Grammar;

public class GrammarService : IGrammarService
{
    private const int MaxPageSize = 100;

    private readonly AppDbContext _context;
    private readonly ILogger<GrammarService> _logger;

    public GrammarService(AppDbContext context, ILogger<GrammarService> logger)
    {
        _context = context;
        _logger = logger;
    }

    private static readonly Expression<Func<Models.Grammar, GrammarResponseDto>> ToResponse =
        g => new GrammarResponseDto
        {
            Id = g.Id,
            Pattern = g.Pattern,
            Structure = g.Structure,
            Meaning = g.Meaning,
            Explanation = g.Explanation,
            Notes = g.Notes.Select(n => (string?)n.Description).ToList(),
            Level = g.Level,
            LessonId = g.LessonId,
            CreatedAt = g.CreatedAt,
            UpdatedAt = g.UpdatedAt
        };

    private static readonly Func<Models.Grammar, GrammarResponseDto> MapToResponse = ToResponse.Compile();

    public async Task<GrammarResponseDto> FindByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var grammar = await _context.Grammars
            .AsNoTracking()
            .Where(g => g.Id == id)
            .Select(ToResponse)
            .FirstOrDefaultAsync(cancellationToken);

        return grammar ?? throw new KeyNotFoundException($"Grammar with id {id} not found");
    }

    public async Task<GrammarResponseDto> CreateAsync(GrammarCreateDto dto, CancellationToken cancellationToken)
    {
        await EnsureLessonExistsAsync(dto.LessonId, cancellationToken);

        var now = DateTime.UtcNow;
        var newGrammar = new Models.Grammar
        {
            Id = Guid.NewGuid(),
            Pattern = dto.Pattern.Trim(),
            Structure = dto.Structure.Trim(),
            Meaning = dto.Meaning.Trim(),
            Explanation = dto.Explanation?.Trim(),
            Level = dto.Level,
            LessonId = dto.LessonId,
            CreatedAt = now,
            UpdatedAt = now,
            Examples = new List<Example>()
        };

        await _context.Grammars.AddAsync(newGrammar, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Created grammar {GrammarId}", newGrammar.Id);

        return MapToResponse(newGrammar);
    }

    public async Task<PagedResultDto<GrammarResponseDto>> FindAllAsync(
        GrammarQueryParams queryParams,
        CancellationToken cancellationToken)
    {
        var pageNumber = Math.Max(queryParams.PageNumber, 1);
        var pageSize = Math.Clamp(queryParams.PageSize, 1, MaxPageSize);

        var query = _context.Grammars.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(queryParams.SearchTerm))
        {
            var search = queryParams.SearchTerm.Trim();
            query = query.Where(g =>
                g.Pattern.Contains(search) ||
                g.Structure.Contains(search) ||
                g.Meaning.Contains(search));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var grammars = await query
            .OrderBy(g => g.CreatedAt)
            .ThenBy(g => g.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(ToResponse)
            .ToListAsync(cancellationToken);

        return new PagedResultDto<GrammarResponseDto>
        {
            Items = grammars,
            TotalCount = totalCount
        };
    }

    public async Task<GrammarUpdateDto> UpdateAsync(Guid id, GrammarUpdateDto dto, CancellationToken cancellationToken)
    {
        var grammar = await _context.Grammars.FirstOrDefaultAsync(v => v.Id == id, cancellationToken)
                      ?? throw new KeyNotFoundException($"Grammar with id {id} not found");

        if (dto.LessonId != Guid.Empty && dto.LessonId != grammar.LessonId)
        {
            await EnsureLessonExistsAsync(dto.LessonId, cancellationToken);
            grammar.LessonId = dto.LessonId;
        }

        grammar.Pattern = dto.Pattern?.Trim() ?? grammar.Pattern;
        grammar.Structure = dto.Structure?.Trim() ?? grammar.Structure;
        grammar.Meaning = dto.Meaning?.Trim() ?? grammar.Meaning;
        grammar.Explanation = dto.Explanation?.Trim();
        grammar.Level = dto.Level;
        grammar.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return dto;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var rowAffected = await _context.Grammars
            .Where(g => g.Id == id)
            .ExecuteDeleteAsync(cancellationToken);

        return rowAffected > 0;
    }

    private async Task EnsureLessonExistsAsync(Guid lessonId, CancellationToken cancellationToken)
    {
        if (!await _context.Lessons.AnyAsync(l => l.Id == lessonId, cancellationToken))
        {
            throw new KeyNotFoundException($"Lesson with id {lessonId} not found");
        }
    }
}