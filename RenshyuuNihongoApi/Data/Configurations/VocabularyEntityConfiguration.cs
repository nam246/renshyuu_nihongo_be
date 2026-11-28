using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RenshyuuNihongoApi.Models;
using RenshyuuNihongoApi.Enums;

namespace RenshyuuNihongoApi.Data.Configurations;

public class VocabularyEntityConfiguration : IEntityTypeConfiguration<Vocabulary>
{
    // Timestamp cố định. KHÔNG dùng DateTime.UtcNow, vì mỗi lần build model sẽ đổi
    // và EF sẽ báo "pending model changes" / sinh migration thừa.
    private static readonly DateTime SeedTimestamp =
        new(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    // ID của 3 record gốc (public để ExampleEntityConfiguration tham chiếu được)
    public static readonly Guid WatashiId = new("c3d4e5f6-0000-0000-0000-000000000101");
    public static readonly Guid AnataId   = new("c3d4e5f6-0000-0000-0000-000000000102");
    public static readonly Guid TaberuId  = new("c3d4e5f6-0000-0000-0000-000000000103");

    public void Configure(EntityTypeBuilder<Vocabulary> entity)
    {
        /*
         * Loai bo .HasColumnName() vì o Program.cs đã có options.UseNpgsql(connectionString).UseSnakeCaseNamingConvention()
         */

        entity.HasKey(v => v.Id);

        entity.Property(v => v.Id).HasDefaultValueSql("gen_random_uuid()").IsRequired();
        entity.Property(v => v.Word).HasMaxLength(255).IsRequired();
        entity.Property(v => v.Kana).HasMaxLength(255).IsRequired();
        entity.Property(v => v.Romaji).HasMaxLength(255).IsRequired();
        entity.Property(v => v.Meaning).HasMaxLength(255).IsRequired();
        entity.Property(v => v.WordType).HasConversion<string>().HasDefaultValue(WordType.OTHER).HasSentinel(WordType.OTHER);
        entity.Property(v => v.Level).HasConversion<string>().HasDefaultValue(Level.N5).HasSentinel(Level.N5);
        entity.Property(v => v.LessonId);
        entity.Property(v => v.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP").IsRequired();
        entity.Property(v => v.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP").IsRequired();

        entity.HasIndex(v => v.LessonId)
            .HasDatabaseName("IX_vocabulary_lesson_id");

        // Relationships
        entity.HasOne(v => v.Lesson)
            .WithMany(l => l.Vocabularies)
            .HasForeignKey(v => v.LessonId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull)
            .HasConstraintName("FK_vocabulary_lesson_id");

        entity.HasMany(v => v.Examples)
            .WithOne(e => e.Vocabulary)
            .HasForeignKey(e => e.VocabularyId)
            .OnDelete(DeleteBehavior.Cascade);

        // Seed data
        entity.HasData(GetSeedData());
    }
    
    public static Guid VocabularyIdBySeedNumber(int n) => n switch
    {
        101 => WatashiId,
        102 => AnataId,
        103 => TaberuId,
        >= 1 and <= 43 => SeedId(n),
        _ => throw new ArgumentOutOfRangeException(nameof(n))
    };

    private static Guid SeedId(int n) =>
        new($"c3d4e5f6-0000-0000-0000-{n:D12}");

    private static Vocabulary Create(
        Guid id,
        string word,
        string kana,
        string romaji,
        string meaning,
        WordType wordType,
        Level level,
        int lessonNumber) => new()
    {
        Id = id,
        Word = word,
        Kana = kana,
        Romaji = romaji,
        Meaning = meaning,
        WordType = wordType,
        Level = level,
        LessonId = LessonEntityConfiguration.LessonIdByNumber(lessonNumber),
        CreatedAt = SeedTimestamp,
        UpdatedAt = SeedTimestamp
    };

    private static Vocabulary Create(
        int n,
        string word,
        string kana,
        string romaji,
        string meaning,
        WordType wordType,
        Level level,
        int lessonNumber) =>
        Create(SeedId(n), word, kana, romaji, meaning, wordType, level, lessonNumber);

    private static Vocabulary[] GetSeedData() =>
    [
        // ===== Record gốc (N5 - bài 1) =====
        Create(WatashiId, "私",    "わたし", "watashi", "Tôi",  WordType.PRONOUN, Level.N5, 1),
        Create(AnataId,   "あなた", "あなた", "anata",   "Bạn",  WordType.PRONOUN, Level.N5, 1),
        Create(TaberuId,  "食べる", "たべる", "taberu",  "Ăn",   WordType.VERB,    Level.N5, 1),

        // ===== N5 =====
        Create(1,  "学生",   "がくせい",     "gakusei",     "Học sinh, sinh viên",   WordType.NOUN,        Level.N5, 1),
        Create(2,  "先生",   "せんせい",     "sensei",      "Giáo viên",             WordType.NOUN,        Level.N5, 1),
        Create(3,  "会社員", "かいしゃいん", "kaishain",    "Nhân viên công ty",     WordType.NOUN,        Level.N5, 1),
        Create(4,  "本",     "ほん",         "hon",         "Sách",                  WordType.NOUN,        Level.N5, 2),
        Create(5,  "鞄",     "かばん",       "kaban",       "Cặp, túi xách",         WordType.NOUN,        Level.N5, 2),
        Create(6,  "時計",   "とけい",       "tokei",       "Đồng hồ",               WordType.NOUN,        Level.N5, 2),
        Create(7,  "ここ",   "ここ",         "koko",        "Ở đây",                 WordType.PRONOUN,     Level.N5, 3),
        Create(8,  "学校",   "がっこう",     "gakkou",      "Trường học",            WordType.NOUN,        Level.N5, 3),
        Create(9,  "いくら", "いくら",       "ikura",       "Bao nhiêu (giá tiền)",  WordType.PRONOUN,     Level.N5, 3),
        Create(10, "今日",   "きょう",       "kyou",        "Hôm nay",               WordType.NOUN,        Level.N5, 4),
        Create(11, "起きる", "おきる",       "okiru",       "Thức dậy",              WordType.VERB,        Level.N5, 4),
        Create(12, "勉強",   "べんきょう",   "benkyou",     "Việc học",              WordType.NOUN,        Level.N5, 4),
        Create(13, "行く",   "いく",         "iku",         "Đi",                    WordType.VERB,        Level.N5, 5),
        Create(14, "飲む",   "のむ",         "nomu",        "Uống",                  WordType.VERB,        Level.N5, 6),
        Create(15, "見る",   "みる",         "miru",        "Xem, nhìn",             WordType.VERB,        Level.N5, 6),
        Create(16, "欲しい", "ほしい",       "hoshii",      "Muốn có",               WordType.I_ADJECTIVE, Level.N5, 13),
        Create(17, "書く",   "かく",         "kaku",        "Viết",                  WordType.VERB,        Level.N5, 14),

        // ===== N4 =====
        Create(18, "見つける", "みつける",   "mitsukeru",   "Tìm thấy",              WordType.VERB,        Level.N4, 26),
        Create(19, "片付ける", "かたづける", "katazukeru",  "Dọn dẹp",               WordType.VERB,        Level.N4, 26),
        Create(20, "できる",   "できる",     "dekiru",      "Có thể, làm được",      WordType.VERB,        Level.N4, 27),
        Create(21, "壁",       "かべ",       "kabe",        "Bức tường",             WordType.NOUN,        Level.N4, 28),
        Create(22, "趣味",     "しゅみ",     "shumi",       "Sở thích",              WordType.NOUN,        Level.N4, 28),
        Create(23, "続ける",   "つづける",   "tsuzukeru",   "Tiếp tục",              WordType.VERB,        Level.N4, 28),
        Create(24, "届ける",   "とどける",   "todokeru",    "Giao, chuyển đến",      WordType.VERB,        Level.N4, 29),
        Create(25, "壊れる",   "こわれる",   "kowareru",    "Bị hỏng",               WordType.VERB,        Level.N4, 29),
        Create(26, "準備",     "じゅんび",   "junbi",       "Chuẩn bị",              WordType.NOUN,        Level.N4, 30),
        Create(27, "経験",     "けいけん",   "keiken",      "Kinh nghiệm",           WordType.NOUN,        Level.N4, 30),

        // ===== N3 =====
        Create(28, "状況",     "じょうきょう", "joukyou",   "Tình hình, hoàn cảnh",  WordType.NOUN,        Level.N3, 51),
        Create(29, "環境",     "かんきょう",   "kankyou",   "Môi trường",            WordType.NOUN,        Level.N3, 51),
        Create(30, "増える",   "ふえる",       "fueru",     "Tăng lên",              WordType.VERB,        Level.N3, 52),
        Create(31, "減る",     "へる",         "heru",      "Giảm đi",               WordType.VERB,        Level.N3, 52),
        Create(32, "確認",     "かくにん",     "kakunin",   "Xác nhận",              WordType.NOUN,        Level.N3, 53),
        Create(33, "柔らかい", "やわらかい",   "yawarakai", "Mềm, mềm mại",          WordType.NA_ADJECTIVE, Level.N3, 53),
        Create(34, "だんだん", "だんだん",     "dandan",    "Dần dần",               WordType.ADVERB,      Level.N3, 54),
        Create(35, "相談",     "そうだん",     "soudan",    "Bàn bạc, tư vấn",       WordType.NOUN,        Level.N3, 54),

        // ===== N2 =====
        Create(36, "維持",   "いじ",         "iji",          "Duy trì",                WordType.NOUN,        Level.N2, 71),
        Create(37, "把握",   "はあく",       "haaku",        "Nắm bắt, hiểu rõ",       WordType.NOUN,        Level.N2, 71),
        Create(38, "著しい", "いちじるしい", "ichijirushii", "Đáng kể, rõ rệt",        WordType.I_ADJECTIVE, Level.N2, 72),
        Create(39, "招く",   "まねく",       "maneku",       "Mời, gây ra",            WordType.VERB,        Level.N2, 72),
        Create(40, "偏る",   "かたよる",     "katayoru",     "Thiên lệch, nghiêng về", WordType.VERB,        Level.N2, 73),

        // ===== N1 =====
        Create(41, "煩雑", "はんざつ", "hanzatsu", "Phức tạp, rườm rà", WordType.NA_ADJECTIVE, Level.N1, 91),
        Create(42, "憂慮", "ゆうりょ", "yuuryo",   "Lo ngại, lo lắng",   WordType.NOUN,         Level.N1, 91),
        Create(43, "趨勢", "すうせい", "suusei",   "Xu thế, xu hướng",   WordType.NOUN,         Level.N1, 92),
    ];
}