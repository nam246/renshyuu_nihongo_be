namespace RenshyuuNihongoApi.Services.Bookmark;

public interface IBookmarkService
{
    Task FindAllAsync(Guid userId, CancellationToken cancellationToken);
    Task SaveAsync(CancellationToken cancellationToken);
    Task UnsaveAsync(CancellationToken cancellationToken);
    Task FindBookmarkedVocabularyAsync(Guid id, CancellationToken cancellationToken);
    Task FindBookmarkedGrammarAsync(Guid id, CancellationToken cancellationToken);
    Task FindBookmarkedKanjiAsync(Guid id, CancellationToken cancellationToken);
}