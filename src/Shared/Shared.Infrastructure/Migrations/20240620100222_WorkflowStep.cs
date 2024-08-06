using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shared.Infrastructure.Migrations;

/// <inheritdoc />
public partial class WorkflowStep : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        _ = migrationBuilder.AddColumn<bool>(
            name: "initial",
            schema: "workflow",
            table: "steps",
            type: "bit",
            nullable: false,
            defaultValue: false);

        _ = migrationBuilder.AddColumn<Guid>(
            name: "user_registration_id",
            schema: "open_end",
            table: "scheme_customers",
            type: "uniqueidentifier",
            nullable: true);

        _ = migrationBuilder.CreateIndex(
            name: "ix_scheme_customers_user_registration_id",
            schema: "open_end",
            table: "scheme_customers",
            column: "user_registration_id");

        _ = migrationBuilder.AddForeignKey(
            name: "fk_scheme_customers_user_registrations_user_registration_id",
            schema: "open_end",
            table: "scheme_customers",
            column: "user_registration_id",
            principalSchema: "onboarding",
            principalTable: "user_registrations",
            principalColumn: "id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        _ = migrationBuilder.DropForeignKey(
            name: "fk_scheme_customers_user_registrations_user_registration_id",
            schema: "open_end",
            table: "scheme_customers");

        _ = migrationBuilder.DropIndex(
            name: "ix_scheme_customers_user_registration_id",
            schema: "open_end",
            table: "scheme_customers");

        _ = migrationBuilder.DropColumn(
            name: "initial",
            schema: "workflow",
            table: "steps");

        _ = migrationBuilder.DropColumn(
            name: "user_registration_id",
            schema: "open_end",
            table: "scheme_customers");
    }
}
