using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Microting.eForm.Migrations;

/// <inheritdoc />
public partial class AddFieldFrequency : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "CaseExcludedFields",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                CaseId = table.Column<int>(type: "int", nullable: false),
                FieldId = table.Column<int>(type: "int", nullable: false),
                Version = table.Column<int>(type: "int", nullable: true),
                WorkflowState = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                UpdatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CaseExcludedFields", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "CaseExcludedFieldVersions",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                CaseExcludedFieldId = table.Column<int>(type: "int", nullable: false),
                CaseId = table.Column<int>(type: "int", nullable: false),
                FieldId = table.Column<int>(type: "int", nullable: false),
                Version = table.Column<int>(type: "int", nullable: true),
                WorkflowState = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                UpdatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CaseExcludedFieldVersions", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateIndex(
            name: "IX_CaseExcludedFields_CaseId_FieldId",
            table: "CaseExcludedFields",
            columns: new[] { "CaseId", "FieldId" },
            unique: true);

        migrationBuilder.AddColumn<int>(
            name: "FrequencyEvery",
            table: "FieldVersions",
            type: "int",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "FrequencyUnit",
            table: "FieldVersions",
            type: "int",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "FrequencyEvery",
            table: "Fields",
            type: "int",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "FrequencyUnit",
            table: "Fields",
            type: "int",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "CaseExcludedFields");

        migrationBuilder.DropTable(
            name: "CaseExcludedFieldVersions");

        migrationBuilder.DropColumn(
            name: "FrequencyEvery",
            table: "FieldVersions");

        migrationBuilder.DropColumn(
            name: "FrequencyUnit",
            table: "FieldVersions");

        migrationBuilder.DropColumn(
            name: "FrequencyEvery",
            table: "Fields");

        migrationBuilder.DropColumn(
            name: "FrequencyUnit",
            table: "Fields");
    }
}
