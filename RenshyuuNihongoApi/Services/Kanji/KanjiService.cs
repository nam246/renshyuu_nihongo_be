using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using RenshyuuNihongoApi.Data;
using RenshyuuNihongoApi.DTOs;

namespace RenshyuuNihongoApi.Services.Kanji;

public class KanjiService(AppDbContext context) : IKanjiService
{
    private const int MaxPageSize = 100;

    // Expression để EF Core dịch sang SQL (giống `select` trong Prisma)
    private static readonly Expression<Func<Models.Kanji, KanjiResponseDto>> ToResponse =
        k => new KanjiResponseDto
        {
            Id = k.Id,
            Character = k.Character,
            SinoVi = k.SinoVi,
            OnYomi = k.OnYomi,
            KunYomi = k.KunYomi,
            Meaning = k.Meaning,
            Level = k.Level,
            StrokeCount = k.StrokeCount,
            LessonId = k.LessonId,
            CreatedAt = k.CreatedAt,
            UpdatedAt = k.UpdatedAt
        };

    // Bản compile để map entity đã nằm trong bộ nhớ
    private static readonly Func<Models.Kanji, KanjiResponseDto> MapToResponse = ToResponse.Compile();

    public async Task<PagedResultDto<KanjiResponseDto>> FindAllAsync(
        QueryParams queryParams,
        CancellationToken cancellationToken)
    {
        var pageNumber = Math.Max(queryParams.PageNumber, 1);
        var pageSize = Math.Clamp(queryParams.PageSize, 1, MaxPageSize);

        var query = context.Kanjis.AsNoTracking();

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(k => k.CreatedAt)
            .ThenBy(k => k.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(ToResponse)
            .ToListAsync(cancellationToken);

        return new PagedResultDto<KanjiResponseDto>
        {
            Items = items,
            TotalCount = totalCount
        };
    }

    public async Task<KanjiResponseDto> FindByIdAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var kanji = await context.Kanjis
            .AsNoTracking()
            .Where(k => k.Id == id)
            .Select(ToResponse)
            .FirstOrDefaultAsync(cancellationToken);

        return kanji ?? throw new KeyNotFoundException($"Kanji with id {id} not found");
    }

    public async Task<KanjiResponseDto> CreateAsync(
        KanjiCreateDto dto,
        CancellationToken cancellationToken)
    {
        await EnsureLessonExistsAsync(dto.LessonId, cancellationToken);

        var now = DateTime.UtcNow;
        var kanji = new Models.Kanji
        {
            Character = dto.Character.Trim(),
            SinoVi = dto.SinoVi.Trim(),
            OnYomi = NormalizeReadings(dto.OnYomi),
            KunYomi = NormalizeReadings(dto.KunYomi),
            Meaning = dto.Meaning.Trim(),
            Level = dto.Level,
            StrokeCount = dto.StrokeCount,
            LessonId = dto.LessonId,
            CreatedAt = now,
            UpdatedAt = now
        };

        context.Kanjis.Add(kanji);
        await context.SaveChangesAsync(cancellationToken);

        return MapToResponse(kanji);
    }

    public async Task<KanjiResponseDto> UpdateAsync(
        Guid id,
        KanjiUpdateDto dto,
        CancellationToken cancellationToken)
    {
        var kanji = await context.Kanjis.FindAsync([id], cancellationToken)
            ?? throw new KeyNotFoundException($"Kanji with id {id} not found");

        await EnsureLessonExistsAsync(dto.LessonId, cancellationToken);

        kanji.Character = dto.Character.Trim();
        kanji.SinoVi = dto.SinoVi.Trim();
        kanji.OnYomi = NormalizeReadings(dto.OnYomi);
        kanji.KunYomi = NormalizeReadings(dto.KunYomi);
        kanji.Meaning = dto.Meaning.Trim();
        kanji.Level = dto.Level;
        kanji.StrokeCount = dto.StrokeCount;
        kanji.LessonId = dto.LessonId;
        kanji.UpdatedAt = DateTime.UtcNow;

        await context.SaveChangesAsync(cancellationToken);

        return MapToResponse(kanji);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var kanji = await context.Kanjis.FindAsync([id], cancellationToken);
        if (kanji is null)
        {
            return false;
        }

        context.Kanjis.Remove(kanji);
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private async Task EnsureLessonExistsAsync(Guid lessonId, CancellationToken cancellationToken)
    {
        if (!await context.Lessons.AnyAsync(l => l.Id == lessonId, cancellationToken))
        {
            throw new KeyNotFoundException($"Lesson with id {lessonId} not found");
        }
    }

    private static List<string> NormalizeReadings(IEnumerable<string> readings) =>
        readings
            .Where(r => !string.IsNullOrWhiteSpace(r))
            .Select(r => r.Trim())
            .Distinct()
            .ToList();
}