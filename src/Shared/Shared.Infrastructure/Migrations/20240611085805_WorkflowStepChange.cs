using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shared.Infrastructure.Migrations;

/// <inheritdoc />
public partial class WorkflowStepChange : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(
            name: "initial",
            schema: "workflow",
            table: "steps",
            type: "bit",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AlterColumn<string>(
            name: "scheme_name_nep",
            schema: "mutual_fund",
            table: "schemes",
            type: "nvarchar(256)",
            maxLength: 256,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(500)",
            oldMaxLength: 500);

        migrationBuilder.AddColumn<Guid>(
            name: "user_registration_id",
            schema: "open_end",
            table: "scheme_customers",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "ix_scheme_customers_user_registration_id",
            schema: "open_end",
            table: "scheme_customers",
            column: "user_registration_id");

        migrationBuilder.AddForeignKey(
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
        migrationBuilder.DropForeignKey(
            name: "fk_scheme_customers_user_registrations_user_registration_id",
            schema: "open_end",
            table: "scheme_customers");

        migrationBuilder.DropIndex(
            name: "ix_scheme_customers_user_registration_id",
            schema: "open_end",
            table: "scheme_customers");

        migrationBuilder.DropColumn(
            name: "initial",
            schema: "workflow",
            table: "steps");

        migrationBuilder.DropColumn(
            name: "user_registration_id",
            schema: "open_end",
            table: "scheme_customers");

        migrationBuilder.AlterColumn<string>(
            name: "scheme_name_nep",
            schema: "mutual_fund",
            table: "schemes",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(256)",
            oldMaxLength: 256);
    }
}
