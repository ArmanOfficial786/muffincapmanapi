using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shared.Infrastructure.Migrations;

/// <inheritdoc />
public partial class FixUserRoles : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "fk_user_roles_roles_user_id",
            schema: "security",
            table: "user_roles");

        migrationBuilder.AlterColumn<Guid>(
            name: "user_id",
            schema: "security",
            table: "user_roles",
            type: "uniqueidentifier",
            nullable: true,
            oldClrType: typeof(Guid),
            oldType: "uniqueidentifier");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<Guid>(
            name: "user_id",
            schema: "security",
            table: "user_roles",
            type: "uniqueidentifier",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
            oldClrType: typeof(Guid),
            oldType: "uniqueidentifier",
            oldNullable: true);

        migrationBuilder.AddForeignKey(
            name: "fk_user_roles_roles_user_id",
            schema: "security",
            table: "user_roles",
            column: "user_id",
            principalSchema: "security",
            principalTable: "roles",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);
    }
}
