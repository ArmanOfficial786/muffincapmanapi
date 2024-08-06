using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shared.Infrastructure.Migrations;

/// <inheritdoc />
public partial class ClientPasswordReset : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        _ = migrationBuilder.AlterColumn<string>(
            name: "password_hash",
            schema: "open_end",
            table: "customer_users",
            type: "nvarchar(max)",
            nullable: true,
            oldClrType: typeof(string),
            oldType: "nvarchar(max)");

        _ = migrationBuilder.AddColumn<string>(
            name: "password_reset_token",
            schema: "open_end",
            table: "customer_users",
            type: "nvarchar(64)",
            maxLength: 64,
            nullable: true);

        _ = migrationBuilder.AddColumn<DateTime>(
            name: "password_reset_token_expiry",
            schema: "open_end",
            table: "customer_users",
            type: "datetime2",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        _ = migrationBuilder.DropColumn(
            name: "password_reset_token",
            schema: "open_end",
            table: "customer_users");

        _ = migrationBuilder.DropColumn(
            name: "password_reset_token_expiry",
            schema: "open_end",
            table: "customer_users");

        _ = migrationBuilder.AlterColumn<string>(
            name: "password_hash",
            schema: "open_end",
            table: "customer_users",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(max)",
            oldNullable: true);
    }
}
