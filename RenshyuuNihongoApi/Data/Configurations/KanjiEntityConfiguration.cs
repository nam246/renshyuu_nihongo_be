using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RenshyuuNihongoApi.Enums;
using RenshyuuNihongoApi.Models;

namespace RenshyuuNihongoApi.Data.Configurations;

public class KanjiEntityConfiguration : IEntityTypeConfiguration<Kanji>
{
    // Timestamp cố định. KHÔNG dùng DateTime.UtcNow.
    private static readonly DateTime SeedTimestamp =
        new(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    // ID của record gốc (日), public để các config khác tham chiếu
    public static readonly Guid NichiKanjiId = new("d4e5f6a7-0000-0000-0000-000000000100");

    public void Configure(EntityTypeBuilder<Kanji> builder)
    {
        builder.HasKey(k => k.Id);

        builder.Property(k => k.Character).HasMaxLength(255).IsRequired();
        builder.Property(k => k.SinoVi).HasMaxLength(255).IsRequired();
        builder.Property(k => k.Meaning).HasMaxLength(255).IsRequired();
        builder.Property(k => k.StrokeCount).HasDefaultValue(0);
        builder.Property(k => k.Level)
            .HasConversion<string>()
            .HasDefaultValue(Level.N5)
            .HasSentinel(Level.N5);

        // Onyomi, Kunyomi: Npgsql tự map List<string> sang text[] NOT NULL

        builder.HasOne(k => k.Lesson)
            .WithMany(l => l.Kanjis)
            .HasForeignKey(k => k.LessonId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(GetSeedData());
    }

    public static Guid KanjiIdBySeedNumber(int n) => n switch
    {
        100 => NichiKanjiId,
        >= 1 and <= 47 => SeedId(n),
        _ => throw new ArgumentOutOfRangeException(nameof(n))
    };

    private static Guid SeedId(int n) =>
        new($"d4e5f6a7-0000-0000-0000-{n:D12}");

    private static Kanji Create(
        Guid id,
        string character,
        string sinoVi,
        List<string> onYomi,
        List<string> kunYomi,
        string meaning,
        Level level,
        int strokeCount,
        int lessonNumber) => new()
    {
        Id = id,
        Character = character,
        SinoVi = sinoVi,
        OnYomi = onYomi,
        KunYomi = kunYomi,
        Meaning = meaning,
        Level = level,
        StrokeCount = strokeCount,
        LessonId = LessonEntityConfiguration.LessonIdByNumber(lessonNumber),
        CreatedAt = SeedTimestamp,
        UpdatedAt = SeedTimestamp
    };

    private static Kanji Create(
        int n,
        string character,
        string sinoVi,
        List<string> onYomi,
        List<string> kunYomi,
        string meaning,
        Level level,
        int strokeCount,
        int lessonNumber) =>
        Create(SeedId(n), character, sinoVi, onYomi, kunYomi, meaning, level, strokeCount, lessonNumber);

    private static Kanji[] GetSeedData() =>
    [
        // ===== Record gốc (N5 - bài 1) =====
        Create(NichiKanjiId, "日", "ひ", ["ニチ"], ["ひ", "か"], "Ngày, mặt trời", Level.N5, 4, 1),

        // ===== N5 =====
        Create(1,  "月", "つき",   ["ゲツ", "ガツ"],     ["つき"],                           "Tháng, mặt trăng",  Level.N5, 4,  1),
        Create(2,  "火", "ひ",     ["カ"],               ["ひ"],                             "Lửa",               Level.N5, 4,  1),
        Create(3,  "水", "みず",   ["スイ"],             ["みず"],                           "Nước",              Level.N5, 4,  1),
        Create(4,  "木", "き",     ["モク", "ボク"],     ["き"],                             "Cây, gỗ",           Level.N5, 4,  1),
        Create(5,  "金", "かね",   ["キン", "コン"],     ["かね", "かな"],                   "Vàng, tiền",        Level.N5, 8,  1),
        Create(6,  "土", "つち",   ["ド", "ト"],         ["つち"],                           "Đất",               Level.N5, 3,  1),
        Create(7,  "人", "ひと",   ["ジン", "ニン"],     ["ひと"],                           "Người",             Level.N5, 2,  1),
        Create(8,  "山", "やま",   ["サン"],             ["やま"],                           "Núi",               Level.N5, 3,  2),
        Create(9,  "川", "かわ",   ["セン"],             ["かわ"],                           "Sông",              Level.N5, 3,  2),
        Create(10, "大", "おお",   ["ダイ", "タイ"],     ["おお(きい)"],                     "Lớn, to",           Level.N5, 3,  2),
        Create(11, "小", "ちい",   ["ショウ"],           ["ちい(さい)", "こ", "お"],         "Nhỏ",               Level.N5, 3,  2),
        Create(12, "学", "まな",   ["ガク"],             ["まな(ぶ)"],                       "Học",               Level.N5, 8,  3),
        Create(13, "生", "い",     ["セイ", "ショウ"],   ["い(きる)", "う(まれる)", "なま"], "Sống, sinh",        Level.N5, 5,  3),
        Create(14, "先", "さき",   ["セン"],             ["さき"],                           "Trước, tiên",       Level.N5, 6,  3),
        Create(15, "本", "ほん",   ["ホン"],             ["もと"],                           "Sách, gốc",         Level.N5, 5,  4),
        Create(16, "車", "くるま", ["シャ"],             ["くるま"],                         "Xe",                Level.N5, 7,  5),
        Create(17, "行", "い",     ["コウ", "ギョウ"],   ["い(く)", "おこな(う)"],           "Đi",                Level.N5, 6,  5),
        Create(18, "食", "た",     ["ショク"],           ["た(べる)", "く(う)"],             "Ăn",                Level.N5, 9,  6),
        Create(19, "飲", "の",     ["イン"],             ["の(む)"],                         "Uống",              Level.N5, 12, 6),
        Create(20, "見", "み",     ["ケン"],             ["み(る)"],                         "Nhìn, thấy",        Level.N5, 7,  6),

        // ===== N4 =====
        Create(21, "町", "まち",   ["チョウ"],           ["まち"],                           "Thị trấn, phố",     Level.N4, 7,  26),
        Create(22, "駅", "えき",   ["エキ"],             [],                                 "Ga tàu",            Level.N4, 14, 26),
        Create(23, "院", "いん",   ["イン"],             [],                                 "Viện, học viện",    Level.N4, 10, 27),
        Create(24, "病", "びょう", ["ビョウ", "ヘイ"],   ["や(む)", "やまい"],               "Bệnh",              Level.N4, 10, 27),
        Create(25, "運", "うん",   ["ウン"],             ["はこ(ぶ)"],                       "Vận chuyển, vận",   Level.N4, 12, 28),
        Create(26, "動", "うご",   ["ドウ"],             ["うご(く)"],                       "Động, chuyển động", Level.N4, 11, 28),
        Create(27, "英", "えい",   ["エイ"],             [],                                 "Anh (nước Anh)",    Level.N4, 8,  29),
        Create(28, "教", "おし",   ["キョウ"],           ["おし(える)"],                     "Dạy, giáo",         Level.N4, 11, 29),
        Create(29, "験", "けん",   ["ケン"],             [],                                 "Nghiệm, thi",       Level.N4, 18, 30),
        Create(30, "屋", "や",     ["オク"],             ["や"],                             "Nhà, cửa hàng",     Level.N4, 9,  30),

        // ===== N3 =====
        Create(31, "政", "せい",   ["セイ", "ショウ"],       ["まつりごと"],             "Chính trị",         Level.N3, 9,  51),
        Create(32, "経", "けい",   ["ケイ", "キョウ"],       ["へ(る)"],                 "Kinh, trải qua",    Level.N3, 11, 51),
        Create(33, "済", "さい",   ["サイ"],                 ["す(む)", "す(ます)"],     "Xong, cứu giúp",    Level.N3, 11, 52),
        Create(34, "理", "り",     ["リ"],                   [],                         "Lý, lẽ",            Level.N3, 11, 52),
        Create(35, "由", "ゆう",   ["ユウ", "ユ", "ユイ"],   ["よし"],                   "Lý do, nguyên do",  Level.N3, 5,  53),
        Create(36, "質", "しつ",   ["シツ", "シチ", "チ"],   [],                         "Chất, chất lượng",  Level.N3, 15, 53),
        Create(37, "決", "き",     ["ケツ"],                 ["き(める)", "き(まる)"],   "Quyết định",        Level.N3, 7,  54),
        Create(38, "持", "も",     ["ジ"],                   ["も(つ)"],                 "Cầm, mang, giữ",    Level.N3, 9,  54),

        // ===== N2 =====
        Create(39, "維", "い",     ["イ"],               [],                       "Duy (duy trì)",   Level.N2, 14, 71),
        Create(40, "影", "かげ",   ["エイ"],             ["かげ"],                 "Bóng, ảnh hưởng", Level.N2, 15, 71),
        Create(41, "響", "ひび",   ["キョウ"],           ["ひび(く)"],             "Vang, âm hưởng",  Level.N2, 20, 72),
        Create(42, "承", "しょう", ["ショウ"],           ["うけたまわ(る)"],       "Tiếp nhận, thừa", Level.N2, 8,  72),
        Create(43, "傾", "かたむ", ["ケイ"],             ["かたむ(く)"],           "Nghiêng, khuynh", Level.N2, 13, 73),

        // ===== N1 =====
        Create(44, "憂", "うれ",   ["ユウ"],             ["うれ(い)", "う(い)"],   "Lo, ưu",               Level.N1, 15, 91),
        Create(45, "趨", "すう",   ["スウ"],             [],                       "Xu hướng",             Level.N1, 17, 91),
        Create(46, "煩", "はん",   ["ハン", "ボン"],     ["わずら(わしい)"],       "Phiền, phức tạp",      Level.N1, 13, 92),
        Create(47, "瞬", "しゅん", ["シュン"],           ["またた(く)"],           "Chớp mắt, thoáng",     Level.N1, 18, 92),
    ];
}