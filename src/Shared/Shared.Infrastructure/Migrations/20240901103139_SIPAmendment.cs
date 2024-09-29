using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shared.Infrastructure.Migrations;

/// <inheritdoc />
public partial class SIPAmendment : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "fk_scheme_customer_sips_asp_net_users_entry_by_id",
            schema: "open_end",
            table: "scheme_customer_sips"
        );

        migrationBuilder.DropForeignKey(
            name: "fk_scheme_customer_sips_asp_net_users_updated_by_id",
            schema: "open_end",
            table: "scheme_customer_sips"
        );

        migrationBuilder.DropForeignKey(
            name: "fk_scheme_customer_sips_scheme_customers_scheme_customer_id",
            schema: "open_end",
            table: "scheme_customer_sips"
        );

        migrationBuilder.DropForeignKey(
            name: "fk_scheme_customer_sips_intervals_scheme_customer_sips_customer_sip_id",
            schema: "open_end",
            table: "scheme_customer_sips_intervals"
        );

        migrationBuilder.DropForeignKey(
            name: "fk_scheme_customer_sips_intervals_unit_transaction_detail_transaction_detail_id",
            schema: "open_end",
            table: "scheme_customer_sips_intervals"
        );

        migrationBuilder.DropForeignKey(
            name: "fk_scheme_unit_transaction_details_scheme_unit_transactions_unit_transaction_id",
            schema: "open_end",
            table: "scheme_unit_transaction_details"
        );

        migrationBuilder.DropForeignKey(
            name: "fk_scheme_unit_transaction_payment_scheme_unit_transactions_unit_transaction_id",
            schema: "open_end",
            table: "scheme_unit_transaction_payment"
        );

        migrationBuilder.DropForeignKey(
            name: "fk_scheme_unit_transactions_scheme_customers_scheme_customer_id",
            schema: "open_end",
            table: "scheme_unit_transactions"
        );

        migrationBuilder.DropPrimaryKey(
            name: "pk_scheme_unit_transactions",
            schema: "open_end",
            table: "scheme_unit_transactions"
        );

        migrationBuilder.DropPrimaryKey(
            name: "pk_scheme_unit_transaction_payment",
            schema: "open_end",
            table: "scheme_unit_transaction_payment"
        );

        migrationBuilder.DropPrimaryKey(
            name: "pk_scheme_unit_transaction_details",
            schema: "open_end",
            table: "scheme_unit_transaction_details"
        );

        migrationBuilder.DropPrimaryKey(
            name: "pk_scheme_customer_sips_intervals",
            schema: "open_end",
            table: "scheme_customer_sips_intervals"
        );

        migrationBuilder.DropPrimaryKey(
            name: "pk_scheme_customer_sips",
            schema: "open_end",
            table: "scheme_customer_sips"
        );

        migrationBuilder.DropColumn(
            name: "received_amount",
            schema: "open_end",
            table: "scheme_customer_sips_intervals"
        );

        migrationBuilder.RenameTable(
            name: "scheme_unit_transactions",
            schema: "open_end",
            newName: "unit_transactions",
            newSchema: "open_end"
        );

        migrationBuilder.RenameTable(
            name: "scheme_unit_transaction_payment",
            schema: "open_end",
            newName: "unit_transaction_payments",
            newSchema: "open_end"
        );

        migrationBuilder.RenameTable(
            name: "scheme_unit_transaction_details",
            schema: "open_end",
            newName: "unit_transaction_details",
            newSchema: "open_end"
        );

        migrationBuilder.RenameTable(
            name: "scheme_customer_sips_intervals",
            schema: "open_end",
            newName: "sip_intervals",
            newSchema: "open_end"
        );

        migrationBuilder.RenameTable(
            name: "scheme_customer_sips",
            schema: "open_end",
            newName: "sips",
            newSchema: "open_end"
        );

        migrationBuilder.RenameIndex(
            name: "ix_scheme_unit_transactions_scheme_customer_id",
            schema: "open_end",
            table: "unit_transactions",
            newName: "ix_unit_transactions_scheme_customer_id"
        );

        migrationBuilder.RenameColumn(
            name: "vendor_txnid",
            schema: "open_end",
            table: "unit_transaction_payments",
            newName: "vendor_txn_id"
        );

        migrationBuilder.RenameColumn(
            name: "txnid",
            schema: "open_end",
            table: "unit_transaction_payments",
            newName: "txn_id"
        );

        migrationBuilder.RenameColumn(
            name: "transaction_gateway",
            schema: "open_end",
            table: "unit_transaction_payments",
            newName: "payment_mode"
        );

        migrationBuilder.RenameIndex(
            name: "ix_scheme_unit_transaction_payment_unit_transaction_id",
            schema: "open_end",
            table: "unit_transaction_payments",
            newName: "ix_unit_transaction_payments_unit_transaction_id"
        );

        migrationBuilder.RenameIndex(
            name: "ix_scheme_unit_transaction_details_unit_transaction_id",
            schema: "open_end",
            table: "unit_transaction_details",
            newName: "ix_unit_transaction_details_unit_transaction_id"
        );

        migrationBuilder.RenameIndex(
            name: "ix_scheme_customer_sips_intervals_transaction_detail_id",
            schema: "open_end",
            table: "sip_intervals",
            newName: "ix_sip_intervals_transaction_detail_id"
        );

        migrationBuilder.RenameIndex(
            name: "ix_scheme_customer_sips_intervals_customer_sip_id",
            schema: "open_end",
            table: "sip_intervals",
            newName: "ix_sip_intervals_customer_sip_id"
        );

        migrationBuilder.RenameIndex(
            name: "ix_scheme_customer_sips_updated_by_id",
            schema: "open_end",
            table: "sips",
            newName: "ix_sips_updated_by_id"
        );

        migrationBuilder.RenameIndex(
            name: "ix_scheme_customer_sips_scheme_customer_id",
            schema: "open_end",
            table: "sips",
            newName: "ix_sips_scheme_customer_id"
        );

        migrationBuilder.RenameIndex(
            name: "ix_scheme_customer_sips_entry_by_id",
            schema: "open_end",
            table: "sips",
            newName: "ix_sips_entry_by_id"
        );

        migrationBuilder.AlterColumn<DateTime>(
            name: "reconciliation_date",
            schema: "open_end",
            table: "unit_transaction_payments",
            type: "datetime2",
            nullable: true,
            oldClrType: typeof(DateTime),
            oldType: "datetime2"
        );

        migrationBuilder.AddColumn<int>(
            name: "payment_gateway",
            schema: "open_end",
            table: "unit_transaction_payments",
            type: "int",
            nullable: true
        );

        migrationBuilder.AlterColumn<Guid>(
            name: "unit_transaction_id",
            schema: "open_end",
            table: "unit_transaction_details",
            type: "uniqueidentifier",
            nullable: true,
            oldClrType: typeof(Guid),
            oldType: "uniqueidentifier"
        );

        migrationBuilder.AlterColumn<decimal>(
            name: "unit",
            schema: "open_end",
            table: "unit_transaction_details",
            type: "decimal(18,2)",
            precision: 18,
            scale: 2,
            nullable: true,
            oldClrType: typeof(decimal),
            oldType: "decimal(18,2)",
            oldPrecision: 18,
            oldScale: 2
        );

        migrationBuilder.AlterColumn<decimal>(
            name: "amount",
            schema: "open_end",
            table: "unit_transaction_details",
            type: "decimal(18,2)",
            precision: 18,
            scale: 2,
            nullable: true,
            oldClrType: typeof(decimal),
            oldType: "decimal(18,2)",
            oldPrecision: 18,
            oldScale: 2
        );

        migrationBuilder.AddColumn<Guid>(
            name: "customer_unit_id",
            schema: "open_end",
            table: "unit_transaction_details",
            type: "uniqueidentifier",
            nullable: true
        );

        migrationBuilder.AlterColumn<Guid>(
            name: "customer_sip_id",
            schema: "open_end",
            table: "sip_intervals",
            type: "uniqueidentifier",
            nullable: true,
            oldClrType: typeof(Guid),
            oldType: "uniqueidentifier"
        );

        migrationBuilder.AddPrimaryKey(
            name: "pk_unit_transactions",
            schema: "open_end",
            table: "unit_transactions",
            column: "id"
        );

        migrationBuilder.AddPrimaryKey(
            name: "pk_unit_transaction_payments",
            schema: "open_end",
            table: "unit_transaction_payments",
            column: "id"
        );

        migrationBuilder.AddPrimaryKey(
            name: "pk_unit_transaction_details",
            schema: "open_end",
            table: "unit_transaction_details",
            column: "id"
        );

        migrationBuilder.AddPrimaryKey(
            name: "pk_sip_intervals",
            schema: "open_end",
            table: "sip_intervals",
            column: "id"
        );

        migrationBuilder.AddPrimaryKey(
            name: "pk_sips",
            schema: "open_end",
            table: "sips",
            column: "id"
        );

        migrationBuilder.CreateTable(
            name: "sip_amendments",
            schema: "open_end",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                end_date = table.Column<DateOnly>(type: "date", nullable: true),
                sip_type = table.Column<int>(type: "int", nullable: false),
                interval_type = table.Column<int>(type: "int", nullable: false),
                amount = table.Column<decimal>(
                    type: "decimal(18,2)",
                    precision: 18,
                    scale: 2,
                    nullable: false
                ),
                payment_type = table.Column<int>(type: "int", nullable: true),
                customer_sip_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                from_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                to_date = table.Column<DateOnly>(type: "date", nullable: true),
                entry_by_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                updated_by_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                entry_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                updated_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                verification_status = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_sip_amendments", x => x.id);
                table.ForeignKey(
                    name: "fk_sip_amendments_asp_net_users_entry_by_id",
                    column: x => x.entry_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id"
                );
                table.ForeignKey(
                    name: "fk_sip_amendments_asp_net_users_updated_by_id",
                    column: x => x.updated_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id"
                );
                table.ForeignKey(
                    name: "fk_sip_amendments_customer_sip_customer_sip_id",
                    column: x => x.customer_sip_id,
                    principalSchema: "open_end",
                    principalTable: "sips",
                    principalColumn: "id"
                );
            }
        );

        migrationBuilder.CreateIndex(
            name: "ix_unit_transaction_details_customer_unit_id",
            schema: "open_end",
            table: "unit_transaction_details",
            column: "customer_unit_id"
        );

        migrationBuilder.CreateIndex(
            name: "ix_sip_amendments_customer_sip_id",
            schema: "open_end",
            table: "sip_amendments",
            column: "customer_sip_id"
        );

        migrationBuilder.CreateIndex(
            name: "ix_sip_amendments_entry_by_id",
            schema: "open_end",
            table: "sip_amendments",
            column: "entry_by_id"
        );

        migrationBuilder.CreateIndex(
            name: "ix_sip_amendments_updated_by_id",
            schema: "open_end",
            table: "sip_amendments",
            column: "updated_by_id"
        );

        migrationBuilder.AddForeignKey(
            name: "fk_sip_intervals_sips_customer_sip_id",
            schema: "open_end",
            table: "sip_intervals",
            column: "customer_sip_id",
            principalSchema: "open_end",
            principalTable: "sips",
            principalColumn: "id"
        );

        migrationBuilder.AddForeignKey(
            name: "fk_sip_intervals_unit_transaction_detail_transaction_detail_id",
            schema: "open_end",
            table: "sip_intervals",
            column: "transaction_detail_id",
            principalSchema: "open_end",
            principalTable: "unit_transaction_details",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict
        );

        migrationBuilder.AddForeignKey(
            name: "fk_sips_asp_net_users_entry_by_id",
            schema: "open_end",
            table: "sips",
            column: "entry_by_id",
            principalSchema: "security",
            principalTable: "users",
            principalColumn: "id"
        );

        migrationBuilder.AddForeignKey(
            name: "fk_sips_asp_net_users_updated_by_id",
            schema: "open_end",
            table: "sips",
            column: "updated_by_id",
            principalSchema: "security",
            principalTable: "users",
            principalColumn: "id"
        );

        migrationBuilder.AddForeignKey(
            name: "fk_sips_scheme_customers_scheme_customer_id",
            schema: "open_end",
            table: "sips",
            column: "scheme_customer_id",
            principalSchema: "open_end",
            principalTable: "scheme_customers",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade
        );

        migrationBuilder.AddForeignKey(
            name: "fk_unit_transaction_details_scheme_customer_units_customer_unit_id",
            schema: "open_end",
            table: "unit_transaction_details",
            column: "customer_unit_id",
            principalSchema: "open_end",
            principalTable: "scheme_customer_units",
            principalColumn: "id"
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

        migrationBuilder.AddForeignKey(
            name: "fk_unit_transaction_payments_unit_transactions_unit_transaction_id",
            schema: "open_end",
            table: "unit_transaction_payments",
            column: "unit_transaction_id",
            principalSchema: "open_end",
            principalTable: "unit_transactions",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade
        );

        migrationBuilder.AddForeignKey(
            name: "fk_unit_transactions_scheme_customers_scheme_customer_id",
            schema: "open_end",
            table: "unit_transactions",
            column: "scheme_customer_id",
            principalSchema: "open_end",
            principalTable: "scheme_customers",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "fk_sip_intervals_sips_customer_sip_id",
            schema: "open_end",
            table: "sip_intervals"
        );

        migrationBuilder.DropForeignKey(
            name: "fk_sip_intervals_unit_transaction_detail_transaction_detail_id",
            schema: "open_end",
            table: "sip_intervals"
        );

        migrationBuilder.DropForeignKey(
            name: "fk_sips_asp_net_users_entry_by_id",
            schema: "open_end",
            table: "sips"
        );

        migrationBuilder.DropForeignKey(
            name: "fk_sips_asp_net_users_updated_by_id",
            schema: "open_end",
            table: "sips"
        );

        migrationBuilder.DropForeignKey(
            name: "fk_sips_scheme_customers_scheme_customer_id",
            schema: "open_end",
            table: "sips"
        );

        migrationBuilder.DropForeignKey(
            name: "fk_unit_transaction_details_scheme_customer_units_customer_unit_id",
            schema: "open_end",
            table: "unit_transaction_details"
        );

        migrationBuilder.DropForeignKey(
            name: "fk_unit_transaction_details_unit_transactions_unit_transaction_id",
            schema: "open_end",
            table: "unit_transaction_details"
        );

        migrationBuilder.DropForeignKey(
            name: "fk_unit_transaction_payments_unit_transactions_unit_transaction_id",
            schema: "open_end",
            table: "unit_transaction_payments"
        );

        migrationBuilder.DropForeignKey(
            name: "fk_unit_transactions_scheme_customers_scheme_customer_id",
            schema: "open_end",
            table: "unit_transactions"
        );

        migrationBuilder.DropTable(name: "sip_amendments", schema: "open_end");

        migrationBuilder.DropPrimaryKey(
            name: "pk_unit_transactions",
            schema: "open_end",
            table: "unit_transactions"
        );

        migrationBuilder.DropPrimaryKey(
            name: "pk_unit_transaction_payments",
            schema: "open_end",
            table: "unit_transaction_payments"
        );

        migrationBuilder.DropPrimaryKey(
            name: "pk_unit_transaction_details",
            schema: "open_end",
            table: "unit_transaction_details"
        );

        migrationBuilder.DropIndex(
            name: "ix_unit_transaction_details_customer_unit_id",
            schema: "open_end",
            table: "unit_transaction_details"
        );

        migrationBuilder.DropPrimaryKey(name: "pk_sips", schema: "open_end", table: "sips");

        migrationBuilder.DropPrimaryKey(
            name: "pk_sip_intervals",
            schema: "open_end",
            table: "sip_intervals"
        );

        migrationBuilder.DropColumn(
            name: "payment_gateway",
            schema: "open_end",
            table: "unit_transaction_payments"
        );

        migrationBuilder.DropColumn(
            name: "customer_unit_id",
            schema: "open_end",
            table: "unit_transaction_details"
        );

        migrationBuilder.RenameTable(
            name: "unit_transactions",
            schema: "open_end",
            newName: "scheme_unit_transactions",
            newSchema: "open_end"
        );

        migrationBuilder.RenameTable(
            name: "unit_transaction_payments",
            schema: "open_end",
            newName: "scheme_unit_transaction_payment",
            newSchema: "open_end"
        );

        migrationBuilder.RenameTable(
            name: "unit_transaction_details",
            schema: "open_end",
            newName: "scheme_unit_transaction_details",
            newSchema: "open_end"
        );

        migrationBuilder.RenameTable(
            name: "sips",
            schema: "open_end",
            newName: "scheme_customer_sips",
            newSchema: "open_end"
        );

        migrationBuilder.RenameTable(
            name: "sip_intervals",
            schema: "open_end",
            newName: "scheme_customer_sips_intervals",
            newSchema: "open_end"
        );

        migrationBuilder.RenameIndex(
            name: "ix_unit_transactions_scheme_customer_id",
            schema: "open_end",
            table: "scheme_unit_transactions",
            newName: "ix_scheme_unit_transactions_scheme_customer_id"
        );

        migrationBuilder.RenameColumn(
            name: "vendor_txn_id",
            schema: "open_end",
            table: "scheme_unit_transaction_payment",
            newName: "vendor_txnid"
        );

        migrationBuilder.RenameColumn(
            name: "txn_id",
            schema: "open_end",
            table: "scheme_unit_transaction_payment",
            newName: "txnid"
        );

        migrationBuilder.RenameColumn(
            name: "payment_mode",
            schema: "open_end",
            table: "scheme_unit_transaction_payment",
            newName: "transaction_gateway"
        );

        migrationBuilder.RenameIndex(
            name: "ix_unit_transaction_payments_unit_transaction_id",
            schema: "open_end",
            table: "scheme_unit_transaction_payment",
            newName: "ix_scheme_unit_transaction_payment_unit_transaction_id"
        );

        migrationBuilder.RenameIndex(
            name: "ix_unit_transaction_details_unit_transaction_id",
            schema: "open_end",
            table: "scheme_unit_transaction_details",
            newName: "ix_scheme_unit_transaction_details_unit_transaction_id"
        );

        migrationBuilder.RenameIndex(
            name: "ix_sips_updated_by_id",
            schema: "open_end",
            table: "scheme_customer_sips",
            newName: "ix_scheme_customer_sips_updated_by_id"
        );

        migrationBuilder.RenameIndex(
            name: "ix_sips_scheme_customer_id",
            schema: "open_end",
            table: "scheme_customer_sips",
            newName: "ix_scheme_customer_sips_scheme_customer_id"
        );

        migrationBuilder.RenameIndex(
            name: "ix_sips_entry_by_id",
            schema: "open_end",
            table: "scheme_customer_sips",
            newName: "ix_scheme_customer_sips_entry_by_id"
        );

        migrationBuilder.RenameIndex(
            name: "ix_sip_intervals_transaction_detail_id",
            schema: "open_end",
            table: "scheme_customer_sips_intervals",
            newName: "ix_scheme_customer_sips_intervals_transaction_detail_id"
        );

        migrationBuilder.RenameIndex(
            name: "ix_sip_intervals_customer_sip_id",
            schema: "open_end",
            table: "scheme_customer_sips_intervals",
            newName: "ix_scheme_customer_sips_intervals_customer_sip_id"
        );

        migrationBuilder.AlterColumn<DateTime>(
            name: "reconciliation_date",
            schema: "open_end",
            table: "scheme_unit_transaction_payment",
            type: "datetime2",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
            oldClrType: typeof(DateTime),
            oldType: "datetime2",
            oldNullable: true
        );

        migrationBuilder.AlterColumn<Guid>(
            name: "unit_transaction_id",
            schema: "open_end",
            table: "scheme_unit_transaction_details",
            type: "uniqueidentifier",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
            oldClrType: typeof(Guid),
            oldType: "uniqueidentifier",
            oldNullable: true
        );

        migrationBuilder.AlterColumn<decimal>(
            name: "unit",
            schema: "open_end",
            table: "scheme_unit_transaction_details",
            type: "decimal(18,2)",
            precision: 18,
            scale: 2,
            nullable: false,
            defaultValue: 0m,
            oldClrType: typeof(decimal),
            oldType: "decimal(18,2)",
            oldPrecision: 18,
            oldScale: 2,
            oldNullable: true
        );

        migrationBuilder.AlterColumn<decimal>(
            name: "amount",
            schema: "open_end",
            table: "scheme_unit_transaction_details",
            type: "decimal(18,2)",
            precision: 18,
            scale: 2,
            nullable: false,
            defaultValue: 0m,
            oldClrType: typeof(decimal),
            oldType: "decimal(18,2)",
            oldPrecision: 18,
            oldScale: 2,
            oldNullable: true
        );

        migrationBuilder.AlterColumn<Guid>(
            name: "customer_sip_id",
            schema: "open_end",
            table: "scheme_customer_sips_intervals",
            type: "uniqueidentifier",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
            oldClrType: typeof(Guid),
            oldType: "uniqueidentifier",
            oldNullable: true
        );

        migrationBuilder.AddColumn<decimal>(
            name: "received_amount",
            schema: "open_end",
            table: "scheme_customer_sips_intervals",
            type: "decimal(18,2)",
            precision: 18,
            scale: 2,
            nullable: false,
            defaultValue: 0m
        );

        migrationBuilder.AddPrimaryKey(
            name: "pk_scheme_unit_transactions",
            schema: "open_end",
            table: "scheme_unit_transactions",
            column: "id"
        );

        migrationBuilder.AddPrimaryKey(
            name: "pk_scheme_unit_transaction_payment",
            schema: "open_end",
            table: "scheme_unit_transaction_payment",
            column: "id"
        );

        migrationBuilder.AddPrimaryKey(
            name: "pk_scheme_unit_transaction_details",
            schema: "open_end",
            table: "scheme_unit_transaction_details",
            column: "id"
        );

        migrationBuilder.AddPrimaryKey(
            name: "pk_scheme_customer_sips",
            schema: "open_end",
            table: "scheme_customer_sips",
            column: "id"
        );

        migrationBuilder.AddPrimaryKey(
            name: "pk_scheme_customer_sips_intervals",
            schema: "open_end",
            table: "scheme_customer_sips_intervals",
            column: "id"
        );

        migrationBuilder.AddForeignKey(
            name: "fk_scheme_customer_sips_asp_net_users_entry_by_id",
            schema: "open_end",
            table: "scheme_customer_sips",
            column: "entry_by_id",
            principalSchema: "security",
            principalTable: "users",
            principalColumn: "id"
        );

        migrationBuilder.AddForeignKey(
            name: "fk_scheme_customer_sips_asp_net_users_updated_by_id",
            schema: "open_end",
            table: "scheme_customer_sips",
            column: "updated_by_id",
            principalSchema: "security",
            principalTable: "users",
            principalColumn: "id"
        );

        migrationBuilder.AddForeignKey(
            name: "fk_scheme_customer_sips_scheme_customers_scheme_customer_id",
            schema: "open_end",
            table: "scheme_customer_sips",
            column: "scheme_customer_id",
            principalSchema: "open_end",
            principalTable: "scheme_customers",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade
        );

        migrationBuilder.AddForeignKey(
            name: "fk_scheme_customer_sips_intervals_scheme_customer_sips_customer_sip_id",
            schema: "open_end",
            table: "scheme_customer_sips_intervals",
            column: "customer_sip_id",
            principalSchema: "open_end",
            principalTable: "scheme_customer_sips",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade
        );

        migrationBuilder.AddForeignKey(
            name: "fk_scheme_customer_sips_intervals_unit_transaction_detail_transaction_detail_id",
            schema: "open_end",
            table: "scheme_customer_sips_intervals",
            column: "transaction_detail_id",
            principalSchema: "open_end",
            principalTable: "scheme_unit_transaction_details",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict
        );

        migrationBuilder.AddForeignKey(
            name: "fk_scheme_unit_transaction_details_scheme_unit_transactions_unit_transaction_id",
            schema: "open_end",
            table: "scheme_unit_transaction_details",
            column: "unit_transaction_id",
            principalSchema: "open_end",
            principalTable: "scheme_unit_transactions",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade
        );

        migrationBuilder.AddForeignKey(
            name: "fk_scheme_unit_transaction_payment_scheme_unit_transactions_unit_transaction_id",
            schema: "open_end",
            table: "scheme_unit_transaction_payment",
            column: "unit_transaction_id",
            principalSchema: "open_end",
            principalTable: "scheme_unit_transactions",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade
        );

        migrationBuilder.AddForeignKey(
            name: "fk_scheme_unit_transactions_scheme_customers_scheme_customer_id",
            schema: "open_end",
            table: "scheme_unit_transactions",
            column: "scheme_customer_id",
            principalSchema: "open_end",
            principalTable: "scheme_customers",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade
        );
    }
}
