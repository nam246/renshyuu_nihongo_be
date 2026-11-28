
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RenshyuuNihongoApi.Models;

namespace RenshyuuNihongoApi.Data.Configurations;

public class ExampleEntityConfiguration : IEntityTypeConfiguration<Example>
{
    private static readonly DateTime SeedTimestamp =
        new(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    private static Guid SeedId(int n) =>
        new($"c2b2c3d4-0000-0000-0000-{n:D12}");

    public void Configure(EntityTypeBuilder<Example> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Description)
            .IsRequired()
            .HasMaxLength(1000);

        // Vocabulary -> Examples
        builder.HasOne(x => x.Vocabulary)
            .WithMany(x => x.Examples)
            .HasForeignKey(x => x.VocabularyId)
            .OnDelete(DeleteBehavior.NoAction);

        // Grammar -> Examples
        builder.HasOne(x => x.Grammar)
            .WithMany(x => x.Examples)
            .HasForeignKey(x => x.GrammarId)
            .OnDelete(DeleteBehavior.NoAction);

        // Kanji -> Examples
        builder.HasOne(x => x.Kanji)
            .WithMany(x => x.Examples)
            .HasForeignKey(x => x.KanjiId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasData(GetSeedData());
    }

    private static Example Create(
        int id,
        Guid? vocabularyId,
        Guid? grammarId,
        Guid? kanjiId,
        string title,
        string description)
    {
        return new Example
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

    private static Example[] GetSeedData()
    {
        return
        [
            // ==========================================
            // GRAMMAR EXAMPLES
            // ==========================================

            // Grammar: 〜です
            Create(1, null, GrammarEntityConfiguration.DesuGrammarId, null,
                "Giới thiệu bản thân",
                "わたしは学生です。 (Watashi wa gakusei desu.) - Tôi là học sinh."),

            Create(2, null, GrammarEntityConfiguration.DesuGrammarId, null,
                "Giới thiệu nghề nghiệp",
                "わたしは先生です。 (Watashi wa sensei desu.) - Tôi là giáo viên."),

            // Grammar 1
            Create(3, null, GrammarEntityConfiguration.GrammarIdBySeedNumber(1), null,
                "Câu phủ định",
                "わたしは学生じゃありません。 - Tôi không phải học sinh."),

            // Grammar 2
            Create(4, null, GrammarEntityConfiguration.GrammarIdBySeedNumber(2), null,
                "Câu nghi vấn",
                "あなたは会社員ですか。 - Bạn là nhân viên công ty phải không?"),

            // Grammar 3
            Create(5, null, GrammarEntityConfiguration.GrammarIdBySeedNumber(3), null,
                "Diễn tả sự tương đồng",
                "わたしもベトナム人です。 - Tôi cũng là người Việt Nam."),

            // Grammar 4
            Create(6, null, GrammarEntityConfiguration.GrammarIdBySeedNumber(4), null,
                "Diễn tả sở hữu",
                "これはわたしの本です。 - Đây là sách của tôi."),

            // Grammar 5
            Create(7, null, GrammarEntityConfiguration.GrammarIdBySeedNumber(5), null,
                "Chỉ định sự vật",
                "これは何ですか。 - Đây là cái gì?"),

            // Grammar 6
            Create(8, null, GrammarEntityConfiguration.GrammarIdBySeedNumber(6), null,
                "Diễn tả hành động",
                "毎日、日本語を勉強します。 - Tôi học tiếng Nhật mỗi ngày."),

            // Grammar 7
            Create(9, null, GrammarEntityConfiguration.GrammarIdBySeedNumber(7), null,
                "Diễn tả địa điểm",
                "学校に行きます。 - Tôi đi đến trường."),

            // Grammar 9
            Create(10, null, GrammarEntityConfiguration.GrammarIdBySeedNumber(9), null,
                "Diễn tả cùng với ai",
                "友達と映画を見ます。 - Tôi xem phim cùng bạn."),

            // ==========================================
            // VOCABULARY EXAMPLES
            // ==========================================

            // 私
            Create(11, VocabularyEntityConfiguration.WatashiId, null, null,
                "Giới thiệu bản thân",
                "わたしはベトナム人です。 - Tôi là người Việt Nam."),

            Create(12, VocabularyEntityConfiguration.WatashiId, null, null,
                "Nói về bản thân",
                "わたしの名前はアンです。 - Tên tôi là An."),

            // あなた
            Create(13, VocabularyEntityConfiguration.AnataId, null, null,
                "Hỏi thông tin",
                "あなたは学生ですか。 - Bạn là học sinh phải không?"),

            // 食べる
            Create(14, VocabularyEntityConfiguration.TaberuId, null, null,
                "Thể từ điển",
                "毎朝、パンを食べる。 - Mỗi sáng tôi ăn bánh mì."),

            Create(15, VocabularyEntityConfiguration.TaberuId, null, null,
                "Thể ます",
                "毎日、ご飯を食べます。 - Tôi ăn cơm mỗi ngày."),

            // N5
            Create(16, VocabularyEntityConfiguration.VocabularyIdBySeedNumber(1), null, null,
                "学生",
                "わたしは大学の学生です。 - Tôi là sinh viên đại học."),

            Create(17, VocabularyEntityConfiguration.VocabularyIdBySeedNumber(2), null, null,
                "先生",
                "田中先生は日本語の先生です。 - Thầy Tanaka là giáo viên tiếng Nhật."),

            Create(18, VocabularyEntityConfiguration.VocabularyIdBySeedNumber(4), null, null,
                "本",
                "図書館で本を読みます。 - Tôi đọc sách ở thư viện."),

            Create(19, VocabularyEntityConfiguration.VocabularyIdBySeedNumber(13), null, null,
                "行く",
                "明日、学校に行きます。 - Ngày mai tôi đi đến trường."),

            // N4
            Create(20, VocabularyEntityConfiguration.VocabularyIdBySeedNumber(18), null, null,
                "見つける",
                "駅で友達を見つけました。 - Tôi đã tìm thấy bạn ở nhà ga."),

            // ==========================================
            // KANJI EXAMPLES
            // ==========================================

            // 日
            Create(21, null, null, KanjiEntityConfiguration.NichiKanjiId,
                "日本",
                "日本（にほん） - Nhật Bản."),

            Create(22, null, null, KanjiEntityConfiguration.NichiKanjiId,
                "日曜日",
                "日曜日（にちようび）は休みです。 - Chủ nhật là ngày nghỉ."),

            // N5: 月
            Create(23, null, null, KanjiEntityConfiguration.KanjiIdBySeedNumber(1),
                "月曜日",
                "月曜日（げつようび）に学校へ行きます。 - Tôi đi học vào thứ Hai."),

            // N5: 火
            Create(24, null, null, KanjiEntityConfiguration.KanjiIdBySeedNumber(2),
                "火曜日",
                "火曜日（かようび）に友達と会います。 - Tôi gặp bạn vào thứ Ba."),

            // N5: 人
            Create(25, null, null, KanjiEntityConfiguration.KanjiIdBySeedNumber(7),
                "日本人",
                "田中さんは日本人です。 - Anh Tanaka là người Nhật."),

            // N5: 学
            Create(26, null, null, KanjiEntityConfiguration.KanjiIdBySeedNumber(12),
                "学校",
                "毎日、学校で日本語を勉強します。 - Mỗi ngày tôi học tiếng Nhật ở trường."),

            // N5: 生
            Create(27, null, null, KanjiEntityConfiguration.KanjiIdBySeedNumber(13),
                "学生",
                "わたしは大学生です。 - Tôi là sinh viên đại học."),

            // N4: 駅
            Create(28, null, null, KanjiEntityConfiguration.KanjiIdBySeedNumber(22),
                "駅前",
                "駅前にコンビニがあります。 - Có cửa hàng tiện lợi trước nhà ga."),

            // N3: 経
            Create(29, null, null, KanjiEntityConfiguration.KanjiIdBySeedNumber(31),
                "経験",
                "日本で働いた経験があります。 - Tôi có kinh nghiệm làm việc tại Nhật Bản."),

            // N2: 影
            Create(30, null, null, KanjiEntityConfiguration.KanjiIdBySeedNumber(40),
                "影響",
                "天気は体調に影響します。 - Thời tiết ảnh hưởng đến tình trạng sức khỏe.")
        ];
    }
}
