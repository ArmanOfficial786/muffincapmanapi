using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shared.Infrastructure.Migrations;

/// <inheritdoc />
public partial class CustomerAdd : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "fk_cusotmer_user_scheme_customer_customer_id",
            schema: "open_end",
            table: "cusotmer_user");

        migrationBuilder.DropForeignKey(
            name: "fk_scheme_customers_institutions_institution_id",
            schema: "open_end",
            table: "scheme_customers");

        migrationBuilder.DropForeignKey(
            name: "fk_scheme_customers_persons_person_id",
            schema: "open_end",
            table: "scheme_customers");

        migrationBuilder.DropForeignKey(
            name: "fk_scheme_customers_user_registrations_user_registration_id",
            schema: "open_end",
            table: "scheme_customers");

        migrationBuilder.DropForeignKey(
            name: "fk_user_registrations_scheme_scheme_id",
            schema: "onboarding",
            table: "user_registrations");

        migrationBuilder.DropIndex(
            name: "ix_user_registrations_scheme_id",
            schema: "onboarding",
            table: "user_registrations");

        migrationBuilder.DropIndex(
            name: "ix_scheme_customers_institution_id",
            schema: "open_end",
            table: "scheme_customers");

        migrationBuilder.DropIndex(
            name: "ix_scheme_customers_person_id",
            schema: "open_end",
            table: "scheme_customers");

        migrationBuilder.DropColumn(
            name: "scheme_id",
            schema: "onboarding",
            table: "user_registrations");

        migrationBuilder.DropColumn(
            name: "institution_id",
            schema: "open_end",
            table: "scheme_customers");

        migrationBuilder.DropColumn(
            name: "person_id",
            schema: "open_end",
            table: "scheme_customers");

        migrationBuilder.RenameColumn(
            name: "user_registration_id",
            schema: "open_end",
            table: "scheme_customers",
            newName: "customer_id");

        migrationBuilder.RenameIndex(
            name: "ix_scheme_customers_user_registration_id",
            schema: "open_end",
            table: "scheme_customers",
            newName: "ix_scheme_customers_customer_id");

        migrationBuilder.CreateTable(
            name: "customer",
            schema: "open_end",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                person_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                institution_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                user_registration_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_customer", x => x.id);
                table.ForeignKey(
                    name: "fk_customer_institutions_institution_id",
                    column: x => x.institution_id,
                    principalSchema: "common",
                    principalTable: "institutions",
                    principalColumn: "id");
                table.ForeignKey(
                    name: "fk_customer_persons_person_id",
                    column: x => x.person_id,
                    principalSchema: "common",
                    principalTable: "persons",
                    principalColumn: "id");
                table.ForeignKey(
                    name: "fk_customer_user_registrations_user_registration_id",
                    column: x => x.user_registration_id,
                    principalSchema: "onboarding",
                    principalTable: "user_registrations",
                    principalColumn: "id");
            });

        migrationBuilder.CreateIndex(
            name: "ix_customer_institution_id",
            schema: "open_end",
            table: "customer",
            column: "institution_id");

        migrationBuilder.CreateIndex(
            name: "ix_customer_person_id",
            schema: "open_end",
            table: "customer",
            column: "person_id");

        migrationBuilder.CreateIndex(
            name: "ix_customer_user_registration_id",
            schema: "open_end",
            table: "customer",
            column: "user_registration_id");

        migrationBuilder.AddForeignKey(
            name: "fk_cusotmer_user_customer_customer_id",
            schema: "open_end",
            table: "cusotmer_user",
            column: "customer_id",
            principalSchema: "open_end",
            principalTable: "customer",
            principalColumn: "id");

        migrationBuilder.AddForeignKey(
            name: "fk_scheme_customers_customer_customer_id",
            schema: "open_end",
            table: "scheme_customers",
            column: "customer_id",
            principalSchema: "open_end",
            principalTable: "customer",
            principalColumn: "id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "fk_cusotmer_user_customer_customer_id",
            schema: "open_end",
            table: "cusotmer_user");

        migrationBuilder.DropForeignKey(
            name: "fk_scheme_customers_customer_customer_id",
            schema: "open_end",
            table: "scheme_customers");

        migrationBuilder.DropTable(
            name: "customer",
            schema: "open_end");

        migrationBuilder.RenameColumn(
            name: "customer_id",
            schema: "open_end",
            table: "scheme_customers",
            newName: "user_registration_id");

        migrationBuilder.RenameIndex(
            name: "ix_scheme_customers_customer_id",
            schema: "open_end",
            table: "scheme_customers",
            newName: "ix_scheme_customers_user_registration_id");

        migrationBuilder.AddColumn<Guid>(
            name: "scheme_id",
            schema: "onboarding",
            table: "user_registrations",
            type: "uniqueidentifier",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.AddColumn<Guid>(
            name: "institution_id",
            schema: "open_end",
            table: "scheme_customers",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "person_id",
            schema: "open_end",
            table: "scheme_customers",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "ix_user_registrations_scheme_id",
            schema: "onboarding",
            table: "user_registrations",
            column: "scheme_id");

        migrationBuilder.CreateIndex(
            name: "ix_scheme_customers_institution_id",
            schema: "open_end",
            table: "scheme_customers",
            column: "institution_id");

        migrationBuilder.CreateIndex(
            name: "ix_scheme_customers_person_id",
            schema: "open_end",
            table: "scheme_customers",
            column: "person_id");

        migrationBuilder.AddForeignKey(
            name: "fk_cusotmer_user_scheme_customer_customer_id",
            schema: "open_end",
            table: "cusotmer_user",
            column: "customer_id",
            principalSchema: "open_end",
            principalTable: "scheme_customers",
            principalColumn: "id");

        migrationBuilder.AddForeignKey(
            name: "fk_scheme_customers_institutions_institution_id",
            schema: "open_end",
            table: "scheme_customers",
            column: "institution_id",
            principalSchema: "common",
            principalTable: "institutions",
            principalColumn: "id");

        migrationBuilder.AddForeignKey(
            name: "fk_scheme_customers_persons_person_id",
            schema: "open_end",
            table: "scheme_customers",
            column: "person_id",
            principalSchema: "common",
            principalTable: "persons",
            principalColumn: "id");

        migrationBuilder.AddForeignKey(
            name: "fk_scheme_customers_user_registrations_user_registration_id",
            schema: "open_end",
            table: "scheme_customers",
            column: "user_registration_id",
            principalSchema: "onboarding",
            principalTable: "user_registrations",
            principalColumn: "id");

        migrationBuilder.AddForeignKey(
            name: "fk_user_registrations_scheme_scheme_id",
            schema: "onboarding",
            table: "user_registrations",
            column: "scheme_id",
            principalSchema: "mutual_fund",
            principalTable: "schemes",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);
    }
}
