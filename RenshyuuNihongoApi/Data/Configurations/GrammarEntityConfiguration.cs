using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RenshyuuNihongoApi.Enums;
using RenshyuuNihongoApi.Models;

namespace RenshyuuNihongoApi.Data.Configurations;

public class GrammarEntityConfiguration : IEntityTypeConfiguration<Grammar>
{
    // Timestamp cố định. KHÔNG dùng DateTime.UtcNow.
    private static readonly DateTime SeedTimestamp =
        new(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    // ID của record gốc (〜です), public để các config khác tham chiếu
    public static readonly Guid DesuGrammarId = new("a1b2c3d4-0000-0000-0000-000000000100");

    public void Configure(EntityTypeBuilder<Grammar> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Level).IsRequired();
        builder.Property(x => x.Notes)
            .Metadata.SetValueComparer(new ValueComparer<List<string>?>(
                (left, right) => left != null && right != null
                    ? left.SequenceEqual(right)
                    : left == right,
                value => value == null
                    ? 0
                    : value.Aggregate(0, (hash, item) => HashCode.Combine(hash, item.GetHashCode())),
                value => value == null ? null : value.ToList()));
        builder.HasOne(x => x.Lesson)
            .WithMany(x => x.Grammars)
            .HasForeignKey(x => x.LessonId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasData(GetSeedData());
    }

    private static Guid SeedId(int n) =>
        new($"a1b2c3d4-0000-0000-0000-{n:D12}");

    // bai: số bài trong Minna no Nihongo mà mẫu ngữ pháp này xuất hiện
    private static Grammar Create(
        Guid id,
        int bai,
        string pattern,
        string structure,
        string meaning,
        string explanation,
        params string[] notes) => new()
    {
        Id = id,
        Pattern = pattern,
        Structure = structure,
        Meaning = meaning,
        Explanation = explanation,
        Notes = notes.ToList(),
        Level = Level.N5,
        LessonId = LessonEntityConfiguration.MinnaLessonId(bai),
        CreatedAt = SeedTimestamp,
        UpdatedAt = SeedTimestamp
    };

    private static Grammar Create(
        int n,
        int bai,
        string pattern,
        string structure,
        string meaning,
        string explanation,
        params string[] notes) =>
        Create(SeedId(n), bai, pattern, structure, meaning, explanation, notes);

    private static Grammar[] GetSeedData() =>
    [
        // Record gốc - bài 1
        Create(DesuGrammarId, 1, "〜です", "N は N です", "Là...",
            "Dùng để giới thiệu hoặc mô tả danh tính, trạng thái.",
            "Danh từ đứng trước は là chủ đề."),

        // ===== Bài 1 =====
        Create(1, 1, "〜じゃありません", "N は N じゃありません", "Không phải là...",
            "Dạng phủ định của です, dùng để phủ định danh từ.",
            "Văn viết/trang trọng dùng ではありません.",
            "Ví dụ: わたしは学生じゃありません。(Tôi không phải học sinh.)"),

        Create(2, 1, "〜ですか", "S + ですか", "...phải không?",
            "Thêm か vào cuối câu để tạo câu hỏi Yes/No.",
            "Trả lời: はい、そうです / いいえ、ちがいます。",
            "Ví dụ: あなたは先生ですか。(Bạn là giáo viên à?)"),

        Create(3, 1, "〜も", "N も N です", "Cũng là...",
            "Trợ từ も thay thế は hoặc が để chỉ sự giống nhau, 'cũng'.",
            "Ví dụ: わたしも学生です。(Tôi cũng là học sinh.)"),

        Create(4, 1, "〜の", "N1 の N2", "N2 của N1",
            "Trợ từ の nối hai danh từ, thể hiện sở hữu, thuộc tính hoặc nguồn gốc.",
            "Ví dụ: わたしの本 (Sách của tôi).",
            "Cũng dùng để nói về lĩnh vực: 日本語の先生 (Giáo viên tiếng Nhật)."),

        // ===== Bài 2 =====
        Create(5, 2, "これ/それ/あれ", "これ/それ/あれ は N です", "Cái này / cái đó / cái kia là...",
            "Chỉ định đồ vật theo khoảng cách: gần người nói, gần người nghe, xa cả hai.",
            "これ: gần người nói; それ: gần người nghe; あれ: xa cả hai.",
            "Hỏi: これは何ですか。(Đây là cái gì?)"),

        // ===== Bài 5 =====
        Create(7, 5, "〜に行きます", "Địa điểm に 行きます", "Đi đến...",
            "Trợ từ に chỉ điểm đến của các động từ di chuyển (行きます、来ます、帰ります).",
            "Ví dụ: 学校に行きます。(Tôi đi đến trường.)"),

        Create(9, 5, "〜と一緒に", "N と 一緒に V ます", "Cùng với N làm gì",
            "Diễn tả hành động thực hiện cùng người khác.",
            "Ví dụ: 友達と一緒に映画を見ます。(Tôi xem phim cùng bạn.)"),

        // ===== Bài 6 =====
        Create(6, 6, "〜を〜ます", "N を V ます", "Làm (hành động) với N",
            "Trợ từ を đánh dấu tân ngữ trực tiếp của động từ.",
            "Ví dụ: パンを食べます。(Tôi ăn bánh mì.)",
            "を đọc là 'o'."),

        Create(8, 6, "〜で〜ます", "Địa điểm で V ます", "Làm gì ở đâu",
            "Trợ từ で chỉ nơi diễn ra hành động.",
            "Khác với に (nơi tồn tại/điểm đến).",
            "Ví dụ: 図書館で勉強します。(Tôi học ở thư viện.)"),

        Create(14, 6, "〜ませんか", "V ませんか", "Bạn có... không? (rủ rê)",
            "Dùng để mời, rủ ai đó làm gì một cách lịch sự.",
            "Ví dụ: いっしょに行きませんか。(Cùng đi nhé?)",
            "Đáp lại đồng ý: いいですね。/ ええ、ぜひ。"),

        Create(15, 6, "〜ましょう", "V ましょう", "Cùng... nào",
            "Dùng để đề nghị hoặc chủ động rủ cùng làm việc gì.",
            "Ví dụ: 休みましょう。(Nghỉ thôi nào.)",
            "Thường dùng để đáp lại câu rủ ませんか."),

        // ===== Bài 13 =====
        Create(10, 13, "〜がほしいです", "N が ほしいです", "Muốn có N",
            "Diễn tả mong muốn sở hữu một vật.",
            "Dùng が trước ほしい.",
            "Chủ yếu dùng cho ngôi thứ nhất và câu hỏi ngôi thứ hai."),

        Create(11, 13, "〜たいです", "V(ます bỏ ます) たいです", "Muốn làm gì",
            "Diễn tả mong muốn thực hiện một hành động.",
            "Tân ngữ có thể dùng を hoặc が.",
            "Ví dụ: 日本へ行きたいです。(Tôi muốn đi Nhật.)"),

        // ===== Bài 14 =====
        Create(12, 14, "〜ています", "V て います", "Đang làm...",
            "Diễn tả hành động đang diễn ra hoặc trạng thái kéo dài.",
            "Ví dụ: 今、ご飯を食べています。(Bây giờ tôi đang ăn cơm.)",
            "Cũng dùng cho thói quen và trạng thái: 結婚しています。"),

        Create(13, 14, "〜てください", "V て ください", "Hãy làm... / Xin hãy...",
            "Dùng để nhờ vả, yêu cầu hoặc chỉ dẫn lịch sự.",
            "Ví dụ: ここに名前を書いてください。(Hãy viết tên vào đây.)")
    ];
}