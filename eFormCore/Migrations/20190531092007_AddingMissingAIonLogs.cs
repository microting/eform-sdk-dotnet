// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Microting.eForm.Migrations
{
    public partial class AddingMissingAIonLogs : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            //Setup for SQL Server Provider

            string autoIDGenStrategy = "SqlServer:ValueGenerationStrategy";
            object autoIDGenStrategyValue= MySqlValueGenerationStrategy.IdentityColumn;

            // Setup for MySQL Provider
            if (migrationBuilder.ActiveProvider=="Microting.EntityFrameworkCore.MySql")
            {
                DbConfig.IsMySQL = true;
                autoIDGenStrategy = "MySql:ValueGenerationStrategy";
                autoIDGenStrategyValue = MySqlValueGenerationStrategy.IdentityColumn;
            }

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                "logs").Annotation(autoIDGenStrategy, autoIDGenStrategyValue);

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                "log_exceptions").Annotation(autoIDGenStrategy, autoIDGenStrategyValue);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}