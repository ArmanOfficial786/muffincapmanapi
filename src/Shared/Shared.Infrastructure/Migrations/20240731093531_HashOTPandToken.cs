using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shared.Infrastructure.Migrations;

/// <inheritdoc />
public partial class HashOTPandToken : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "fk_customer_users_customers_customer_id",
            schema: "open_end",
            table: "customer_users");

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
            name: "password_hash",
            schema: "open_end",
            table: "customer_users",
            type: "nvarchar(max)",
            nullable: true,
            oldClrType: typeof(string),
            oldType: "nvarchar(max)");

        migrationBuilder.AlterColumn<Guid>(
            name: "customer_id",
            schema: "open_end",
            table: "customer_users",
            type: "uniqueidentifier",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
            oldClrType: typeof(Guid),
            oldType: "uniqueidentifier",
            oldNullable: true);

        migrationBuilder.AddColumn<string>(
            name: "password_reset_token",
            schema: "open_end",
            table: "customer_users",
            type: "nvarchar(256)",
            maxLength: 256,
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "password_reset_token_expiry",
            schema: "open_end",
            table: "customer_users",
            type: "datetime2",
            nullable: true);

        migrationBuilder.AddForeignKey(
            name: "fk_customer_users_customers_customer_id",
            schema: "open_end",
            table: "customer_users",
            column: "customer_id",
            principalSchema: "open_end",
            principalTable: "customers",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "fk_customer_users_customers_customer_id",
            schema: "open_end",
            table: "customer_users");

        migrationBuilder.DropColumn(
            name: "password_reset_token",
            schema: "open_end",
            table: "customer_users");

        migrationBuilder.DropColumn(
            name: "password_reset_token_expiry",
            schema: "open_end",
            table: "customer_users");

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
            name: "password_hash",
            schema: "open_end",
            table: "customer_users",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(max)",
            oldNullable: true);

        migrationBuilder.AlterColumn<Guid>(
            name: "customer_id",
            schema: "open_end",
            table: "customer_users",
            type: "uniqueidentifier",
            nullable: true,
            oldClrType: typeof(Guid),
            oldType: "uniqueidentifier");

        migrationBuilder.AddForeignKey(
            name: "fk_customer_users_customers_customer_id",
            schema: "open_end",
            table: "customer_users",
            column: "customer_id",
            principalSchema: "open_end",
            principalTable: "customers",
            principalColumn: "id");
    }
}
