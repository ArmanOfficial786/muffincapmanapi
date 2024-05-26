using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shared.Infrastructure.Migrations;

/// <inheritdoc />
public partial class CompanyAddToLookup : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "company_id",
            schema: "onboarding",
            table: "user_registrations",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<Guid>(
            name: "scheme_id",
            schema: "onboarding",
            table: "user_registrations",
            type: "uniqueidentifier",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.AlterColumn<string>(
            name: "scheme_name_np",
            schema: "mutual_fund",
            table: "schemes",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(max)");

        migrationBuilder.AlterColumn<string>(
            name: "scheme_name_eng",
            schema: "mutual_fund",
            table: "schemes",
            type: "nvarchar(256)",
            maxLength: 256,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(max)");

        migrationBuilder.AlterColumn<string>(
            name: "phone_number_np",
            schema: "mutual_fund",
            table: "schemes",
            type: "nvarchar(20)",
            maxLength: 20,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(max)");

        migrationBuilder.AlterColumn<string>(
            name: "phone_number_eng",
            schema: "mutual_fund",
            table: "schemes",
            type: "nvarchar(20)",
            maxLength: 20,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(max)");

        migrationBuilder.AlterColumn<string>(
            name: "image",
            schema: "mutual_fund",
            table: "schemes",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(max)");

        migrationBuilder.AlterColumn<string>(
            name: "email",
            schema: "mutual_fund",
            table: "schemes",
            type: "nvarchar(20)",
            maxLength: 20,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(max)");

        migrationBuilder.AlterColumn<string>(
            name: "address_np2",
            schema: "mutual_fund",
            table: "schemes",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(max)");

        migrationBuilder.AlterColumn<string>(
            name: "address_np1",
            schema: "mutual_fund",
            table: "schemes",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(max)");

        migrationBuilder.AlterColumn<string>(
            name: "address_eng2",
            schema: "mutual_fund",
            table: "schemes",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(max)");

        migrationBuilder.AlterColumn<string>(
            name: "address_eng1",
            schema: "mutual_fund",
            table: "schemes",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(max)");

        migrationBuilder.AddColumn<int>(
            name: "company_id",
            schema: "lookup",
            table: "relation_types",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<int>(
            name: "company_id",
            schema: "lookup",
            table: "occupation_types",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<int>(
            name: "company_id",
            schema: "lookup",
            table: "institution_designations",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<int>(
            name: "company_id",
            schema: "lookup",
            table: "document_types",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.CreateIndex(
            name: "ix_user_registrations_company_id",
            schema: "onboarding",
            table: "user_registrations",
            column: "company_id");

        migrationBuilder.CreateIndex(
            name: "ix_user_registrations_scheme_id",
            schema: "onboarding",
            table: "user_registrations",
            column: "scheme_id");

        migrationBuilder.CreateIndex(
            name: "ix_scheme_navs_nav_date",
            schema: "mutual_fund",
            table: "scheme_navs",
            column: "nav_date");

        migrationBuilder.CreateIndex(
            name: "ix_relation_types_company_id",
            schema: "lookup",
            table: "relation_types",
            column: "company_id");

        migrationBuilder.CreateIndex(
            name: "ix_occupation_types_company_id",
            schema: "lookup",
            table: "occupation_types",
            column: "company_id");

        migrationBuilder.CreateIndex(
            name: "ix_institution_designations_company_id",
            schema: "lookup",
            table: "institution_designations",
            column: "company_id");

        migrationBuilder.CreateIndex(
            name: "ix_document_types_company_id",
            schema: "lookup",
            table: "document_types",
            column: "company_id");

        migrationBuilder.AddForeignKey(
            name: "fk_document_types_company_company_id",
            schema: "lookup",
            table: "document_types",
            column: "company_id",
            principalSchema: "security",
            principalTable: "companies",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "fk_institution_designations_company_company_id",
            schema: "lookup",
            table: "institution_designations",
            column: "company_id",
            principalSchema: "security",
            principalTable: "companies",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "fk_occupation_types_company_company_id",
            schema: "lookup",
            table: "occupation_types",
            column: "company_id",
            principalSchema: "security",
            principalTable: "companies",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "fk_relation_types_company_company_id",
            schema: "lookup",
            table: "relation_types",
            column: "company_id",
            principalSchema: "security",
            principalTable: "companies",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "fk_user_registrations_company_company_id",
            schema: "onboarding",
            table: "user_registrations",
            column: "company_id",
            principalSchema: "security",
            principalTable: "companies",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade);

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

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "fk_document_types_company_company_id",
            schema: "lookup",
            table: "document_types");

        migrationBuilder.DropForeignKey(
            name: "fk_institution_designations_company_company_id",
            schema: "lookup",
            table: "institution_designations");

        migrationBuilder.DropForeignKey(
            name: "fk_occupation_types_company_company_id",
            schema: "lookup",
            table: "occupation_types");

        migrationBuilder.DropForeignKey(
            name: "fk_relation_types_company_company_id",
            schema: "lookup",
            table: "relation_types");

        migrationBuilder.DropForeignKey(
            name: "fk_user_registrations_company_company_id",
            schema: "onboarding",
            table: "user_registrations");

        migrationBuilder.DropForeignKey(
            name: "fk_user_registrations_scheme_scheme_id",
            schema: "onboarding",
            table: "user_registrations");

        migrationBuilder.DropIndex(
            name: "ix_user_registrations_company_id",
            schema: "onboarding",
            table: "user_registrations");

        migrationBuilder.DropIndex(
            name: "ix_user_registrations_scheme_id",
            schema: "onboarding",
            table: "user_registrations");

        migrationBuilder.DropIndex(
            name: "ix_scheme_navs_nav_date",
            schema: "mutual_fund",
            table: "scheme_navs");

        migrationBuilder.DropIndex(
            name: "ix_relation_types_company_id",
            schema: "lookup",
            table: "relation_types");

        migrationBuilder.DropIndex(
            name: "ix_occupation_types_company_id",
            schema: "lookup",
            table: "occupation_types");

        migrationBuilder.DropIndex(
            name: "ix_institution_designations_company_id",
            schema: "lookup",
            table: "institution_designations");

        migrationBuilder.DropIndex(
            name: "ix_document_types_company_id",
            schema: "lookup",
            table: "document_types");

        migrationBuilder.DropColumn(
            name: "company_id",
            schema: "onboarding",
            table: "user_registrations");

        migrationBuilder.DropColumn(
            name: "scheme_id",
            schema: "onboarding",
            table: "user_registrations");

        migrationBuilder.DropColumn(
            name: "company_id",
            schema: "lookup",
            table: "relation_types");

        migrationBuilder.DropColumn(
            name: "company_id",
            schema: "lookup",
            table: "occupation_types");

        migrationBuilder.DropColumn(
            name: "company_id",
            schema: "lookup",
            table: "institution_designations");

        migrationBuilder.DropColumn(
            name: "company_id",
            schema: "lookup",
            table: "document_types");

        migrationBuilder.AlterColumn<string>(
            name: "scheme_name_np",
            schema: "mutual_fund",
            table: "schemes",
            type: "nvarchar(max)",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(500)",
            oldMaxLength: 500);

        migrationBuilder.AlterColumn<string>(
            name: "scheme_name_eng",
            schema: "mutual_fund",
            table: "schemes",
            type: "nvarchar(max)",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(256)",
            oldMaxLength: 256);

        migrationBuilder.AlterColumn<string>(
            name: "phone_number_np",
            schema: "mutual_fund",
            table: "schemes",
            type: "nvarchar(max)",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(20)",
            oldMaxLength: 20);

        migrationBuilder.AlterColumn<string>(
            name: "phone_number_eng",
            schema: "mutual_fund",
            table: "schemes",
            type: "nvarchar(max)",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(20)",
            oldMaxLength: 20);

        migrationBuilder.AlterColumn<string>(
            name: "image",
            schema: "mutual_fund",
            table: "schemes",
            type: "nvarchar(max)",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(500)",
            oldMaxLength: 500);

        migrationBuilder.AlterColumn<string>(
            name: "email",
            schema: "mutual_fund",
            table: "schemes",
            type: "nvarchar(max)",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(20)",
            oldMaxLength: 20);

        migrationBuilder.AlterColumn<string>(
            name: "address_np2",
            schema: "mutual_fund",
            table: "schemes",
            type: "nvarchar(max)",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(500)",
            oldMaxLength: 500);

        migrationBuilder.AlterColumn<string>(
            name: "address_np1",
            schema: "mutual_fund",
            table: "schemes",
            type: "nvarchar(max)",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(500)",
            oldMaxLength: 500);

        migrationBuilder.AlterColumn<string>(
            name: "address_eng2",
            schema: "mutual_fund",
            table: "schemes",
            type: "nvarchar(max)",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(500)",
            oldMaxLength: 500);

        migrationBuilder.AlterColumn<string>(
            name: "address_eng1",
            schema: "mutual_fund",
            table: "schemes",
            type: "nvarchar(max)",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(500)",
            oldMaxLength: 500);
    }
}
