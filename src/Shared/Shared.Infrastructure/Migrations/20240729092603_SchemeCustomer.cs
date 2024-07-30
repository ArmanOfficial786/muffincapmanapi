using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shared.Infrastructure.Migrations;

/// <inheritdoc />
public partial class SchemeCustomer : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "fk_customer_users_customers_customer_id",
            schema: "open_end",
            table: "customer_users");

        migrationBuilder.DropForeignKey(
            name: "fk_scheme_customers_branch_branch_id",
            schema: "open_end",
            table: "scheme_customers");

        migrationBuilder.DropForeignKey(
            name: "fk_scheme_customers_customers_customer_id",
            schema: "open_end",
            table: "scheme_customers");

        migrationBuilder.DropIndex(
            name: "ix_scheme_customers_branch_id",
            schema: "open_end",
            table: "scheme_customers");

        migrationBuilder.DropColumn(
            name: "branch_id",
            schema: "open_end",
            table: "scheme_customers");

        migrationBuilder.AlterColumn<Guid>(
            name: "customer_id",
            schema: "open_end",
            table: "scheme_customers",
            type: "uniqueidentifier",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
            oldClrType: typeof(Guid),
            oldType: "uniqueidentifier",
            oldNullable: true);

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
            type: "nvarchar(64)",
            maxLength: 64,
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

        migrationBuilder.AddForeignKey(
            name: "fk_scheme_customers_customers_customer_id",
            schema: "open_end",
            table: "scheme_customers",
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

        migrationBuilder.DropForeignKey(
            name: "fk_scheme_customers_customers_customer_id",
            schema: "open_end",
            table: "scheme_customers");

        migrationBuilder.DropColumn(
            name: "password_reset_token",
            schema: "open_end",
            table: "customer_users");

        migrationBuilder.DropColumn(
            name: "password_reset_token_expiry",
            schema: "open_end",
            table: "customer_users");

        migrationBuilder.AlterColumn<Guid>(
            name: "customer_id",
            schema: "open_end",
            table: "scheme_customers",
            type: "uniqueidentifier",
            nullable: true,
            oldClrType: typeof(Guid),
            oldType: "uniqueidentifier");

        migrationBuilder.AddColumn<Guid>(
            name: "branch_id",
            schema: "open_end",
            table: "scheme_customers",
            type: "uniqueidentifier",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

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

        migrationBuilder.CreateIndex(
            name: "ix_scheme_customers_branch_id",
            schema: "open_end",
            table: "scheme_customers",
            column: "branch_id");

        migrationBuilder.AddForeignKey(
            name: "fk_customer_users_customers_customer_id",
            schema: "open_end",
            table: "customer_users",
            column: "customer_id",
            principalSchema: "open_end",
            principalTable: "customers",
            principalColumn: "id");

        migrationBuilder.AddForeignKey(
            name: "fk_scheme_customers_branch_branch_id",
            schema: "open_end",
            table: "scheme_customers",
            column: "branch_id",
            principalSchema: "security",
            principalTable: "branches",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "fk_scheme_customers_customers_customer_id",
            schema: "open_end",
            table: "scheme_customers",
            column: "customer_id",
            principalSchema: "open_end",
            principalTable: "customers",
            principalColumn: "id");
    }
}
