using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RenshyuuNihongoApi.Data.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "lessons",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    lesson_number = table.Column<int>(type: "integer", nullable: false),
                    source = table.Column<string>(type: "text", nullable: true),
                    level = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_lessons", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "mock_tests",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    level = table.Column<int>(type: "integer", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_mock_tests", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    email = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: true),
                    username = table.Column<string>(type: "text", nullable: false),
                    password = table.Column<string>(type: "text", nullable: false),
                    role = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_users", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "grammars",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    pattern = table.Column<string>(type: "text", nullable: false),
                    structure = table.Column<string>(type: "text", nullable: false),
                    meaning = table.Column<string>(type: "text", nullable: false),
                    explanation = table.Column<string>(type: "text", nullable: true),
                    notes = table.Column<List<string>>(type: "text[]", nullable: true),
                    level = table.Column<int>(type: "integer", nullable: false),
                    lesson_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_grammars", x => x.id);
                    table.ForeignKey(
                        name: "fk_grammars_lessons_lesson_id",
                        column: x => x.lesson_id,
                        principalTable: "lessons",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "kanjis",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    character = table.Column<string>(type: "text", nullable: false),
                    kana = table.Column<string>(type: "text", nullable: false),
                    onyomi = table.Column<string>(type: "text", nullable: true),
                    kunyomi = table.Column<string>(type: "text", nullable: true),
                    meaning = table.Column<string>(type: "text", nullable: false),
                    level = table.Column<int>(type: "integer", nullable: false),
                    stroke_count = table.Column<int>(type: "integer", nullable: true),
                    lesson_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_kanjis", x => x.id);
                    table.ForeignKey(
                        name: "fk_kanjis_lessons_lesson_id",
                        column: x => x.lesson_id,
                        principalTable: "lessons",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "vocabularies",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    word = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    kana = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    romaji = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    meaning = table.Column<string>(type: "text", nullable: false),
                    word_type = table.Column<string>(type: "text", nullable: false),
                    level = table.Column<string>(type: "text", nullable: false),
                    lesson_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_vocabularies", x => x.id);
                    table.ForeignKey(
                        name: "FK_vocabulary_lesson_id",
                        column: x => x.lesson_id,
                        principalTable: "lessons",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "questions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    section = table.Column<int>(type: "integer", nullable: false),
                    text = table.Column<string>(type: "text", nullable: false),
                    answers = table.Column<List<string>>(type: "text[]", nullable: false),
                    correct_answer = table.Column<string>(type: "text", nullable: false),
                    mock_test_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_questions", x => x.id);
                    table.ForeignKey(
                        name: "fk_questions_mock_tests_mock_test_id",
                        column: x => x.mock_test_id,
                        principalTable: "mock_tests",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "examples",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    title = table.Column<string>(type: "text", nullable: false),
                    description = table.Column<string>(type: "text", nullable: false),
                    vocabulary_id = table.Column<Guid>(type: "uuid", nullable: false),
                    grammar_id = table.Column<Guid>(type: "uuid", nullable: false),
                    kanji_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_examples", x => x.id);
                    table.ForeignKey(
                        name: "fk_examples_grammars_grammar_id",
                        column: x => x.grammar_id,
                        principalTable: "grammars",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_examples_kanjis_kanji_id",
                        column: x => x.kanji_id,
                        principalTable: "kanjis",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_examples_vocabularies_vocabulary_id",
                        column: x => x.vocabulary_id,
                        principalTable: "vocabularies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "kanji_vocabulary",
                columns: table => new
                {
                    kanjis_id = table.Column<Guid>(type: "uuid", nullable: false),
                    vocabularies_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_kanji_vocabulary", x => new { x.kanjis_id, x.vocabularies_id });
                    table.ForeignKey(
                        name: "fk_kanji_vocabulary_kanjis_kanjis_id",
                        column: x => x.kanjis_id,
                        principalTable: "kanjis",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_kanji_vocabulary_vocabularies_vocabularies_id",
                        column: x => x.vocabularies_id,
                        principalTable: "vocabularies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "lessons",
                columns: new[] { "id", "created_at", "lesson_number", "level", "source" },
                values: new object[,]
                {
                    { new Guid("b2c3d4e5-0000-0000-0000-000000000001"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2, "N5", "Minna no Nihongo" },
                    { new Guid("b2c3d4e5-0000-0000-0000-000000000002"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 3, "N5", "Minna no Nihongo" },
                    { new Guid("b2c3d4e5-0000-0000-0000-000000000003"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 4, "N5", "Minna no Nihongo" },
                    { new Guid("b2c3d4e5-0000-0000-0000-000000000004"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 5, "N5", "Minna no Nihongo" },
                    { new Guid("b2c3d4e5-0000-0000-0000-000000000005"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 6, "N5", "Minna no Nihongo" },
                    { new Guid("b2c3d4e5-0000-0000-0000-000000000006"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 26, "N4", "Minna no Nihongo" },
                    { new Guid("b2c3d4e5-0000-0000-0000-000000000007"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 27, "N4", "Minna no Nihongo" },
                    { new Guid("b2c3d4e5-0000-0000-0000-000000000008"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 28, "N4", "Minna no Nihongo" },
                    { new Guid("b2c3d4e5-0000-0000-0000-000000000009"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 29, "N4", "Minna no Nihongo" },
                    { new Guid("b2c3d4e5-0000-0000-0000-000000000010"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 30, "N4", "Minna no Nihongo" },
                    { new Guid("b2c3d4e5-0000-0000-0000-000000000011"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 51, "N3", "Try! N3" },
                    { new Guid("b2c3d4e5-0000-0000-0000-000000000012"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 52, "N3", "Try! N3" },
                    { new Guid("b2c3d4e5-0000-0000-0000-000000000013"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 53, "N3", "Try! N3" },
                    { new Guid("b2c3d4e5-0000-0000-0000-000000000014"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 54, "N3", "Try! N3" },
                    { new Guid("b2c3d4e5-0000-0000-0000-000000000015"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 71, "N2", "Shin Kanzen Master N2" },
                    { new Guid("b2c3d4e5-0000-0000-0000-000000000016"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 72, "N2", "Shin Kanzen Master N2" },
                    { new Guid("b2c3d4e5-0000-0000-0000-000000000017"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 73, "N2", "Shin Kanzen Master N2" },
                    { new Guid("b2c3d4e5-0000-0000-0000-000000000018"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 91, "N1", "Shin Kanzen Master N1" },
                    { new Guid("b2c3d4e5-0000-0000-0000-000000000019"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 92, "N1", "Shin Kanzen Master N1" },
                    { new Guid("b2c3d4e5-0000-0000-0000-000000000020"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 13, "N5", "Minna no Nihongo" },
                    { new Guid("b2c3d4e5-0000-0000-0000-000000000021"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 14, "N5", "Minna no Nihongo" },
                    { new Guid("b2c3d4e5-0000-0000-0000-000000000100"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "N5", "Minna no Nihongo" }
                });

            migrationBuilder.InsertData(
                table: "mock_tests",
                columns: new[] { "id", "created_at", "level", "updated_at" },
                values: new object[] { new Guid("e5f6a7b8-0000-0000-0000-000000000100"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 5, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.InsertData(
                table: "users",
                columns: new[] { "id", "created_at", "email", "name", "password", "role", "updated_at", "username" },
                values: new object[] { new Guid("a7b8c9d0-0000-0000-0000-000000000100"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "demo@renshyuu.local", "Demo User", "$2a$11$WCHb.33AJW2F/tNoR0Hcg.1kpYJVRuR1Gp8rXhhGBw9nOvk38Uqs6", "Administrator", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "demo" });

            migrationBuilder.InsertData(
                table: "grammars",
                columns: new[] { "id", "created_at", "explanation", "lesson_id", "level", "meaning", "notes", "pattern", "structure", "updated_at" },
                values: new object[,]
                {
                    { new Guid("a1b2c3d4-0000-0000-0000-000000000001"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Dạng phủ định của です, dùng để phủ định danh từ.", new Guid("b2c3d4e5-0000-0000-0000-000000000100"), 5, "Không phải là...", new List<string> { "Văn viết/trang trọng dùng ではありません.", "Ví dụ: わたしは学生じゃありません。(Tôi không phải học sinh.)" }, "〜じゃありません", "N は N じゃありません", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a1b2c3d4-0000-0000-0000-000000000002"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Thêm か vào cuối câu để tạo câu hỏi Yes/No.", new Guid("b2c3d4e5-0000-0000-0000-000000000100"), 5, "...phải không?", new List<string> { "Trả lời: はい、そうです / いいえ、ちがいます。", "Ví dụ: あなたは先生ですか。(Bạn là giáo viên à?)" }, "〜ですか", "S + ですか", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a1b2c3d4-0000-0000-0000-000000000003"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Trợ từ も thay thế は hoặc が để chỉ sự giống nhau, 'cũng'.", new Guid("b2c3d4e5-0000-0000-0000-000000000100"), 5, "Cũng là...", new List<string> { "Ví dụ: わたしも学生です。(Tôi cũng là học sinh.)" }, "〜も", "N も N です", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a1b2c3d4-0000-0000-0000-000000000004"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Trợ từ の nối hai danh từ, thể hiện sở hữu, thuộc tính hoặc nguồn gốc.", new Guid("b2c3d4e5-0000-0000-0000-000000000100"), 5, "N2 của N1", new List<string> { "Ví dụ: わたしの本 (Sách của tôi).", "Cũng dùng để nói về lĩnh vực: 日本語の先生 (Giáo viên tiếng Nhật)." }, "〜の", "N1 の N2", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a1b2c3d4-0000-0000-0000-000000000005"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Chỉ định đồ vật theo khoảng cách: gần người nói, gần người nghe, xa cả hai.", new Guid("b2c3d4e5-0000-0000-0000-000000000001"), 5, "Cái này / cái đó / cái kia là...", new List<string> { "これ: gần người nói; それ: gần người nghe; あれ: xa cả hai.", "Hỏi: これは何ですか。(Đây là cái gì?)" }, "これ/それ/あれ", "これ/それ/あれ は N です", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a1b2c3d4-0000-0000-0000-000000000006"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Trợ từ を đánh dấu tân ngữ trực tiếp của động từ.", new Guid("b2c3d4e5-0000-0000-0000-000000000005"), 5, "Làm (hành động) với N", new List<string> { "Ví dụ: パンを食べます。(Tôi ăn bánh mì.)", "を đọc là 'o'." }, "〜を〜ます", "N を V ます", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a1b2c3d4-0000-0000-0000-000000000007"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Trợ từ に chỉ điểm đến của các động từ di chuyển (行きます、来ます、帰ります).", new Guid("b2c3d4e5-0000-0000-0000-000000000004"), 5, "Đi đến...", new List<string> { "Ví dụ: 学校に行きます。(Tôi đi đến trường.)" }, "〜に行きます", "Địa điểm に 行きます", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a1b2c3d4-0000-0000-0000-000000000008"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Trợ từ で chỉ nơi diễn ra hành động.", new Guid("b2c3d4e5-0000-0000-0000-000000000005"), 5, "Làm gì ở đâu", new List<string> { "Khác với に (nơi tồn tại/điểm đến).", "Ví dụ: 図書館で勉強します。(Tôi học ở thư viện.)" }, "〜で〜ます", "Địa điểm で V ます", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a1b2c3d4-0000-0000-0000-000000000009"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Diễn tả hành động thực hiện cùng người khác.", new Guid("b2c3d4e5-0000-0000-0000-000000000004"), 5, "Cùng với N làm gì", new List<string> { "Ví dụ: 友達と一緒に映画を見ます。(Tôi xem phim cùng bạn.)" }, "〜と一緒に", "N と 一緒に V ます", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a1b2c3d4-0000-0000-0000-000000000010"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Diễn tả mong muốn sở hữu một vật.", new Guid("b2c3d4e5-0000-0000-0000-000000000020"), 5, "Muốn có N", new List<string> { "Dùng が trước ほしい.", "Chủ yếu dùng cho ngôi thứ nhất và câu hỏi ngôi thứ hai." }, "〜がほしいです", "N が ほしいです", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a1b2c3d4-0000-0000-0000-000000000011"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Diễn tả mong muốn thực hiện một hành động.", new Guid("b2c3d4e5-0000-0000-0000-000000000020"), 5, "Muốn làm gì", new List<string> { "Tân ngữ có thể dùng を hoặc が.", "Ví dụ: 日本へ行きたいです。(Tôi muốn đi Nhật.)" }, "〜たいです", "V(ます bỏ ます) たいです", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a1b2c3d4-0000-0000-0000-000000000012"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Diễn tả hành động đang diễn ra hoặc trạng thái kéo dài.", new Guid("b2c3d4e5-0000-0000-0000-000000000021"), 5, "Đang làm...", new List<string> { "Ví dụ: 今、ご飯を食べています。(Bây giờ tôi đang ăn cơm.)", "Cũng dùng cho thói quen và trạng thái: 結婚しています。" }, "〜ています", "V て います", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a1b2c3d4-0000-0000-0000-000000000013"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Dùng để nhờ vả, yêu cầu hoặc chỉ dẫn lịch sự.", new Guid("b2c3d4e5-0000-0000-0000-000000000021"), 5, "Hãy làm... / Xin hãy...", new List<string> { "Ví dụ: ここに名前を書いてください。(Hãy viết tên vào đây.)" }, "〜てください", "V て ください", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a1b2c3d4-0000-0000-0000-000000000014"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Dùng để mời, rủ ai đó làm gì một cách lịch sự.", new Guid("b2c3d4e5-0000-0000-0000-000000000005"), 5, "Bạn có... không? (rủ rê)", new List<string> { "Ví dụ: いっしょに行きませんか。(Cùng đi nhé?)", "Đáp lại đồng ý: いいですね。/ ええ、ぜひ。" }, "〜ませんか", "V ませんか", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a1b2c3d4-0000-0000-0000-000000000015"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Dùng để đề nghị hoặc chủ động rủ cùng làm việc gì.", new Guid("b2c3d4e5-0000-0000-0000-000000000005"), 5, "Cùng... nào", new List<string> { "Ví dụ: 休みましょう。(Nghỉ thôi nào.)", "Thường dùng để đáp lại câu rủ ませんか." }, "〜ましょう", "V ましょう", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a1b2c3d4-0000-0000-0000-000000000100"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Dùng để giới thiệu hoặc mô tả danh tính, trạng thái.", new Guid("b2c3d4e5-0000-0000-0000-000000000100"), 5, "Là...", new List<string> { "Danh từ đứng trước は là chủ đề." }, "〜です", "N は N です", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "kanjis",
                columns: new[] { "id", "character", "created_at", "kana", "kunyomi", "lesson_id", "level", "meaning", "onyomi", "stroke_count", "updated_at" },
                values: new object[,]
                {
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000001"), "月", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "つき", "つき", new Guid("b2c3d4e5-0000-0000-0000-000000000100"), 5, "Tháng, mặt trăng", "ゲツ、ガツ", 4, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000002"), "火", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "ひ", "ひ", new Guid("b2c3d4e5-0000-0000-0000-000000000100"), 5, "Lửa", "カ", 4, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000003"), "水", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "みず", "みず", new Guid("b2c3d4e5-0000-0000-0000-000000000100"), 5, "Nước", "スイ", 4, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000004"), "木", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "き", "き", new Guid("b2c3d4e5-0000-0000-0000-000000000100"), 5, "Cây, gỗ", "モク、ボク", 4, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000005"), "金", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "かね", "かね、かな", new Guid("b2c3d4e5-0000-0000-0000-000000000100"), 5, "Vàng, tiền", "キン、コン", 8, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000006"), "土", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "つち", "つち", new Guid("b2c3d4e5-0000-0000-0000-000000000100"), 5, "Đất", "ド、ト", 3, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000007"), "人", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "ひと", "ひと", new Guid("b2c3d4e5-0000-0000-0000-000000000100"), 5, "Người", "ジン、ニン", 2, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000008"), "山", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "やま", "やま", new Guid("b2c3d4e5-0000-0000-0000-000000000001"), 5, "Núi", "サン", 3, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000009"), "川", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "かわ", "かわ", new Guid("b2c3d4e5-0000-0000-0000-000000000001"), 5, "Sông", "セン", 3, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000010"), "大", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "おお", "おお(きい)", new Guid("b2c3d4e5-0000-0000-0000-000000000001"), 5, "Lớn, to", "ダイ、タイ", 3, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000011"), "小", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "ちい", "ちい(さい)、こ、お", new Guid("b2c3d4e5-0000-0000-0000-000000000001"), 5, "Nhỏ", "ショウ", 3, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000012"), "学", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "まな", "まな(ぶ)", new Guid("b2c3d4e5-0000-0000-0000-000000000002"), 5, "Học", "ガク", 8, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000013"), "生", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "い", "い(きる)、う(まれる)、なま", new Guid("b2c3d4e5-0000-0000-0000-000000000002"), 5, "Sống, sinh", "セイ、ショウ", 5, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000014"), "先", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "さき", "さき", new Guid("b2c3d4e5-0000-0000-0000-000000000002"), 5, "Trước, tiên", "セン", 6, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000015"), "本", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "ほん", "もと", new Guid("b2c3d4e5-0000-0000-0000-000000000003"), 5, "Sách, gốc", "ホン", 5, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000016"), "車", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "くるま", "くるま", new Guid("b2c3d4e5-0000-0000-0000-000000000004"), 5, "Xe", "シャ", 7, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000017"), "行", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "い", "い(く)、おこな(う)", new Guid("b2c3d4e5-0000-0000-0000-000000000004"), 5, "Đi", "コウ、ギョウ", 6, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000018"), "食", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "た", "た(べる)、く(う)", new Guid("b2c3d4e5-0000-0000-0000-000000000005"), 5, "Ăn", "ショク", 9, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000019"), "飲", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "の", "の(む)", new Guid("b2c3d4e5-0000-0000-0000-000000000005"), 5, "Uống", "イン", 12, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000020"), "見", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "み", "み(る)", new Guid("b2c3d4e5-0000-0000-0000-000000000005"), 5, "Nhìn, thấy", "ケン", 7, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000021"), "町", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "まち", "まち", new Guid("b2c3d4e5-0000-0000-0000-000000000006"), 4, "Thị trấn, phố", "チョウ", 7, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000022"), "駅", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "えき", "", new Guid("b2c3d4e5-0000-0000-0000-000000000006"), 4, "Ga tàu", "エキ", 14, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000023"), "院", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "いん", "", new Guid("b2c3d4e5-0000-0000-0000-000000000007"), 4, "Viện, học viện", "イン", 10, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000024"), "病", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "びょう", "や(む)、やまい", new Guid("b2c3d4e5-0000-0000-0000-000000000007"), 4, "Bệnh", "ビョウ、ヘイ", 10, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000025"), "運", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "うん", "はこ(ぶ)", new Guid("b2c3d4e5-0000-0000-0000-000000000008"), 4, "Vận chuyển, vận", "ウン", 12, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000026"), "動", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "うご", "うご(く)", new Guid("b2c3d4e5-0000-0000-0000-000000000008"), 4, "Động, chuyển động", "ドウ", 11, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000027"), "英", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "えい", "", new Guid("b2c3d4e5-0000-0000-0000-000000000009"), 4, "Anh (nước Anh)", "エイ", 8, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000028"), "教", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "おし", "おし(える)", new Guid("b2c3d4e5-0000-0000-0000-000000000009"), 4, "Dạy, giáo", "キョウ", 11, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000029"), "験", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "けん", "", new Guid("b2c3d4e5-0000-0000-0000-000000000010"), 4, "Nghiệm, thi", "ケン", 18, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000030"), "屋", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "や", "や", new Guid("b2c3d4e5-0000-0000-0000-000000000010"), 4, "Nhà, cửa hàng", "オク", 9, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000031"), "政", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "せい", "まつりごと", new Guid("b2c3d4e5-0000-0000-0000-000000000011"), 3, "Chính trị", "セイ、ショウ", 9, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000032"), "経", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "けい", "へ(る)", new Guid("b2c3d4e5-0000-0000-0000-000000000011"), 3, "Kinh, trải qua", "ケイ、キョウ", 11, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000033"), "済", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "さい", "す(む)、す(ます)", new Guid("b2c3d4e5-0000-0000-0000-000000000012"), 3, "Xong, cứu giúp", "サイ", 11, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000034"), "理", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "り", "", new Guid("b2c3d4e5-0000-0000-0000-000000000012"), 3, "Lý, lẽ", "リ", 11, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000035"), "由", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "ゆう", "よし", new Guid("b2c3d4e5-0000-0000-0000-000000000013"), 3, "Lý do, nguyên do", "ユウ、ユ、ユイ", 5, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000036"), "質", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "しつ", "", new Guid("b2c3d4e5-0000-0000-0000-000000000013"), 3, "Chất, chất lượng", "シツ、シチ、チ", 15, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000037"), "決", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "き", "き(める)、き(まる)", new Guid("b2c3d4e5-0000-0000-0000-000000000014"), 3, "Quyết định", "ケツ", 7, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000038"), "持", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "も", "も(つ)", new Guid("b2c3d4e5-0000-0000-0000-000000000014"), 3, "Cầm, mang, giữ", "ジ", 9, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000039"), "維", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "い", "", new Guid("b2c3d4e5-0000-0000-0000-000000000015"), 2, "Duy (duy trì)", "イ", 14, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000040"), "影", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "かげ", "かげ", new Guid("b2c3d4e5-0000-0000-0000-000000000015"), 2, "Bóng, ảnh hưởng", "エイ", 15, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000041"), "響", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "ひび", "ひび(く)", new Guid("b2c3d4e5-0000-0000-0000-000000000016"), 2, "Vang, âm hưởng", "キョウ", 20, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000042"), "承", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "しょう", "うけたまわ(る)", new Guid("b2c3d4e5-0000-0000-0000-000000000016"), 2, "Tiếp nhận, thừa", "ショウ", 8, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000043"), "傾", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "かたむ", "かたむ(く)", new Guid("b2c3d4e5-0000-0000-0000-000000000017"), 2, "Nghiêng, khuynh", "ケイ", 13, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000044"), "憂", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "うれ", "うれ(い)、う(い)", new Guid("b2c3d4e5-0000-0000-0000-000000000018"), 1, "Lo, ưu", "ユウ", 15, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000045"), "趨", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "すう", "", new Guid("b2c3d4e5-0000-0000-0000-000000000018"), 1, "Xu hướng", "スウ", 17, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000046"), "煩", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "はん", "わずら(わしい)", new Guid("b2c3d4e5-0000-0000-0000-000000000019"), 1, "Phiền, phức tạp", "ハン、ボン", 13, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000047"), "瞬", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "しゅん", "またた(く)", new Guid("b2c3d4e5-0000-0000-0000-000000000019"), 1, "Chớp mắt, thoáng", "シュン", 18, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000100"), "日", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "ひ", "ひ、か", new Guid("b2c3d4e5-0000-0000-0000-000000000100"), 5, "Ngày, mặt trời", "ニチ", 4, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "questions",
                columns: new[] { "id", "answers", "correct_answer", "created_at", "mock_test_id", "section", "text", "updated_at" },
                values: new object[] { new Guid("f6a7b8c9-0000-0000-0000-000000000100"), new List<string> { "わたし", "あなた", "たべる", "にち" }, "わたし", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("e5f6a7b8-0000-0000-0000-000000000100"), 0, "「私」の読み方は何ですか。", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.InsertData(
                table: "vocabularies",
                columns: new[] { "id", "created_at", "kana", "lesson_id", "level", "meaning", "romaji", "word", "word_type" },
                values: new object[,]
                {
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000001"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "がくせい", new Guid("b2c3d4e5-0000-0000-0000-000000000100"), "N5", "Học sinh, sinh viên", "gakusei", "学生", "NOUN" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000002"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "せんせい", new Guid("b2c3d4e5-0000-0000-0000-000000000100"), "N5", "Giáo viên", "sensei", "先生", "NOUN" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000003"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "かいしゃいん", new Guid("b2c3d4e5-0000-0000-0000-000000000100"), "N5", "Nhân viên công ty", "kaishain", "会社員", "NOUN" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000004"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "ほん", new Guid("b2c3d4e5-0000-0000-0000-000000000001"), "N5", "Sách", "hon", "本", "NOUN" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000005"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "かばん", new Guid("b2c3d4e5-0000-0000-0000-000000000001"), "N5", "Cặp, túi xách", "kaban", "鞄", "NOUN" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000006"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "とけい", new Guid("b2c3d4e5-0000-0000-0000-000000000001"), "N5", "Đồng hồ", "tokei", "時計", "NOUN" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000007"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "ここ", new Guid("b2c3d4e5-0000-0000-0000-000000000002"), "N5", "Ở đây", "koko", "ここ", "PRONOUN" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000008"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "がっこう", new Guid("b2c3d4e5-0000-0000-0000-000000000002"), "N5", "Trường học", "gakkou", "学校", "NOUN" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000009"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "いくら", new Guid("b2c3d4e5-0000-0000-0000-000000000002"), "N5", "Bao nhiêu (giá tiền)", "ikura", "いくら", "PRONOUN" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000010"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "きょう", new Guid("b2c3d4e5-0000-0000-0000-000000000003"), "N5", "Hôm nay", "kyou", "今日", "NOUN" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000011"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "おきる", new Guid("b2c3d4e5-0000-0000-0000-000000000003"), "N5", "Thức dậy", "okiru", "起きる", "VERB" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000012"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "べんきょう", new Guid("b2c3d4e5-0000-0000-0000-000000000003"), "N5", "Việc học", "benkyou", "勉強", "NOUN" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000013"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "いく", new Guid("b2c3d4e5-0000-0000-0000-000000000004"), "N5", "Đi", "iku", "行く", "VERB" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000014"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "のむ", new Guid("b2c3d4e5-0000-0000-0000-000000000005"), "N5", "Uống", "nomu", "飲む", "VERB" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000015"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "みる", new Guid("b2c3d4e5-0000-0000-0000-000000000005"), "N5", "Xem, nhìn", "miru", "見る", "VERB" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000016"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "ほしい", new Guid("b2c3d4e5-0000-0000-0000-000000000020"), "N5", "Muốn có", "hoshii", "欲しい", "I_ADJECTIVE" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000017"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "かく", new Guid("b2c3d4e5-0000-0000-0000-000000000021"), "N5", "Viết", "kaku", "書く", "VERB" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000018"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "みつける", new Guid("b2c3d4e5-0000-0000-0000-000000000006"), "N4", "Tìm thấy", "mitsukeru", "見つける", "VERB" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000019"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "かたづける", new Guid("b2c3d4e5-0000-0000-0000-000000000006"), "N4", "Dọn dẹp", "katazukeru", "片付ける", "VERB" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000020"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "できる", new Guid("b2c3d4e5-0000-0000-0000-000000000007"), "N4", "Có thể, làm được", "dekiru", "できる", "VERB" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000021"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "かべ", new Guid("b2c3d4e5-0000-0000-0000-000000000008"), "N4", "Bức tường", "kabe", "壁", "NOUN" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000022"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "しゅみ", new Guid("b2c3d4e5-0000-0000-0000-000000000008"), "N4", "Sở thích", "shumi", "趣味", "NOUN" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000023"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "つづける", new Guid("b2c3d4e5-0000-0000-0000-000000000008"), "N4", "Tiếp tục", "tsuzukeru", "続ける", "VERB" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000024"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "とどける", new Guid("b2c3d4e5-0000-0000-0000-000000000009"), "N4", "Giao, chuyển đến", "todokeru", "届ける", "VERB" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000025"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "こわれる", new Guid("b2c3d4e5-0000-0000-0000-000000000009"), "N4", "Bị hỏng", "kowareru", "壊れる", "VERB" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000026"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "じゅんび", new Guid("b2c3d4e5-0000-0000-0000-000000000010"), "N4", "Chuẩn bị", "junbi", "準備", "NOUN" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000027"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "けいけん", new Guid("b2c3d4e5-0000-0000-0000-000000000010"), "N4", "Kinh nghiệm", "keiken", "経験", "NOUN" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000028"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "じょうきょう", new Guid("b2c3d4e5-0000-0000-0000-000000000011"), "N3", "Tình hình, hoàn cảnh", "joukyou", "状況", "NOUN" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000029"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "かんきょう", new Guid("b2c3d4e5-0000-0000-0000-000000000011"), "N3", "Môi trường", "kankyou", "環境", "NOUN" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000030"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "ふえる", new Guid("b2c3d4e5-0000-0000-0000-000000000012"), "N3", "Tăng lên", "fueru", "増える", "VERB" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000031"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "へる", new Guid("b2c3d4e5-0000-0000-0000-000000000012"), "N3", "Giảm đi", "heru", "減る", "VERB" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000032"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "かくにん", new Guid("b2c3d4e5-0000-0000-0000-000000000013"), "N3", "Xác nhận", "kakunin", "確認", "NOUN" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000033"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "やわらかい", new Guid("b2c3d4e5-0000-0000-0000-000000000013"), "N3", "Mềm, mềm mại", "yawarakai", "柔らかい", "NA_ADJECTIVE" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000034"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "だんだん", new Guid("b2c3d4e5-0000-0000-0000-000000000014"), "N3", "Dần dần", "dandan", "だんだん", "ADVERB" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000035"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "そうだん", new Guid("b2c3d4e5-0000-0000-0000-000000000014"), "N3", "Bàn bạc, tư vấn", "soudan", "相談", "NOUN" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000036"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "いじ", new Guid("b2c3d4e5-0000-0000-0000-000000000015"), "N2", "Duy trì", "iji", "維持", "NOUN" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000037"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "はあく", new Guid("b2c3d4e5-0000-0000-0000-000000000015"), "N2", "Nắm bắt, hiểu rõ", "haaku", "把握", "NOUN" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000038"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "いちじるしい", new Guid("b2c3d4e5-0000-0000-0000-000000000016"), "N2", "Đáng kể, rõ rệt", "ichijirushii", "著しい", "I_ADJECTIVE" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000039"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "まねく", new Guid("b2c3d4e5-0000-0000-0000-000000000016"), "N2", "Mời, gây ra", "maneku", "招く", "VERB" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000040"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "かたよる", new Guid("b2c3d4e5-0000-0000-0000-000000000017"), "N2", "Thiên lệch, nghiêng về", "katayoru", "偏る", "VERB" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000041"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "はんざつ", new Guid("b2c3d4e5-0000-0000-0000-000000000018"), "N1", "Phức tạp, rườm rà", "hanzatsu", "煩雑", "NA_ADJECTIVE" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000042"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "ゆうりょ", new Guid("b2c3d4e5-0000-0000-0000-000000000018"), "N1", "Lo ngại, lo lắng", "yuuryo", "憂慮", "NOUN" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000043"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "すうせい", new Guid("b2c3d4e5-0000-0000-0000-000000000019"), "N1", "Xu thế, xu hướng", "suusei", "趨勢", "NOUN" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000101"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "わたし", new Guid("b2c3d4e5-0000-0000-0000-000000000100"), "N5", "Tôi", "watashi", "私", "PRONOUN" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000102"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "あなた", new Guid("b2c3d4e5-0000-0000-0000-000000000100"), "N5", "Bạn", "anata", "あなた", "PRONOUN" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000103"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "たべる", new Guid("b2c3d4e5-0000-0000-0000-000000000100"), "N5", "Ăn", "taberu", "食べる", "VERB" }
                });

            migrationBuilder.CreateIndex(
                name: "ix_examples_grammar_id",
                table: "examples",
                column: "grammar_id");

            migrationBuilder.CreateIndex(
                name: "ix_examples_kanji_id",
                table: "examples",
                column: "kanji_id");

            migrationBuilder.CreateIndex(
                name: "ix_examples_vocabulary_id",
                table: "examples",
                column: "vocabulary_id");

            migrationBuilder.CreateIndex(
                name: "ix_grammars_lesson_id",
                table: "grammars",
                column: "lesson_id");

            migrationBuilder.CreateIndex(
                name: "ix_kanji_vocabulary_vocabularies_id",
                table: "kanji_vocabulary",
                column: "vocabularies_id");

            migrationBuilder.CreateIndex(
                name: "ix_kanjis_lesson_id",
                table: "kanjis",
                column: "lesson_id");

            migrationBuilder.CreateIndex(
                name: "ix_lessons_lesson_number",
                table: "lessons",
                column: "lesson_number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_lessons_level",
                table: "lessons",
                column: "level");

            migrationBuilder.CreateIndex(
                name: "ix_lessons_source",
                table: "lessons",
                column: "source");

            migrationBuilder.CreateIndex(
                name: "ix_questions_mock_test_id",
                table: "questions",
                column: "mock_test_id");

            migrationBuilder.CreateIndex(
                name: "ix_users_email",
                table: "users",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_vocabulary_lesson_id",
                table: "vocabularies",
                column: "lesson_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "examples");

            migrationBuilder.DropTable(
                name: "kanji_vocabulary");

            migrationBuilder.DropTable(
                name: "questions");

            migrationBuilder.DropTable(
                name: "users");

            migrationBuilder.DropTable(
                name: "grammars");

            migrationBuilder.DropTable(
                name: "kanjis");

            migrationBuilder.DropTable(
                name: "vocabularies");

            migrationBuilder.DropTable(
                name: "mock_tests");

            migrationBuilder.DropTable(
                name: "lessons");
        }
    }
}
