// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using Microsoft.EntityFrameworkCore.Migrations;

namespace Microting.eForm.Migrations
{
    public partial class AddingMicrotingUidToInSight : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MicrotingUid",
                table: "QuestionTranslationVersions",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MicrotingUid",
                table: "QuestionTranslations",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MicrotingUid",
                table: "OptionTranslationVersions",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MicrotingUid",
                table: "OptionTranslations",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MicrotingUid",
                table: "LanguageQuestionSetVersions",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MicrotingUid",
                table: "LanguageQuestionSets",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MicrotingUid",
                table: "QuestionTranslationVersions");

            migrationBuilder.DropColumn(
                name: "MicrotingUid",
                table: "QuestionTranslations");

            migrationBuilder.DropColumn(
                name: "MicrotingUid",
                table: "OptionTranslationVersions");

            migrationBuilder.DropColumn(
                name: "MicrotingUid",
                table: "OptionTranslations");

            migrationBuilder.DropColumn(
                name: "MicrotingUid",
                table: "LanguageQuestionSetVersions");

            migrationBuilder.DropColumn(
                name: "MicrotingUid",
                table: "LanguageQuestionSets");
        }
    }
}