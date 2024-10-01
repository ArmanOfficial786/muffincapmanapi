using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shared.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddedDistrictInAddress : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ward_no",
                schema: "onboarding",
                table: "person_addresses",
                newName: "ward_id");

            migrationBuilder.RenameColumn(
                name: "ward_no",
                schema: "common",
                table: "person_addresses",
                newName: "ward_id");

            migrationBuilder.RenameColumn(
                name: "ward_no",
                schema: "onboarding",
                table: "institution_addresses",
                newName: "ward_id");

            migrationBuilder.RenameColumn(
                name: "ward_no",
                schema: "common",
                table: "institution_addresses",
                newName: "ward_id");

            migrationBuilder.AddColumn<int>(
                name: "gender",
                schema: "lookup",
                table: "relation_types",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "district_id",
                schema: "onboarding",
                table: "person_addresses",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "district_id",
                schema: "common",
                table: "person_addresses",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "district_id",
                schema: "onboarding",
                table: "institution_addresses",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "district_id",
                schema: "common",
                table: "institution_addresses",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_person_addresses_district_id",
                schema: "onboarding",
                table: "person_addresses",
                column: "district_id");

            migrationBuilder.CreateIndex(
                name: "ix_person_addresses_ward_id",
                schema: "onboarding",
                table: "person_addresses",
                column: "ward_id");

            migrationBuilder.CreateIndex(
                name: "ix_person_addresses_district_id",
                schema: "common",
                table: "person_addresses",
                column: "district_id");

            migrationBuilder.CreateIndex(
                name: "ix_person_addresses_ward_id",
                schema: "common",
                table: "person_addresses",
                column: "ward_id");

            migrationBuilder.CreateIndex(
                name: "ix_institution_addresses_district_id",
                schema: "onboarding",
                table: "institution_addresses",
                column: "district_id");

            migrationBuilder.CreateIndex(
                name: "ix_institution_addresses_ward_id",
                schema: "onboarding",
                table: "institution_addresses",
                column: "ward_id");

            migrationBuilder.CreateIndex(
                name: "ix_institution_addresses_district_id",
                schema: "common",
                table: "institution_addresses",
                column: "district_id");

            migrationBuilder.CreateIndex(
                name: "ix_institution_addresses_ward_id",
                schema: "common",
                table: "institution_addresses",
                column: "ward_id");

            migrationBuilder.AddForeignKey(
                name: "fk_institution_addresses_districts_district_id",
                schema: "common",
                table: "institution_addresses",
                column: "district_id",
                principalSchema: "common",
                principalTable: "districts",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_institution_addresses_ward_ward_id",
                schema: "common",
                table: "institution_addresses",
                column: "ward_id",
                principalSchema: "common",
                principalTable: "wards",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_institution_addresses_districts_district_id",
                schema: "onboarding",
                table: "institution_addresses",
                column: "district_id",
                principalSchema: "common",
                principalTable: "districts",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_institution_addresses_wards_ward_id",
                schema: "onboarding",
                table: "institution_addresses",
                column: "ward_id",
                principalSchema: "common",
                principalTable: "wards",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_person_addresses_districts_district_id",
                schema: "common",
                table: "person_addresses",
                column: "district_id",
                principalSchema: "common",
                principalTable: "districts",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_person_addresses_ward_ward_id",
                schema: "common",
                table: "person_addresses",
                column: "ward_id",
                principalSchema: "common",
                principalTable: "wards",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_person_addresses_districts_district_id",
                schema: "onboarding",
                table: "person_addresses",
                column: "district_id",
                principalSchema: "common",
                principalTable: "districts",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_person_addresses_wards_ward_id",
                schema: "onboarding",
                table: "person_addresses",
                column: "ward_id",
                principalSchema: "common",
                principalTable: "wards",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_institution_addresses_districts_district_id",
                schema: "common",
                table: "institution_addresses");

            migrationBuilder.DropForeignKey(
                name: "fk_institution_addresses_ward_ward_id",
                schema: "common",
                table: "institution_addresses");

            migrationBuilder.DropForeignKey(
                name: "fk_institution_addresses_districts_district_id",
                schema: "onboarding",
                table: "institution_addresses");

            migrationBuilder.DropForeignKey(
                name: "fk_institution_addresses_wards_ward_id",
                schema: "onboarding",
                table: "institution_addresses");

            migrationBuilder.DropForeignKey(
                name: "fk_person_addresses_districts_district_id",
                schema: "common",
                table: "person_addresses");

            migrationBuilder.DropForeignKey(
                name: "fk_person_addresses_ward_ward_id",
                schema: "common",
                table: "person_addresses");

            migrationBuilder.DropForeignKey(
                name: "fk_person_addresses_districts_district_id",
                schema: "onboarding",
                table: "person_addresses");

            migrationBuilder.DropForeignKey(
                name: "fk_person_addresses_wards_ward_id",
                schema: "onboarding",
                table: "person_addresses");

            migrationBuilder.DropIndex(
                name: "ix_person_addresses_district_id",
                schema: "onboarding",
                table: "person_addresses");

            migrationBuilder.DropIndex(
                name: "ix_person_addresses_ward_id",
                schema: "onboarding",
                table: "person_addresses");

            migrationBuilder.DropIndex(
                name: "ix_person_addresses_district_id",
                schema: "common",
                table: "person_addresses");

            migrationBuilder.DropIndex(
                name: "ix_person_addresses_ward_id",
                schema: "common",
                table: "person_addresses");

            migrationBuilder.DropIndex(
                name: "ix_institution_addresses_district_id",
                schema: "onboarding",
                table: "institution_addresses");

            migrationBuilder.DropIndex(
                name: "ix_institution_addresses_ward_id",
                schema: "onboarding",
                table: "institution_addresses");

            migrationBuilder.DropIndex(
                name: "ix_institution_addresses_district_id",
                schema: "common",
                table: "institution_addresses");

            migrationBuilder.DropIndex(
                name: "ix_institution_addresses_ward_id",
                schema: "common",
                table: "institution_addresses");

            migrationBuilder.DropColumn(
                name: "gender",
                schema: "lookup",
                table: "relation_types");

            migrationBuilder.DropColumn(
                name: "district_id",
                schema: "onboarding",
                table: "person_addresses");

            migrationBuilder.DropColumn(
                name: "district_id",
                schema: "common",
                table: "person_addresses");

            migrationBuilder.DropColumn(
                name: "district_id",
                schema: "onboarding",
                table: "institution_addresses");

            migrationBuilder.DropColumn(
                name: "district_id",
                schema: "common",
                table: "institution_addresses");

            migrationBuilder.RenameColumn(
                name: "ward_id",
                schema: "onboarding",
                table: "person_addresses",
                newName: "ward_no");

            migrationBuilder.RenameColumn(
                name: "ward_id",
                schema: "common",
                table: "person_addresses",
                newName: "ward_no");

            migrationBuilder.RenameColumn(
                name: "ward_id",
                schema: "onboarding",
                table: "institution_addresses",
                newName: "ward_no");

            migrationBuilder.RenameColumn(
                name: "ward_id",
                schema: "common",
                table: "institution_addresses",
                newName: "ward_no");
        }
    }
}
