using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shared.Infrastructure.Migrations;

/// <inheritdoc />
public partial class Installment : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "fk_unit_transaction_details_unit_transactions_unit_transaction_id",
            schema: "open_end",
            table: "unit_transaction_details"
        );

        migrationBuilder.DropTable(name: "sip_intervals", schema: "open_end");

        migrationBuilder.DropIndex(
            name: "ix_unit_transaction_details_unit_transaction_id",
            schema: "open_end",
            table: "unit_transaction_details"
        );

        migrationBuilder.AddColumn<Guid>(
            name: "transaction_id",
            schema: "open_end",
            table: "unit_transaction_details",
            type: "uniqueidentifier",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000")
        );

        migrationBuilder.Sql(
            "update open_end.unit_transaction_details set transaction_id = unit_transaction_id;"
        );

        migrationBuilder.DropColumn(
            name: "unit_transaction_id",
            schema: "open_end",
            table: "unit_transaction_details"
        );

        migrationBuilder.AddColumn<int>(
            name: "duration_in_months",
            schema: "mutual_fund",
            table: "scheme_charges",
            type: "int",
            nullable: true
        );

        migrationBuilder.CreateTable(
            name: "sip_installments",
            schema: "open_end",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                sip_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                year = table.Column<int>(type: "int", nullable: false),
                seq_no = table.Column<int>(type: "int", nullable: false),
                amount = table.Column<decimal>(
                    type: "decimal(18,2)",
                    precision: 18,
                    scale: 2,
                    nullable: false
                ),
                installment_date = table.Column<DateOnly>(type: "date", nullable: false),
                installment_status = table.Column<int>(type: "int", nullable: false),
                transaction_detail_id = table.Column<Guid>(
                    type: "uniqueidentifier",
                    nullable: true
                ),
                from_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                to_date = table.Column<DateOnly>(type: "date", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_sip_installments", x => x.id);
                table.ForeignKey(
                    name: "fk_sip_installments_sips_sip_id",
                    column: x => x.sip_id,
                    principalSchema: "open_end",
                    principalTable: "sips",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "fk_sip_installments_unit_transaction_detail_transaction_detail_id",
                    column: x => x.transaction_detail_id,
                    principalSchema: "open_end",
                    principalTable: "unit_transaction_details",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict
                );
            }
        );

        migrationBuilder.CreateIndex(
            name: "ix_unit_transaction_details_transaction_id",
            schema: "open_end",
            table: "unit_transaction_details",
            column: "transaction_id"
        );

        migrationBuilder.CreateIndex(
            name: "ix_sip_installments_sip_id",
            schema: "open_end",
            table: "sip_installments",
            column: "sip_id"
        );

        migrationBuilder.CreateIndex(
            name: "ix_sip_installments_transaction_detail_id",
            schema: "open_end",
            table: "sip_installments",
            column: "transaction_detail_id"
        );

        migrationBuilder.AddForeignKey(
            name: "fk_unit_transaction_details_unit_transactions_transaction_id",
            schema: "open_end",
            table: "unit_transaction_details",
            column: "transaction_id",
            principalSchema: "open_end",
            principalTable: "unit_transactions",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "fk_unit_transaction_details_unit_transactions_transaction_id",
            schema: "open_end",
            table: "unit_transaction_details"
        );

        migrationBuilder.DropTable(name: "sip_installments", schema: "open_end");

        migrationBuilder.DropIndex(
            name: "ix_unit_transaction_details_transaction_id",
            schema: "open_end",
            table: "unit_transaction_details"
        );

        migrationBuilder.DropColumn(
            name: "duration_in_months",
            schema: "mutual_fund",
            table: "scheme_charges"
        );

        migrationBuilder.AddColumn<Guid>(
            name: "unit_transaction_id",
            schema: "open_end",
            table: "unit_transaction_details",
            type: "uniqueidentifier",
            nullable: true
        );

        migrationBuilder.Sql(
            "update open_end.unit_transaction_details set unit_transaction_id = transaction_id;"
        );

        migrationBuilder.DropColumn(
            name: "transaction_id",
            schema: "open_end",
            table: "unit_transaction_details"
        );

        migrationBuilder.CreateTable(
            name: "sip_intervals",
            schema: "open_end",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                transaction_detail_id = table.Column<Guid>(
                    type: "uniqueidentifier",
                    nullable: false
                ),
                amount = table.Column<decimal>(
                    type: "decimal(18,2)",
                    precision: 18,
                    scale: 2,
                    nullable: false
                ),
                customer_sip_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                from_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                interval_date = table.Column<DateOnly>(type: "date", nullable: false),
                seq_no = table.Column<int>(type: "int", nullable: false),
                to_date = table.Column<DateOnly>(type: "date", nullable: true),
                year = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_sip_intervals", x => x.id);
                table.ForeignKey(
                    name: "fk_sip_intervals_sips_customer_sip_id",
                    column: x => x.customer_sip_id,
                    principalSchema: "open_end",
                    principalTable: "sips",
                    principalColumn: "id"
                );
                table.ForeignKey(
                    name: "fk_sip_intervals_unit_transaction_detail_transaction_detail_id",
                    column: x => x.transaction_detail_id,
                    principalSchema: "open_end",
                    principalTable: "unit_transaction_details",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict
                );
            }
        );

        migrationBuilder.CreateIndex(
            name: "ix_unit_transaction_details_unit_transaction_id",
            schema: "open_end",
            table: "unit_transaction_details",
            column: "unit_transaction_id"
        );

        migrationBuilder.CreateIndex(
            name: "ix_sip_intervals_customer_sip_id",
            schema: "open_end",
            table: "sip_intervals",
            column: "customer_sip_id"
        );

        migrationBuilder.CreateIndex(
            name: "ix_sip_intervals_transaction_detail_id",
            schema: "open_end",
            table: "sip_intervals",
            column: "transaction_detail_id"
        );

        migrationBuilder.AddForeignKey(
            name: "fk_unit_transaction_details_unit_transactions_unit_transaction_id",
            schema: "open_end",
            table: "unit_transaction_details",
            column: "unit_transaction_id",
            principalSchema: "open_end",
            principalTable: "unit_transactions",
            principalColumn: "id"
        );
    }
}
