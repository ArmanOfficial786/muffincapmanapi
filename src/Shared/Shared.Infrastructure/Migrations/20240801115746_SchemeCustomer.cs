using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shared.Infrastructure.Migrations;

/// <inheritdoc />
public partial class SchemeCustomer : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        _ = migrationBuilder.DropForeignKey(
            name: "fk_customer_users_customers_customer_id",
            schema: "open_end",
            table: "customer_users");

        _ = migrationBuilder.DropForeignKey(
            name: "fk_scheme_customers_branch_branch_id",
            schema: "open_end",
            table: "scheme_customers");

        _ = migrationBuilder.DropForeignKey(
            name: "fk_scheme_customers_customers_customer_id",
            schema: "open_end",
            table: "scheme_customers");

        _ = migrationBuilder.DropIndex(
            name: "ix_scheme_customers_branch_id",
            schema: "open_end",
            table: "scheme_customers");

        _ = migrationBuilder.DropColumn(
            name: "branch_id",
            schema: "open_end",
            table: "scheme_customers");

        _ = migrationBuilder.AlterColumn<Guid>(
            name: "customer_id",
            schema: "open_end",
            table: "scheme_customers",
            type: "uniqueidentifier",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
            oldClrType: typeof(Guid),
            oldType: "uniqueidentifier",
            oldNullable: true);

        _ = migrationBuilder.AddColumn<string>(
            name: "remarks",
            schema: "workflow",
            table: "module_requests",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: "");

        _ = migrationBuilder.AddColumn<long>(
            name: "submission_no",
            schema: "workflow",
            table: "module_requests",
            type: "bigint",
            maxLength: 100,
            nullable: false,
            defaultValue: 0L);

        _ = migrationBuilder.AlterColumn<Guid>(
            name: "customer_id",
            schema: "open_end",
            table: "customer_users",
            type: "uniqueidentifier",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
            oldClrType: typeof(Guid),
            oldType: "uniqueidentifier",
            oldNullable: true);

        _ = migrationBuilder.AddForeignKey(
            name: "fk_customer_users_customers_customer_id",
            schema: "open_end",
            table: "customer_users",
            column: "customer_id",
            principalSchema: "open_end",
            principalTable: "customers",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade);

        _ = migrationBuilder.AddForeignKey(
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
        _ = migrationBuilder.DropForeignKey(
            name: "fk_customer_users_customers_customer_id",
            schema: "open_end",
            table: "customer_users");

        _ = migrationBuilder.DropForeignKey(
            name: "fk_scheme_customers_customers_customer_id",
            schema: "open_end",
            table: "scheme_customers");

        _ = migrationBuilder.DropColumn(
            name: "remarks",
            schema: "workflow",
            table: "module_requests");

        _ = migrationBuilder.DropColumn(
            name: "submission_no",
            schema: "workflow",
            table: "module_requests");

        _ = migrationBuilder.AlterColumn<Guid>(
            name: "customer_id",
            schema: "open_end",
            table: "scheme_customers",
            type: "uniqueidentifier",
            nullable: true,
            oldClrType: typeof(Guid),
            oldType: "uniqueidentifier");

        _ = migrationBuilder.AddColumn<Guid>(
            name: "branch_id",
            schema: "open_end",
            table: "scheme_customers",
            type: "uniqueidentifier",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        _ = migrationBuilder.AlterColumn<Guid>(
            name: "customer_id",
            schema: "open_end",
            table: "customer_users",
            type: "uniqueidentifier",
            nullable: true,
            oldClrType: typeof(Guid),
            oldType: "uniqueidentifier");

        _ = migrationBuilder.CreateIndex(
            name: "ix_scheme_customers_branch_id",
            schema: "open_end",
            table: "scheme_customers",
            column: "branch_id");

        _ = migrationBuilder.AddForeignKey(
            name: "fk_customer_users_customers_customer_id",
            schema: "open_end",
            table: "customer_users",
            column: "customer_id",
            principalSchema: "open_end",
            principalTable: "customers",
            principalColumn: "id");

        _ = migrationBuilder.AddForeignKey(
            name: "fk_scheme_customers_branch_branch_id",
            schema: "open_end",
            table: "scheme_customers",
            column: "branch_id",
            principalSchema: "security",
            principalTable: "branches",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade);

        _ = migrationBuilder.AddForeignKey(
            name: "fk_scheme_customers_customers_customer_id",
            schema: "open_end",
            table: "scheme_customers",
            column: "customer_id",
            principalSchema: "open_end",
            principalTable: "customers",
            principalColumn: "id");
    }
}
