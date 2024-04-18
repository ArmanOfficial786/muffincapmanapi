using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shared.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FromDate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "from_date",
                schema: "onboarding",
                table: "person_occupations",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "from_date",
                schema: "onboarding",
                table: "person_contacts",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "from_date",
                table: "person_contact",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "from_date",
                table: "person_bank_account",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "from_date",
                schema: "onboarding",
                table: "person_addresses",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "from_date",
                table: "person_address",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "from_date",
                schema: "onboarding",
                table: "institution_documents",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "from_date",
                schema: "onboarding",
                table: "institution_contacts",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "from_date",
                schema: "onboarding",
                table: "institution_contact_persons",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "from_date",
                schema: "onboarding",
                table: "institution_addresses",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "from_date",
                table: "dirty_person_bank_account",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "from_date",
                schema: "common",
                table: "banks",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "from_date",
                schema: "onboarding",
                table: "person_occupations");

            migrationBuilder.DropColumn(
                name: "from_date",
                schema: "onboarding",
                table: "person_contacts");

            migrationBuilder.DropColumn(
                name: "from_date",
                table: "person_contact");

            migrationBuilder.DropColumn(
                name: "from_date",
                table: "person_bank_account");

            migrationBuilder.DropColumn(
                name: "from_date",
                schema: "onboarding",
                table: "person_addresses");

            migrationBuilder.DropColumn(
                name: "from_date",
                table: "person_address");

            migrationBuilder.DropColumn(
                name: "from_date",
                schema: "onboarding",
                table: "institution_documents");

            migrationBuilder.DropColumn(
                name: "from_date",
                schema: "onboarding",
                table: "institution_contacts");

            migrationBuilder.DropColumn(
                name: "from_date",
                schema: "onboarding",
                table: "institution_contact_persons");

            migrationBuilder.DropColumn(
                name: "from_date",
                schema: "onboarding",
                table: "institution_addresses");

            migrationBuilder.DropColumn(
                name: "from_date",
                table: "dirty_person_bank_account");

            migrationBuilder.DropColumn(
                name: "from_date",
                schema: "common",
                table: "banks");
        }
    }
}
