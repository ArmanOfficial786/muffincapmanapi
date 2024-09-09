using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shared.Infrastructure.Migrations;

/// <inheritdoc />
public partial class Payment : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "fk_unit_transaction_payments_unit_transactions_unit_transaction_id",
            schema: "open_end",
            table: "unit_transaction_payments");

        migrationBuilder.DropColumn(
            name: "txn_id",
            schema: "open_end",
            table: "unit_transaction_payments");

        migrationBuilder.AlterColumn<Guid>(
            name: "unit_transaction_id",
            schema: "open_end",
            table: "unit_transaction_payments",
            type: "uniqueidentifier",
            nullable: true,
            oldClrType: typeof(Guid),
            oldType: "uniqueidentifier");

        migrationBuilder.AddForeignKey(
            name: "fk_unit_transaction_payments_unit_transactions_unit_transaction_id",
            schema: "open_end",
            table: "unit_transaction_payments",
            column: "unit_transaction_id",
            principalSchema: "open_end",
            principalTable: "unit_transactions",
            principalColumn: "id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "fk_unit_transaction_payments_unit_transactions_unit_transaction_id",
            schema: "open_end",
            table: "unit_transaction_payments");

        migrationBuilder.AlterColumn<Guid>(
            name: "unit_transaction_id",
            schema: "open_end",
            table: "unit_transaction_payments",
            type: "uniqueidentifier",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
            oldClrType: typeof(Guid),
            oldType: "uniqueidentifier",
            oldNullable: true);

        migrationBuilder.AddColumn<string>(
            name: "txn_id",
            schema: "open_end",
            table: "unit_transaction_payments",
            type: "nvarchar(100)",
            maxLength: 100,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddForeignKey(
            name: "fk_unit_transaction_payments_unit_transactions_unit_transaction_id",
            schema: "open_end",
            table: "unit_transaction_payments",
            column: "unit_transaction_id",
            principalSchema: "open_end",
            principalTable: "unit_transactions",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade);
    }
}
