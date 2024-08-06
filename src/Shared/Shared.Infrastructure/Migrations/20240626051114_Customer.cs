using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shared.Infrastructure.Migrations;

/// <inheritdoc />
public partial class Customer : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        _ = migrationBuilder.DropForeignKey(
            name: "fk_cusotmer_user_asp_net_users_entry_by_id",
            schema: "open_end",
            table: "cusotmer_user");

        _ = migrationBuilder.DropForeignKey(
            name: "fk_cusotmer_user_asp_net_users_updated_by_id",
            schema: "open_end",
            table: "cusotmer_user");

        _ = migrationBuilder.DropForeignKey(
            name: "fk_cusotmer_user_scheme_customer_customer_id",
            schema: "open_end",
            table: "cusotmer_user");

        _ = migrationBuilder.DropForeignKey(
            name: "fk_scheme_customers_institutions_institution_id",
            schema: "open_end",
            table: "scheme_customers");

        _ = migrationBuilder.DropForeignKey(
            name: "fk_scheme_customers_persons_person_id",
            schema: "open_end",
            table: "scheme_customers");

        _ = migrationBuilder.DropForeignKey(
            name: "fk_scheme_customers_user_registrations_user_registration_id",
            schema: "open_end",
            table: "scheme_customers");

        _ = migrationBuilder.DropForeignKey(
            name: "fk_user_registrations_scheme_scheme_id",
            schema: "onboarding",
            table: "user_registrations");

        _ = migrationBuilder.DropIndex(
            name: "ix_user_registrations_scheme_id",
            schema: "onboarding",
            table: "user_registrations");

        _ = migrationBuilder.DropIndex(
            name: "ix_scheme_customers_institution_id",
            schema: "open_end",
            table: "scheme_customers");

        _ = migrationBuilder.DropIndex(
            name: "ix_scheme_customers_person_id",
            schema: "open_end",
            table: "scheme_customers");

        _ = migrationBuilder.DropPrimaryKey(
            name: "pk_cusotmer_user",
            schema: "open_end",
            table: "cusotmer_user");

        _ = migrationBuilder.DropColumn(
            name: "scheme_id",
            schema: "onboarding",
            table: "user_registrations");

        _ = migrationBuilder.DropColumn(
            name: "institution_id",
            schema: "open_end",
            table: "scheme_customers");

        _ = migrationBuilder.DropColumn(
            name: "person_id",
            schema: "open_end",
            table: "scheme_customers");

        _ = migrationBuilder.RenameTable(
            name: "cusotmer_user",
            schema: "open_end",
            newName: "customer_users",
            newSchema: "open_end");

        _ = migrationBuilder.RenameColumn(
            name: "user_registration_id",
            schema: "open_end",
            table: "scheme_customers",
            newName: "customer_id");

        _ = migrationBuilder.RenameIndex(
            name: "ix_scheme_customers_user_registration_id",
            schema: "open_end",
            table: "scheme_customers",
            newName: "ix_scheme_customers_customer_id");

        _ = migrationBuilder.RenameIndex(
            name: "ix_cusotmer_user_updated_by_id",
            schema: "open_end",
            table: "customer_users",
            newName: "ix_customer_users_updated_by_id");

        _ = migrationBuilder.RenameIndex(
            name: "ix_cusotmer_user_entry_by_id",
            schema: "open_end",
            table: "customer_users",
            newName: "ix_customer_users_entry_by_id");

        _ = migrationBuilder.RenameIndex(
            name: "ix_cusotmer_user_customer_id",
            schema: "open_end",
            table: "customer_users",
            newName: "ix_customer_users_customer_id");

        _ = migrationBuilder.AddColumn<int>(
            name: "company_id",
            schema: "onboarding",
            table: "user_registrations",
            type: "int",
            nullable: false,
            defaultValue: 1);

        _ = migrationBuilder.AddPrimaryKey(
            name: "pk_customer_users",
            schema: "open_end",
            table: "customer_users",
            column: "id");

        _ = migrationBuilder.CreateTable(
            name: "customers",
            schema: "open_end",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                person_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                institution_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                user_registration_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                company_id = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                _ = table.PrimaryKey("pk_customers", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_customers_company_company_id",
                    column: x => x.company_id,
                    principalSchema: "security",
                    principalTable: "companies",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                _ = table.ForeignKey(
                    name: "fk_customers_institutions_institution_id",
                    column: x => x.institution_id,
                    principalSchema: "common",
                    principalTable: "institutions",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_customers_persons_person_id",
                    column: x => x.person_id,
                    principalSchema: "common",
                    principalTable: "persons",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_customers_user_registrations_user_registration_id",
                    column: x => x.user_registration_id,
                    principalSchema: "onboarding",
                    principalTable: "user_registrations",
                    principalColumn: "id");
            });

        _ = migrationBuilder.CreateIndex(
            name: "ix_user_registrations_company_id",
            schema: "onboarding",
            table: "user_registrations",
            column: "company_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_customers_company_id",
            schema: "open_end",
            table: "customers",
            column: "company_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_customers_institution_id",
            schema: "open_end",
            table: "customers",
            column: "institution_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_customers_person_id",
            schema: "open_end",
            table: "customers",
            column: "person_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_customers_user_registration_id",
            schema: "open_end",
            table: "customers",
            column: "user_registration_id");

        _ = migrationBuilder.AddForeignKey(
            name: "fk_customer_users_asp_net_users_entry_by_id",
            schema: "open_end",
            table: "customer_users",
            column: "entry_by_id",
            principalSchema: "security",
            principalTable: "users",
            principalColumn: "id");

        _ = migrationBuilder.AddForeignKey(
            name: "fk_customer_users_asp_net_users_updated_by_id",
            schema: "open_end",
            table: "customer_users",
            column: "updated_by_id",
            principalSchema: "security",
            principalTable: "users",
            principalColumn: "id");

        _ = migrationBuilder.AddForeignKey(
            name: "fk_customer_users_customers_customer_id",
            schema: "open_end",
            table: "customer_users",
            column: "customer_id",
            principalSchema: "open_end",
            principalTable: "customers",
            principalColumn: "id");

        _ = migrationBuilder.AddForeignKey(
            name: "fk_scheme_customers_customers_customer_id",
            schema: "open_end",
            table: "scheme_customers",
            column: "customer_id",
            principalSchema: "open_end",
            principalTable: "customers",
            principalColumn: "id");

        _ = migrationBuilder.AddForeignKey(
            name: "fk_user_registrations_company_company_id",
            schema: "onboarding",
            table: "user_registrations",
            column: "company_id",
            principalSchema: "security",
            principalTable: "companies",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        _ = migrationBuilder.DropForeignKey(
            name: "fk_customer_users_asp_net_users_entry_by_id",
            schema: "open_end",
            table: "customer_users");

        _ = migrationBuilder.DropForeignKey(
            name: "fk_customer_users_asp_net_users_updated_by_id",
            schema: "open_end",
            table: "customer_users");

        _ = migrationBuilder.DropForeignKey(
            name: "fk_customer_users_customers_customer_id",
            schema: "open_end",
            table: "customer_users");

        _ = migrationBuilder.DropForeignKey(
            name: "fk_scheme_customers_customers_customer_id",
            schema: "open_end",
            table: "scheme_customers");

        _ = migrationBuilder.DropForeignKey(
            name: "fk_user_registrations_company_company_id",
            schema: "onboarding",
            table: "user_registrations");

        _ = migrationBuilder.DropTable(
            name: "customers",
            schema: "open_end");

        _ = migrationBuilder.DropIndex(
            name: "ix_user_registrations_company_id",
            schema: "onboarding",
            table: "user_registrations");

        _ = migrationBuilder.DropPrimaryKey(
            name: "pk_customer_users",
            schema: "open_end",
            table: "customer_users");

        _ = migrationBuilder.DropColumn(
            name: "company_id",
            schema: "onboarding",
            table: "user_registrations");

        _ = migrationBuilder.RenameTable(
            name: "customer_users",
            schema: "open_end",
            newName: "cusotmer_user",
            newSchema: "open_end");

        _ = migrationBuilder.RenameColumn(
            name: "customer_id",
            schema: "open_end",
            table: "scheme_customers",
            newName: "user_registration_id");

        _ = migrationBuilder.RenameIndex(
            name: "ix_scheme_customers_customer_id",
            schema: "open_end",
            table: "scheme_customers",
            newName: "ix_scheme_customers_user_registration_id");

        _ = migrationBuilder.RenameIndex(
            name: "ix_customer_users_updated_by_id",
            schema: "open_end",
            table: "cusotmer_user",
            newName: "ix_cusotmer_user_updated_by_id");

        _ = migrationBuilder.RenameIndex(
            name: "ix_customer_users_entry_by_id",
            schema: "open_end",
            table: "cusotmer_user",
            newName: "ix_cusotmer_user_entry_by_id");

        _ = migrationBuilder.RenameIndex(
            name: "ix_customer_users_customer_id",
            schema: "open_end",
            table: "cusotmer_user",
            newName: "ix_cusotmer_user_customer_id");

        _ = migrationBuilder.AddColumn<Guid>(
            name: "scheme_id",
            schema: "onboarding",
            table: "user_registrations",
            type: "uniqueidentifier",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        _ = migrationBuilder.AddColumn<Guid>(
            name: "institution_id",
            schema: "open_end",
            table: "scheme_customers",
            type: "uniqueidentifier",
            nullable: true);

        _ = migrationBuilder.AddColumn<Guid>(
            name: "person_id",
            schema: "open_end",
            table: "scheme_customers",
            type: "uniqueidentifier",
            nullable: true);

        _ = migrationBuilder.AddPrimaryKey(
            name: "pk_cusotmer_user",
            schema: "open_end",
            table: "cusotmer_user",
            column: "id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_user_registrations_scheme_id",
            schema: "onboarding",
            table: "user_registrations",
            column: "scheme_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_scheme_customers_institution_id",
            schema: "open_end",
            table: "scheme_customers",
            column: "institution_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_scheme_customers_person_id",
            schema: "open_end",
            table: "scheme_customers",
            column: "person_id");

        _ = migrationBuilder.AddForeignKey(
            name: "fk_cusotmer_user_asp_net_users_entry_by_id",
            schema: "open_end",
            table: "cusotmer_user",
            column: "entry_by_id",
            principalSchema: "security",
            principalTable: "users",
            principalColumn: "id");

        _ = migrationBuilder.AddForeignKey(
            name: "fk_cusotmer_user_asp_net_users_updated_by_id",
            schema: "open_end",
            table: "cusotmer_user",
            column: "updated_by_id",
            principalSchema: "security",
            principalTable: "users",
            principalColumn: "id");

        _ = migrationBuilder.AddForeignKey(
            name: "fk_cusotmer_user_scheme_customer_customer_id",
            schema: "open_end",
            table: "cusotmer_user",
            column: "customer_id",
            principalSchema: "open_end",
            principalTable: "scheme_customers",
            principalColumn: "id");

        _ = migrationBuilder.AddForeignKey(
            name: "fk_scheme_customers_institutions_institution_id",
            schema: "open_end",
            table: "scheme_customers",
            column: "institution_id",
            principalSchema: "common",
            principalTable: "institutions",
            principalColumn: "id");

        _ = migrationBuilder.AddForeignKey(
            name: "fk_scheme_customers_persons_person_id",
            schema: "open_end",
            table: "scheme_customers",
            column: "person_id",
            principalSchema: "common",
            principalTable: "persons",
            principalColumn: "id");

        _ = migrationBuilder.AddForeignKey(
            name: "fk_scheme_customers_user_registrations_user_registration_id",
            schema: "open_end",
            table: "scheme_customers",
            column: "user_registration_id",
            principalSchema: "onboarding",
            principalTable: "user_registrations",
            principalColumn: "id");

        _ = migrationBuilder.AddForeignKey(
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
