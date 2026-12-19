using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RenshyuuNihongoApi.Models.MockTest;
using RenshyuuNihongoApi.Enums;

// thêm using namespace chứa các entity của bạn
public static class MockTestSeed
{
    // kind: 1 = test, 2 = section, 3 = mondai, 4 = question
    private static Guid Id(int kind, int n) => Guid.Parse($"{kind}0000000-0000-0000-0000-{n:D12}");

    public static readonly MockTest[] Tests =
    [
        new() { Id = Id(1, 1), Level = Level.N3 }
    ];

    public static readonly TestSection[] Sections =
    [
        new() { Id = Id(2, 1), MockTestId = Id(1, 1), SortOrder = 0, Title = "N3 言語知識(文字・語彙)30 分" },
        new() { Id = Id(2, 2), MockTestId = Id(1, 1), SortOrder = 1, Title = "N3 言語知識(文法)・読解 60 分" }
    ];

    public static readonly Mondai[] Mondai =
    [
        M(1, section: 1, order: 0, "問題I: __の言葉の読み方として最もよいものを、1・2・3・4から一つ選びなさい。"),
        M(2, section: 1, order: 1, "問題II: __の言葉を漢字で書くとき、最もよいものを、1・2・3・4から一つ選びなさい。"),
        M(3, section: 2, order: 0, "問題I: ( )に何を入れますか。1・2・3・4から一番いいものを一つ選んでください。"),
        M(4, section: 2, order: 1, "問題II: 次の文の ★ に最もよいものを、1・2・3・4から一つ選びなさい。"),
        M(5, section: 2, order: 2, "問題III: 次の文章を読んで、質問に答えなさい。")
    ];

    public static readonly Question[] Questions =
    [
        Q(1, mondai: 1, order: 0, "[1] このスープは少し<u>薄い</u>ですね。", 2,
            "1 あつい", "2 うすい", "3 こい", "4 ぬるい"),
        Q(2, mondai: 1, order: 1, "[2] 駅までの道を<u>覚えて</u>いますか。", 1,
            "1 おぼえて", "2 かぞえて", "3 こたえて", "4 ふえて"),

        Q(3, mondai: 2, order: 0, "[1] 毎朝、公園を<u>さんぽ</u>しています。", 1,
            "1 散歩", "2 参歩", "3 散走", "4 賛歩"),
        Q(4, mondai: 2, order: 1, "[2] 会議の時間を<u>へんこう</u>します。", 3,
            "1 変向", "2 返更", "3 変更", "4 編更"),

        Q(5, mondai: 3, order: 0, "[1] 雨が降っていた（　）、試合は行われた。", 1,
            "1 のに", "2 ので", "3 ために", "4 ように"),
        Q(6, mondai: 3, order: 1, "[2] 日本に来て（　）、一度も富士山を見ていない。", 1,
            "1 から", "2 まで", "3 より", "4 ほど"),

        Q(7, mondai: 4, order: 0, "[1] これは ＿＿ ＿＿ ★ ＿＿ ケーキです。", 2,
            "1 作ってくれた", "2 ために", "3 母が", "4 私の"),

        // Nhóm đọc hiểu (cha)
        new()
        {
            Id = Id(4, 8), MondaiId = Id(3, 5), SortOrder = 0,
            Content = "田中さんへ　明日の会議は、午後2時からに変わりました。場所は3階の会議室です。資料は私が準備しますので、パソコンだけ持ってきてください。　山田"
        },
        Q(9, mondai: 5, order: 0, "[1] 会議は何時からですか。", 3,
            "1 午前10時", "2 午後1時", "3 午後2時", "4 午後3時") ,
        Q(10, mondai: 5, order: 1, "[2] 田中さんは何を持っていきますか。", 2,
            "1 資料", "2 パソコン", "3 お弁当", "4 辞書")
    ];

    static MockTestSeed()
    {
        // 2 câu cuối là con của nhóm đọc hiểu
        Questions[^2].ParentId = Id(4, 8);
        Questions[^1].ParentId = Id(4, 8);
    }

    private static Mondai M(int n, int section, int order, string instruction) =>
        new() { Id = Id(3, n), TestSectionId = Id(2, section), SortOrder = order, Instruction = instruction };

    private static Question Q(int n, int mondai, int order, string content, int correct, params string[] options) =>
        new()
        {
            Id = Id(4, n), MondaiId = Id(3, mondai), SortOrder = order,
            Content = content, CorrectOption = correct, Options = options
        };
}

public class MockTestConfiguration :
    IEntityTypeConfiguration<MockTest>,
    IEntityTypeConfiguration<TestSection>,
    IEntityTypeConfiguration<Mondai>,
    IEntityTypeConfiguration<Question>
{
    public void Configure(EntityTypeBuilder<MockTest> b)
    {
        b.HasKey(x => x.Id);

        b.Property(v => v.Level).HasConversion<string>().HasDefaultValue(Level.N5).HasSentinel(Level.N5);
        b.Property(v => v.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP").IsRequired();
        b.Property(v => v.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP").IsRequired();
        
        b.HasMany(x => x.Sections).WithOne().HasForeignKey(x => x.MockTestId);
        
        b.HasData(MockTestSeed.Tests);
    }

    public void Configure(EntityTypeBuilder<TestSection> b)
    {
        b.HasKey(x => x.Id);
        b.Property(x => x.Title).HasMaxLength(255);
        b.HasIndex(x => new { x.MockTestId, x.SortOrder }).IsUnique();
        b.HasMany(x => x.Mondai).WithOne().HasForeignKey(x => x.TestSectionId);
        b.Property(v => v.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP").IsRequired();
        b.Property(v => v.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP").IsRequired();
        b.HasData(MockTestSeed.Sections);
    }

    public void Configure(EntityTypeBuilder<Mondai> b)
    {
        b.HasIndex(x => new { x.TestSectionId, x.SortOrder }).IsUnique();
        b.HasMany(x => x.Questions).WithOne().HasForeignKey(x => x.MondaiId);
        b.HasOne(x => x.Media).WithOne();
        b.Property(v => v.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP").IsRequired();
        b.Property(v => v.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP").IsRequired();
        b.HasData(MockTestSeed.Mondai);
    }

    public void Configure(EntityTypeBuilder<Question> b)
    {
        b.HasMany(x => x.Children).WithOne()
            .HasForeignKey(x => x.ParentId)
            .OnDelete(DeleteBehavior.Cascade);
        b.Property(v => v.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP").IsRequired();
        b.Property(v => v.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP").IsRequired();
        b.HasData(MockTestSeed.Questions);
    }
}