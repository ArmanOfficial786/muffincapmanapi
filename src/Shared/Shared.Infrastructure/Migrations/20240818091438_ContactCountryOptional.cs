using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shared.Infrastructure.Migrations;

/// <inheritdoc />
public partial class ContactCountryOptional : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "fk_person_contacts_countries_country_id",
            schema: "common",
            table: "person_contacts");

        migrationBuilder.AlterColumn<int>(
            name: "country_id",
            schema: "common",
            table: "person_contacts",
            type: "int",
            nullable: true,
            oldClrType: typeof(int),
            oldType: "int");

        migrationBuilder.AddForeignKey(
            name: "fk_person_contacts_countries_country_id",
            schema: "common",
            table: "person_contacts",
            column: "country_id",
            principalSchema: "common",
            principalTable: "countries",
            principalColumn: "id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "fk_person_contacts_countries_country_id",
            schema: "common",
            table: "person_contacts");

        migrationBuilder.AlterColumn<int>(
            name: "country_id",
            schema: "common",
            table: "person_contacts",
            type: "int",
            nullable: false,
            defaultValue: 0,
            oldClrType: typeof(int),
            oldType: "int",
            oldNullable: true);

        migrationBuilder.AddForeignKey(
            name: "fk_person_contacts_countries_country_id",
            schema: "common",
            table: "person_contacts",
            column: "country_id",
            principalSchema: "common",
            principalTable: "countries",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade);
    }
}
