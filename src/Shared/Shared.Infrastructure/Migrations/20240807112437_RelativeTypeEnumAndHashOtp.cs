using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shared.Infrastructure.Migrations;

/// <inheritdoc />
public partial class RelativeTypeEnumAndHashOtp : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "relative_type_code",
            schema: "lookup",
            table: "relation_types",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AlterColumn<string>(
            name: "otp",
            schema: "onboarding",
            table: "otps",
            type: "nvarchar(256)",
            maxLength: 256,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(4)",
            oldMaxLength: 4);

        migrationBuilder.AlterColumn<string>(
            name: "password_reset_token",
            schema: "open_end",
            table: "customer_users",
            type: "nvarchar(256)",
            maxLength: 256,
            nullable: true,
            oldClrType: typeof(string),
            oldType: "nvarchar(64)",
            oldMaxLength: 64,
            oldNullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "relative_type_code",
            schema: "lookup",
            table: "relation_types");

        migrationBuilder.AlterColumn<string>(
            name: "otp",
            schema: "onboarding",
            table: "otps",
            type: "nvarchar(4)",
            maxLength: 4,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(256)",
            oldMaxLength: 256);

        migrationBuilder.AlterColumn<string>(
            name: "password_reset_token",
            schema: "open_end",
            table: "customer_users",
            type: "nvarchar(64)",
            maxLength: 64,
            nullable: true,
            oldClrType: typeof(string),
            oldType: "nvarchar(256)",
            oldMaxLength: 256,
            oldNullable: true);
    }
}
