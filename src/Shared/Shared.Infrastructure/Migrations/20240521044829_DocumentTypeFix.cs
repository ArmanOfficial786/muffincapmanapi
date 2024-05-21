using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shared.Infrastructure.Migrations;

/// <inheritdoc />
public partial class DocumentTypeFix : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(
            name: "has_issued_by",
            schema: "lookup",
            table: "document_types",
            type: "bit",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<bool>(
            name: "has_issued_date",
            schema: "lookup",
            table: "document_types",
            type: "bit",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<bool>(
            name: "required",
            schema: "lookup",
            table: "document_types",
            type: "bit",
            nullable: false,
            defaultValue: false);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "has_issued_by",
            schema: "lookup",
            table: "document_types");

        migrationBuilder.DropColumn(
            name: "has_issued_date",
            schema: "lookup",
            table: "document_types");

        migrationBuilder.DropColumn(
            name: "required",
            schema: "lookup",
            table: "document_types");
    }
}
