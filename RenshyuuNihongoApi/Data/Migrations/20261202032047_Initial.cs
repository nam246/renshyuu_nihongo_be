using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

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
                    title = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false, defaultValue: ""),
                    lesson_number = table.Column<int>(type: "integer", nullable: false),
                    source = table.Column<string>(type: "text", nullable: false, defaultValue: "OTHER"),
                    level = table.Column<string>(type: "text", nullable: false, defaultValue: "N5"),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_lessons", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "listenings",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    level = table.Column<int>(type: "integer", nullable: false),
                    source = table.Column<int>(type: "integer", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_listenings", x => x.id);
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
                name: "readings",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    level = table.Column<int>(type: "integer", nullable: false),
                    source = table.Column<int>(type: "integer", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_readings", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    email = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    username = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    password = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    role = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    current_level = table.Column<string>(type: "text", nullable: false, defaultValue: "N5"),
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
                    pattern = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false, defaultValue: ""),
                    structure = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false, defaultValue: ""),
                    meaning = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false, defaultValue: ""),
                    explanation = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    level = table.Column<string>(type: "text", nullable: false, defaultValue: "N5"),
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
                    character = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    sino_vi = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    meaning = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    on_yomi = table.Column<List<string>>(type: "text[]", nullable: false),
                    kun_yomi = table.Column<List<string>>(type: "text[]", nullable: false),
                    level = table.Column<string>(type: "text", nullable: false, defaultValue: "N5"),
                    stroke_count = table.Column<int>(type: "integer", nullable: true, defaultValue: 0),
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
                    meaning = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    word_type = table.Column<string>(type: "text", nullable: false, defaultValue: "OTHER"),
                    level = table.Column<string>(type: "text", nullable: false, defaultValue: "N5"),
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
                    question_title = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    listening_id = table.Column<Guid>(type: "uuid", nullable: true),
                    mock_test_id = table.Column<Guid>(type: "uuid", nullable: true),
                    reading_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_questions", x => x.id);
                    table.ForeignKey(
                        name: "fk_questions_listenings_listening_id",
                        column: x => x.listening_id,
                        principalTable: "listenings",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_questions_mock_tests_mock_test_id",
                        column: x => x.mock_test_id,
                        principalTable: "mock_tests",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_questions_readings_reading_id",
                        column: x => x.reading_id,
                        principalTable: "readings",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "refresh_tokens",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    user_id = table.Column<int>(type: "integer", nullable: false),
                    user_id1 = table.Column<Guid>(type: "uuid", nullable: false),
                    jwt_id = table.Column<string>(type: "text", nullable: true),
                    is_used = table.Column<bool>(type: "boolean", nullable: false),
                    is_revoked = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    expired_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_refresh_tokens", x => x.id);
                    table.ForeignKey(
                        name: "fk_refresh_tokens_users_user_id1",
                        column: x => x.user_id1,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "examples",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    vocabulary_id = table.Column<Guid>(type: "uuid", nullable: true),
                    grammar_id = table.Column<Guid>(type: "uuid", nullable: true),
                    kanji_id = table.Column<Guid>(type: "uuid", nullable: true),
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
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_examples_kanjis_kanji_id",
                        column: x => x.kanji_id,
                        principalTable: "kanjis",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_examples_vocabularies_vocabulary_id",
                        column: x => x.vocabulary_id,
                        principalTable: "vocabularies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "notes",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    vocabulary_id = table.Column<Guid>(type: "uuid", nullable: true),
                    grammar_id = table.Column<Guid>(type: "uuid", nullable: true),
                    kanji_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_notes", x => x.id);
                    table.ForeignKey(
                        name: "fk_notes_grammars_grammar_id",
                        column: x => x.grammar_id,
                        principalTable: "grammars",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_notes_kanjis_kanji_id",
                        column: x => x.kanji_id,
                        principalTable: "kanjis",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_notes_vocabularies_vocabulary_id",
                        column: x => x.vocabulary_id,
                        principalTable: "vocabularies",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "reviews",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    vocabulary_id = table.Column<Guid>(type: "uuid", nullable: true),
                    grammar_id = table.Column<Guid>(type: "uuid", nullable: true),
                    kanji_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_reviews", x => x.id);
                    table.CheckConstraint("ck_bookmarked_single_target", "num_nonnulls(vocabulary_id, grammar_id, kanji_id) = 1");
                    table.ForeignKey(
                        name: "fk_reviews_grammars_grammar_id",
                        column: x => x.grammar_id,
                        principalTable: "grammars",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_reviews_kanjis_kanji_id",
                        column: x => x.kanji_id,
                        principalTable: "kanjis",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_reviews_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_reviews_vocabularies_vocabulary_id",
                        column: x => x.vocabulary_id,
                        principalTable: "vocabularies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "medias",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    url = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    path = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    mime_type = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    size = table.Column<int>(type: "integer", nullable: false),
                    listening_id = table.Column<Guid>(type: "uuid", nullable: true),
                    question_id = table.Column<Guid>(type: "uuid", nullable: true),
                    reading_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_medias", x => x.id);
                    table.ForeignKey(
                        name: "fk_medias_listenings_listening_id",
                        column: x => x.listening_id,
                        principalTable: "listenings",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_medias_questions_question_id",
                        column: x => x.question_id,
                        principalTable: "questions",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_medias_readings_reading_id",
                        column: x => x.reading_id,
                        principalTable: "readings",
                        principalColumn: "id");
                });

            migrationBuilder.InsertData(
                table: "lessons",
                columns: new[] { "id", "created_at", "lesson_number", "level", "title", "updated_at" },
                values: new object[,]
                {
                    { new Guid("b2c3d4e5-0000-0000-0000-000000000001"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2, "N5", "Minna no Nihongo - Bài 2", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("b2c3d4e5-0000-0000-0000-000000000002"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 3, "N5", "Minna no Nihongo - Bài 3", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("b2c3d4e5-0000-0000-0000-000000000003"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 4, "N5", "Minna no Nihongo - Bài 4", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("b2c3d4e5-0000-0000-0000-000000000004"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 5, "N5", "Minna no Nihongo - Bài 5", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("b2c3d4e5-0000-0000-0000-000000000005"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 6, "N5", "Minna no Nihongo - Bài 6", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "lessons",
                columns: new[] { "id", "created_at", "lesson_number", "level", "source", "title", "updated_at" },
                values: new object[,]
                {
                    { new Guid("b2c3d4e5-0000-0000-0000-000000000006"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 26, "N4", "MINNA_NO_NIHONGO_N4", "Minna no Nihongo - Bài 26", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("b2c3d4e5-0000-0000-0000-000000000007"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 27, "N4", "MINNA_NO_NIHONGO_N4", "Minna no Nihongo - Bài 27", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("b2c3d4e5-0000-0000-0000-000000000008"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 28, "N4", "MINNA_NO_NIHONGO_N4", "Minna no Nihongo - Bài 28", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("b2c3d4e5-0000-0000-0000-000000000009"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 29, "N4", "MINNA_NO_NIHONGO_N4", "Minna no Nihongo - Bài 29", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("b2c3d4e5-0000-0000-0000-000000000010"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 30, "N4", "MINNA_NO_NIHONGO_N4", "Minna no Nihongo - Bài 30", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("b2c3d4e5-0000-0000-0000-000000000011"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 51, "N3", "TRY", "Try! N3 - Bài 1", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("b2c3d4e5-0000-0000-0000-000000000012"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 52, "N3", "TRY", "Try! N3 - Bài 2", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("b2c3d4e5-0000-0000-0000-000000000013"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 53, "N3", "TRY", "Try! N3 - Bài 3", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("b2c3d4e5-0000-0000-0000-000000000014"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 54, "N3", "TRY", "Try! N3 - Bài 4", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("b2c3d4e5-0000-0000-0000-000000000015"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 71, "N2", "SOUMATOME", "Shin Kanzen Master N2 - Bài 1", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("b2c3d4e5-0000-0000-0000-000000000016"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 72, "N2", "SOUMATOME", "Shin Kanzen Master N2 - Bài 2", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("b2c3d4e5-0000-0000-0000-000000000017"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 73, "N2", "SOUMATOME", "Shin Kanzen Master N2 - Bài 3", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("b2c3d4e5-0000-0000-0000-000000000018"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 91, "N1", "SOUMATOME", "Shin Kanzen Master N1 - Bài 1", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("b2c3d4e5-0000-0000-0000-000000000019"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 92, "N1", "SOUMATOME", "Shin Kanzen Master N1 - Bài 2", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "lessons",
                columns: new[] { "id", "created_at", "lesson_number", "level", "title", "updated_at" },
                values: new object[,]
                {
                    { new Guid("b2c3d4e5-0000-0000-0000-000000000020"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 13, "N5", "Minna no Nihongo - Bài 13", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("b2c3d4e5-0000-0000-0000-000000000021"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 14, "N5", "Minna no Nihongo - Bài 14", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("b2c3d4e5-0000-0000-0000-000000000100"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "N5", "Minna no Nihongo - Bài 1", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "mock_tests",
                columns: new[] { "id", "created_at", "level", "updated_at" },
                values: new object[] { new Guid("e5f6a7b8-0000-0000-0000-000000000100"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 5, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.InsertData(
                table: "users",
                columns: new[] { "id", "created_at", "current_level", "email", "password", "role", "updated_at", "username" },
                values: new object[] { new Guid("a7b8c9d0-0000-0000-0000-000000000100"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "N5", "admin@renshyuu.local", "$2a$11$WCHb.33AJW2F/tNoR0Hcg.1kpYJVRuR1Gp8rXhhGBw9nOvk38Uqs6", "Administrator", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "admin" });

            migrationBuilder.InsertData(
                table: "grammars",
                columns: new[] { "id", "created_at", "explanation", "lesson_id", "level", "meaning", "pattern", "structure", "updated_at" },
                values: new object[,]
                {
                    { new Guid("a1b2c3d4-0000-0000-0000-000000000001"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Dạng phủ định của です, dùng để phủ định danh từ.", new Guid("b2c3d4e5-0000-0000-0000-000000000100"), "N5", "Không phải là...", "〜じゃありません", "N は N じゃありません", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a1b2c3d4-0000-0000-0000-000000000002"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Thêm か vào cuối câu để tạo câu hỏi Yes/No.", new Guid("b2c3d4e5-0000-0000-0000-000000000100"), "N5", "...phải không?", "〜ですか", "S + ですか", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a1b2c3d4-0000-0000-0000-000000000003"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Trợ từ も thay thế は hoặc が để chỉ sự giống nhau, 'cũng'.", new Guid("b2c3d4e5-0000-0000-0000-000000000100"), "N5", "Cũng là...", "〜も", "N も N です", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a1b2c3d4-0000-0000-0000-000000000004"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Trợ từ の nối hai danh từ, thể hiện sở hữu, thuộc tính hoặc nguồn gốc.", new Guid("b2c3d4e5-0000-0000-0000-000000000100"), "N5", "N2 của N1", "〜の", "N1 の N2", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a1b2c3d4-0000-0000-0000-000000000005"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Chỉ định đồ vật theo khoảng cách: gần người nói, gần người nghe, xa cả hai.", new Guid("b2c3d4e5-0000-0000-0000-000000000001"), "N5", "Cái này / cái đó / cái kia là...", "これ/それ/あれ", "これ/それ/あれ は N です", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a1b2c3d4-0000-0000-0000-000000000006"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Trợ từ を đánh dấu tân ngữ trực tiếp của động từ.", new Guid("b2c3d4e5-0000-0000-0000-000000000005"), "N5", "Làm (hành động) với N", "〜を〜ます", "N を V ます", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a1b2c3d4-0000-0000-0000-000000000007"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Trợ từ に chỉ điểm đến của các động từ di chuyển (行きます、来ます、帰ります).", new Guid("b2c3d4e5-0000-0000-0000-000000000004"), "N5", "Đi đến...", "〜に行きます", "Địa điểm に 行きます", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a1b2c3d4-0000-0000-0000-000000000008"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Trợ từ で chỉ nơi diễn ra hành động.", new Guid("b2c3d4e5-0000-0000-0000-000000000005"), "N5", "Làm gì ở đâu", "〜で〜ます", "Địa điểm で V ます", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a1b2c3d4-0000-0000-0000-000000000009"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Diễn tả hành động thực hiện cùng người khác.", new Guid("b2c3d4e5-0000-0000-0000-000000000004"), "N5", "Cùng với N làm gì", "〜と一緒に", "N と 一緒に V ます", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a1b2c3d4-0000-0000-0000-000000000010"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Diễn tả mong muốn sở hữu một vật.", new Guid("b2c3d4e5-0000-0000-0000-000000000020"), "N5", "Muốn có N", "〜がほしいです", "N が ほしいです", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a1b2c3d4-0000-0000-0000-000000000011"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Diễn tả mong muốn thực hiện một hành động.", new Guid("b2c3d4e5-0000-0000-0000-000000000020"), "N5", "Muốn làm gì", "〜たいです", "V(ます bỏ ます) たいです", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a1b2c3d4-0000-0000-0000-000000000012"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Diễn tả hành động đang diễn ra hoặc trạng thái kéo dài.", new Guid("b2c3d4e5-0000-0000-0000-000000000021"), "N5", "Đang làm...", "〜ています", "V て います", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a1b2c3d4-0000-0000-0000-000000000013"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Dùng để nhờ vả, yêu cầu hoặc chỉ dẫn lịch sự.", new Guid("b2c3d4e5-0000-0000-0000-000000000021"), "N5", "Hãy làm... / Xin hãy...", "〜てください", "V て ください", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a1b2c3d4-0000-0000-0000-000000000014"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Dùng để mời, rủ ai đó làm gì một cách lịch sự.", new Guid("b2c3d4e5-0000-0000-0000-000000000005"), "N5", "Bạn có... không? (rủ rê)", "〜ませんか", "V ませんか", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a1b2c3d4-0000-0000-0000-000000000015"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Dùng để đề nghị hoặc chủ động rủ cùng làm việc gì.", new Guid("b2c3d4e5-0000-0000-0000-000000000005"), "N5", "Cùng... nào", "〜ましょう", "V ましょう", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a1b2c3d4-0000-0000-0000-000000000100"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Dùng để giới thiệu hoặc mô tả danh tính, trạng thái.", new Guid("b2c3d4e5-0000-0000-0000-000000000100"), "N5", "Là...", "〜です", "N は N です", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "kanjis",
                columns: new[] { "id", "character", "created_at", "kun_yomi", "lesson_id", "level", "meaning", "on_yomi", "sino_vi", "stroke_count", "updated_at" },
                values: new object[,]
                {
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000001"), "月", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new List<string> { "つき" }, new Guid("b2c3d4e5-0000-0000-0000-000000000100"), "N5", "Tháng, mặt trăng", new List<string> { "ゲツ", "ガツ" }, "つき", 4, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000002"), "火", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new List<string> { "ひ" }, new Guid("b2c3d4e5-0000-0000-0000-000000000100"), "N5", "Lửa", new List<string> { "カ" }, "ひ", 4, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000003"), "水", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new List<string> { "みず" }, new Guid("b2c3d4e5-0000-0000-0000-000000000100"), "N5", "Nước", new List<string> { "スイ" }, "みず", 4, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000004"), "木", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new List<string> { "き" }, new Guid("b2c3d4e5-0000-0000-0000-000000000100"), "N5", "Cây, gỗ", new List<string> { "モク", "ボク" }, "き", 4, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000005"), "金", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new List<string> { "かね", "かな" }, new Guid("b2c3d4e5-0000-0000-0000-000000000100"), "N5", "Vàng, tiền", new List<string> { "キン", "コン" }, "かね", 8, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000006"), "土", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new List<string> { "つち" }, new Guid("b2c3d4e5-0000-0000-0000-000000000100"), "N5", "Đất", new List<string> { "ド", "ト" }, "つち", 3, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000007"), "人", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new List<string> { "ひと" }, new Guid("b2c3d4e5-0000-0000-0000-000000000100"), "N5", "Người", new List<string> { "ジン", "ニン" }, "ひと", 2, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000008"), "山", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new List<string> { "やま" }, new Guid("b2c3d4e5-0000-0000-0000-000000000001"), "N5", "Núi", new List<string> { "サン" }, "やま", 3, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000009"), "川", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new List<string> { "かわ" }, new Guid("b2c3d4e5-0000-0000-0000-000000000001"), "N5", "Sông", new List<string> { "セン" }, "かわ", 3, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000010"), "大", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new List<string> { "おお(きい)" }, new Guid("b2c3d4e5-0000-0000-0000-000000000001"), "N5", "Lớn, to", new List<string> { "ダイ", "タイ" }, "おお", 3, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000011"), "小", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new List<string> { "ちい(さい)", "こ", "お" }, new Guid("b2c3d4e5-0000-0000-0000-000000000001"), "N5", "Nhỏ", new List<string> { "ショウ" }, "ちい", 3, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000012"), "学", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new List<string> { "まな(ぶ)" }, new Guid("b2c3d4e5-0000-0000-0000-000000000002"), "N5", "Học", new List<string> { "ガク" }, "まな", 8, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000013"), "生", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new List<string> { "い(きる)", "う(まれる)", "なま" }, new Guid("b2c3d4e5-0000-0000-0000-000000000002"), "N5", "Sống, sinh", new List<string> { "セイ", "ショウ" }, "い", 5, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000014"), "先", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new List<string> { "さき" }, new Guid("b2c3d4e5-0000-0000-0000-000000000002"), "N5", "Trước, tiên", new List<string> { "セン" }, "さき", 6, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000015"), "本", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new List<string> { "もと" }, new Guid("b2c3d4e5-0000-0000-0000-000000000003"), "N5", "Sách, gốc", new List<string> { "ホン" }, "ほん", 5, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000016"), "車", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new List<string> { "くるま" }, new Guid("b2c3d4e5-0000-0000-0000-000000000004"), "N5", "Xe", new List<string> { "シャ" }, "くるま", 7, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000017"), "行", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new List<string> { "い(く)", "おこな(う)" }, new Guid("b2c3d4e5-0000-0000-0000-000000000004"), "N5", "Đi", new List<string> { "コウ", "ギョウ" }, "い", 6, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000018"), "食", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new List<string> { "た(べる)", "く(う)" }, new Guid("b2c3d4e5-0000-0000-0000-000000000005"), "N5", "Ăn", new List<string> { "ショク" }, "た", 9, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000019"), "飲", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new List<string> { "の(む)" }, new Guid("b2c3d4e5-0000-0000-0000-000000000005"), "N5", "Uống", new List<string> { "イン" }, "の", 12, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000020"), "見", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new List<string> { "み(る)" }, new Guid("b2c3d4e5-0000-0000-0000-000000000005"), "N5", "Nhìn, thấy", new List<string> { "ケン" }, "み", 7, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000021"), "町", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new List<string> { "まち" }, new Guid("b2c3d4e5-0000-0000-0000-000000000006"), "N4", "Thị trấn, phố", new List<string> { "チョウ" }, "まち", 7, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000022"), "駅", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new List<string>(), new Guid("b2c3d4e5-0000-0000-0000-000000000006"), "N4", "Ga tàu", new List<string> { "エキ" }, "えき", 14, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000023"), "院", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new List<string>(), new Guid("b2c3d4e5-0000-0000-0000-000000000007"), "N4", "Viện, học viện", new List<string> { "イン" }, "いん", 10, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000024"), "病", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new List<string> { "や(む)", "やまい" }, new Guid("b2c3d4e5-0000-0000-0000-000000000007"), "N4", "Bệnh", new List<string> { "ビョウ", "ヘイ" }, "びょう", 10, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000025"), "運", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new List<string> { "はこ(ぶ)" }, new Guid("b2c3d4e5-0000-0000-0000-000000000008"), "N4", "Vận chuyển, vận", new List<string> { "ウン" }, "うん", 12, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000026"), "動", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new List<string> { "うご(く)" }, new Guid("b2c3d4e5-0000-0000-0000-000000000008"), "N4", "Động, chuyển động", new List<string> { "ドウ" }, "うご", 11, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000027"), "英", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new List<string>(), new Guid("b2c3d4e5-0000-0000-0000-000000000009"), "N4", "Anh (nước Anh)", new List<string> { "エイ" }, "えい", 8, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000028"), "教", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new List<string> { "おし(える)" }, new Guid("b2c3d4e5-0000-0000-0000-000000000009"), "N4", "Dạy, giáo", new List<string> { "キョウ" }, "おし", 11, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000029"), "験", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new List<string>(), new Guid("b2c3d4e5-0000-0000-0000-000000000010"), "N4", "Nghiệm, thi", new List<string> { "ケン" }, "けん", 18, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000030"), "屋", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new List<string> { "や" }, new Guid("b2c3d4e5-0000-0000-0000-000000000010"), "N4", "Nhà, cửa hàng", new List<string> { "オク" }, "や", 9, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000031"), "政", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new List<string> { "まつりごと" }, new Guid("b2c3d4e5-0000-0000-0000-000000000011"), "N3", "Chính trị", new List<string> { "セイ", "ショウ" }, "せい", 9, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000032"), "経", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new List<string> { "へ(る)" }, new Guid("b2c3d4e5-0000-0000-0000-000000000011"), "N3", "Kinh, trải qua", new List<string> { "ケイ", "キョウ" }, "けい", 11, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000033"), "済", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new List<string> { "す(む)", "す(ます)" }, new Guid("b2c3d4e5-0000-0000-0000-000000000012"), "N3", "Xong, cứu giúp", new List<string> { "サイ" }, "さい", 11, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000034"), "理", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new List<string>(), new Guid("b2c3d4e5-0000-0000-0000-000000000012"), "N3", "Lý, lẽ", new List<string> { "リ" }, "り", 11, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000035"), "由", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new List<string> { "よし" }, new Guid("b2c3d4e5-0000-0000-0000-000000000013"), "N3", "Lý do, nguyên do", new List<string> { "ユウ", "ユ", "ユイ" }, "ゆう", 5, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000036"), "質", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new List<string>(), new Guid("b2c3d4e5-0000-0000-0000-000000000013"), "N3", "Chất, chất lượng", new List<string> { "シツ", "シチ", "チ" }, "しつ", 15, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000037"), "決", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new List<string> { "き(める)", "き(まる)" }, new Guid("b2c3d4e5-0000-0000-0000-000000000014"), "N3", "Quyết định", new List<string> { "ケツ" }, "き", 7, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000038"), "持", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new List<string> { "も(つ)" }, new Guid("b2c3d4e5-0000-0000-0000-000000000014"), "N3", "Cầm, mang, giữ", new List<string> { "ジ" }, "も", 9, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000039"), "維", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new List<string>(), new Guid("b2c3d4e5-0000-0000-0000-000000000015"), "N2", "Duy (duy trì)", new List<string> { "イ" }, "い", 14, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000040"), "影", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new List<string> { "かげ" }, new Guid("b2c3d4e5-0000-0000-0000-000000000015"), "N2", "Bóng, ảnh hưởng", new List<string> { "エイ" }, "かげ", 15, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000041"), "響", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new List<string> { "ひび(く)" }, new Guid("b2c3d4e5-0000-0000-0000-000000000016"), "N2", "Vang, âm hưởng", new List<string> { "キョウ" }, "ひび", 20, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000042"), "承", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new List<string> { "うけたまわ(る)" }, new Guid("b2c3d4e5-0000-0000-0000-000000000016"), "N2", "Tiếp nhận, thừa", new List<string> { "ショウ" }, "しょう", 8, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000043"), "傾", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new List<string> { "かたむ(く)" }, new Guid("b2c3d4e5-0000-0000-0000-000000000017"), "N2", "Nghiêng, khuynh", new List<string> { "ケイ" }, "かたむ", 13, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000044"), "憂", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new List<string> { "うれ(い)", "う(い)" }, new Guid("b2c3d4e5-0000-0000-0000-000000000018"), "N1", "Lo, ưu", new List<string> { "ユウ" }, "うれ", 15, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000045"), "趨", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new List<string>(), new Guid("b2c3d4e5-0000-0000-0000-000000000018"), "N1", "Xu hướng", new List<string> { "スウ" }, "すう", 17, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000046"), "煩", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new List<string> { "わずら(わしい)" }, new Guid("b2c3d4e5-0000-0000-0000-000000000019"), "N1", "Phiền, phức tạp", new List<string> { "ハン", "ボン" }, "はん", 13, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000047"), "瞬", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new List<string> { "またた(く)" }, new Guid("b2c3d4e5-0000-0000-0000-000000000019"), "N1", "Chớp mắt, thoáng", new List<string> { "シュン" }, "しゅん", 18, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("d4e5f6a7-0000-0000-0000-000000000100"), "日", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new List<string> { "ひ", "か" }, new Guid("b2c3d4e5-0000-0000-0000-000000000100"), "N5", "Ngày, mặt trời", new List<string> { "ニチ" }, "ひ", 4, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "vocabularies",
                columns: new[] { "id", "created_at", "kana", "lesson_id", "level", "meaning", "romaji", "updated_at", "word" },
                values: new object[,]
                {
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000001"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "がくせい", new Guid("b2c3d4e5-0000-0000-0000-000000000100"), "N5", "Học sinh, sinh viên", "gakusei", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "学生" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000002"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "せんせい", new Guid("b2c3d4e5-0000-0000-0000-000000000100"), "N5", "Giáo viên", "sensei", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "先生" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000003"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "かいしゃいん", new Guid("b2c3d4e5-0000-0000-0000-000000000100"), "N5", "Nhân viên công ty", "kaishain", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "会社員" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000004"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "ほん", new Guid("b2c3d4e5-0000-0000-0000-000000000001"), "N5", "Sách", "hon", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "本" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000005"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "かばん", new Guid("b2c3d4e5-0000-0000-0000-000000000001"), "N5", "Cặp, túi xách", "kaban", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "鞄" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000006"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "とけい", new Guid("b2c3d4e5-0000-0000-0000-000000000001"), "N5", "Đồng hồ", "tokei", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "時計" }
                });

            migrationBuilder.InsertData(
                table: "vocabularies",
                columns: new[] { "id", "created_at", "kana", "lesson_id", "level", "meaning", "romaji", "updated_at", "word", "word_type" },
                values: new object[] { new Guid("c3d4e5f6-0000-0000-0000-000000000007"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "ここ", new Guid("b2c3d4e5-0000-0000-0000-000000000002"), "N5", "Ở đây", "koko", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "ここ", "PRONOUN" });

            migrationBuilder.InsertData(
                table: "vocabularies",
                columns: new[] { "id", "created_at", "kana", "lesson_id", "level", "meaning", "romaji", "updated_at", "word" },
                values: new object[] { new Guid("c3d4e5f6-0000-0000-0000-000000000008"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "がっこう", new Guid("b2c3d4e5-0000-0000-0000-000000000002"), "N5", "Trường học", "gakkou", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "学校" });

            migrationBuilder.InsertData(
                table: "vocabularies",
                columns: new[] { "id", "created_at", "kana", "lesson_id", "level", "meaning", "romaji", "updated_at", "word", "word_type" },
                values: new object[] { new Guid("c3d4e5f6-0000-0000-0000-000000000009"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "いくら", new Guid("b2c3d4e5-0000-0000-0000-000000000002"), "N5", "Bao nhiêu (giá tiền)", "ikura", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "いくら", "PRONOUN" });

            migrationBuilder.InsertData(
                table: "vocabularies",
                columns: new[] { "id", "created_at", "kana", "lesson_id", "level", "meaning", "romaji", "updated_at", "word" },
                values: new object[] { new Guid("c3d4e5f6-0000-0000-0000-000000000010"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "きょう", new Guid("b2c3d4e5-0000-0000-0000-000000000003"), "N5", "Hôm nay", "kyou", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "今日" });

            migrationBuilder.InsertData(
                table: "vocabularies",
                columns: new[] { "id", "created_at", "kana", "lesson_id", "level", "meaning", "romaji", "updated_at", "word", "word_type" },
                values: new object[] { new Guid("c3d4e5f6-0000-0000-0000-000000000011"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "おきる", new Guid("b2c3d4e5-0000-0000-0000-000000000003"), "N5", "Thức dậy", "okiru", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "起きる", "VERB" });

            migrationBuilder.InsertData(
                table: "vocabularies",
                columns: new[] { "id", "created_at", "kana", "lesson_id", "level", "meaning", "romaji", "updated_at", "word" },
                values: new object[] { new Guid("c3d4e5f6-0000-0000-0000-000000000012"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "べんきょう", new Guid("b2c3d4e5-0000-0000-0000-000000000003"), "N5", "Việc học", "benkyou", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "勉強" });

            migrationBuilder.InsertData(
                table: "vocabularies",
                columns: new[] { "id", "created_at", "kana", "lesson_id", "level", "meaning", "romaji", "updated_at", "word", "word_type" },
                values: new object[,]
                {
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000013"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "いく", new Guid("b2c3d4e5-0000-0000-0000-000000000004"), "N5", "Đi", "iku", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "行く", "VERB" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000014"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "のむ", new Guid("b2c3d4e5-0000-0000-0000-000000000005"), "N5", "Uống", "nomu", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "飲む", "VERB" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000015"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "みる", new Guid("b2c3d4e5-0000-0000-0000-000000000005"), "N5", "Xem, nhìn", "miru", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "見る", "VERB" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000016"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "ほしい", new Guid("b2c3d4e5-0000-0000-0000-000000000020"), "N5", "Muốn có", "hoshii", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "欲しい", "I_ADJECTIVE" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000017"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "かく", new Guid("b2c3d4e5-0000-0000-0000-000000000021"), "N5", "Viết", "kaku", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "書く", "VERB" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000018"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "みつける", new Guid("b2c3d4e5-0000-0000-0000-000000000006"), "N4", "Tìm thấy", "mitsukeru", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "見つける", "VERB" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000019"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "かたづける", new Guid("b2c3d4e5-0000-0000-0000-000000000006"), "N4", "Dọn dẹp", "katazukeru", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "片付ける", "VERB" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000020"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "できる", new Guid("b2c3d4e5-0000-0000-0000-000000000007"), "N4", "Có thể, làm được", "dekiru", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "できる", "VERB" }
                });

            migrationBuilder.InsertData(
                table: "vocabularies",
                columns: new[] { "id", "created_at", "kana", "lesson_id", "level", "meaning", "romaji", "updated_at", "word" },
                values: new object[,]
                {
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000021"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "かべ", new Guid("b2c3d4e5-0000-0000-0000-000000000008"), "N4", "Bức tường", "kabe", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "壁" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000022"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "しゅみ", new Guid("b2c3d4e5-0000-0000-0000-000000000008"), "N4", "Sở thích", "shumi", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "趣味" }
                });

            migrationBuilder.InsertData(
                table: "vocabularies",
                columns: new[] { "id", "created_at", "kana", "lesson_id", "level", "meaning", "romaji", "updated_at", "word", "word_type" },
                values: new object[,]
                {
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000023"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "つづける", new Guid("b2c3d4e5-0000-0000-0000-000000000008"), "N4", "Tiếp tục", "tsuzukeru", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "続ける", "VERB" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000024"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "とどける", new Guid("b2c3d4e5-0000-0000-0000-000000000009"), "N4", "Giao, chuyển đến", "todokeru", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "届ける", "VERB" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000025"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "こわれる", new Guid("b2c3d4e5-0000-0000-0000-000000000009"), "N4", "Bị hỏng", "kowareru", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "壊れる", "VERB" }
                });

            migrationBuilder.InsertData(
                table: "vocabularies",
                columns: new[] { "id", "created_at", "kana", "lesson_id", "level", "meaning", "romaji", "updated_at", "word" },
                values: new object[,]
                {
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000026"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "じゅんび", new Guid("b2c3d4e5-0000-0000-0000-000000000010"), "N4", "Chuẩn bị", "junbi", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "準備" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000027"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "けいけん", new Guid("b2c3d4e5-0000-0000-0000-000000000010"), "N4", "Kinh nghiệm", "keiken", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "経験" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000028"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "じょうきょう", new Guid("b2c3d4e5-0000-0000-0000-000000000011"), "N3", "Tình hình, hoàn cảnh", "joukyou", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "状況" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000029"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "かんきょう", new Guid("b2c3d4e5-0000-0000-0000-000000000011"), "N3", "Môi trường", "kankyou", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "環境" }
                });

            migrationBuilder.InsertData(
                table: "vocabularies",
                columns: new[] { "id", "created_at", "kana", "lesson_id", "level", "meaning", "romaji", "updated_at", "word", "word_type" },
                values: new object[,]
                {
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000030"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "ふえる", new Guid("b2c3d4e5-0000-0000-0000-000000000012"), "N3", "Tăng lên", "fueru", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "増える", "VERB" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000031"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "へる", new Guid("b2c3d4e5-0000-0000-0000-000000000012"), "N3", "Giảm đi", "heru", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "減る", "VERB" }
                });

            migrationBuilder.InsertData(
                table: "vocabularies",
                columns: new[] { "id", "created_at", "kana", "lesson_id", "level", "meaning", "romaji", "updated_at", "word" },
                values: new object[] { new Guid("c3d4e5f6-0000-0000-0000-000000000032"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "かくにん", new Guid("b2c3d4e5-0000-0000-0000-000000000013"), "N3", "Xác nhận", "kakunin", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "確認" });

            migrationBuilder.InsertData(
                table: "vocabularies",
                columns: new[] { "id", "created_at", "kana", "lesson_id", "level", "meaning", "romaji", "updated_at", "word", "word_type" },
                values: new object[,]
                {
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000033"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "やわらかい", new Guid("b2c3d4e5-0000-0000-0000-000000000013"), "N3", "Mềm, mềm mại", "yawarakai", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "柔らかい", "NA_ADJECTIVE" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000034"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "だんだん", new Guid("b2c3d4e5-0000-0000-0000-000000000014"), "N3", "Dần dần", "dandan", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "だんだん", "ADVERB" }
                });

            migrationBuilder.InsertData(
                table: "vocabularies",
                columns: new[] { "id", "created_at", "kana", "lesson_id", "level", "meaning", "romaji", "updated_at", "word" },
                values: new object[,]
                {
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000035"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "そうだん", new Guid("b2c3d4e5-0000-0000-0000-000000000014"), "N3", "Bàn bạc, tư vấn", "soudan", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "相談" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000036"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "いじ", new Guid("b2c3d4e5-0000-0000-0000-000000000015"), "N2", "Duy trì", "iji", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "維持" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000037"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "はあく", new Guid("b2c3d4e5-0000-0000-0000-000000000015"), "N2", "Nắm bắt, hiểu rõ", "haaku", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "把握" }
                });

            migrationBuilder.InsertData(
                table: "vocabularies",
                columns: new[] { "id", "created_at", "kana", "lesson_id", "level", "meaning", "romaji", "updated_at", "word", "word_type" },
                values: new object[,]
                {
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000038"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "いちじるしい", new Guid("b2c3d4e5-0000-0000-0000-000000000016"), "N2", "Đáng kể, rõ rệt", "ichijirushii", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "著しい", "I_ADJECTIVE" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000039"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "まねく", new Guid("b2c3d4e5-0000-0000-0000-000000000016"), "N2", "Mời, gây ra", "maneku", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "招く", "VERB" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000040"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "かたよる", new Guid("b2c3d4e5-0000-0000-0000-000000000017"), "N2", "Thiên lệch, nghiêng về", "katayoru", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "偏る", "VERB" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000041"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "はんざつ", new Guid("b2c3d4e5-0000-0000-0000-000000000018"), "N1", "Phức tạp, rườm rà", "hanzatsu", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "煩雑", "NA_ADJECTIVE" }
                });

            migrationBuilder.InsertData(
                table: "vocabularies",
                columns: new[] { "id", "created_at", "kana", "lesson_id", "level", "meaning", "romaji", "updated_at", "word" },
                values: new object[,]
                {
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000042"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "ゆうりょ", new Guid("b2c3d4e5-0000-0000-0000-000000000018"), "N1", "Lo ngại, lo lắng", "yuuryo", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "憂慮" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000043"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "すうせい", new Guid("b2c3d4e5-0000-0000-0000-000000000019"), "N1", "Xu thế, xu hướng", "suusei", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "趨勢" }
                });

            migrationBuilder.InsertData(
                table: "vocabularies",
                columns: new[] { "id", "created_at", "kana", "lesson_id", "level", "meaning", "romaji", "updated_at", "word", "word_type" },
                values: new object[,]
                {
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000101"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "わたし", new Guid("b2c3d4e5-0000-0000-0000-000000000100"), "N5", "Tôi", "watashi", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "私", "PRONOUN" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000102"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "あなた", new Guid("b2c3d4e5-0000-0000-0000-000000000100"), "N5", "Bạn", "anata", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "あなた", "PRONOUN" },
                    { new Guid("c3d4e5f6-0000-0000-0000-000000000103"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "たべる", new Guid("b2c3d4e5-0000-0000-0000-000000000100"), "N5", "Ăn", "taberu", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "食べる", "VERB" }
                });

            migrationBuilder.InsertData(
                table: "examples",
                columns: new[] { "id", "created_at", "description", "grammar_id", "kanji_id", "title", "updated_at", "vocabulary_id" },
                values: new object[,]
                {
                    { new Guid("c2b2c3d4-0000-0000-0000-000000000001"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "わたしは学生です。 (Watashi wa gakusei desu.) - Tôi là học sinh.", new Guid("a1b2c3d4-0000-0000-0000-000000000100"), null, "Giới thiệu bản thân", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c2b2c3d4-0000-0000-0000-000000000002"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "わたしは先生です。 (Watashi wa sensei desu.) - Tôi là giáo viên.", new Guid("a1b2c3d4-0000-0000-0000-000000000100"), null, "Giới thiệu nghề nghiệp", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c2b2c3d4-0000-0000-0000-000000000003"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "わたしは学生じゃありません。 - Tôi không phải học sinh.", new Guid("a1b2c3d4-0000-0000-0000-000000000001"), null, "Câu phủ định", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c2b2c3d4-0000-0000-0000-000000000004"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "あなたは会社員ですか。 - Bạn là nhân viên công ty phải không?", new Guid("a1b2c3d4-0000-0000-0000-000000000002"), null, "Câu nghi vấn", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c2b2c3d4-0000-0000-0000-000000000005"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "わたしもベトナム人です。 - Tôi cũng là người Việt Nam.", new Guid("a1b2c3d4-0000-0000-0000-000000000003"), null, "Diễn tả sự tương đồng", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c2b2c3d4-0000-0000-0000-000000000006"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "これはわたしの本です。 - Đây là sách của tôi.", new Guid("a1b2c3d4-0000-0000-0000-000000000004"), null, "Diễn tả sở hữu", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c2b2c3d4-0000-0000-0000-000000000007"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "これは何ですか。 - Đây là cái gì?", new Guid("a1b2c3d4-0000-0000-0000-000000000005"), null, "Chỉ định sự vật", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c2b2c3d4-0000-0000-0000-000000000008"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "毎日、日本語を勉強します。 - Tôi học tiếng Nhật mỗi ngày.", new Guid("a1b2c3d4-0000-0000-0000-000000000006"), null, "Diễn tả hành động", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c2b2c3d4-0000-0000-0000-000000000009"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "学校に行きます。 - Tôi đi đến trường.", new Guid("a1b2c3d4-0000-0000-0000-000000000007"), null, "Diễn tả địa điểm", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c2b2c3d4-0000-0000-0000-000000000010"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "友達と映画を見ます。 - Tôi xem phim cùng bạn.", new Guid("a1b2c3d4-0000-0000-0000-000000000009"), null, "Diễn tả cùng với ai", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c2b2c3d4-0000-0000-0000-000000000011"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "わたしはベトナム人です。 - Tôi là người Việt Nam.", null, null, "Giới thiệu bản thân", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("c3d4e5f6-0000-0000-0000-000000000101") },
                    { new Guid("c2b2c3d4-0000-0000-0000-000000000012"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "わたしの名前はアンです。 - Tên tôi là An.", null, null, "Nói về bản thân", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("c3d4e5f6-0000-0000-0000-000000000101") },
                    { new Guid("c2b2c3d4-0000-0000-0000-000000000013"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "あなたは学生ですか。 - Bạn là học sinh phải không?", null, null, "Hỏi thông tin", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("c3d4e5f6-0000-0000-0000-000000000102") },
                    { new Guid("c2b2c3d4-0000-0000-0000-000000000014"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "毎朝、パンを食べる。 - Mỗi sáng tôi ăn bánh mì.", null, null, "Thể từ điển", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("c3d4e5f6-0000-0000-0000-000000000103") },
                    { new Guid("c2b2c3d4-0000-0000-0000-000000000015"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "毎日、ご飯を食べます。 - Tôi ăn cơm mỗi ngày.", null, null, "Thể ます", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("c3d4e5f6-0000-0000-0000-000000000103") },
                    { new Guid("c2b2c3d4-0000-0000-0000-000000000016"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "わたしは大学の学生です。 - Tôi là sinh viên đại học.", null, null, "学生", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("c3d4e5f6-0000-0000-0000-000000000001") },
                    { new Guid("c2b2c3d4-0000-0000-0000-000000000017"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "田中先生は日本語の先生です。 - Thầy Tanaka là giáo viên tiếng Nhật.", null, null, "先生", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("c3d4e5f6-0000-0000-0000-000000000002") },
                    { new Guid("c2b2c3d4-0000-0000-0000-000000000018"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "図書館で本を読みます。 - Tôi đọc sách ở thư viện.", null, null, "本", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("c3d4e5f6-0000-0000-0000-000000000004") },
                    { new Guid("c2b2c3d4-0000-0000-0000-000000000019"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "明日、学校に行きます。 - Ngày mai tôi đi đến trường.", null, null, "行く", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("c3d4e5f6-0000-0000-0000-000000000013") },
                    { new Guid("c2b2c3d4-0000-0000-0000-000000000020"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "駅で友達を見つけました。 - Tôi đã tìm thấy bạn ở nhà ga.", null, null, "見つける", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("c3d4e5f6-0000-0000-0000-000000000018") },
                    { new Guid("c2b2c3d4-0000-0000-0000-000000000021"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "日本（にほん） - Nhật Bản.", null, new Guid("d4e5f6a7-0000-0000-0000-000000000100"), "日本", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c2b2c3d4-0000-0000-0000-000000000022"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "日曜日（にちようび）は休みです。 - Chủ nhật là ngày nghỉ.", null, new Guid("d4e5f6a7-0000-0000-0000-000000000100"), "日曜日", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c2b2c3d4-0000-0000-0000-000000000023"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "月曜日（げつようび）に学校へ行きます。 - Tôi đi học vào thứ Hai.", null, new Guid("d4e5f6a7-0000-0000-0000-000000000001"), "月曜日", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c2b2c3d4-0000-0000-0000-000000000024"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "火曜日（かようび）に友達と会います。 - Tôi gặp bạn vào thứ Ba.", null, new Guid("d4e5f6a7-0000-0000-0000-000000000002"), "火曜日", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c2b2c3d4-0000-0000-0000-000000000025"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "田中さんは日本人です。 - Anh Tanaka là người Nhật.", null, new Guid("d4e5f6a7-0000-0000-0000-000000000007"), "日本人", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c2b2c3d4-0000-0000-0000-000000000026"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "毎日、学校で日本語を勉強します。 - Mỗi ngày tôi học tiếng Nhật ở trường.", null, new Guid("d4e5f6a7-0000-0000-0000-000000000012"), "学校", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c2b2c3d4-0000-0000-0000-000000000027"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "わたしは大学生です。 - Tôi là sinh viên đại học.", null, new Guid("d4e5f6a7-0000-0000-0000-000000000013"), "学生", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c2b2c3d4-0000-0000-0000-000000000028"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "駅前にコンビニがあります。 - Có cửa hàng tiện lợi trước nhà ga.", null, new Guid("d4e5f6a7-0000-0000-0000-000000000022"), "駅前", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c2b2c3d4-0000-0000-0000-000000000029"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "日本で働いた経験があります。 - Tôi có kinh nghiệm làm việc tại Nhật Bản.", null, new Guid("d4e5f6a7-0000-0000-0000-000000000031"), "経験", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c2b2c3d4-0000-0000-0000-000000000030"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "天気は体調に影響します。 - Thời tiết ảnh hưởng đến tình trạng sức khỏe.", null, new Guid("d4e5f6a7-0000-0000-0000-000000000040"), "影響", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null }
                });

            migrationBuilder.InsertData(
                table: "notes",
                columns: new[] { "id", "created_at", "description", "grammar_id", "kanji_id", "title", "updated_at", "vocabulary_id" },
                values: new object[,]
                {
                    { new Guid("c1b2c3d4-0000-0000-0000-000000000001"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Danh từ đứng trước は là chủ đề của câu.", new Guid("a1b2c3d4-0000-0000-0000-000000000100"), null, "Cách sử dụng", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c1b2c3d4-0000-0000-0000-000000000002"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Dùng để giới thiệu bản thân hoặc người khác.", new Guid("a1b2c3d4-0000-0000-0000-000000000100"), null, "Lưu ý", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c1b2c3d4-0000-0000-0000-000000000003"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Văn viết hoặc cách nói trang trọng sử dụng ではありません.", new Guid("a1b2c3d4-0000-0000-0000-000000000001"), null, "Cách phủ định", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c1b2c3d4-0000-0000-0000-000000000004"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "わたしは学生じゃありません。(Tôi không phải học sinh.)", new Guid("a1b2c3d4-0000-0000-0000-000000000001"), null, "Ví dụ", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c1b2c3d4-0000-0000-0000-000000000005"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Có thể trả lời はい、そうです hoặc いいえ、ちがいます。", new Guid("a1b2c3d4-0000-0000-0000-000000000002"), null, "Cách trả lời", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c1b2c3d4-0000-0000-0000-000000000006"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "あなたは先生ですか。(Bạn là giáo viên à?)", new Guid("a1b2c3d4-0000-0000-0000-000000000002"), null, "Ví dụ", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c1b2c3d4-0000-0000-0000-000000000007"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "わたしも学生です。(Tôi cũng là học sinh.)", new Guid("a1b2c3d4-0000-0000-0000-000000000003"), null, "Ví dụ", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c1b2c3d4-0000-0000-0000-000000000008"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "わたしの本 (Sách của tôi).", new Guid("a1b2c3d4-0000-0000-0000-000000000004"), null, "Ví dụ", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c1b2c3d4-0000-0000-0000-000000000009"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Trợ từ の cũng dùng để nói về lĩnh vực hoặc quan hệ sở thuộc. Ví dụ: 日本語の先生 (Giáo viên tiếng Nhật).", new Guid("a1b2c3d4-0000-0000-0000-000000000004"), null, "Cách sử dụng", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c1b2c3d4-0000-0000-0000-000000000010"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "これ: gần người nói; それ: gần người nghe; あれ: xa cả hai.", new Guid("a1b2c3d4-0000-0000-0000-000000000005"), null, "Phân biệt", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c1b2c3d4-0000-0000-0000-000000000011"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "これは何ですか。(Đây là cái gì?)", new Guid("a1b2c3d4-0000-0000-0000-000000000005"), null, "Ví dụ", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c1b2c3d4-0000-0000-0000-000000000012"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "学校に行きます。(Tôi đi đến trường.)", new Guid("a1b2c3d4-0000-0000-0000-000000000007"), null, "Ví dụ", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c1b2c3d4-0000-0000-0000-000000000013"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "友達と一緒に映画を見ます。(Tôi xem phim cùng bạn.)", new Guid("a1b2c3d4-0000-0000-0000-000000000009"), null, "Ví dụ", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c1b2c3d4-0000-0000-0000-000000000014"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Trợ từ を được đọc là 'o', không đọc là 'wo' trong tiếng Nhật hiện đại.", new Guid("a1b2c3d4-0000-0000-0000-000000000006"), null, "Cách đọc", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c1b2c3d4-0000-0000-0000-000000000015"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "に thường chỉ thời điểm, địa điểm tồn tại hoặc điểm đến; cần phân biệt với で.", new Guid("a1b2c3d4-0000-0000-0000-000000000008"), null, "Phân biệt", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c1b2c3d4-0000-0000-0000-000000000016"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Có thể đồng ý lời mời bằng いいですね。 hoặc ええ、ぜひ。", new Guid("a1b2c3d4-0000-0000-0000-000000000014"), null, "Cách trả lời", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c1b2c3d4-0000-0000-0000-000000000017"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Thường được sử dụng để đáp lại lời mời có cấu trúc ませんか.", new Guid("a1b2c3d4-0000-0000-0000-000000000015"), null, "Cách sử dụng", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c1b2c3d4-0000-0000-0000-000000000018"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Sử dụng が trước 欲しい để diễn tả mong muốn có được một thứ gì đó.", new Guid("a1b2c3d4-0000-0000-0000-000000000010"), null, "Trợ từ", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c1b2c3d4-0000-0000-0000-000000000019"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "欲しい chủ yếu dùng cho mong muốn của người nói và thường dùng trong câu hỏi dành cho người nghe.", new Guid("a1b2c3d4-0000-0000-0000-000000000010"), null, "Lưu ý", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c1b2c3d4-0000-0000-0000-000000000020"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Tân ngữ trong một số cấu trúc có thể sử dụng を hoặc が tùy theo động từ và ngữ cảnh.", new Guid("a1b2c3d4-0000-0000-0000-000000000011"), null, "Trợ từ", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c1b2c3d4-0000-0000-0000-000000000021"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "今、ご飯を食べています。(Bây giờ tôi đang ăn cơm.)", new Guid("a1b2c3d4-0000-0000-0000-000000000012"), null, "Ví dụ", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c1b2c3d4-0000-0000-0000-000000000022"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "～ています cũng diễn tả thói quen hoặc trạng thái kết quả. Ví dụ: 結婚しています。", new Guid("a1b2c3d4-0000-0000-0000-000000000012"), null, "Lưu ý", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c1b2c3d4-0000-0000-0000-000000000030"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "私（わたし）là đại từ nhân xưng ngôi thứ nhất, nghĩa là tôi. Đây là cách nói lịch sự và phổ biến.", null, null, "Cách sử dụng", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("c3d4e5f6-0000-0000-0000-000000000101") },
                    { new Guid("c1b2c3d4-0000-0000-0000-000000000031"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "あなた có nghĩa là bạn. Trong giao tiếp tiếng Nhật, người ta thường gọi tên hoặc chức danh thay vì sử dụng あなた.", null, null, "Lưu ý", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("c3d4e5f6-0000-0000-0000-000000000102") },
                    { new Guid("c1b2c3d4-0000-0000-0000-000000000032"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "食べる là động từ nhóm II (一段動詞). Dạng ます là 食べます, dạng て là 食べて.", null, null, "Nhóm động từ", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("c3d4e5f6-0000-0000-0000-000000000103") },
                    { new Guid("c1b2c3d4-0000-0000-0000-000000000033"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "学生 gồm hai Kanji 学 (học) và 生 (sinh). Dùng để chỉ học sinh hoặc sinh viên.", null, null, "Kanji", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("c3d4e5f6-0000-0000-0000-000000000001") },
                    { new Guid("c1b2c3d4-0000-0000-0000-000000000034"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "先生 được sử dụng để gọi giáo viên, bác sĩ hoặc người có chuyên môn. Không dùng 先生 để tự gọi bản thân.", null, null, "Cách xưng hô", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("c3d4e5f6-0000-0000-0000-000000000002") },
                    { new Guid("c1b2c3d4-0000-0000-0000-000000000035"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "本 có cách đọc phổ biến là ほん (hon), nghĩa là sách. Ngoài ra còn có nghĩa là vật dài, thẳng khi dùng làm từ loại đếm.", null, null, "Cách đọc", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("c3d4e5f6-0000-0000-0000-000000000004") },
                    { new Guid("c1b2c3d4-0000-0000-0000-000000000036"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "今日 đọc là きょう (kyou), là cách đọc đặc biệt, không đọc theo từng âm On thông thường.", null, null, "Cách đọc đặc biệt", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("c3d4e5f6-0000-0000-0000-000000000010") },
                    { new Guid("c1b2c3d4-0000-0000-0000-000000000037"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "行く là động từ nhóm I. Dạng ます là 行きます, dạng て là 行って (ngoại lệ so với quy tắc thông thường).", null, null, "Chia động từ", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("c3d4e5f6-0000-0000-0000-000000000013") },
                    { new Guid("c1b2c3d4-0000-0000-0000-000000000038"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "欲しい là tính từ đuôi い, thường kết hợp với trợ từ が để diễn tả mong muốn sở hữu một vật.", null, null, "Ngữ pháp", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("c3d4e5f6-0000-0000-0000-000000000016") },
                    { new Guid("c1b2c3d4-0000-0000-0000-000000000039"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "見つける là động từ tha động từ (他動詞), mang nghĩa tìm thấy. Cặp tự động từ tương ứng là 見つかる.", null, null, "Phân biệt", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("c3d4e5f6-0000-0000-0000-000000000018") },
                    { new Guid("c1b2c3d4-0000-0000-0000-000000000040"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "片付ける có nghĩa là dọn dẹp, sắp xếp đồ đạc. Ví dụ: 部屋を片付ける (dọn dẹp phòng).", null, null, "Cách sử dụng", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("c3d4e5f6-0000-0000-0000-000000000019") },
                    { new Guid("c1b2c3d4-0000-0000-0000-000000000041"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "状況 thường được sử dụng trong văn viết và hội thoại để mô tả tình hình hoặc hoàn cảnh hiện tại.", null, null, "Từ vựng", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("c3d4e5f6-0000-0000-0000-000000000028") },
                    { new Guid("c1b2c3d4-0000-0000-0000-000000000042"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "増える là tự động từ, diễn tả số lượng tăng lên. Tha động từ tương ứng là 増やす.", null, null, "Phân biệt", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("c3d4e5f6-0000-0000-0000-000000000030") },
                    { new Guid("c1b2c3d4-0000-0000-0000-000000000043"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "維持 thường kết hợp với する thành 維持する, nghĩa là duy trì hoặc giữ nguyên trạng thái.", null, null, "Cách sử dụng", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("c3d4e5f6-0000-0000-0000-000000000036") },
                    { new Guid("c1b2c3d4-0000-0000-0000-000000000044"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "煩雑 diễn tả sự phức tạp, rườm rà của công việc, thủ tục hoặc quy trình.", null, null, "Cách sử dụng", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("c3d4e5f6-0000-0000-0000-000000000041") },
                    { new Guid("c1b2c3d4-0000-0000-0000-000000000045"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "日 có Onyomi là ニチ、ジツ và Kunyomi là ひ、か. Ví dụ: 日本（にほん）, 日曜日（にちようび）.", null, new Guid("d4e5f6a7-0000-0000-0000-000000000100"), "Onyomi và Kunyomi", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c1b2c3d4-0000-0000-0000-000000000046"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "月 có thể đọc là つき khi chỉ mặt trăng và ガツ khi chỉ tháng. Ví dụ: 月曜日（げつようび）, 一月（いちがつ）.", null, new Guid("d4e5f6a7-0000-0000-0000-000000000001"), "Từ ghép", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c1b2c3d4-0000-0000-0000-000000000047"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "火 có nghĩa là lửa. Ví dụ: 火曜日（かようび）, 火山（かざん）.", null, new Guid("d4e5f6a7-0000-0000-0000-000000000002"), "Từ ghép", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c1b2c3d4-0000-0000-0000-000000000048"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "人 có cách đọc phổ biến là ひと, ジン và ニン. Ví dụ: 日本人（にほんじん）, 三人（さんにん）.", null, new Guid("d4e5f6a7-0000-0000-0000-000000000007"), "Từ ghép", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c1b2c3d4-0000-0000-0000-000000000049"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "学 liên quan đến việc học tập. Ví dụ: 学校（がっこう）, 学生（がくせい）, 大学（だいがく）.", null, new Guid("d4e5f6a7-0000-0000-0000-000000000012"), "Từ ghép", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c1b2c3d4-0000-0000-0000-000000000050"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "生 có nhiều cách đọc tùy ngữ cảnh như セイ、ショウ、いきる、うまれる và なま. Cần học thông qua từ ghép.", null, new Guid("d4e5f6a7-0000-0000-0000-000000000013"), "Lưu ý", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c1b2c3d4-0000-0000-0000-000000000051"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "駅 thường xuất hiện trong các từ liên quan đến giao thông. Ví dụ: 駅前（えきまえ）, 駅員（えきいん）.", null, new Guid("d4e5f6a7-0000-0000-0000-000000000022"), "Từ ghép", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c1b2c3d4-0000-0000-0000-000000000052"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "病 thường kết hợp với 院 thành 病院（びょういん）, nghĩa là bệnh viện.", null, new Guid("d4e5f6a7-0000-0000-0000-000000000024"), "Từ ghép", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c1b2c3d4-0000-0000-0000-000000000053"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "経 có nghĩa liên quan đến kinh nghiệm, kinh tế hoặc trải qua. Ví dụ: 経験（けいけん）, 経済（けいざい）.", null, new Guid("d4e5f6a7-0000-0000-0000-000000000031"), "Từ ghép", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c1b2c3d4-0000-0000-0000-000000000054"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "決 có nghĩa quyết định. Ví dụ: 決定（けってい）, 決心（けっしん）, 解決（かいけつ）.", null, new Guid("d4e5f6a7-0000-0000-0000-000000000037"), "Từ ghép", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c1b2c3d4-0000-0000-0000-000000000055"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "維 thường xuất hiện trong 維持（いじ）, nghĩa là duy trì, giữ vững trạng thái.", null, new Guid("d4e5f6a7-0000-0000-0000-000000000039"), "Từ ghép", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c1b2c3d4-0000-0000-0000-000000000056"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "影 có Onyomi là エイ và Kunyomi là かげ. Ví dụ: 影響（えいきょう）, 人影（ひとかげ）.", null, new Guid("d4e5f6a7-0000-0000-0000-000000000040"), "Từ ghép", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c1b2c3d4-0000-0000-0000-000000000057"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "憂 có nghĩa là lo lắng, ưu phiền. Ví dụ: 憂慮（ゆうりょ）, 憂鬱（ゆううつ）.", null, new Guid("d4e5f6a7-0000-0000-0000-000000000044"), "Từ ghép", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null }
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
                name: "ix_grammars_level",
                table: "grammars",
                column: "level");

            migrationBuilder.CreateIndex(
                name: "ix_grammars_pattern",
                table: "grammars",
                column: "pattern");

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
                name: "ix_medias_listening_id",
                table: "medias",
                column: "listening_id");

            migrationBuilder.CreateIndex(
                name: "ix_medias_question_id",
                table: "medias",
                column: "question_id");

            migrationBuilder.CreateIndex(
                name: "ix_medias_reading_id",
                table: "medias",
                column: "reading_id");

            migrationBuilder.CreateIndex(
                name: "ix_notes_grammar_id",
                table: "notes",
                column: "grammar_id");

            migrationBuilder.CreateIndex(
                name: "ix_notes_kanji_id",
                table: "notes",
                column: "kanji_id");

            migrationBuilder.CreateIndex(
                name: "ix_notes_vocabulary_id",
                table: "notes",
                column: "vocabulary_id");

            migrationBuilder.CreateIndex(
                name: "ix_questions_listening_id",
                table: "questions",
                column: "listening_id");

            migrationBuilder.CreateIndex(
                name: "ix_questions_mock_test_id",
                table: "questions",
                column: "mock_test_id");

            migrationBuilder.CreateIndex(
                name: "ix_questions_reading_id",
                table: "questions",
                column: "reading_id");

            migrationBuilder.CreateIndex(
                name: "ix_refresh_tokens_user_id1",
                table: "refresh_tokens",
                column: "user_id1");

            migrationBuilder.CreateIndex(
                name: "ix_reviews_grammar_id",
                table: "reviews",
                column: "grammar_id");

            migrationBuilder.CreateIndex(
                name: "ix_reviews_kanji_id",
                table: "reviews",
                column: "kanji_id");

            migrationBuilder.CreateIndex(
                name: "ix_reviews_user_id_grammar_id",
                table: "reviews",
                columns: new[] { "user_id", "grammar_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_reviews_user_id_kanji_id",
                table: "reviews",
                columns: new[] { "user_id", "kanji_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_reviews_user_id_vocabulary_id",
                table: "reviews",
                columns: new[] { "user_id", "vocabulary_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_reviews_vocabulary_id",
                table: "reviews",
                column: "vocabulary_id");

            migrationBuilder.CreateIndex(
                name: "ix_users_email",
                table: "users",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_users_username",
                table: "users",
                column: "username",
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
                name: "medias");

            migrationBuilder.DropTable(
                name: "notes");

            migrationBuilder.DropTable(
                name: "refresh_tokens");

            migrationBuilder.DropTable(
                name: "reviews");

            migrationBuilder.DropTable(
                name: "questions");

            migrationBuilder.DropTable(
                name: "grammars");

            migrationBuilder.DropTable(
                name: "kanjis");

            migrationBuilder.DropTable(
                name: "users");

            migrationBuilder.DropTable(
                name: "vocabularies");

            migrationBuilder.DropTable(
                name: "listenings");

            migrationBuilder.DropTable(
                name: "mock_tests");

            migrationBuilder.DropTable(
                name: "readings");

            migrationBuilder.DropTable(
                name: "lessons");
        }
    }
}
