using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shared.Infrastructure.Migrations;

/// <inheritdoc />
public partial class Scheme : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "ix_scheme_customer_sips_registration_number",
            schema: "open_end",
            table: "scheme_customer_sips");

        migrationBuilder.DropColumn(
            name: "is_derp",
            schema: "open_end",
            table: "scheme_customers");

        migrationBuilder.DropColumn(
            name: "registration_number",
            schema: "open_end",
            table: "scheme_customer_sips");

        migrationBuilder.RenameColumn(
            name: "is_sip",
            schema: "open_end",
            table: "scheme_customers",
            newName: "is_drep");

        migrationBuilder.AlterColumn<DateOnly>(
            name: "end_date",
            schema: "open_end",
            table: "scheme_customer_sips",
            type: "date",
            nullable: true,
            oldClrType: typeof(DateOnly),
            oldType: "date");

        migrationBuilder.AddColumn<int>(
            name: "sip_parameter",
            schema: "open_end",
            table: "scheme_customer_sip_parameters",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.CreateTable(
            name: "scheme_customer_sips_intervals",
            schema: "open_end",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                customer_sip_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                year = table.Column<int>(type: "int", nullable: false),
                seq_no = table.Column<int>(type: "int", nullable: false),
                amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                received_amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                interval_date = table.Column<DateOnly>(type: "date", nullable: false),
                transaction_detail_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                from_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                to_date = table.Column<DateOnly>(type: "date", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_scheme_customer_sips_intervals", x => x.id);
                table.ForeignKey(
                    name: "fk_scheme_customer_sips_intervals_scheme_customer_sips_customer_sip_id",
                    column: x => x.customer_sip_id,
                    principalSchema: "open_end",
                    principalTable: "scheme_customer_sips",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_scheme_customer_sips_intervals_unit_transaction_detail_transaction_detail_id",
                    column: x => x.transaction_detail_id,
                    principalSchema: "open_end",
                    principalTable: "scheme_unit_transaction_details",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "ix_scheme_customer_sips_intervals_customer_sip_id",
            schema: "open_end",
            table: "scheme_customer_sips_intervals",
            column: "customer_sip_id");

        migrationBuilder.CreateIndex(
            name: "ix_scheme_customer_sips_intervals_transaction_detail_id",
            schema: "open_end",
            table: "scheme_customer_sips_intervals",
            column: "transaction_detail_id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "scheme_customer_sips_intervals",
            schema: "open_end");

        migrationBuilder.DropColumn(
            name: "sip_parameter",
            schema: "open_end",
            table: "scheme_customer_sip_parameters");

        migrationBuilder.RenameColumn(
            name: "is_drep",
            schema: "open_end",
            table: "scheme_customers",
            newName: "is_sip");

        migrationBuilder.AddColumn<bool>(
            name: "is_derp",
            schema: "open_end",
            table: "scheme_customers",
            type: "bit",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AlterColumn<DateOnly>(
            name: "end_date",
            schema: "open_end",
            table: "scheme_customer_sips",
            type: "date",
            nullable: false,
            defaultValue: new DateOnly(1, 1, 1),
            oldClrType: typeof(DateOnly),
            oldType: "date",
            oldNullable: true);

        migrationBuilder.AddColumn<string>(
            name: "registration_number",
            schema: "open_end",
            table: "scheme_customer_sips",
            type: "nvarchar(450)",
            nullable: false,
            defaultValue: "");

        migrationBuilder.CreateIndex(
            name: "ix_scheme_customer_sips_registration_number",
            schema: "open_end",
            table: "scheme_customer_sips",
            column: "registration_number",
            unique: true);
    }
}
