
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RenshyuuNihongoApi.Models.Shared;
using RenshyuuNihongoApi.Data.Configurations;

namespace RenshyuuNihongoApi.Data.Configurations;

public class NoteEntityConfiguration : IEntityTypeConfiguration<Note>
{
    private static readonly DateTime SeedTimestamp =
        new(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    private static Guid SeedId(int n) =>
        new($"c1b2c3d4-0000-0000-0000-{n:D12}");

    public void Configure(EntityTypeBuilder<Note> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Description)
            .IsRequired()
            .HasMaxLength(1000);

        // Vocabulary -> Notes
        builder.HasOne(x => x.Vocabulary)
            .WithMany(x => x.Notes)
            .HasForeignKey(x => x.VocabularyId)
            .OnDelete(DeleteBehavior.NoAction);

        // Grammar -> Notes
        builder.HasOne(x => x.Grammar)
            .WithMany(x => x.Notes)
            .HasForeignKey(x => x.GrammarId)
            .OnDelete(DeleteBehavior.NoAction);

        // Kanji -> Notes
        builder.HasOne(x => x.Kanji)
            .WithMany(x => x.Notes)
            .HasForeignKey(x => x.KanjiId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasData(GetSeedData());
    }

    private static Note Create(
        int id,
        Guid? vocabularyId,
        Guid? grammarId,
        Guid? kanjiId,
        string title,
        string description)
    {
        return new Note
        {
            Id = SeedId(id),

            VocabularyId = vocabularyId,
            GrammarId = grammarId,
            KanjiId = kanjiId,

            Title = title,
            Description = description,

            CreatedAt = SeedTimestamp,
            UpdatedAt = SeedTimestamp
        };
    }

    private static Note[] GetSeedData()
    {
        return
        [
            // ==========================================
            // GRAMMAR NOTES
            // ==========================================

            // Grammar: 〜です
            Create(1, null, GrammarEntityConfiguration.DesuGrammarId, null,
                "Cách sử dụng",
                "Danh từ đứng trước は là chủ đề của câu."),

            Create(2, null, GrammarEntityConfiguration.DesuGrammarId, null,
                "Lưu ý",
                "Dùng để giới thiệu bản thân hoặc người khác."),

            // Grammar 1
            Create(3, null, GrammarEntityConfiguration.GrammarIdBySeedNumber(1), null,
                "Cách phủ định",
                "Văn viết hoặc cách nói trang trọng sử dụng ではありません."),

            Create(4, null, GrammarEntityConfiguration.GrammarIdBySeedNumber(1), null,
                "Ví dụ",
                "わたしは学生じゃありません。(Tôi không phải học sinh.)"),

            // Grammar 2
            Create(5, null, GrammarEntityConfiguration.GrammarIdBySeedNumber(2), null,
                "Cách trả lời",
                "Có thể trả lời はい、そうです hoặc いいえ、ちがいます。"),

            Create(6, null, GrammarEntityConfiguration.GrammarIdBySeedNumber(2), null,
                "Ví dụ",
                "あなたは先生ですか。(Bạn là giáo viên à?)"),

            // Grammar 3
            Create(7, null, GrammarEntityConfiguration.GrammarIdBySeedNumber(3), null,
                "Ví dụ",
                "わたしも学生です。(Tôi cũng là học sinh.)"),

            // Grammar 4
            Create(8, null, GrammarEntityConfiguration.GrammarIdBySeedNumber(4), null,
                "Ví dụ",
                "わたしの本 (Sách của tôi)."),

            Create(9, null, GrammarEntityConfiguration.GrammarIdBySeedNumber(4), null,
                "Cách sử dụng",
                "Trợ từ の cũng dùng để nói về lĩnh vực hoặc quan hệ sở thuộc. Ví dụ: 日本語の先生 (Giáo viên tiếng Nhật)."),

            // Grammar 5
            Create(10, null, GrammarEntityConfiguration.GrammarIdBySeedNumber(5), null,
                "Phân biệt",
                "これ: gần người nói; それ: gần người nghe; あれ: xa cả hai."),

            Create(11, null, GrammarEntityConfiguration.GrammarIdBySeedNumber(5), null,
                "Ví dụ",
                "これは何ですか。(Đây là cái gì?)"),

            // Grammar 7
            Create(12, null, GrammarEntityConfiguration.GrammarIdBySeedNumber(7), null,
                "Ví dụ",
                "学校に行きます。(Tôi đi đến trường.)"),

            // Grammar 9
            Create(13, null, GrammarEntityConfiguration.GrammarIdBySeedNumber(9), null,
                "Ví dụ",
                "友達と一緒に映画を見ます。(Tôi xem phim cùng bạn.)"),

            // Grammar 6
            Create(14, null, GrammarEntityConfiguration.GrammarIdBySeedNumber(6), null,
                "Cách đọc",
                "Trợ từ を được đọc là 'o', không đọc là 'wo' trong tiếng Nhật hiện đại."),

            // Grammar 8
            Create(15, null, GrammarEntityConfiguration.GrammarIdBySeedNumber(8), null,
                "Phân biệt",
                "に thường chỉ thời điểm, địa điểm tồn tại hoặc điểm đến; cần phân biệt với で."),

            // Grammar 14
            Create(16, null, GrammarEntityConfiguration.GrammarIdBySeedNumber(14), null,
                "Cách trả lời",
                "Có thể đồng ý lời mời bằng いいですね。 hoặc ええ、ぜひ。"),

            // Grammar 15
            Create(17, null, GrammarEntityConfiguration.GrammarIdBySeedNumber(15), null,
                "Cách sử dụng",
                "Thường được sử dụng để đáp lại lời mời có cấu trúc ませんか."),

            // Grammar 10
            Create(18, null, GrammarEntityConfiguration.GrammarIdBySeedNumber(10), null,
                "Trợ từ",
                "Sử dụng が trước 欲しい để diễn tả mong muốn có được một thứ gì đó."),

            Create(19, null, GrammarEntityConfiguration.GrammarIdBySeedNumber(10), null,
                "Lưu ý",
                "欲しい chủ yếu dùng cho mong muốn của người nói và thường dùng trong câu hỏi dành cho người nghe."),

            // Grammar 11
            Create(20, null, GrammarEntityConfiguration.GrammarIdBySeedNumber(11), null,
                "Trợ từ",
                "Tân ngữ trong một số cấu trúc có thể sử dụng を hoặc が tùy theo động từ và ngữ cảnh."),

            // Grammar 12
            Create(21, null, GrammarEntityConfiguration.GrammarIdBySeedNumber(12), null,
                "Ví dụ",
                "今、ご飯を食べています。(Bây giờ tôi đang ăn cơm.)"),

            Create(22, null, GrammarEntityConfiguration.GrammarIdBySeedNumber(12), null,
                "Lưu ý",
                "～ています cũng diễn tả thói quen hoặc trạng thái kết quả. Ví dụ: 結婚しています。"),

            // ==========================================
            // VOCABULARY NOTES
            // ==========================================

            // Vocabulary roots
            Create(30, VocabularyEntityConfiguration.WatashiId, null, null,
                "Cách sử dụng",
                "私（わたし）là đại từ nhân xưng ngôi thứ nhất, nghĩa là tôi. Đây là cách nói lịch sự và phổ biến."),

            Create(31, VocabularyEntityConfiguration.AnataId, null, null,
                "Lưu ý",
                "あなた có nghĩa là bạn. Trong giao tiếp tiếng Nhật, người ta thường gọi tên hoặc chức danh thay vì sử dụng あなた."),

            Create(32, VocabularyEntityConfiguration.TaberuId, null, null,
                "Nhóm động từ",
                "食べる là động từ nhóm II (一段動詞). Dạng ます là 食べます, dạng て là 食べて."),

            // N5
            Create(33, VocabularyEntityConfiguration.VocabularyIdBySeedNumber(1), null, null,
                "Kanji",
                "学生 gồm hai Kanji 学 (học) và 生 (sinh). Dùng để chỉ học sinh hoặc sinh viên."),

            Create(34, VocabularyEntityConfiguration.VocabularyIdBySeedNumber(2), null, null,
                "Cách xưng hô",
                "先生 được sử dụng để gọi giáo viên, bác sĩ hoặc người có chuyên môn. Không dùng 先生 để tự gọi bản thân."),

            Create(35, VocabularyEntityConfiguration.VocabularyIdBySeedNumber(4), null, null,
                "Cách đọc",
                "本 có cách đọc phổ biến là ほん (hon), nghĩa là sách. Ngoài ra còn có nghĩa là vật dài, thẳng khi dùng làm từ loại đếm."),

            Create(36, VocabularyEntityConfiguration.VocabularyIdBySeedNumber(10), null, null,
                "Cách đọc đặc biệt",
                "今日 đọc là きょう (kyou), là cách đọc đặc biệt, không đọc theo từng âm On thông thường."),

            Create(37, VocabularyEntityConfiguration.VocabularyIdBySeedNumber(13), null, null,
                "Chia động từ",
                "行く là động từ nhóm I. Dạng ます là 行きます, dạng て là 行って (ngoại lệ so với quy tắc thông thường)."),

            Create(38, VocabularyEntityConfiguration.VocabularyIdBySeedNumber(16), null, null,
                "Ngữ pháp",
                "欲しい là tính từ đuôi い, thường kết hợp với trợ từ が để diễn tả mong muốn sở hữu một vật."),

            // N4
            Create(39, VocabularyEntityConfiguration.VocabularyIdBySeedNumber(18), null, null,
                "Phân biệt",
                "見つける là động từ tha động từ (他動詞), mang nghĩa tìm thấy. Cặp tự động từ tương ứng là 見つかる."),

            Create(40, VocabularyEntityConfiguration.VocabularyIdBySeedNumber(19), null, null,
                "Cách sử dụng",
                "片付ける có nghĩa là dọn dẹp, sắp xếp đồ đạc. Ví dụ: 部屋を片付ける (dọn dẹp phòng)."),

            // N3
            Create(41, VocabularyEntityConfiguration.VocabularyIdBySeedNumber(28), null, null,
                "Từ vựng",
                "状況 thường được sử dụng trong văn viết và hội thoại để mô tả tình hình hoặc hoàn cảnh hiện tại."),

            Create(42, VocabularyEntityConfiguration.VocabularyIdBySeedNumber(30), null, null,
                "Phân biệt",
                "増える là tự động từ, diễn tả số lượng tăng lên. Tha động từ tương ứng là 増やす."),

            // N2
            Create(43, VocabularyEntityConfiguration.VocabularyIdBySeedNumber(36), null, null,
                "Cách sử dụng",
                "維持 thường kết hợp với する thành 維持する, nghĩa là duy trì hoặc giữ nguyên trạng thái."),

            // N1
            Create(44, VocabularyEntityConfiguration.VocabularyIdBySeedNumber(41), null, null,
                "Cách sử dụng",
                "煩雑 diễn tả sự phức tạp, rườm rà của công việc, thủ tục hoặc quy trình."),

            // ==========================================
            // KANJI NOTES
            // ==========================================

            // Root Kanji
            Create(45, null, null, KanjiEntityConfiguration.NichiKanjiId,
                "Onyomi và Kunyomi",
                "日 có Onyomi là ニチ、ジツ và Kunyomi là ひ、か. Ví dụ: 日本（にほん）, 日曜日（にちようび）."),

            // N5
            Create(46, null, null, KanjiEntityConfiguration.KanjiIdBySeedNumber(1),
                "Từ ghép",
                "月 có thể đọc là つき khi chỉ mặt trăng và ガツ khi chỉ tháng. Ví dụ: 月曜日（げつようび）, 一月（いちがつ）."),

            Create(47, null, null, KanjiEntityConfiguration.KanjiIdBySeedNumber(2),
                "Từ ghép",
                "火 có nghĩa là lửa. Ví dụ: 火曜日（かようび）, 火山（かざん）."),

            Create(48, null, null, KanjiEntityConfiguration.KanjiIdBySeedNumber(7),
                "Từ ghép",
                "人 có cách đọc phổ biến là ひと, ジン và ニン. Ví dụ: 日本人（にほんじん）, 三人（さんにん）."),

            Create(49, null, null, KanjiEntityConfiguration.KanjiIdBySeedNumber(12),
                "Từ ghép",
                "学 liên quan đến việc học tập. Ví dụ: 学校（がっこう）, 学生（がくせい）, 大学（だいがく）."),

            Create(50, null, null, KanjiEntityConfiguration.KanjiIdBySeedNumber(13),
                "Lưu ý",
                "生 có nhiều cách đọc tùy ngữ cảnh như セイ、ショウ、いきる、うまれる và なま. Cần học thông qua từ ghép."),

            // N4
            Create(51, null, null, KanjiEntityConfiguration.KanjiIdBySeedNumber(22),
                "Từ ghép",
                "駅 thường xuất hiện trong các từ liên quan đến giao thông. Ví dụ: 駅前（えきまえ）, 駅員（えきいん）."),

            Create(52, null, null, KanjiEntityConfiguration.KanjiIdBySeedNumber(24),
                "Từ ghép",
                "病 thường kết hợp với 院 thành 病院（びょういん）, nghĩa là bệnh viện."),

            // N3
            Create(53, null, null, KanjiEntityConfiguration.KanjiIdBySeedNumber(31),
                "Từ ghép",
                "経 có nghĩa liên quan đến kinh nghiệm, kinh tế hoặc trải qua. Ví dụ: 経験（けいけん）, 経済（けいざい）."),

            Create(54, null, null, KanjiEntityConfiguration.KanjiIdBySeedNumber(37),
                "Từ ghép",
                "決 có nghĩa quyết định. Ví dụ: 決定（けってい）, 決心（けっしん）, 解決（かいけつ）."),

            // N2
            Create(55, null, null, KanjiEntityConfiguration.KanjiIdBySeedNumber(39),
                "Từ ghép",
                "維 thường xuất hiện trong 維持（いじ）, nghĩa là duy trì, giữ vững trạng thái."),

            Create(56, null, null, KanjiEntityConfiguration.KanjiIdBySeedNumber(40),
                "Từ ghép",
                "影 có Onyomi là エイ và Kunyomi là かげ. Ví dụ: 影響（えいきょう）, 人影（ひとかげ）."),

            // N1
            Create(57, null, null, KanjiEntityConfiguration.KanjiIdBySeedNumber(44),
                "Từ ghép",
                "憂 có nghĩa là lo lắng, ưu phiền. Ví dụ: 憂慮（ゆうりょ）, 憂鬱（ゆううつ）.")
        ];
    }
}
