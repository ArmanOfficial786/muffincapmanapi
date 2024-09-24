using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shared.Infrastructure.Migrations;

/// <inheritdoc />
public partial class AmendmentAndDocTypeRequiredIf : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "fk_sip_amendments_customer_sip_customer_sip_id",
            schema: "open_end",
            table: "sip_amendments"
        );

        migrationBuilder.DropForeignKey(
            name: "fk_sip_cancellations_sips_customer_sip_id",
            schema: "open_end",
            table: "sip_cancellations"
        );

        migrationBuilder.Sql("delete from open_end.sip_amendments where customer_sip_id is null");

        migrationBuilder.AlterColumn<Guid>(
            name: "customer_sip_id",
            schema: "open_end",
            table: "sip_amendments",
            type: "uniqueidentifier",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
            oldClrType: typeof(Guid),
            oldType: "uniqueidentifier",
            oldNullable: true
        );

        migrationBuilder.AddColumn<string>(
            name: "required_if",
            schema: "lookup",
            table: "document_types",
            type: "nvarchar(max)",
            nullable: true
        );

        migrationBuilder.AddForeignKey(
            name: "fk_sip_amendments_sips_customer_sip_id",
            schema: "open_end",
            table: "sip_amendments",
            column: "customer_sip_id",
            principalSchema: "open_end",
            principalTable: "sips",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade
        );

        migrationBuilder.AddForeignKey(
            name: "fk_sip_cancellations_sips_customer_sip_id",
            schema: "open_end",
            table: "sip_cancellations",
            column: "customer_sip_id",
            principalSchema: "open_end",
            principalTable: "sips",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "fk_sip_amendments_sips_customer_sip_id",
            schema: "open_end",
            table: "sip_amendments"
        );

        migrationBuilder.DropForeignKey(
            name: "fk_sip_cancellations_sips_customer_sip_id",
            schema: "open_end",
            table: "sip_cancellations"
        );

        migrationBuilder.DropColumn(name: "required_if", schema: "lookup", table: "document_types");

        migrationBuilder.AlterColumn<Guid>(
            name: "customer_sip_id",
            schema: "open_end",
            table: "sip_amendments",
            type: "uniqueidentifier",
            nullable: true,
            oldClrType: typeof(Guid),
            oldType: "uniqueidentifier"
        );

        migrationBuilder.AddForeignKey(
            name: "fk_sip_amendments_customer_sip_customer_sip_id",
            schema: "open_end",
            table: "sip_amendments",
            column: "customer_sip_id",
            principalSchema: "open_end",
            principalTable: "sips",
            principalColumn: "id"
        );

        migrationBuilder.AddForeignKey(
            name: "fk_sip_cancellations_sips_customer_sip_id",
            schema: "open_end",
            table: "sip_cancellations",
            column: "customer_sip_id",
            principalSchema: "open_end",
            principalTable: "sips",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict
        );
    }
}
