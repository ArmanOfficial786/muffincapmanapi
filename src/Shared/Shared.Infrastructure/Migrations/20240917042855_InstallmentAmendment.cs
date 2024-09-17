using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shared.Infrastructure.Migrations;

/// <inheritdoc />
public partial class InstallmentAmendment : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(
            name: "sip_amendment_id",
            schema: "open_end",
            table: "sip_installments",
            type: "uniqueidentifier",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.CreateIndex(
            name: "ix_sip_installments_sip_amendment_id",
            schema: "open_end",
            table: "sip_installments",
            column: "sip_amendment_id");

        migrationBuilder.AddForeignKey(
            name: "fk_sip_installments_sip_amendments_sip_amendment_id",
            schema: "open_end",
            table: "sip_installments",
            column: "sip_amendment_id",
            principalSchema: "open_end",
            principalTable: "sip_amendments",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "fk_sip_installments_sip_amendments_sip_amendment_id",
            schema: "open_end",
            table: "sip_installments");

        migrationBuilder.DropIndex(
            name: "ix_sip_installments_sip_amendment_id",
            schema: "open_end",
            table: "sip_installments");

        migrationBuilder.DropColumn(
            name: "sip_amendment_id",
            schema: "open_end",
            table: "sip_installments");
    }
}
