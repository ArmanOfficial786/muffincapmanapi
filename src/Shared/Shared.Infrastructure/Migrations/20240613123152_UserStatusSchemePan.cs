using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shared.Infrastructure.Migrations;

/// <inheritdoc />
public partial class UserStatusSchemePan : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "fk_user_roles_users_updated_by_id",
            schema: "security",
            table: "user_roles");

        migrationBuilder.DropForeignKey(
            name: "fk_user_statuses_users_user_id",
            schema: "security",
            table: "user_statuses");

        migrationBuilder.AlterColumn<string>(
            name: "remarks",
            schema: "security",
            table: "user_statuses",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: true,
            oldClrType: typeof(string),
            oldType: "nvarchar(500)",
            oldMaxLength: 500);

        migrationBuilder.AlterColumn<string>(
            name: "scheme_name_nep",
            schema: "mutual_fund",
            table: "schemes",
            type: "nvarchar(256)",
            maxLength: 256,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(500)",
            oldMaxLength: 500);

        migrationBuilder.AddColumn<string>(
            name: "pan",
            schema: "mutual_fund",
            table: "schemes",
            type: "nvarchar(9)",
            maxLength: 9,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddForeignKey(
            name: "fk_user_roles_users_updated_by_id",
            schema: "security",
            table: "user_roles",
            column: "updated_by_id",
            principalSchema: "security",
            principalTable: "users",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "fk_user_statuses_users_user_id",
            schema: "security",
            table: "user_statuses",
            column: "user_id",
            principalSchema: "security",
            principalTable: "users",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "fk_user_roles_users_updated_by_id",
            schema: "security",
            table: "user_roles");

        migrationBuilder.DropForeignKey(
            name: "fk_user_statuses_users_user_id",
            schema: "security",
            table: "user_statuses");

        migrationBuilder.DropColumn(
            name: "pan",
            schema: "mutual_fund",
            table: "schemes");

        migrationBuilder.AlterColumn<string>(
            name: "remarks",
            schema: "security",
            table: "user_statuses",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(500)",
            oldMaxLength: 500,
            oldNullable: true);

        migrationBuilder.AlterColumn<string>(
            name: "scheme_name_nep",
            schema: "mutual_fund",
            table: "schemes",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(256)",
            oldMaxLength: 256);

        migrationBuilder.AddForeignKey(
            name: "fk_user_roles_users_updated_by_id",
            schema: "security",
            table: "user_roles",
            column: "updated_by_id",
            principalSchema: "security",
            principalTable: "users",
            principalColumn: "id");

        migrationBuilder.AddForeignKey(
            name: "fk_user_statuses_users_user_id",
            schema: "security",
            table: "user_statuses",
            column: "user_id",
            principalSchema: "security",
            principalTable: "users",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);
    }
}
