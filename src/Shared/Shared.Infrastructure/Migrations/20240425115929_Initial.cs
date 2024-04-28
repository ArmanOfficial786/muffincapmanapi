using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shared.Infrastructure.Migrations;

/// <inheritdoc />
public partial class Initial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "security");

        migrationBuilder.EnsureSchema(
            name: "common");

        migrationBuilder.EnsureSchema(
            name: "lookup");

        migrationBuilder.EnsureSchema(
            name: "onboarding");

        migrationBuilder.CreateTable(
            name: "applications",
            schema: "security",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                desc = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_applications", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "banks",
            schema: "common",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                bank_name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                nchl_code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                swiftcode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                from_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                to_date = table.Column<DateOnly>(type: "date", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_banks", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "companies",
            schema: "security",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                eng_name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                nep_name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                eng_address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                nep_address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                phone1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                phone2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                pan = table.Column<string>(type: "nvarchar(max)", nullable: false),
                reg_no = table.Column<string>(type: "nvarchar(max)", nullable: false),
                url = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_companies", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "countries",
            schema: "common",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                cd2 = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                cd3 = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                dial_code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                country_name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_countries", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "document_types",
            schema: "lookup",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                name_eng = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                name_alt = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                status = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_document_types", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "institution_designations",
            schema: "lookup",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                name_eng = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                name_alt = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                status = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_institution_designations", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "institutions",
            schema: "common",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                name = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                boid = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                tel_no = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                pan = table.Column<string>(type: "nvarchar(450)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_institutions", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "institutions",
            schema: "onboarding",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                name = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                boid = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                tel_no = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                pan = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_institutions", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "occupation_types",
            schema: "lookup",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                name_eng = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                name_alt = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                status = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_occupation_types", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "persons",
            schema: "common",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                first_name = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                middle_name = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                last_name = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                gender = table.Column<int>(type: "int", nullable: false),
                dob = table.Column<DateOnly>(type: "date", nullable: true),
                photo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                boid = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_persons", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "persons",
            schema: "onboarding",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                first_name = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                middle_name = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                last_name = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                gender = table.Column<int>(type: "int", nullable: false),
                dob = table.Column<DateOnly>(type: "date", nullable: true),
                photo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                boid = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_persons", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "relation_types",
            schema: "lookup",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                name_eng = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                name_alt = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                status = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_relation_types", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "users",
            schema: "security",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                user_id = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                first_name = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                middle_name = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                last_name = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                contact = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                password_reset_token = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                password_reset_token_expiry = table.Column<DateTime>(type: "datetime2", nullable: true),
                entry_by_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                entry_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                session_id = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                company_id = table.Column<int>(type: "int", nullable: false),
                is_admin = table.Column<bool>(type: "bit", nullable: false),
                user_name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                normalized_user_name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                normalized_email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                email_confirmed = table.Column<bool>(type: "bit", nullable: false),
                password_hash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                security_stamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                concurrency_stamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                phone_number = table.Column<string>(type: "nvarchar(max)", nullable: true),
                phone_number_confirmed = table.Column<bool>(type: "bit", nullable: false),
                two_factor_enabled = table.Column<bool>(type: "bit", nullable: false),
                lockout_end = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                lockout_enabled = table.Column<bool>(type: "bit", nullable: false),
                access_failed_count = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_users", x => x.id);
                table.ForeignKey(
                    name: "fk_users_companies_company_id",
                    column: x => x.company_id,
                    principalSchema: "security",
                    principalTable: "companies",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_users_users_entry_by_id",
                    column: x => x.entry_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "provinces",
            schema: "common",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                country_id = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_provinces", x => x.id);
                table.ForeignKey(
                    name: "fk_provinces_countries_country_id",
                    column: x => x.country_id,
                    principalSchema: "common",
                    principalTable: "countries",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "institution_contacts",
            schema: "common",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                institution_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                from_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                to_date = table.Column<DateOnly>(type: "date", nullable: true),
                seq_no = table.Column<int>(type: "int", nullable: false),
                contact_type = table.Column<int>(type: "int", nullable: false),
                contact_value = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                country_id = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_institution_contacts", x => x.id);
                table.ForeignKey(
                    name: "fk_institution_contacts_countries_country_id",
                    column: x => x.country_id,
                    principalSchema: "common",
                    principalTable: "countries",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_institution_contacts_institutions_institution_id",
                    column: x => x.institution_id,
                    principalSchema: "common",
                    principalTable: "institutions",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "institution_documents",
            schema: "common",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                institution_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                from_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                to_date = table.Column<DateOnly>(type: "date", nullable: true),
                seq_no = table.Column<int>(type: "int", nullable: false),
                document_no = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                issued_by = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                issue_date = table.Column<DateOnly>(type: "date", nullable: true),
                file = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                document_type_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_institution_documents", x => x.id);
                table.ForeignKey(
                    name: "fk_institution_documents_document_types_document_type_id",
                    column: x => x.document_type_id,
                    principalSchema: "lookup",
                    principalTable: "document_types",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_institution_documents_institutions_institution_id",
                    column: x => x.institution_id,
                    principalSchema: "common",
                    principalTable: "institutions",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "institution_contacts",
            schema: "onboarding",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                institution_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                from_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                to_date = table.Column<DateOnly>(type: "date", nullable: true),
                seq_no = table.Column<int>(type: "int", nullable: false),
                contact_type = table.Column<int>(type: "int", nullable: false),
                contact_value = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                country_id = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_institution_contacts", x => x.id);
                table.ForeignKey(
                    name: "fk_institution_contacts_countries_country_id",
                    column: x => x.country_id,
                    principalSchema: "common",
                    principalTable: "countries",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_institution_contacts_institutions_institution_id",
                    column: x => x.institution_id,
                    principalSchema: "onboarding",
                    principalTable: "institutions",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "institution_documents",
            schema: "onboarding",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                institution_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                from_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                to_date = table.Column<DateOnly>(type: "date", nullable: true),
                seq_no = table.Column<int>(type: "int", nullable: false),
                document_no = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                issued_by = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                issue_date = table.Column<DateOnly>(type: "date", nullable: true),
                file = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                document_type_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_institution_documents", x => x.id);
                table.ForeignKey(
                    name: "fk_institution_documents_document_types_document_type_id",
                    column: x => x.document_type_id,
                    principalSchema: "lookup",
                    principalTable: "document_types",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_institution_documents_institutions_institution_id",
                    column: x => x.institution_id,
                    principalSchema: "onboarding",
                    principalTable: "institutions",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "institution_contact_persons",
            schema: "common",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                person_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                institution_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                from_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                to_date = table.Column<DateOnly>(type: "date", nullable: true),
                seq_no = table.Column<int>(type: "int", nullable: false),
                institution_designation_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_institution_contact_persons", x => x.id);
                table.ForeignKey(
                    name: "fk_institution_contact_persons_institution_designations_institution_designation_id",
                    column: x => x.institution_designation_id,
                    principalSchema: "lookup",
                    principalTable: "institution_designations",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_institution_contact_persons_institutions_institution_id",
                    column: x => x.institution_id,
                    principalSchema: "common",
                    principalTable: "institutions",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_institution_contact_persons_person_person_id",
                    column: x => x.person_id,
                    principalSchema: "common",
                    principalTable: "persons",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "institution_contact_persons",
            schema: "onboarding",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                person_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                institution_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                from_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                to_date = table.Column<DateOnly>(type: "date", nullable: true),
                seq_no = table.Column<int>(type: "int", nullable: false),
                institution_designation_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_institution_contact_persons", x => x.id);
                table.ForeignKey(
                    name: "fk_institution_contact_persons_institution_designations_institution_designation_id",
                    column: x => x.institution_designation_id,
                    principalSchema: "lookup",
                    principalTable: "institution_designations",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_institution_contact_persons_institutions_institution_id",
                    column: x => x.institution_id,
                    principalSchema: "onboarding",
                    principalTable: "institutions",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_institution_contact_persons_persons_person_id",
                    column: x => x.person_id,
                    principalSchema: "common",
                    principalTable: "persons",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "person_bank_accounts",
            schema: "common",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                from_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                to_date = table.Column<DateOnly>(type: "date", nullable: true),
                person_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                bank_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                account_number = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_person_bank_accounts", x => x.id);
                table.ForeignKey(
                    name: "fk_person_bank_accounts_banks_bank_id",
                    column: x => x.bank_id,
                    principalSchema: "common",
                    principalTable: "banks",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_person_bank_accounts_person_person_id",
                    column: x => x.person_id,
                    principalSchema: "common",
                    principalTable: "persons",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "person_contacts",
            schema: "common",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                person_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                from_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                to_date = table.Column<DateOnly>(type: "date", nullable: true),
                seq_no = table.Column<int>(type: "int", nullable: false),
                contact_type = table.Column<int>(type: "int", nullable: false),
                contact_value = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                country_id = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_person_contacts", x => x.id);
                table.ForeignKey(
                    name: "fk_person_contacts_countries_country_id",
                    column: x => x.country_id,
                    principalSchema: "common",
                    principalTable: "countries",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_person_contacts_persons_person_id",
                    column: x => x.person_id,
                    principalSchema: "common",
                    principalTable: "persons",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "person_documents",
            schema: "common",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                person_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                from_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                to_date = table.Column<DateOnly>(type: "date", nullable: true),
                document_no = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                issued_by = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                issue_date = table.Column<DateOnly>(type: "date", nullable: true),
                file = table.Column<string>(type: "nvarchar(max)", nullable: true),
                document_type_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_person_documents", x => x.id);
                table.ForeignKey(
                    name: "fk_person_documents_document_types_document_type_id",
                    column: x => x.document_type_id,
                    principalSchema: "lookup",
                    principalTable: "document_types",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_person_documents_persons_person_id",
                    column: x => x.person_id,
                    principalSchema: "common",
                    principalTable: "persons",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "person_occupations",
            schema: "common",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                person_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                from_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                to_date = table.Column<DateOnly>(type: "date", nullable: true),
                seq_no = table.Column<int>(type: "int", nullable: false),
                annual_income = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                occupation_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_person_occupations", x => x.id);
                table.ForeignKey(
                    name: "fk_person_occupations_occupation_types_occupation_id",
                    column: x => x.occupation_id,
                    principalSchema: "lookup",
                    principalTable: "occupation_types",
                    principalColumn: "id");
                table.ForeignKey(
                    name: "fk_person_occupations_persons_person_id",
                    column: x => x.person_id,
                    principalSchema: "common",
                    principalTable: "persons",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "person_contacts",
            schema: "onboarding",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                person_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                from_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                to_date = table.Column<DateOnly>(type: "date", nullable: true),
                seq_no = table.Column<int>(type: "int", nullable: false),
                contact_type = table.Column<int>(type: "int", nullable: false),
                contact_value = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                country_id = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_person_contacts", x => x.id);
                table.ForeignKey(
                    name: "fk_person_contacts_countries_country_id",
                    column: x => x.country_id,
                    principalSchema: "common",
                    principalTable: "countries",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_person_contacts_persons_person_id",
                    column: x => x.person_id,
                    principalSchema: "onboarding",
                    principalTable: "persons",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "person_documents",
            schema: "onboarding",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                person_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                from_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                to_date = table.Column<DateOnly>(type: "date", nullable: true),
                document_no = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                issued_by = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                issue_date = table.Column<DateOnly>(type: "date", nullable: true),
                file = table.Column<string>(type: "nvarchar(max)", nullable: true),
                document_type_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_person_documents", x => x.id);
                table.ForeignKey(
                    name: "fk_person_documents_document_types_document_type_id",
                    column: x => x.document_type_id,
                    principalSchema: "lookup",
                    principalTable: "document_types",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_person_documents_persons_person_id",
                    column: x => x.person_id,
                    principalSchema: "onboarding",
                    principalTable: "persons",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "person_occupations",
            schema: "onboarding",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                person_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                from_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                to_date = table.Column<DateOnly>(type: "date", nullable: true),
                seq_no = table.Column<int>(type: "int", nullable: false),
                annual_income = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                occupation_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_person_occupations", x => x.id);
                table.ForeignKey(
                    name: "fk_person_occupations_occupation_types_occupation_id",
                    column: x => x.occupation_id,
                    principalSchema: "lookup",
                    principalTable: "occupation_types",
                    principalColumn: "id");
                table.ForeignKey(
                    name: "fk_person_occupations_persons_person_id",
                    column: x => x.person_id,
                    principalSchema: "onboarding",
                    principalTable: "persons",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "person_relatives",
            schema: "common",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                relative_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                person_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                nominee = table.Column<bool>(type: "bit", nullable: true),
                relation_type_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_person_relatives", x => x.id);
                table.ForeignKey(
                    name: "fk_person_relatives_persons_person_id",
                    column: x => x.person_id,
                    principalSchema: "common",
                    principalTable: "persons",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_person_relatives_persons_relative_id",
                    column: x => x.relative_id,
                    principalSchema: "common",
                    principalTable: "persons",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_person_relatives_relation_types_relation_type_id",
                    column: x => x.relation_type_id,
                    principalSchema: "lookup",
                    principalTable: "relation_types",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "person_relatives",
            schema: "onboarding",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                relative_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                person_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                nominee = table.Column<bool>(type: "bit", nullable: true),
                relation_type_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_person_relatives", x => x.id);
                table.ForeignKey(
                    name: "fk_person_relatives_persons_person_id",
                    column: x => x.person_id,
                    principalSchema: "onboarding",
                    principalTable: "persons",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_person_relatives_persons_relative_id",
                    column: x => x.relative_id,
                    principalSchema: "onboarding",
                    principalTable: "persons",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_person_relatives_relation_types_relation_type_id",
                    column: x => x.relation_type_id,
                    principalSchema: "lookup",
                    principalTable: "relation_types",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "login_logs",
            schema: "security",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ip_address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                mac_address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                client_agent = table.Column<string>(type: "nvarchar(max)", nullable: false),
                os = table.Column<string>(type: "nvarchar(max)", nullable: true),
                login_date = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_login_logs", x => x.id);
                table.ForeignKey(
                    name: "fk_login_logs_users_user_id",
                    column: x => x.user_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "roles",
            schema: "security",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                desc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                entry_by_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                entry_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                from_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                to_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                normalized_name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                concurrency_stamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_roles", x => x.id);
                table.ForeignKey(
                    name: "fk_roles_asp_net_users_entry_by_id",
                    column: x => x.entry_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
            });

        migrationBuilder.CreateTable(
            name: "user_claims",
            schema: "security",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                claim_type = table.Column<string>(type: "nvarchar(max)", nullable: true),
                claim_value = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_user_claims", x => x.id);
                table.ForeignKey(
                    name: "fk_user_claims_users_user_id",
                    column: x => x.user_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "user_logins",
            schema: "security",
            columns: table => new
            {
                login_provider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                provider_key = table.Column<string>(type: "nvarchar(450)", nullable: false),
                provider_display_name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_user_logins", x => new { x.login_provider, x.provider_key });
                table.ForeignKey(
                    name: "fk_user_logins_users_user_id",
                    column: x => x.user_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "user_registrations",
            schema: "onboarding",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                submission_no = table.Column<long>(type: "bigint", nullable: false),
                boid = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                otp_type = table.Column<int>(type: "int", nullable: false),
                otp_contact = table.Column<string>(type: "nvarchar(320)", maxLength: 320, nullable: true),
                referrer_type_id = table.Column<int>(type: "int", nullable: true),
                status = table.Column<int>(type: "int", nullable: false),
                institution_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                person_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                from_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                to_date = table.Column<DateOnly>(type: "date", nullable: true),
                entry_by_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                updated_by_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                entry_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                updated_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                verification_status = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_user_registrations", x => x.id);
                table.ForeignKey(
                    name: "fk_user_registrations_dirty_institutions_institution_id",
                    column: x => x.institution_id,
                    principalSchema: "onboarding",
                    principalTable: "institutions",
                    principalColumn: "id");
                table.ForeignKey(
                    name: "fk_user_registrations_dirty_persons_person_id",
                    column: x => x.person_id,
                    principalSchema: "onboarding",
                    principalTable: "persons",
                    principalColumn: "id");
                table.ForeignKey(
                    name: "fk_user_registrations_users_entry_by_id",
                    column: x => x.entry_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
                table.ForeignKey(
                    name: "fk_user_registrations_users_updated_by_id",
                    column: x => x.updated_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
            });

        migrationBuilder.CreateTable(
            name: "user_statuses",
            schema: "security",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                from_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                to_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                remarks = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_user_statuses", x => x.id);
                table.ForeignKey(
                    name: "fk_user_statuses_users_user_id",
                    column: x => x.user_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "user_tokens",
            schema: "security",
            columns: table => new
            {
                user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                login_provider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                value = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_user_tokens", x => new { x.user_id, x.login_provider, x.name });
                table.ForeignKey(
                    name: "fk_user_tokens_users_user_id",
                    column: x => x.user_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "municipalities",
            schema: "common",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                province_id = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_municipalities", x => x.id);
                table.ForeignKey(
                    name: "fk_municipalities_provinces_province_id",
                    column: x => x.province_id,
                    principalSchema: "common",
                    principalTable: "provinces",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "company_roles",
            schema: "security",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                role_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                company_id = table.Column<int>(type: "int", nullable: true),
                from_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                to_date = table.Column<DateOnly>(type: "date", nullable: true),
                entry_by_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                updated_by_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                entry_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                updated_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                verification_status = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_company_roles", x => x.id);
                table.ForeignKey(
                    name: "fk_company_roles_asp_net_roles_role_id",
                    column: x => x.role_id,
                    principalSchema: "security",
                    principalTable: "roles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_company_roles_asp_net_users_entry_by_id",
                    column: x => x.entry_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
                table.ForeignKey(
                    name: "fk_company_roles_asp_net_users_updated_by_id",
                    column: x => x.updated_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
                table.ForeignKey(
                    name: "fk_company_roles_company_company_id",
                    column: x => x.company_id,
                    principalSchema: "security",
                    principalTable: "companies",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "role_claims",
            schema: "security",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                role_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                claim_type = table.Column<string>(type: "nvarchar(max)", nullable: true),
                claim_value = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_role_claims", x => x.id);
                table.ForeignKey(
                    name: "fk_role_claims_roles_role_id",
                    column: x => x.role_id,
                    principalSchema: "security",
                    principalTable: "roles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "user_roles",
            schema: "security",
            columns: table => new
            {
                user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                role_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_user_roles", x => new { x.user_id, x.role_id });
                table.ForeignKey(
                    name: "fk_user_roles_roles_role_id",
                    column: x => x.role_id,
                    principalSchema: "security",
                    principalTable: "roles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_user_roles_users_user_id",
                    column: x => x.user_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "institution_addresses",
            schema: "common",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                institution_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                from_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                to_date = table.Column<DateOnly>(type: "date", nullable: true),
                address_type = table.Column<int>(type: "int", nullable: false),
                country_id = table.Column<int>(type: "int", nullable: false),
                province_id = table.Column<int>(type: "int", nullable: true),
                state_name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                city = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                municipality_id = table.Column<int>(type: "int", nullable: true),
                ward_no = table.Column<int>(type: "int", nullable: true),
                address_line1 = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                address_line2 = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_institution_addresses", x => x.id);
                table.ForeignKey(
                    name: "fk_institution_addresses_countries_country_id",
                    column: x => x.country_id,
                    principalSchema: "common",
                    principalTable: "countries",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_institution_addresses_institutions_institution_id",
                    column: x => x.institution_id,
                    principalSchema: "common",
                    principalTable: "institutions",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_institution_addresses_municipalities_municipality_id",
                    column: x => x.municipality_id,
                    principalSchema: "common",
                    principalTable: "municipalities",
                    principalColumn: "id");
                table.ForeignKey(
                    name: "fk_institution_addresses_provinces_province_id",
                    column: x => x.province_id,
                    principalSchema: "common",
                    principalTable: "provinces",
                    principalColumn: "id");
            });

        migrationBuilder.CreateTable(
            name: "institution_addresses",
            schema: "onboarding",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                institution_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                from_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                to_date = table.Column<DateOnly>(type: "date", nullable: true),
                address_type = table.Column<int>(type: "int", nullable: false),
                country_id = table.Column<int>(type: "int", nullable: false),
                province_id = table.Column<int>(type: "int", nullable: true),
                state_name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                city = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                municipality_id = table.Column<int>(type: "int", nullable: true),
                ward_no = table.Column<int>(type: "int", nullable: true),
                address_line1 = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                address_line2 = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_institution_addresses", x => x.id);
                table.ForeignKey(
                    name: "fk_institution_addresses_countries_country_id",
                    column: x => x.country_id,
                    principalSchema: "common",
                    principalTable: "countries",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_institution_addresses_institutions_institution_id",
                    column: x => x.institution_id,
                    principalSchema: "onboarding",
                    principalTable: "institutions",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_institution_addresses_municipalities_municipality_id",
                    column: x => x.municipality_id,
                    principalSchema: "common",
                    principalTable: "municipalities",
                    principalColumn: "id");
                table.ForeignKey(
                    name: "fk_institution_addresses_provinces_province_id",
                    column: x => x.province_id,
                    principalSchema: "common",
                    principalTable: "provinces",
                    principalColumn: "id");
            });

        migrationBuilder.CreateTable(
            name: "person_addresses",
            schema: "common",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                person_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                from_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                to_date = table.Column<DateOnly>(type: "date", nullable: true),
                address_type = table.Column<int>(type: "int", nullable: false),
                country_id = table.Column<int>(type: "int", nullable: false),
                province_id = table.Column<int>(type: "int", nullable: true),
                state_name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                city = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                municipality_id = table.Column<int>(type: "int", nullable: true),
                ward_no = table.Column<int>(type: "int", nullable: true),
                address_line1 = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                address_line2 = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_person_addresses", x => x.id);
                table.ForeignKey(
                    name: "fk_person_addresses_countries_country_id",
                    column: x => x.country_id,
                    principalSchema: "common",
                    principalTable: "countries",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_person_addresses_municipalities_municipality_id",
                    column: x => x.municipality_id,
                    principalSchema: "common",
                    principalTable: "municipalities",
                    principalColumn: "id");
                table.ForeignKey(
                    name: "fk_person_addresses_persons_person_id",
                    column: x => x.person_id,
                    principalSchema: "common",
                    principalTable: "persons",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_person_addresses_provinces_province_id",
                    column: x => x.province_id,
                    principalSchema: "common",
                    principalTable: "provinces",
                    principalColumn: "id");
            });

        migrationBuilder.CreateTable(
            name: "person_addresses",
            schema: "onboarding",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                person_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                from_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                to_date = table.Column<DateOnly>(type: "date", nullable: true),
                address_type = table.Column<int>(type: "int", nullable: false),
                country_id = table.Column<int>(type: "int", nullable: false),
                province_id = table.Column<int>(type: "int", nullable: true),
                state_name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                city = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                municipality_id = table.Column<int>(type: "int", nullable: true),
                ward_no = table.Column<int>(type: "int", nullable: true),
                address_line1 = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                address_line2 = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_person_addresses", x => x.id);
                table.ForeignKey(
                    name: "fk_person_addresses_countries_country_id",
                    column: x => x.country_id,
                    principalSchema: "common",
                    principalTable: "countries",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_person_addresses_municipalities_municipality_id",
                    column: x => x.municipality_id,
                    principalSchema: "common",
                    principalTable: "municipalities",
                    principalColumn: "id");
                table.ForeignKey(
                    name: "fk_person_addresses_persons_person_id",
                    column: x => x.person_id,
                    principalSchema: "onboarding",
                    principalTable: "persons",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_person_addresses_provinces_province_id",
                    column: x => x.province_id,
                    principalSchema: "common",
                    principalTable: "provinces",
                    principalColumn: "id");
            });

        migrationBuilder.CreateTable(
            name: "agents",
            schema: "security",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                eng_name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                nep_name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                eng_address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                nep_address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                pan = table.Column<string>(type: "nvarchar(max)", nullable: false),
                reg_no = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                is_parent = table.Column<bool>(type: "bit", nullable: false),
                role_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                company_id = table.Column<int>(type: "int", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_agents", x => x.id);
                table.ForeignKey(
                    name: "fk_agents_company_company_id",
                    column: x => x.company_id,
                    principalSchema: "security",
                    principalTable: "companies",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_agents_company_role_role_id",
                    column: x => x.role_id,
                    principalSchema: "security",
                    principalTable: "company_roles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "agent_roles",
            schema: "security",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                role_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                agent_id = table.Column<int>(type: "int", nullable: true),
                from_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                to_date = table.Column<DateOnly>(type: "date", nullable: true),
                entry_by_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                updated_by_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                entry_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                updated_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                verification_status = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_agent_roles", x => x.id);
                table.ForeignKey(
                    name: "fk_agent_roles_agents_agent_id",
                    column: x => x.agent_id,
                    principalSchema: "security",
                    principalTable: "agents",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_agent_roles_asp_net_roles_role_id",
                    column: x => x.role_id,
                    principalSchema: "security",
                    principalTable: "roles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_agent_roles_asp_net_users_entry_by_id",
                    column: x => x.entry_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
                table.ForeignKey(
                    name: "fk_agent_roles_asp_net_users_updated_by_id",
                    column: x => x.updated_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
            });

        migrationBuilder.CreateTable(
            name: "branches",
            schema: "security",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                eng_name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                nep_name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                eng_address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                nep_address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                agent_id = table.Column<int>(type: "int", nullable: false),
                is_parent = table.Column<bool>(type: "bit", nullable: false),
                role_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_branches", x => x.id);
                table.ForeignKey(
                    name: "fk_branches_agent_roles_role_id",
                    column: x => x.role_id,
                    principalSchema: "security",
                    principalTable: "agent_roles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_branches_agents_agent_id",
                    column: x => x.agent_id,
                    principalSchema: "security",
                    principalTable: "agents",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "branch_roles",
            schema: "security",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                role_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                branch_id = table.Column<int>(type: "int", nullable: true),
                from_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                to_date = table.Column<DateOnly>(type: "date", nullable: true),
                entry_by_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                updated_by_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                entry_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                updated_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                verification_status = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_branch_roles", x => x.id);
                table.ForeignKey(
                    name: "fk_branch_roles_asp_net_roles_role_id",
                    column: x => x.role_id,
                    principalSchema: "security",
                    principalTable: "roles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_branch_roles_asp_net_users_entry_by_id",
                    column: x => x.entry_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
                table.ForeignKey(
                    name: "fk_branch_roles_asp_net_users_updated_by_id",
                    column: x => x.updated_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
                table.ForeignKey(
                    name: "fk_branch_roles_branches_branch_id",
                    column: x => x.branch_id,
                    principalSchema: "security",
                    principalTable: "branches",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "branch_users",
            schema: "security",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                branch_id = table.Column<int>(type: "int", nullable: false),
                from_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                to_date = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_branch_users", x => x.id);
                table.ForeignKey(
                    name: "fk_branch_users_asp_net_users_user_id",
                    column: x => x.user_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_branch_users_branches_branch_id",
                    column: x => x.branch_id,
                    principalSchema: "security",
                    principalTable: "branches",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "menus",
            schema: "security",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                menu_text = table.Column<string>(type: "nvarchar(max)", nullable: false),
                tool_tip = table.Column<string>(type: "nvarchar(max)", nullable: false),
                order_no = table.Column<int>(type: "int", nullable: false),
                url = table.Column<string>(type: "nvarchar(max)", nullable: true),
                parent_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                icon = table.Column<string>(type: "nvarchar(max)", nullable: true),
                color = table.Column<string>(type: "nvarchar(max)", nullable: true),
                active = table.Column<bool>(type: "bit", nullable: false),
                menu_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_menus", x => x.id);
                table.ForeignKey(
                    name: "fk_menus_menus_parent_id",
                    column: x => x.parent_id,
                    principalSchema: "security",
                    principalTable: "menus",
                    principalColumn: "id");
            });

        migrationBuilder.CreateTable(
            name: "modules",
            schema: "security",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                application_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                from_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                to_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                menu_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                module_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_modules", x => x.id);
                table.ForeignKey(
                    name: "fk_modules_applications_application_id",
                    column: x => x.application_id,
                    principalSchema: "security",
                    principalTable: "applications",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_modules_menu_menu_id",
                    column: x => x.menu_id,
                    principalSchema: "security",
                    principalTable: "menus",
                    principalColumn: "id");
                table.ForeignKey(
                    name: "fk_modules_menus_module_id",
                    column: x => x.module_id,
                    principalSchema: "security",
                    principalTable: "menus",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "module_permissions",
            schema: "security",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                permission = table.Column<int>(type: "int", nullable: false),
                module_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_module_permissions", x => new { x.id, x.permission });
                table.ForeignKey(
                    name: "fk_module_permissions_modules_module_id",
                    column: x => x.module_id,
                    principalSchema: "security",
                    principalTable: "modules",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "role_module_permissions",
            schema: "security",
            columns: table => new
            {
                role_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                module_permission_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                module_permission_permission = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_role_module_permissions", x => new { x.role_id, x.module_permission_id });
                table.ForeignKey(
                    name: "fk_role_module_permissions_module_permissions_module_permission_id_module_permission_permission",
                    columns: x => new { x.module_permission_id, x.module_permission_permission },
                    principalSchema: "security",
                    principalTable: "module_permissions",
                    principalColumns: new[] { "id", "permission" },
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_role_module_permissions_roles_role_id",
                    column: x => x.role_id,
                    principalSchema: "security",
                    principalTable: "roles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "user_module_permissions",
            schema: "security",
            columns: table => new
            {
                user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                module_permission_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                module_permission_permission = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_user_module_permissions", x => new { x.user_id, x.module_permission_id });
                table.ForeignKey(
                    name: "fk_user_module_permissions_module_permissions_module_permission_id_module_permission_permission",
                    columns: x => new { x.module_permission_id, x.module_permission_permission },
                    principalSchema: "security",
                    principalTable: "module_permissions",
                    principalColumns: new[] { "id", "permission" },
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_user_module_permissions_users_user_id",
                    column: x => x.user_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "ix_agent_roles_agent_id",
            schema: "security",
            table: "agent_roles",
            column: "agent_id");

        migrationBuilder.CreateIndex(
            name: "ix_agent_roles_entry_by_id",
            schema: "security",
            table: "agent_roles",
            column: "entry_by_id");

        migrationBuilder.CreateIndex(
            name: "ix_agent_roles_role_id",
            schema: "security",
            table: "agent_roles",
            column: "role_id");

        migrationBuilder.CreateIndex(
            name: "ix_agent_roles_updated_by_id",
            schema: "security",
            table: "agent_roles",
            column: "updated_by_id");

        migrationBuilder.CreateIndex(
            name: "ix_agents_company_id",
            schema: "security",
            table: "agents",
            column: "company_id");

        migrationBuilder.CreateIndex(
            name: "ix_agents_role_id",
            schema: "security",
            table: "agents",
            column: "role_id");

        migrationBuilder.CreateIndex(
            name: "ix_applications_name",
            schema: "security",
            table: "applications",
            column: "name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_branch_roles_branch_id",
            schema: "security",
            table: "branch_roles",
            column: "branch_id");

        migrationBuilder.CreateIndex(
            name: "ix_branch_roles_entry_by_id",
            schema: "security",
            table: "branch_roles",
            column: "entry_by_id");

        migrationBuilder.CreateIndex(
            name: "ix_branch_roles_role_id",
            schema: "security",
            table: "branch_roles",
            column: "role_id");

        migrationBuilder.CreateIndex(
            name: "ix_branch_roles_updated_by_id",
            schema: "security",
            table: "branch_roles",
            column: "updated_by_id");

        migrationBuilder.CreateIndex(
            name: "ix_branch_users_branch_id",
            schema: "security",
            table: "branch_users",
            column: "branch_id");

        migrationBuilder.CreateIndex(
            name: "ix_branch_users_user_id",
            schema: "security",
            table: "branch_users",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "ix_branches_agent_id",
            schema: "security",
            table: "branches",
            column: "agent_id");

        migrationBuilder.CreateIndex(
            name: "ix_branches_role_id",
            schema: "security",
            table: "branches",
            column: "role_id");

        migrationBuilder.CreateIndex(
            name: "ix_company_roles_company_id",
            schema: "security",
            table: "company_roles",
            column: "company_id");

        migrationBuilder.CreateIndex(
            name: "ix_company_roles_entry_by_id",
            schema: "security",
            table: "company_roles",
            column: "entry_by_id");

        migrationBuilder.CreateIndex(
            name: "ix_company_roles_role_id",
            schema: "security",
            table: "company_roles",
            column: "role_id");

        migrationBuilder.CreateIndex(
            name: "ix_company_roles_updated_by_id",
            schema: "security",
            table: "company_roles",
            column: "updated_by_id");

        migrationBuilder.CreateIndex(
            name: "ix_institution_addresses_country_id",
            schema: "common",
            table: "institution_addresses",
            column: "country_id");

        migrationBuilder.CreateIndex(
            name: "ix_institution_addresses_institution_id",
            schema: "common",
            table: "institution_addresses",
            column: "institution_id");

        migrationBuilder.CreateIndex(
            name: "ix_institution_addresses_municipality_id",
            schema: "common",
            table: "institution_addresses",
            column: "municipality_id");

        migrationBuilder.CreateIndex(
            name: "ix_institution_addresses_province_id",
            schema: "common",
            table: "institution_addresses",
            column: "province_id");

        migrationBuilder.CreateIndex(
            name: "ix_institution_addresses_country_id",
            schema: "onboarding",
            table: "institution_addresses",
            column: "country_id");

        migrationBuilder.CreateIndex(
            name: "ix_institution_addresses_institution_id",
            schema: "onboarding",
            table: "institution_addresses",
            column: "institution_id");

        migrationBuilder.CreateIndex(
            name: "ix_institution_addresses_municipality_id",
            schema: "onboarding",
            table: "institution_addresses",
            column: "municipality_id");

        migrationBuilder.CreateIndex(
            name: "ix_institution_addresses_province_id",
            schema: "onboarding",
            table: "institution_addresses",
            column: "province_id");

        migrationBuilder.CreateIndex(
            name: "ix_institution_contact_persons_institution_designation_id",
            schema: "common",
            table: "institution_contact_persons",
            column: "institution_designation_id");

        migrationBuilder.CreateIndex(
            name: "ix_institution_contact_persons_institution_id",
            schema: "common",
            table: "institution_contact_persons",
            column: "institution_id");

        migrationBuilder.CreateIndex(
            name: "ix_institution_contact_persons_person_id",
            schema: "common",
            table: "institution_contact_persons",
            column: "person_id");

        migrationBuilder.CreateIndex(
            name: "ix_institution_contact_persons_institution_designation_id",
            schema: "onboarding",
            table: "institution_contact_persons",
            column: "institution_designation_id");

        migrationBuilder.CreateIndex(
            name: "ix_institution_contact_persons_institution_id",
            schema: "onboarding",
            table: "institution_contact_persons",
            column: "institution_id");

        migrationBuilder.CreateIndex(
            name: "ix_institution_contact_persons_person_id",
            schema: "onboarding",
            table: "institution_contact_persons",
            column: "person_id");

        migrationBuilder.CreateIndex(
            name: "ix_institution_contacts_country_id",
            schema: "common",
            table: "institution_contacts",
            column: "country_id");

        migrationBuilder.CreateIndex(
            name: "ix_institution_contacts_institution_id",
            schema: "common",
            table: "institution_contacts",
            column: "institution_id");

        migrationBuilder.CreateIndex(
            name: "ix_institution_contacts_country_id",
            schema: "onboarding",
            table: "institution_contacts",
            column: "country_id");

        migrationBuilder.CreateIndex(
            name: "ix_institution_contacts_institution_id",
            schema: "onboarding",
            table: "institution_contacts",
            column: "institution_id");

        migrationBuilder.CreateIndex(
            name: "ix_institution_documents_document_type_id",
            schema: "common",
            table: "institution_documents",
            column: "document_type_id");

        migrationBuilder.CreateIndex(
            name: "ix_institution_documents_institution_id",
            schema: "common",
            table: "institution_documents",
            column: "institution_id");

        migrationBuilder.CreateIndex(
            name: "ix_institution_documents_document_type_id",
            schema: "onboarding",
            table: "institution_documents",
            column: "document_type_id");

        migrationBuilder.CreateIndex(
            name: "ix_institution_documents_institution_id",
            schema: "onboarding",
            table: "institution_documents",
            column: "institution_id");

        migrationBuilder.CreateIndex(
            name: "ix_institutions_boid",
            schema: "common",
            table: "institutions",
            column: "boid",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_institutions_pan",
            schema: "common",
            table: "institutions",
            column: "pan",
            unique: true,
            filter: "[pan] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "ix_login_logs_user_id",
            schema: "security",
            table: "login_logs",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "ix_menus_menu_id",
            schema: "security",
            table: "menus",
            column: "menu_id",
            unique: true,
            filter: "[menu_id] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "ix_menus_parent_id",
            schema: "security",
            table: "menus",
            column: "parent_id");

        migrationBuilder.CreateIndex(
            name: "ix_module_permissions_module_id",
            schema: "security",
            table: "module_permissions",
            column: "module_id");

        migrationBuilder.CreateIndex(
            name: "ix_modules_application_id",
            schema: "security",
            table: "modules",
            column: "application_id");

        migrationBuilder.CreateIndex(
            name: "ix_modules_menu_id",
            schema: "security",
            table: "modules",
            column: "menu_id",
            unique: true,
            filter: "[menu_id] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "ix_modules_module_id",
            schema: "security",
            table: "modules",
            column: "module_id",
            unique: true,
            filter: "[module_id] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "ix_municipalities_province_id",
            schema: "common",
            table: "municipalities",
            column: "province_id");

        migrationBuilder.CreateIndex(
            name: "ix_person_addresses_country_id",
            schema: "common",
            table: "person_addresses",
            column: "country_id");

        migrationBuilder.CreateIndex(
            name: "ix_person_addresses_municipality_id",
            schema: "common",
            table: "person_addresses",
            column: "municipality_id");

        migrationBuilder.CreateIndex(
            name: "ix_person_addresses_person_id",
            schema: "common",
            table: "person_addresses",
            column: "person_id");

        migrationBuilder.CreateIndex(
            name: "ix_person_addresses_province_id",
            schema: "common",
            table: "person_addresses",
            column: "province_id");

        migrationBuilder.CreateIndex(
            name: "ix_person_addresses_country_id",
            schema: "onboarding",
            table: "person_addresses",
            column: "country_id");

        migrationBuilder.CreateIndex(
            name: "ix_person_addresses_municipality_id",
            schema: "onboarding",
            table: "person_addresses",
            column: "municipality_id");

        migrationBuilder.CreateIndex(
            name: "ix_person_addresses_person_id",
            schema: "onboarding",
            table: "person_addresses",
            column: "person_id");

        migrationBuilder.CreateIndex(
            name: "ix_person_addresses_province_id",
            schema: "onboarding",
            table: "person_addresses",
            column: "province_id");

        migrationBuilder.CreateIndex(
            name: "ix_person_bank_accounts_bank_id",
            schema: "common",
            table: "person_bank_accounts",
            column: "bank_id");

        migrationBuilder.CreateIndex(
            name: "ix_person_bank_accounts_person_id",
            schema: "common",
            table: "person_bank_accounts",
            column: "person_id");

        migrationBuilder.CreateIndex(
            name: "ix_person_contacts_country_id",
            schema: "common",
            table: "person_contacts",
            column: "country_id");

        migrationBuilder.CreateIndex(
            name: "ix_person_contacts_person_id",
            schema: "common",
            table: "person_contacts",
            column: "person_id");

        migrationBuilder.CreateIndex(
            name: "ix_person_contacts_country_id",
            schema: "onboarding",
            table: "person_contacts",
            column: "country_id");

        migrationBuilder.CreateIndex(
            name: "ix_person_contacts_person_id",
            schema: "onboarding",
            table: "person_contacts",
            column: "person_id");

        migrationBuilder.CreateIndex(
            name: "ix_person_documents_document_type_id",
            schema: "common",
            table: "person_documents",
            column: "document_type_id");

        migrationBuilder.CreateIndex(
            name: "ix_person_documents_person_id",
            schema: "common",
            table: "person_documents",
            column: "person_id");

        migrationBuilder.CreateIndex(
            name: "ix_person_documents_document_type_id",
            schema: "onboarding",
            table: "person_documents",
            column: "document_type_id");

        migrationBuilder.CreateIndex(
            name: "ix_person_documents_person_id",
            schema: "onboarding",
            table: "person_documents",
            column: "person_id");

        migrationBuilder.CreateIndex(
            name: "ix_person_occupations_occupation_id",
            schema: "common",
            table: "person_occupations",
            column: "occupation_id");

        migrationBuilder.CreateIndex(
            name: "ix_person_occupations_person_id",
            schema: "common",
            table: "person_occupations",
            column: "person_id");

        migrationBuilder.CreateIndex(
            name: "ix_person_occupations_occupation_id",
            schema: "onboarding",
            table: "person_occupations",
            column: "occupation_id");

        migrationBuilder.CreateIndex(
            name: "ix_person_occupations_person_id",
            schema: "onboarding",
            table: "person_occupations",
            column: "person_id");

        migrationBuilder.CreateIndex(
            name: "ix_person_relatives_person_id",
            schema: "common",
            table: "person_relatives",
            column: "person_id");

        migrationBuilder.CreateIndex(
            name: "ix_person_relatives_relation_type_id",
            schema: "common",
            table: "person_relatives",
            column: "relation_type_id");

        migrationBuilder.CreateIndex(
            name: "ix_person_relatives_relative_id",
            schema: "common",
            table: "person_relatives",
            column: "relative_id");

        migrationBuilder.CreateIndex(
            name: "ix_person_relatives_person_id",
            schema: "onboarding",
            table: "person_relatives",
            column: "person_id");

        migrationBuilder.CreateIndex(
            name: "ix_person_relatives_relation_type_id",
            schema: "onboarding",
            table: "person_relatives",
            column: "relation_type_id");

        migrationBuilder.CreateIndex(
            name: "ix_person_relatives_relative_id",
            schema: "onboarding",
            table: "person_relatives",
            column: "relative_id");

        migrationBuilder.CreateIndex(
            name: "ix_persons_boid",
            schema: "common",
            table: "persons",
            column: "boid",
            unique: true,
            filter: "[boid] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "ix_provinces_country_id",
            schema: "common",
            table: "provinces",
            column: "country_id");

        migrationBuilder.CreateIndex(
            name: "ix_role_claims_role_id",
            schema: "security",
            table: "role_claims",
            column: "role_id");

        migrationBuilder.CreateIndex(
            name: "ix_role_module_permissions_module_permission_id_module_permission_permission",
            schema: "security",
            table: "role_module_permissions",
            columns: new[] { "module_permission_id", "module_permission_permission" });

        migrationBuilder.CreateIndex(
            name: "ix_roles_entry_by_id",
            schema: "security",
            table: "roles",
            column: "entry_by_id");

        migrationBuilder.CreateIndex(
            name: "RoleNameIndex",
            schema: "security",
            table: "roles",
            column: "normalized_name",
            unique: true,
            filter: "[normalized_name] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "ix_user_claims_user_id",
            schema: "security",
            table: "user_claims",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "ix_user_logins_user_id",
            schema: "security",
            table: "user_logins",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "ix_user_module_permissions_module_permission_id_module_permission_permission",
            schema: "security",
            table: "user_module_permissions",
            columns: new[] { "module_permission_id", "module_permission_permission" });

        migrationBuilder.CreateIndex(
            name: "ix_user_registrations_entry_by_id",
            schema: "onboarding",
            table: "user_registrations",
            column: "entry_by_id");

        migrationBuilder.CreateIndex(
            name: "ix_user_registrations_institution_id",
            schema: "onboarding",
            table: "user_registrations",
            column: "institution_id");

        migrationBuilder.CreateIndex(
            name: "ix_user_registrations_person_id",
            schema: "onboarding",
            table: "user_registrations",
            column: "person_id");

        migrationBuilder.CreateIndex(
            name: "ix_user_registrations_updated_by_id",
            schema: "onboarding",
            table: "user_registrations",
            column: "updated_by_id");

        migrationBuilder.CreateIndex(
            name: "ix_user_roles_role_id",
            schema: "security",
            table: "user_roles",
            column: "role_id");

        migrationBuilder.CreateIndex(
            name: "ix_user_statuses_user_id",
            schema: "security",
            table: "user_statuses",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "EmailIndex",
            schema: "security",
            table: "users",
            column: "normalized_email");

        migrationBuilder.CreateIndex(
            name: "ix_users_company_id",
            schema: "security",
            table: "users",
            column: "company_id");

        migrationBuilder.CreateIndex(
            name: "ix_users_entry_by_id",
            schema: "security",
            table: "users",
            column: "entry_by_id");

        migrationBuilder.CreateIndex(
            name: "UserNameIndex",
            schema: "security",
            table: "users",
            column: "normalized_user_name",
            unique: true,
            filter: "[normalized_user_name] IS NOT NULL");

        migrationBuilder.AddForeignKey(
            name: "fk_menus_modules_menu_id",
            schema: "security",
            table: "menus",
            column: "menu_id",
            principalSchema: "security",
            principalTable: "modules",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "fk_menus_modules_menu_id",
            schema: "security",
            table: "menus");

        migrationBuilder.DropTable(
            name: "branch_roles",
            schema: "security");

        migrationBuilder.DropTable(
            name: "branch_users",
            schema: "security");

        migrationBuilder.DropTable(
            name: "institution_addresses",
            schema: "common");

        migrationBuilder.DropTable(
            name: "institution_addresses",
            schema: "onboarding");

        migrationBuilder.DropTable(
            name: "institution_contact_persons",
            schema: "common");

        migrationBuilder.DropTable(
            name: "institution_contact_persons",
            schema: "onboarding");

        migrationBuilder.DropTable(
            name: "institution_contacts",
            schema: "common");

        migrationBuilder.DropTable(
            name: "institution_contacts",
            schema: "onboarding");

        migrationBuilder.DropTable(
            name: "institution_documents",
            schema: "common");

        migrationBuilder.DropTable(
            name: "institution_documents",
            schema: "onboarding");

        migrationBuilder.DropTable(
            name: "login_logs",
            schema: "security");

        migrationBuilder.DropTable(
            name: "person_addresses",
            schema: "common");

        migrationBuilder.DropTable(
            name: "person_addresses",
            schema: "onboarding");

        migrationBuilder.DropTable(
            name: "person_bank_accounts",
            schema: "common");

        migrationBuilder.DropTable(
            name: "person_contacts",
            schema: "common");

        migrationBuilder.DropTable(
            name: "person_contacts",
            schema: "onboarding");

        migrationBuilder.DropTable(
            name: "person_documents",
            schema: "common");

        migrationBuilder.DropTable(
            name: "person_documents",
            schema: "onboarding");

        migrationBuilder.DropTable(
            name: "person_occupations",
            schema: "common");

        migrationBuilder.DropTable(
            name: "person_occupations",
            schema: "onboarding");

        migrationBuilder.DropTable(
            name: "person_relatives",
            schema: "common");

        migrationBuilder.DropTable(
            name: "person_relatives",
            schema: "onboarding");

        migrationBuilder.DropTable(
            name: "role_claims",
            schema: "security");

        migrationBuilder.DropTable(
            name: "role_module_permissions",
            schema: "security");

        migrationBuilder.DropTable(
            name: "user_claims",
            schema: "security");

        migrationBuilder.DropTable(
            name: "user_logins",
            schema: "security");

        migrationBuilder.DropTable(
            name: "user_module_permissions",
            schema: "security");

        migrationBuilder.DropTable(
            name: "user_registrations",
            schema: "onboarding");

        migrationBuilder.DropTable(
            name: "user_roles",
            schema: "security");

        migrationBuilder.DropTable(
            name: "user_statuses",
            schema: "security");

        migrationBuilder.DropTable(
            name: "user_tokens",
            schema: "security");

        migrationBuilder.DropTable(
            name: "branches",
            schema: "security");

        migrationBuilder.DropTable(
            name: "institution_designations",
            schema: "lookup");

        migrationBuilder.DropTable(
            name: "institutions",
            schema: "common");

        migrationBuilder.DropTable(
            name: "municipalities",
            schema: "common");

        migrationBuilder.DropTable(
            name: "banks",
            schema: "common");

        migrationBuilder.DropTable(
            name: "document_types",
            schema: "lookup");

        migrationBuilder.DropTable(
            name: "occupation_types",
            schema: "lookup");

        migrationBuilder.DropTable(
            name: "persons",
            schema: "common");

        migrationBuilder.DropTable(
            name: "relation_types",
            schema: "lookup");

        migrationBuilder.DropTable(
            name: "module_permissions",
            schema: "security");

        migrationBuilder.DropTable(
            name: "institutions",
            schema: "onboarding");

        migrationBuilder.DropTable(
            name: "persons",
            schema: "onboarding");

        migrationBuilder.DropTable(
            name: "agent_roles",
            schema: "security");

        migrationBuilder.DropTable(
            name: "provinces",
            schema: "common");

        migrationBuilder.DropTable(
            name: "agents",
            schema: "security");

        migrationBuilder.DropTable(
            name: "countries",
            schema: "common");

        migrationBuilder.DropTable(
            name: "company_roles",
            schema: "security");

        migrationBuilder.DropTable(
            name: "roles",
            schema: "security");

        migrationBuilder.DropTable(
            name: "users",
            schema: "security");

        migrationBuilder.DropTable(
            name: "companies",
            schema: "security");

        migrationBuilder.DropTable(
            name: "modules",
            schema: "security");

        migrationBuilder.DropTable(
            name: "applications",
            schema: "security");

        migrationBuilder.DropTable(
            name: "menus",
            schema: "security");
    }
}
