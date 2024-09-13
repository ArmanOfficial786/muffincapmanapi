using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Shared.Infrastructure.Migrations;

/// <inheritdoc />
public partial class Initial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        _ = migrationBuilder.EnsureSchema(
            name: "security");

        _ = migrationBuilder.EnsureSchema(
            name: "common");

        _ = migrationBuilder.EnsureSchema(
            name: "lookup");

        _ = migrationBuilder.EnsureSchema(
            name: "onboarding");

        _ = migrationBuilder.EnsureSchema(
            name: "workflow");

        _ = migrationBuilder.EnsureSchema(
            name: "mutual_fund");

        _ = migrationBuilder.EnsureSchema(
            name: "open_end");

        _ = migrationBuilder.CreateTable(
            name: "applications",
            schema: "security",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                code = table.Column<int>(type: "int", nullable: false),
                name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                desc = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
            },
            constraints: table =>
            {
                _ = table.PrimaryKey("pk_applications", x => x.id);
            });

        _ = migrationBuilder.CreateTable(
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
                _ = table.PrimaryKey("pk_banks", x => x.id);
            });

        _ = migrationBuilder.CreateTable(
            name: "companies",
            schema: "security",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                eng_name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                nep_name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                eng_address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                nep_address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                phone1 = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                phone2 = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                pan = table.Column<string>(type: "nvarchar(9)", maxLength: 9, nullable: false),
                reg_no = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                url = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false)
            },
            constraints: table =>
            {
                _ = table.PrimaryKey("pk_companies", x => x.id);
            });

        _ = migrationBuilder.CreateTable(
            name: "countries",
            schema: "common",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                cd2 = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                cd3 = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                dial_code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
            },
            constraints: table =>
            {
                _ = table.PrimaryKey("pk_countries", x => x.id);
            });

        _ = migrationBuilder.CreateTable(
            name: "institutions",
            schema: "common",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                name = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                boid = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                tel_no = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                pan = table.Column<string>(type: "nvarchar(9)", maxLength: 9, nullable: true)
            },
            constraints: table =>
            {
                _ = table.PrimaryKey("pk_institutions", x => x.id);
            });

        _ = migrationBuilder.CreateTable(
            name: "institutions",
            schema: "onboarding",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                name = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                boid = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                tel_no = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                pan = table.Column<string>(type: "nvarchar(9)", maxLength: 9, nullable: true)
            },
            constraints: table =>
            {
                _ = table.PrimaryKey("pk_institutions", x => x.id);
            });

        _ = migrationBuilder.CreateTable(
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
                photo = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                boid = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: true)
            },
            constraints: table =>
            {
                _ = table.PrimaryKey("pk_persons", x => x.id);
            });

        _ = migrationBuilder.CreateTable(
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
                photo = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                boid = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: true)
            },
            constraints: table =>
            {
                _ = table.PrimaryKey("pk_persons", x => x.id);
            });

        _ = migrationBuilder.CreateTable(
            name: "source_of_funds",
            schema: "lookup",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                source_type = table.Column<int>(type: "int", nullable: false),
                other = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
            },
            constraints: table =>
            {
                _ = table.PrimaryKey("pk_source_of_funds", x => x.id);
            });

        _ = migrationBuilder.CreateTable(
            name: "source_of_funds",
            schema: "onboarding",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                source_type = table.Column<int>(type: "int", nullable: false),
                other = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
            },
            constraints: table =>
            {
                _ = table.PrimaryKey("pk_source_of_funds", x => x.id);
            });

        _ = migrationBuilder.CreateTable(
            name: "document_types",
            schema: "lookup",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                required = table.Column<bool>(type: "bit", nullable: false),
                has_issued_by = table.Column<bool>(type: "bit", nullable: false),
                has_issued_date = table.Column<bool>(type: "bit", nullable: false),
                type_code = table.Column<int>(type: "int", nullable: false),
                note = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                sample = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                name_eng = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                name_alt = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                status = table.Column<int>(type: "int", nullable: false),
                company_id = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                _ = table.PrimaryKey("pk_document_types", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_document_types_company_company_id",
                    column: x => x.company_id,
                    principalSchema: "security",
                    principalTable: "companies",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        _ = migrationBuilder.CreateTable(
            name: "institution_designations",
            schema: "lookup",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                name_eng = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                name_alt = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                status = table.Column<int>(type: "int", nullable: false),
                company_id = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                _ = table.PrimaryKey("pk_institution_designations", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_institution_designations_company_company_id",
                    column: x => x.company_id,
                    principalSchema: "security",
                    principalTable: "companies",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        _ = migrationBuilder.CreateTable(
            name: "occupation_types",
            schema: "lookup",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                name_eng = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                name_alt = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                status = table.Column<int>(type: "int", nullable: false),
                company_id = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                _ = table.PrimaryKey("pk_occupation_types", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_occupation_types_company_company_id",
                    column: x => x.company_id,
                    principalSchema: "security",
                    principalTable: "companies",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        _ = migrationBuilder.CreateTable(
            name: "relation_types",
            schema: "lookup",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                name_eng = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                name_alt = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                status = table.Column<int>(type: "int", nullable: false),
                company_id = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                _ = table.PrimaryKey("pk_relation_types", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_relation_types_company_company_id",
                    column: x => x.company_id,
                    principalSchema: "security",
                    principalTable: "companies",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        _ = migrationBuilder.CreateTable(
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
                _ = table.PrimaryKey("pk_users", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_users_companies_company_id",
                    column: x => x.company_id,
                    principalSchema: "security",
                    principalTable: "companies",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                _ = table.ForeignKey(
                    name: "fk_users_users_entry_by_id",
                    column: x => x.entry_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        _ = migrationBuilder.CreateTable(
            name: "provinces",
            schema: "common",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                country_id = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                _ = table.PrimaryKey("pk_provinces", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_provinces_countries_country_id",
                    column: x => x.country_id,
                    principalSchema: "common",
                    principalTable: "countries",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        _ = migrationBuilder.CreateTable(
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
                country_id = table.Column<int>(type: "int", nullable: true)
            },
            constraints: table =>
            {
                _ = table.PrimaryKey("pk_institution_contacts", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_institution_contacts_countries_country_id",
                    column: x => x.country_id,
                    principalSchema: "common",
                    principalTable: "countries",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_institution_contacts_institutions_institution_id",
                    column: x => x.institution_id,
                    principalSchema: "common",
                    principalTable: "institutions",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        _ = migrationBuilder.CreateTable(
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
                country_id = table.Column<int>(type: "int", nullable: true)
            },
            constraints: table =>
            {
                _ = table.PrimaryKey("pk_institution_contacts", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_institution_contacts_countries_country_id",
                    column: x => x.country_id,
                    principalSchema: "common",
                    principalTable: "countries",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_institution_contacts_institutions_institution_id",
                    column: x => x.institution_id,
                    principalSchema: "onboarding",
                    principalTable: "institutions",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        _ = migrationBuilder.CreateTable(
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
                _ = table.PrimaryKey("pk_person_bank_accounts", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_person_bank_accounts_banks_bank_id",
                    column: x => x.bank_id,
                    principalSchema: "common",
                    principalTable: "banks",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                _ = table.ForeignKey(
                    name: "fk_person_bank_accounts_person_person_id",
                    column: x => x.person_id,
                    principalSchema: "common",
                    principalTable: "persons",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        _ = migrationBuilder.CreateTable(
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
                _ = table.PrimaryKey("pk_person_contacts", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_person_contacts_countries_country_id",
                    column: x => x.country_id,
                    principalSchema: "common",
                    principalTable: "countries",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                _ = table.ForeignKey(
                    name: "fk_person_contacts_persons_person_id",
                    column: x => x.person_id,
                    principalSchema: "common",
                    principalTable: "persons",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        _ = migrationBuilder.CreateTable(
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
                country_id = table.Column<int>(type: "int", nullable: true)
            },
            constraints: table =>
            {
                _ = table.PrimaryKey("pk_person_contacts", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_person_contacts_countries_country_id",
                    column: x => x.country_id,
                    principalSchema: "common",
                    principalTable: "countries",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_person_contacts_persons_person_id",
                    column: x => x.person_id,
                    principalSchema: "onboarding",
                    principalTable: "persons",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        _ = migrationBuilder.CreateTable(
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
                _ = table.PrimaryKey("pk_institution_documents", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_institution_documents_document_types_document_type_id",
                    column: x => x.document_type_id,
                    principalSchema: "lookup",
                    principalTable: "document_types",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                _ = table.ForeignKey(
                    name: "fk_institution_documents_institutions_institution_id",
                    column: x => x.institution_id,
                    principalSchema: "common",
                    principalTable: "institutions",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        _ = migrationBuilder.CreateTable(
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
                _ = table.PrimaryKey("pk_institution_documents", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_institution_documents_document_types_document_type_id",
                    column: x => x.document_type_id,
                    principalSchema: "lookup",
                    principalTable: "document_types",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                _ = table.ForeignKey(
                    name: "fk_institution_documents_institutions_institution_id",
                    column: x => x.institution_id,
                    principalSchema: "onboarding",
                    principalTable: "institutions",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        _ = migrationBuilder.CreateTable(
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
                file = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                document_type_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                _ = table.PrimaryKey("pk_person_documents", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_person_documents_document_types_document_type_id",
                    column: x => x.document_type_id,
                    principalSchema: "lookup",
                    principalTable: "document_types",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                _ = table.ForeignKey(
                    name: "fk_person_documents_persons_person_id",
                    column: x => x.person_id,
                    principalSchema: "common",
                    principalTable: "persons",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        _ = migrationBuilder.CreateTable(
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
                file = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                document_type_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                _ = table.PrimaryKey("pk_person_documents", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_person_documents_document_types_document_type_id",
                    column: x => x.document_type_id,
                    principalSchema: "lookup",
                    principalTable: "document_types",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                _ = table.ForeignKey(
                    name: "fk_person_documents_persons_person_id",
                    column: x => x.person_id,
                    principalSchema: "onboarding",
                    principalTable: "persons",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        _ = migrationBuilder.CreateTable(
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
                _ = table.PrimaryKey("pk_institution_contact_persons", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_institution_contact_persons_institution_designations_institution_designation_id",
                    column: x => x.institution_designation_id,
                    principalSchema: "lookup",
                    principalTable: "institution_designations",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                _ = table.ForeignKey(
                    name: "fk_institution_contact_persons_institutions_institution_id",
                    column: x => x.institution_id,
                    principalSchema: "common",
                    principalTable: "institutions",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                _ = table.ForeignKey(
                    name: "fk_institution_contact_persons_person_person_id",
                    column: x => x.person_id,
                    principalSchema: "common",
                    principalTable: "persons",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        _ = migrationBuilder.CreateTable(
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
                _ = table.PrimaryKey("pk_institution_contact_persons", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_institution_contact_persons_dirty_persons_person_id",
                    column: x => x.person_id,
                    principalSchema: "onboarding",
                    principalTable: "persons",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                _ = table.ForeignKey(
                    name: "fk_institution_contact_persons_institution_designations_institution_designation_id",
                    column: x => x.institution_designation_id,
                    principalSchema: "lookup",
                    principalTable: "institution_designations",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                _ = table.ForeignKey(
                    name: "fk_institution_contact_persons_institutions_institution_id",
                    column: x => x.institution_id,
                    principalSchema: "onboarding",
                    principalTable: "institutions",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        _ = migrationBuilder.CreateTable(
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
                _ = table.PrimaryKey("pk_person_occupations", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_person_occupations_occupation_types_occupation_id",
                    column: x => x.occupation_id,
                    principalSchema: "lookup",
                    principalTable: "occupation_types",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_person_occupations_persons_person_id",
                    column: x => x.person_id,
                    principalSchema: "common",
                    principalTable: "persons",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        _ = migrationBuilder.CreateTable(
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
                _ = table.PrimaryKey("pk_person_occupations", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_person_occupations_occupation_types_occupation_id",
                    column: x => x.occupation_id,
                    principalSchema: "lookup",
                    principalTable: "occupation_types",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_person_occupations_persons_person_id",
                    column: x => x.person_id,
                    principalSchema: "onboarding",
                    principalTable: "persons",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        _ = migrationBuilder.CreateTable(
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
                _ = table.PrimaryKey("pk_person_relatives", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_person_relatives_persons_person_id",
                    column: x => x.person_id,
                    principalSchema: "common",
                    principalTable: "persons",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                _ = table.ForeignKey(
                    name: "fk_person_relatives_persons_relative_id",
                    column: x => x.relative_id,
                    principalSchema: "common",
                    principalTable: "persons",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                _ = table.ForeignKey(
                    name: "fk_person_relatives_relation_types_relation_type_id",
                    column: x => x.relation_type_id,
                    principalSchema: "lookup",
                    principalTable: "relation_types",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        _ = migrationBuilder.CreateTable(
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
                _ = table.PrimaryKey("pk_person_relatives", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_person_relatives_persons_person_id",
                    column: x => x.person_id,
                    principalSchema: "onboarding",
                    principalTable: "persons",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                _ = table.ForeignKey(
                    name: "fk_person_relatives_persons_relative_id",
                    column: x => x.relative_id,
                    principalSchema: "onboarding",
                    principalTable: "persons",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                _ = table.ForeignKey(
                    name: "fk_person_relatives_relation_types_relation_type_id",
                    column: x => x.relation_type_id,
                    principalSchema: "lookup",
                    principalTable: "relation_types",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        _ = migrationBuilder.CreateTable(
            name: "login_logs",
            schema: "security",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ip_address = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: false),
                mac_address = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                client_agent = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                os = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                login_date = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                _ = table.PrimaryKey("pk_login_logs", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_login_logs_users_user_id",
                    column: x => x.user_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        _ = migrationBuilder.CreateTable(
            name: "roles",
            schema: "security",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                desc = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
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
                _ = table.PrimaryKey("pk_roles", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_roles_asp_net_users_entry_by_id",
                    column: x => x.entry_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
            });

        _ = migrationBuilder.CreateTable(
            name: "schemes",
            schema: "mutual_fund",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                company_id = table.Column<int>(type: "int", nullable: false),
                scheme_name_eng = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                address_eng1 = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                address_eng2 = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                phone_number_eng = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                scheme_name_nep = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                address_nep1 = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                address_nep2 = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                phone_number_nep = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                image = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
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
                _ = table.PrimaryKey("pk_schemes", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_schemes_asp_net_users_entry_by_id",
                    column: x => x.entry_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_schemes_asp_net_users_updated_by_id",
                    column: x => x.updated_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_schemes_company_company_id",
                    column: x => x.company_id,
                    principalSchema: "security",
                    principalTable: "companies",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        _ = migrationBuilder.CreateTable(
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
                _ = table.PrimaryKey("pk_user_claims", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_user_claims_users_user_id",
                    column: x => x.user_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        _ = migrationBuilder.CreateTable(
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
                _ = table.PrimaryKey("pk_user_logins", x => new { x.login_provider, x.provider_key });
                _ = table.ForeignKey(
                    name: "fk_user_logins_users_user_id",
                    column: x => x.user_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        _ = migrationBuilder.CreateTable(
            name: "user_statuses",
            schema: "security",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                from_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                to_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
            },
            constraints: table =>
            {
                _ = table.PrimaryKey("pk_user_statuses", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_user_statuses_users_user_id",
                    column: x => x.user_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        _ = migrationBuilder.CreateTable(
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
                _ = table.PrimaryKey("pk_user_tokens", x => new { x.user_id, x.login_provider, x.name });
                _ = table.ForeignKey(
                    name: "fk_user_tokens_users_user_id",
                    column: x => x.user_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        _ = migrationBuilder.CreateTable(
            name: "municipalities",
            schema: "common",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                province_id = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                _ = table.PrimaryKey("pk_municipalities", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_municipalities_provinces_province_id",
                    column: x => x.province_id,
                    principalSchema: "common",
                    principalTable: "provinces",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        _ = migrationBuilder.CreateTable(
            name: "AspNetUserRoles",
            columns: table => new
            {
                user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                role_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                _ = table.PrimaryKey("pk_asp_net_user_roles", x => new { x.user_id, x.role_id });
                _ = table.ForeignKey(
                    name: "fk_asp_net_user_roles_asp_net_roles_role_id",
                    column: x => x.role_id,
                    principalSchema: "security",
                    principalTable: "roles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                _ = table.ForeignKey(
                    name: "fk_asp_net_user_roles_asp_net_users_user_id",
                    column: x => x.user_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        _ = migrationBuilder.CreateTable(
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
                _ = table.PrimaryKey("pk_company_roles", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_company_roles_asp_net_roles_role_id",
                    column: x => x.role_id,
                    principalSchema: "security",
                    principalTable: "roles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                _ = table.ForeignKey(
                    name: "fk_company_roles_asp_net_users_entry_by_id",
                    column: x => x.entry_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_company_roles_asp_net_users_updated_by_id",
                    column: x => x.updated_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_company_roles_company_company_id",
                    column: x => x.company_id,
                    principalSchema: "security",
                    principalTable: "companies",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        _ = migrationBuilder.CreateTable(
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
                _ = table.PrimaryKey("pk_role_claims", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_role_claims_roles_role_id",
                    column: x => x.role_id,
                    principalSchema: "security",
                    principalTable: "roles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        _ = migrationBuilder.CreateTable(
            name: "user_roles",
            schema: "security",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                role_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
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
                _ = table.PrimaryKey("pk_user_roles", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_user_roles_roles_role_id",
                    column: x => x.role_id,
                    principalSchema: "security",
                    principalTable: "roles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                _ = table.ForeignKey(
                    name: "fk_user_roles_users_entry_by_id",
                    column: x => x.entry_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                _ = table.ForeignKey(
                    name: "fk_user_roles_users_updated_by_id",
                    column: x => x.updated_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_user_roles_users_user_id",
                    column: x => x.user_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        _ = migrationBuilder.CreateTable(
            name: "scheme_charges",
            schema: "mutual_fund",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                charge_type = table.Column<int>(type: "int", nullable: false),
                calculation_mode = table.Column<int>(type: "int", nullable: false),
                rate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                range_from = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                range_to = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                scheme_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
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
                _ = table.PrimaryKey("pk_scheme_charges", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_scheme_charges_asp_net_users_entry_by_id",
                    column: x => x.entry_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_scheme_charges_asp_net_users_updated_by_id",
                    column: x => x.updated_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_scheme_charges_schemes_scheme_id",
                    column: x => x.scheme_id,
                    principalSchema: "mutual_fund",
                    principalTable: "schemes",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        _ = migrationBuilder.CreateTable(
            name: "scheme_navs",
            schema: "mutual_fund",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                nav_value = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                nav_date = table.Column<DateOnly>(type: "date", nullable: false),
                redemption_complete = table.Column<bool>(type: "bit", nullable: false),
                allocation_complete = table.Column<bool>(type: "bit", nullable: false),
                scheme_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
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
                _ = table.PrimaryKey("pk_scheme_navs", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_scheme_navs_asp_net_users_entry_by_id",
                    column: x => x.entry_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_scheme_navs_asp_net_users_updated_by_id",
                    column: x => x.updated_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_scheme_navs_schemes_scheme_id",
                    column: x => x.scheme_id,
                    principalSchema: "mutual_fund",
                    principalTable: "schemes",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        _ = migrationBuilder.CreateTable(
            name: "scheme_parameters",
            schema: "mutual_fund",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                scheme_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                parameter_name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                parameter_value = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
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
                _ = table.PrimaryKey("pk_scheme_parameters", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_scheme_parameters_asp_net_users_entry_by_id",
                    column: x => x.entry_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_scheme_parameters_asp_net_users_updated_by_id",
                    column: x => x.updated_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_scheme_parameters_schemes_scheme_id",
                    column: x => x.scheme_id,
                    principalSchema: "mutual_fund",
                    principalTable: "schemes",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        _ = migrationBuilder.CreateTable(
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
                _ = table.PrimaryKey("pk_institution_addresses", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_institution_addresses_countries_country_id",
                    column: x => x.country_id,
                    principalSchema: "common",
                    principalTable: "countries",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                _ = table.ForeignKey(
                    name: "fk_institution_addresses_institutions_institution_id",
                    column: x => x.institution_id,
                    principalSchema: "common",
                    principalTable: "institutions",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                _ = table.ForeignKey(
                    name: "fk_institution_addresses_municipalities_municipality_id",
                    column: x => x.municipality_id,
                    principalSchema: "common",
                    principalTable: "municipalities",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_institution_addresses_provinces_province_id",
                    column: x => x.province_id,
                    principalSchema: "common",
                    principalTable: "provinces",
                    principalColumn: "id");
            });

        _ = migrationBuilder.CreateTable(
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
                _ = table.PrimaryKey("pk_institution_addresses", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_institution_addresses_countries_country_id",
                    column: x => x.country_id,
                    principalSchema: "common",
                    principalTable: "countries",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                _ = table.ForeignKey(
                    name: "fk_institution_addresses_institutions_institution_id",
                    column: x => x.institution_id,
                    principalSchema: "onboarding",
                    principalTable: "institutions",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                _ = table.ForeignKey(
                    name: "fk_institution_addresses_municipalities_municipality_id",
                    column: x => x.municipality_id,
                    principalSchema: "common",
                    principalTable: "municipalities",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_institution_addresses_provinces_province_id",
                    column: x => x.province_id,
                    principalSchema: "common",
                    principalTable: "provinces",
                    principalColumn: "id");
            });

        _ = migrationBuilder.CreateTable(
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
                _ = table.PrimaryKey("pk_person_addresses", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_person_addresses_countries_country_id",
                    column: x => x.country_id,
                    principalSchema: "common",
                    principalTable: "countries",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                _ = table.ForeignKey(
                    name: "fk_person_addresses_municipalities_municipality_id",
                    column: x => x.municipality_id,
                    principalSchema: "common",
                    principalTable: "municipalities",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_person_addresses_persons_person_id",
                    column: x => x.person_id,
                    principalSchema: "common",
                    principalTable: "persons",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                _ = table.ForeignKey(
                    name: "fk_person_addresses_provinces_province_id",
                    column: x => x.province_id,
                    principalSchema: "common",
                    principalTable: "provinces",
                    principalColumn: "id");
            });

        _ = migrationBuilder.CreateTable(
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
                _ = table.PrimaryKey("pk_person_addresses", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_person_addresses_countries_country_id",
                    column: x => x.country_id,
                    principalSchema: "common",
                    principalTable: "countries",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                _ = table.ForeignKey(
                    name: "fk_person_addresses_municipalities_municipality_id",
                    column: x => x.municipality_id,
                    principalSchema: "common",
                    principalTable: "municipalities",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_person_addresses_persons_person_id",
                    column: x => x.person_id,
                    principalSchema: "onboarding",
                    principalTable: "persons",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                _ = table.ForeignKey(
                    name: "fk_person_addresses_provinces_province_id",
                    column: x => x.province_id,
                    principalSchema: "common",
                    principalTable: "provinces",
                    principalColumn: "id");
            });

        _ = migrationBuilder.CreateTable(
            name: "agents",
            schema: "security",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                eng_name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                nep_name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                eng_address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                nep_address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                pan = table.Column<string>(type: "nvarchar(9)", maxLength: 9, nullable: false),
                reg_no = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                is_parent = table.Column<bool>(type: "bit", nullable: false),
                referral_code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                role_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                company_id = table.Column<int>(type: "int", nullable: false),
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
                _ = table.PrimaryKey("pk_agents", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_agents_asp_net_users_entry_by_id",
                    column: x => x.entry_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_agents_asp_net_users_updated_by_id",
                    column: x => x.updated_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_agents_company_company_id",
                    column: x => x.company_id,
                    principalSchema: "security",
                    principalTable: "companies",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                _ = table.ForeignKey(
                    name: "fk_agents_company_role_role_id",
                    column: x => x.role_id,
                    principalSchema: "security",
                    principalTable: "company_roles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        _ = migrationBuilder.CreateTable(
            name: "agent_roles",
            schema: "security",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                role_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                agent_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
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
                _ = table.PrimaryKey("pk_agent_roles", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_agent_roles_agents_agent_id",
                    column: x => x.agent_id,
                    principalSchema: "security",
                    principalTable: "agents",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                _ = table.ForeignKey(
                    name: "fk_agent_roles_asp_net_roles_role_id",
                    column: x => x.role_id,
                    principalSchema: "security",
                    principalTable: "roles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                _ = table.ForeignKey(
                    name: "fk_agent_roles_asp_net_users_entry_by_id",
                    column: x => x.entry_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_agent_roles_asp_net_users_updated_by_id",
                    column: x => x.updated_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
            });

        _ = migrationBuilder.CreateTable(
            name: "scheme_agents",
            schema: "mutual_fund",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                scheme_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                agent_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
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
                _ = table.PrimaryKey("pk_scheme_agents", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_scheme_agents_agent_agent_id",
                    column: x => x.agent_id,
                    principalSchema: "security",
                    principalTable: "agents",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                _ = table.ForeignKey(
                    name: "fk_scheme_agents_asp_net_users_entry_by_id",
                    column: x => x.entry_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_scheme_agents_asp_net_users_updated_by_id",
                    column: x => x.updated_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_scheme_agents_scheme_scheme_id",
                    column: x => x.scheme_id,
                    principalSchema: "mutual_fund",
                    principalTable: "schemes",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        _ = migrationBuilder.CreateTable(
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
                scheme_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                agent_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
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
                _ = table.PrimaryKey("pk_user_registrations", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_user_registrations_agent_agent_id",
                    column: x => x.agent_id,
                    principalSchema: "security",
                    principalTable: "agents",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                _ = table.ForeignKey(
                    name: "fk_user_registrations_dirty_institutions_institution_id",
                    column: x => x.institution_id,
                    principalSchema: "onboarding",
                    principalTable: "institutions",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_user_registrations_dirty_persons_person_id",
                    column: x => x.person_id,
                    principalSchema: "onboarding",
                    principalTable: "persons",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_user_registrations_scheme_scheme_id",
                    column: x => x.scheme_id,
                    principalSchema: "mutual_fund",
                    principalTable: "schemes",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                _ = table.ForeignKey(
                    name: "fk_user_registrations_users_entry_by_id",
                    column: x => x.entry_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_user_registrations_users_updated_by_id",
                    column: x => x.updated_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
            });

        _ = migrationBuilder.CreateTable(
            name: "branches",
            schema: "security",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                eng_name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                nep_name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                eng_address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                nep_address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                agent_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                is_parent = table.Column<bool>(type: "bit", nullable: false),
                role_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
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
                _ = table.PrimaryKey("pk_branches", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_branches_agent_roles_role_id",
                    column: x => x.role_id,
                    principalSchema: "security",
                    principalTable: "agent_roles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                _ = table.ForeignKey(
                    name: "fk_branches_agents_agent_id",
                    column: x => x.agent_id,
                    principalSchema: "security",
                    principalTable: "agents",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                _ = table.ForeignKey(
                    name: "fk_branches_asp_net_users_entry_by_id",
                    column: x => x.entry_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_branches_asp_net_users_updated_by_id",
                    column: x => x.updated_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
            });

        _ = migrationBuilder.CreateTable(
            name: "otps",
            schema: "onboarding",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                otp = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: false),
                status = table.Column<int>(type: "int", nullable: false),
                attempt_count = table.Column<int>(type: "int", nullable: false),
                issued_on = table.Column<DateTime>(type: "datetime2", nullable: false),
                expires_on = table.Column<DateTime>(type: "datetime2", nullable: false),
                user_registration_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                _ = table.PrimaryKey("pk_otps", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_otps_user_registrations_user_registration_id",
                    column: x => x.user_registration_id,
                    principalSchema: "onboarding",
                    principalTable: "user_registrations",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        _ = migrationBuilder.CreateTable(
            name: "branch_roles",
            schema: "security",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                role_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                branch_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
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
                _ = table.PrimaryKey("pk_branch_roles", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_branch_roles_asp_net_roles_role_id",
                    column: x => x.role_id,
                    principalSchema: "security",
                    principalTable: "roles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                _ = table.ForeignKey(
                    name: "fk_branch_roles_asp_net_users_entry_by_id",
                    column: x => x.entry_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_branch_roles_asp_net_users_updated_by_id",
                    column: x => x.updated_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_branch_roles_branches_branch_id",
                    column: x => x.branch_id,
                    principalSchema: "security",
                    principalTable: "branches",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        _ = migrationBuilder.CreateTable(
            name: "branch_users",
            schema: "security",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                branch_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                from_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                to_date = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                _ = table.PrimaryKey("pk_branch_users", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_branch_users_asp_net_users_user_id",
                    column: x => x.user_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                _ = table.ForeignKey(
                    name: "fk_branch_users_branches_branch_id",
                    column: x => x.branch_id,
                    principalSchema: "security",
                    principalTable: "branches",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        _ = migrationBuilder.CreateTable(
            name: "scheme_customers",
            schema: "open_end",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                branch_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                scheme_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                person_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                institution_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                total_units = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                is_drep = table.Column<bool>(type: "bit", nullable: false),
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
                _ = table.PrimaryKey("pk_scheme_customers", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_scheme_customers_asp_net_users_entry_by_id",
                    column: x => x.entry_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_scheme_customers_asp_net_users_updated_by_id",
                    column: x => x.updated_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_scheme_customers_branch_branch_id",
                    column: x => x.branch_id,
                    principalSchema: "security",
                    principalTable: "branches",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                _ = table.ForeignKey(
                    name: "fk_scheme_customers_institutions_institution_id",
                    column: x => x.institution_id,
                    principalSchema: "common",
                    principalTable: "institutions",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_scheme_customers_persons_person_id",
                    column: x => x.person_id,
                    principalSchema: "common",
                    principalTable: "persons",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_scheme_customers_schemes_scheme_id",
                    column: x => x.scheme_id,
                    principalSchema: "mutual_fund",
                    principalTable: "schemes",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        _ = migrationBuilder.CreateTable(
            name: "scheme_customer_sips",
            schema: "open_end",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                scheme_customer_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                start_date = table.Column<DateOnly>(type: "date", nullable: false),
                end_date = table.Column<DateOnly>(type: "date", nullable: true),
                sip_type = table.Column<int>(type: "int", nullable: false),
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
                _ = table.PrimaryKey("pk_scheme_customer_sips", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_scheme_customer_sips_asp_net_users_entry_by_id",
                    column: x => x.entry_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_scheme_customer_sips_asp_net_users_updated_by_id",
                    column: x => x.updated_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_scheme_customer_sips_scheme_customers_scheme_customer_id",
                    column: x => x.scheme_customer_id,
                    principalSchema: "open_end",
                    principalTable: "scheme_customers",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        _ = migrationBuilder.CreateTable(
            name: "scheme_customer_units",
            schema: "open_end",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                scheme_customer_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                units_purchased = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                available_units = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                purchase_date = table.Column<DateOnly>(type: "date", nullable: false),
                purchase_amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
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
                _ = table.PrimaryKey("pk_scheme_customer_units", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_scheme_customer_units_asp_net_users_entry_by_id",
                    column: x => x.entry_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_scheme_customer_units_asp_net_users_updated_by_id",
                    column: x => x.updated_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_scheme_customer_units_scheme_customers_scheme_customer_id",
                    column: x => x.scheme_customer_id,
                    principalSchema: "open_end",
                    principalTable: "scheme_customers",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        _ = migrationBuilder.CreateTable(
            name: "scheme_unit_transactions",
            schema: "open_end",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                scheme_customer_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                transaction_source = table.Column<int>(type: "int", nullable: false),
                transaction_date = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                _ = table.PrimaryKey("pk_scheme_unit_transactions", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_scheme_unit_transactions_scheme_customers_scheme_customer_id",
                    column: x => x.scheme_customer_id,
                    principalSchema: "open_end",
                    principalTable: "scheme_customers",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        _ = migrationBuilder.CreateTable(
            name: "scheme_customer_sip_parameters",
            schema: "open_end",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                customer_sip_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                sip_parameter = table.Column<int>(type: "int", nullable: false),
                value = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                from_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                to_date = table.Column<DateOnly>(type: "date", nullable: true)
            },
            constraints: table =>
            {
                _ = table.PrimaryKey("pk_scheme_customer_sip_parameters", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_scheme_customer_sip_parameters_scheme_customer_sips_customer_sip_id",
                    column: x => x.customer_sip_id,
                    principalSchema: "open_end",
                    principalTable: "scheme_customer_sips",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        _ = migrationBuilder.CreateTable(
            name: "scheme_unit_transaction_details",
            schema: "open_end",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                unit_transaction_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                transaction_type = table.Column<int>(type: "int", nullable: false),
                unit = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
            },
            constraints: table =>
            {
                _ = table.PrimaryKey("pk_scheme_unit_transaction_details", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_scheme_unit_transaction_details_scheme_unit_transactions_unit_transaction_id",
                    column: x => x.unit_transaction_id,
                    principalSchema: "open_end",
                    principalTable: "scheme_unit_transactions",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        _ = migrationBuilder.CreateTable(
            name: "scheme_unit_transaction_payment",
            schema: "open_end",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                unit_transaction_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                txnid = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                vendor_txnid = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                transaction_reference = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                transaction_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                reconciliation_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                transaction_gateway = table.Column<int>(type: "int", nullable: false),
                transaction_status = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                _ = table.PrimaryKey("pk_scheme_unit_transaction_payment", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_scheme_unit_transaction_payment_scheme_unit_transactions_unit_transaction_id",
                    column: x => x.unit_transaction_id,
                    principalSchema: "open_end",
                    principalTable: "scheme_unit_transactions",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        _ = migrationBuilder.CreateTable(
            name: "scheme_customer_sips_intervals",
            schema: "open_end",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                customer_sip_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                year = table.Column<int>(type: "int", nullable: false),
                seq_no = table.Column<int>(type: "int", nullable: false),
                amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                received_amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                interval_date = table.Column<DateOnly>(type: "date", nullable: false),
                transaction_detail_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                from_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                to_date = table.Column<DateOnly>(type: "date", nullable: true)
            },
            constraints: table =>
            {
                _ = table.PrimaryKey("pk_scheme_customer_sips_intervals", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_scheme_customer_sips_intervals_scheme_customer_sips_customer_sip_id",
                    column: x => x.customer_sip_id,
                    principalSchema: "open_end",
                    principalTable: "scheme_customer_sips",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                _ = table.ForeignKey(
                    name: "fk_scheme_customer_sips_intervals_unit_transaction_detail_transaction_detail_id",
                    column: x => x.transaction_detail_id,
                    principalSchema: "open_end",
                    principalTable: "scheme_unit_transaction_details",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        _ = migrationBuilder.CreateTable(
            name: "menus",
            schema: "security",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                menu_text = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                tool_tip = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                order_no = table.Column<int>(type: "int", nullable: false),
                url = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                parent_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                icon = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                color = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                active = table.Column<bool>(type: "bit", nullable: false),
                menu_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            },
            constraints: table =>
            {
                _ = table.PrimaryKey("pk_menus", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_menus_menus_parent_id",
                    column: x => x.parent_id,
                    principalSchema: "security",
                    principalTable: "menus",
                    principalColumn: "id");
            });

        _ = migrationBuilder.CreateTable(
            name: "modules",
            schema: "security",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                code = table.Column<int>(type: "int", nullable: false),
                application_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                from_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                to_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                menu_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                module_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            },
            constraints: table =>
            {
                _ = table.PrimaryKey("pk_modules", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_modules_applications_application_id",
                    column: x => x.application_id,
                    principalSchema: "security",
                    principalTable: "applications",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                _ = table.ForeignKey(
                    name: "fk_modules_menu_menu_id",
                    column: x => x.menu_id,
                    principalSchema: "security",
                    principalTable: "menus",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_modules_menus_module_id",
                    column: x => x.module_id,
                    principalSchema: "security",
                    principalTable: "menus",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        _ = migrationBuilder.CreateTable(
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
                _ = table.PrimaryKey("pk_module_permissions", x => new { x.id, x.permission });
                _ = table.ForeignKey(
                    name: "fk_module_permissions_modules_module_id",
                    column: x => x.module_id,
                    principalSchema: "security",
                    principalTable: "modules",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        _ = migrationBuilder.CreateTable(
            name: "module_requests",
            schema: "workflow",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                module_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                reference_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                _ = table.PrimaryKey("pk_module_requests", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_module_requests_modules_module_id",
                    column: x => x.module_id,
                    principalSchema: "security",
                    principalTable: "modules",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        _ = migrationBuilder.CreateTable(
            name: "setups",
            schema: "workflow",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                module_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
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
                _ = table.PrimaryKey("pk_setups", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_setups_modules_module_id",
                    column: x => x.module_id,
                    principalSchema: "security",
                    principalTable: "modules",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                _ = table.ForeignKey(
                    name: "fk_setups_users_entry_by_id",
                    column: x => x.entry_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_setups_users_updated_by_id",
                    column: x => x.updated_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
            });

        _ = migrationBuilder.CreateTable(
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
                _ = table.PrimaryKey("pk_role_module_permissions", x => new { x.role_id, x.module_permission_id });
                _ = table.ForeignKey(
                    name: "fk_role_module_permissions_module_permissions_module_permission_id_module_permission_permission",
                    columns: x => new { x.module_permission_id, x.module_permission_permission },
                    principalSchema: "security",
                    principalTable: "module_permissions",
                    principalColumns: new[] { "id", "permission" },
                    onDelete: ReferentialAction.Cascade);
                _ = table.ForeignKey(
                    name: "fk_role_module_permissions_roles_role_id",
                    column: x => x.role_id,
                    principalSchema: "security",
                    principalTable: "roles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        _ = migrationBuilder.CreateTable(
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
                _ = table.PrimaryKey("pk_user_module_permissions", x => new { x.user_id, x.module_permission_id });
                _ = table.ForeignKey(
                    name: "fk_user_module_permissions_module_permissions_module_permission_id_module_permission_permission",
                    columns: x => new { x.module_permission_id, x.module_permission_permission },
                    principalSchema: "security",
                    principalTable: "module_permissions",
                    principalColumns: new[] { "id", "permission" },
                    onDelete: ReferentialAction.Cascade);
                _ = table.ForeignKey(
                    name: "fk_user_module_permissions_users_user_id",
                    column: x => x.user_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        _ = migrationBuilder.CreateTable(
            name: "steps",
            schema: "workflow",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                order = table.Column<int>(type: "int", nullable: false),
                name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                terminal = table.Column<bool>(type: "bit", nullable: false),
                work_flow_setup_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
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
                _ = table.PrimaryKey("pk_steps", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_steps_setups_work_flow_setup_id",
                    column: x => x.work_flow_setup_id,
                    principalSchema: "workflow",
                    principalTable: "setups",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_steps_users_entry_by_id",
                    column: x => x.entry_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_steps_users_updated_by_id",
                    column: x => x.updated_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
            });

        _ = migrationBuilder.CreateTable(
            name: "role_steps",
            schema: "workflow",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                step_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                role_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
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
                _ = table.PrimaryKey("pk_role_steps", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_role_steps_roles_role_id",
                    column: x => x.role_id,
                    principalSchema: "security",
                    principalTable: "roles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                _ = table.ForeignKey(
                    name: "fk_role_steps_users_entry_by_id",
                    column: x => x.entry_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_role_steps_users_updated_by_id",
                    column: x => x.updated_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_role_steps_work_flow_step_step_id",
                    column: x => x.step_id,
                    principalSchema: "workflow",
                    principalTable: "steps",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        _ = migrationBuilder.CreateTable(
            name: "step_actions",
            schema: "workflow",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                has_remarks = table.Column<bool>(type: "bit", nullable: false),
                has_document = table.Column<bool>(type: "bit", nullable: false),
                next_step_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                action_type = table.Column<int>(type: "int", nullable: false),
                step_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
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
                _ = table.PrimaryKey("pk_step_actions", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_step_actions_steps_step_id",
                    column: x => x.step_id,
                    principalSchema: "workflow",
                    principalTable: "steps",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_step_actions_users_entry_by_id",
                    column: x => x.entry_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_step_actions_users_updated_by_id",
                    column: x => x.updated_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_step_actions_work_flow_step_next_step_id",
                    column: x => x.next_step_id,
                    principalSchema: "workflow",
                    principalTable: "steps",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        _ = migrationBuilder.CreateTable(
            name: "user_steps",
            schema: "workflow",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                step_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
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
                _ = table.PrimaryKey("pk_user_steps", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_user_steps_users_entry_by_id",
                    column: x => x.entry_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_user_steps_users_updated_by_id",
                    column: x => x.updated_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_user_steps_users_user_id",
                    column: x => x.user_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                _ = table.ForeignKey(
                    name: "fk_user_steps_work_flow_step_step_id",
                    column: x => x.step_id,
                    principalSchema: "workflow",
                    principalTable: "steps",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        _ = migrationBuilder.CreateTable(
            name: "module_request_processing",
            schema: "workflow",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                action_by_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                action_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                action_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                forward_user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                remarks = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                module_request_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            },
            constraints: table =>
            {
                _ = table.PrimaryKey("pk_module_request_processing", x => x.id);
                _ = table.ForeignKey(
                    name: "fk_module_request_processing_module_requests_module_request_id",
                    column: x => x.module_request_id,
                    principalSchema: "workflow",
                    principalTable: "module_requests",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_module_request_processing_users_action_by_id",
                    column: x => x.action_by_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                _ = table.ForeignKey(
                    name: "fk_module_request_processing_users_forward_user_id",
                    column: x => x.forward_user_id,
                    principalSchema: "security",
                    principalTable: "users",
                    principalColumn: "id");
                _ = table.ForeignKey(
                    name: "fk_module_request_processing_work_flow_step_action_action_id",
                    column: x => x.action_id,
                    principalSchema: "workflow",
                    principalTable: "step_actions",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        _ = migrationBuilder.InsertData(
            schema: "security",
            table: "applications",
            columns: new[] { "id", "code", "desc", "name" },
            values: new object[,]
            {
                { new Guid("08af7fbe-ff9c-4d7a-a495-d96597f4a5da"), 3, "SIP Management", "SIPManagement" },
                { new Guid("360fda3b-b251-4ea1-ae81-a250fdbad0d3"), 2, "Transaction Management", "TranManagement" },
                { new Guid("4774e101-4520-4d28-9b89-d211b930ff57"), 10, "Closed Ended Mutual Fund", "ClosedEnd" },
                { new Guid("4db85d93-d0f7-4352-bde5-230a04da7a8a"), 9, "Open Ended Mutual Fund", "OpenEnd" },
                { new Guid("5ec9bac9-ca34-476f-9199-faa3a4d465d4"), 6, "Report", "Report" },
                { new Guid("89de1083-5d8b-401c-8914-7f6cc1363fdf"), 0, "Security", "Security" },
                { new Guid("a91d7c3d-170f-4437-8991-e2515cc8dd15"), 4, "Verification", "Verification" },
                { new Guid("cd9ea7a9-8ed8-4bc5-9387-7de29d3d2a32"), 7, "Utilities", "Utilities" },
                { new Guid("e19ef3c3-e151-4fc2-b668-790895994598"), 8, "Grievance", "Grievance" },
                { new Guid("edd2d802-c0a0-4d95-996c-2fd6632e63c9"), 5, "Setup", "Setup" },
                { new Guid("fdd7c968-47e9-44c8-8380-16be8e7ba2b7"), 1, "Workflow", "Workflow" }
            });

        _ = migrationBuilder.InsertData(
            schema: "common",
            table: "countries",
            columns: new[] { "id", "cd2", "cd3", "dial_code", "name" },
            values: new object[,]
            {
                { 1, "AF", "AFG", "93", "Afghanistan" },
                { 2, "AL", "ALB", "355", "Albania" },
                { 3, "DZ", "DZA", "213", "Algeria" },
                { 4, "AS", "ASM", "1-684", "American Samoa" },
                { 5, "AD", "AND", "376", "Andorra" },
                { 6, "AO", "AGO", "244", "Angola" },
                { 7, "AI", "AIA", "1-264", "Anguilla" },
                { 8, "AQ", "ATA", "672", "Antarctica" },
                { 9, "AG", "ATG", "1-268", "Antigua and Barbuda" },
                { 10, "AR", "ARG", "54", "Argentina" },
                { 11, "AM", "ARM", "374", "Armenia" },
                { 12, "AW", "ABW", "297", "Aruba" },
                { 13, "AU", "AUS", "61", "Australia" },
                { 14, "AT", "AUT", "43", "Austria" },
                { 15, "AZ", "AZE", "994", "Azerbaijan" },
                { 16, "BS", "BHS", "1-242", "Bahamas" },
                { 17, "BH", "BHR", "973", "Bahrain" },
                { 18, "BD", "BGD", "880", "Bangladesh" },
                { 19, "BB", "BRB", "1-246", "Barbados" },
                { 20, "BY", "BLR", "375", "Belarus" },
                { 21, "BE", "BEL", "32", "Belgium" },
                { 22, "BZ", "BLZ", "501", "Belize" },
                { 23, "BJ", "BEN", "229", "Benin" },
                { 24, "BM", "BMU", "1-441", "Bermuda" },
                { 25, "BT", "BTN", "975", "Bhutan" },
                { 26, "BO", "BOL", "591", "Bolivia" },
                { 27, "BA", "BIH", "387", "Bosnia and Herzegovina" },
                { 28, "BW", "BWA", "267", "Botswana" },
                { 29, "BR", "BRA", "55", "Brazil" },
                { 30, "IO", "IOT", "246", "British Indian Ocean Territory" },
                { 31, "VG", "VGB", "1-284", "British Virgin Islands" },
                { 32, "BN", "BRN", "673", "Brunei" },
                { 33, "BG", "BGR", "359", "Bulgaria" },
                { 34, "BF", "BFA", "226", "Burkina Faso" },
                { 35, "BI", "BDI", "257", "Burundi" },
                { 36, "KH", "KHM", "855", "Cambodia" },
                { 37, "CM", "CMR", "237", "Cameroon" },
                { 38, "CA", "CAN", "1", "Canada" },
                { 39, "CV", "CPV", "238", "Cape Verde" },
                { 40, "KY", "CYM", "1-345", "Cayman Islands" },
                { 41, "CF", "CAF", "236", "Central African Republic" },
                { 42, "TD", "TCD", "235", "Chad" },
                { 43, "CL", "CHL", "56", "Chile" },
                { 44, "CN", "CHN", "86", "China" },
                { 45, "CX", "CXR", "61", "Christmas Island" },
                { 46, "CC", "CCK", "61", "Cocos Islands" },
                { 47, "CO", "COL", "57", "Colombia" },
                { 48, "KM", "COM", "269", "Comoros" },
                { 49, "CK", "COK", "682", "Cook Islands" },
                { 50, "CR", "CRI", "506", "Costa Rica" },
                { 51, "HR", "HRV", "385", "Croatia" },
                { 52, "CU", "CUB", "53", "Cuba" },
                { 53, "CW", "CUW", "599", "Curacao" },
                { 54, "CY", "CYP", "357", "Cyprus" },
                { 55, "CZ", "CZE", "420", "Czech Republic" },
                { 56, "CD", "COD", "243", "Democratic Republic of the Congo" },
                { 57, "DK", "DNK", "45", "Denmark" },
                { 58, "DJ", "DJI", "253", "Djibouti" },
                { 59, "DM", "DMA", "1-767", "Dominica" },
                { 60, "DO", "DOM", "1-809, 1-829, 1-849", "Dominican Republic" },
                { 61, "TL", "TLS", "670", "East Timor" },
                { 62, "EC", "ECU", "593", "Ecuador" },
                { 63, "EG", "EGY", "20", "Egypt" },
                { 64, "SV", "SLV", "503", "El Salvador" },
                { 65, "GQ", "GNQ", "240", "Equatorial Guinea" },
                { 66, "ER", "ERI", "291", "Eritrea" },
                { 67, "EE", "EST", "372", "Estonia" },
                { 68, "ET", "ETH", "251", "Ethiopia" },
                { 69, "FK", "FLK", "500", "Falkland Islands" },
                { 70, "FO", "FRO", "298", "Faroe Islands" },
                { 71, "FJ", "FJI", "679", "Fiji" },
                { 72, "FI", "FIN", "358", "Finland" },
                { 73, "FR", "FRA", "33", "France" },
                { 74, "PF", "PYF", "689", "French Polynesia" },
                { 75, "GA", "GAB", "241", "Gabon" },
                { 76, "GM", "GMB", "220", "Gambia" },
                { 77, "GE", "GEO", "995", "Georgia" },
                { 78, "DE", "DEU", "49", "Germany" },
                { 79, "GH", "GHA", "233", "Ghana" },
                { 80, "GI", "GIB", "350", "Gibraltar" },
                { 81, "GR", "GRC", "30", "Greece" },
                { 82, "GL", "GRL", "299", "Greenland" },
                { 83, "GD", "GRD", "1-473", "Grenada" },
                { 84, "GU", "GUM", "1-671", "Guam" },
                { 85, "GT", "GTM", "502", "Guatemala" },
                { 86, "GG", "GGY", "44-1481", "Guernsey" },
                { 87, "GN", "GIN", "224", "Guinea" },
                { 88, "GW", "GNB", "245", "Guinea-Bissau" },
                { 89, "GY", "GUY", "592", "Guyana" },
                { 90, "HT", "HTI", "509", "Haiti" },
                { 91, "HN", "HND", "504", "Honduras" },
                { 92, "HK", "HKG", "852", "Hong Kong" },
                { 93, "HU", "HUN", "36", "Hungary" },
                { 94, "IS", "ISL", "354", "Iceland" },
                { 95, "IN", "IND", "91", "India" },
                { 96, "ID", "IDN", "62", "Indonesia" },
                { 97, "IR", "IRN", "98", "Iran" },
                { 98, "IQ", "IRQ", "964", "Iraq" },
                { 99, "IE", "IRL", "353", "Ireland" },
                { 100, "IM", "IMN", "44-1624", "Isle of Man" },
                { 101, "IL", "ISR", "972", "Israel" },
                { 102, "IT", "ITA", "39", "Italy" },
                { 103, "CI", "CIV", "225", "Ivory Coast" },
                { 104, "JM", "JAM", "1-876", "Jamaica" },
                { 105, "JP", "JPN", "81", "Japan" },
                { 106, "JE", "JEY", "44-1534", "Jersey" },
                { 107, "JO", "JOR", "962", "Jordan" },
                { 108, "KZ", "KAZ", "7", "Kazakhstan" },
                { 109, "KE", "KEN", "254", "Kenya" },
                { 110, "KI", "KIR", "686", "Kiribati" },
                { 111, "XK", "XKX", "383", "Kosovo" },
                { 112, "KW", "KWT", "965", "Kuwait" },
                { 113, "KG", "KGZ", "996", "Kyrgyzstan" },
                { 114, "LA", "LAO", "856", "Laos" },
                { 115, "LV", "LVA", "371", "Latvia" },
                { 116, "LB", "LBN", "961", "Lebanon" },
                { 117, "LS", "LSO", "266", "Lesotho" },
                { 118, "LR", "LBR", "231", "Liberia" },
                { 119, "LY", "LBY", "218", "Libya" },
                { 120, "LI", "LIE", "423", "Liechtenstein" },
                { 121, "LT", "LTU", "370", "Lithuania" },
                { 122, "LU", "LUX", "352", "Luxembourg" },
                { 123, "MO", "MAC", "853", "Macau" },
                { 124, "MK", "MKD", "389", "Macedonia" },
                { 125, "MG", "MDG", "261", "Madagascar" },
                { 126, "MW", "MWI", "265", "Malawi" },
                { 127, "MY", "MYS", "60", "Malaysia" },
                { 128, "MV", "MDV", "960", "Maldives" },
                { 129, "ML", "MLI", "223", "Mali" },
                { 130, "MT", "MLT", "356", "Malta" },
                { 131, "MH", "MHL", "692", "Marshall Islands" },
                { 132, "MR", "MRT", "222", "Mauritania" },
                { 133, "MU", "MUS", "230", "Mauritius" },
                { 134, "YT", "MYT", "262", "Mayotte" },
                { 135, "MX", "MEX", "52", "Mexico" },
                { 136, "FM", "FSM", "691", "Micronesia" },
                { 137, "MD", "MDA", "373", "Moldova" },
                { 138, "MC", "MCO", "377", "Monaco" },
                { 139, "MN", "MNG", "976", "Mongolia" },
                { 140, "ME", "MNE", "382", "Montenegro" },
                { 141, "MS", "MSR", "1-664", "Montserrat" },
                { 142, "MA", "MAR", "212", "Morocco" },
                { 143, "MZ", "MOZ", "258", "Mozambique" },
                { 144, "MM", "MMR", "95", "Myanmar" },
                { 145, "NA", "NAM", "264", "Namibia" },
                { 146, "NR", "NRU", "674", "Nauru" },
                { 147, "NP", "NPL", "977", "Nepal" },
                { 148, "NL", "NLD", "31", "Netherlands" },
                { 149, "AN", "ANT", "599", "Netherlands Antilles" },
                { 150, "NC", "NCL", "687", "New Caledonia" },
                { 151, "NZ", "NZL", "64", "New Zealand" },
                { 152, "NI", "NIC", "505", "Nicaragua" },
                { 153, "NE", "NER", "227", "Niger" },
                { 154, "NG", "NGA", "234", "Nigeria" },
                { 155, "NU", "NIU", "683", "Niue" },
                { 156, "KP", "PRK", "850", "North Korea" },
                { 157, "MP", "MNP", "1-670", "Northern Mariana Islands" },
                { 158, "NO", "NOR", "47", "Norway" },
                { 159, "OM", "OMN", "968", "Oman" },
                { 160, "PK", "PAK", "92", "Pakistan" },
                { 161, "PW", "PLW", "680", "Palau" },
                { 162, "PS", "PSE", "970", "Palestine" },
                { 163, "PA", "PAN", "507", "Panama" },
                { 164, "PG", "PNG", "675", "Papua New Guinea" },
                { 165, "PY", "PRY", "595", "Paraguay" },
                { 166, "PE", "PER", "51", "Peru" },
                { 167, "PH", "PHL", "63", "Philippines" },
                { 168, "PN", "PCN", "64", "Pitcairn" },
                { 169, "PL", "POL", "48", "Poland" },
                { 170, "PT", "PRT", "351", "Portugal" },
                { 171, "PR", "PRI", "1-787, 1-939", "Puerto Rico" },
                { 172, "QA", "QAT", "974", "Qatar" },
                { 173, "CG", "COG", "242", "Republic of the Congo" },
                { 174, "RE", "REU", "262", "Reunion" },
                { 175, "RO", "ROU", "40", "Romania" },
                { 176, "RU", "RUS", "7", "Russia" },
                { 177, "RW", "RWA", "250", "Rwanda" },
                { 178, "BL", "BLM", "590", "Saint Barthelemy" },
                { 179, "SH", "SHN", "290", "Saint Helena" },
                { 180, "KN", "KNA", "1-869", "Saint Kitts and Nevis" },
                { 181, "LC", "LCA", "1-758", "Saint Lucia" },
                { 182, "MF", "MAF", "590", "Saint Martin" },
                { 183, "PM", "SPM", "508", "Saint Pierre and Miquelon" },
                { 184, "VC", "VCT", "1-784", "Saint Vincent and the Grenadines" },
                { 185, "WS", "WSM", "685", "Samoa" },
                { 186, "SM", "SMR", "378", "San Marino" },
                { 187, "ST", "STP", "239", "Sao Tome and Principe" },
                { 188, "SA", "SAU", "966", "Saudi Arabia" },
                { 189, "SN", "SEN", "221", "Senegal" },
                { 190, "RS", "SRB", "381", "Serbia" },
                { 191, "SC", "SYC", "248", "Seychelles" },
                { 192, "SL", "SLE", "232", "Sierra Leone" },
                { 193, "SG", "SGP", "65", "Singapore" },
                { 194, "SX", "SXM", "1-721", "Sint Maarten" },
                { 195, "SK", "SVK", "421", "Slovakia" },
                { 196, "SI", "SVN", "386", "Slovenia" },
                { 197, "SB", "SLB", "677", "Solomon Islands" },
                { 198, "SO", "SOM", "252", "Somalia" },
                { 199, "ZA", "ZAF", "27", "South Africa" },
                { 200, "KR", "KOR", "82", "South Korea" },
                { 201, "SS", "SSD", "211", "South Sudan" },
                { 202, "ES", "ESP", "34", "Spain" },
                { 203, "LK", "LKA", "94", "Sri Lanka" },
                { 204, "SD", "SDN", "249", "Sudan" },
                { 205, "SR", "SUR", "597", "Suriname" },
                { 206, "SJ", "SJM", "47", "Svalbard and Jan Mayen" },
                { 207, "SZ", "SWZ", "268", "Swaziland" },
                { 208, "SE", "SWE", "46", "Sweden" },
                { 209, "CH", "CHE", "41", "Switzerland" },
                { 210, "SY", "SYR", "963", "Syria" },
                { 211, "TW", "TWN", "886", "Taiwan" },
                { 212, "TJ", "TJK", "992", "Tajikistan" },
                { 213, "TZ", "TZA", "255", "Tanzania" },
                { 214, "TH", "THA", "66", "Thailand" },
                { 215, "TG", "TGO", "228", "Togo" },
                { 216, "TK", "TKL", "690", "Tokelau" },
                { 217, "TO", "TON", "676", "Tonga" },
                { 218, "TT", "TTO", "1-868", "Trinidad and Tobago" },
                { 219, "TN", "TUN", "216", "Tunisia" },
                { 220, "TR", "TUR", "90", "Turkey" },
                { 221, "TM", "TKM", "993", "Turkmenistan" },
                { 222, "TC", "TCA", "1-649", "Turks and Caicos Islands" },
                { 223, "TV", "TUV", "688", "Tuvalu" },
                { 224, "VI", "VIR", "1-340", "U.S. Virgin Islands" },
                { 225, "UG", "UGA", "256", "Uganda" },
                { 226, "UA", "UKR", "380", "Ukraine" },
                { 227, "AE", "ARE", "971", "United Arab Emirates" },
                { 228, "GB", "GBR", "44", "United Kingdom" },
                { 229, "US", "USA", "1", "United States" },
                { 230, "UY", "URY", "598", "Uruguay" },
                { 231, "UZ", "UZB", "998", "Uzbekistan" },
                { 232, "VU", "VUT", "678", "Vanuatu" },
                { 233, "VA", "VAT", "379", "Vatican" },
                { 234, "VE", "VEN", "58", "Venezuela" },
                { 235, "VN", "VNM", "84", "Vietnam" },
                { 236, "WF", "WLF", "681", "Wallis and Futuna" },
                { 237, "EH", "ESH", "212", "Western Sahara" },
                { 238, "YE", "YEM", "967", "Yemen" },
                { 239, "ZM", "ZMB", "260", "Zambia" },
                { 240, "ZW", "ZWE", "263", "Zimbabwe" }
            });

        _ = migrationBuilder.InsertData(
            schema: "security",
            table: "menus",
            columns: new[] { "id", "active", "color", "icon", "menu_id", "menu_text", "order_no", "parent_id", "tool_tip", "url" },
            values: new object[,]
            {
                { new Guid("11cccec7-3515-4d60-99f6-2a1e7a91bfe5"), true, "blue", "FaUsers", null, "Customer Management", 3, null, "Customer Management", null },
                { new Guid("619c4866-af0a-486f-87c8-58dead9af91f"), true, "green", "FaMoneyCheckDollar", null, "Transaction Management", 2, null, "Transaction Management", null },
                { new Guid("6f19e108-0047-474b-af6e-a061b937540a"), true, "green", "FaListCheck", null, "Verification", 5, null, "Verification", "/verification" },
                { new Guid("9a71e39c-1e80-423e-9d87-16586687575f"), true, "red", "FaShieldHalved", null, "Security", 1, null, "Security", null },
                { new Guid("b17f7d22-e517-4980-b19d-9fac5fb3120e"), false, "blue", "FaGears", null, "Workflow", 4, null, "Workflow", null },
                { new Guid("bf7aef37-ac82-48c6-a02c-a793fafb34be"), true, "orange", "FaGears", null, "Setup", 6, null, "Setup", null },
                { new Guid("032066f9-8df4-4081-93cf-11dea614ec4d"), true, "blue", "FaShop", null, "Collection Center Setup", 2, new Guid("bf7aef37-ac82-48c6-a02c-a793fafb34be"), "Collection Center Setup", "/setup/agent-setup" },
                { new Guid("25328828-2c74-4acc-8664-b1be37badf37"), true, "blue", "FaUserSlash", null, "SIP Cancellation", 5, new Guid("11cccec7-3515-4d60-99f6-2a1e7a91bfe5"), "SIP Cancellation", "/customer-management/sip-cancellation" },
                { new Guid("36f80f0d-b57f-43ff-b221-3379f5f0e5b9"), true, "blue", "FaHandHoldingDolalr", null, "Unit Redemption", 3, new Guid("619c4866-af0a-486f-87c8-58dead9af91f"), "Unit Redemption", "/tran-management/unit-redemption" },
                { new Guid("37878e39-c706-427e-bc86-0e7d13c76665"), true, "blue", "FaUserGear", null, "User Role", 2, new Guid("9a71e39c-1e80-423e-9d87-16586687575f"), "Role for User Management", "/security/user-role" },
                { new Guid("45bda341-5e70-495c-aecd-075efef1885b"), true, "blue", "FaUsersGear", null, "Collection Center Role", 1, new Guid("9a71e39c-1e80-423e-9d87-16586687575f"), "Role for Collection and Distribution Center Management", "/security/agent-role" },
                { new Guid("4ce7e6ee-322f-4537-98dc-db4eef5d1c82"), true, "blue", "FaCoins", null, "SIP Purchase", 2, new Guid("619c4866-af0a-486f-87c8-58dead9af91f"), "SIP Installment Payment", "/tran-management/sip-purchase" },
                { new Guid("55c5661b-62b7-425d-97ab-5a85810deca1"), true, "blue", "FaBuilding", null, "Company Setup", 1, new Guid("bf7aef37-ac82-48c6-a02c-a793fafb34be"), "Company Setup", "/setup/company-setup" },
                { new Guid("5f35399e-05b3-42f1-8548-ab31b8cb731c"), true, "blue", "FaUser", null, "User", 3, new Guid("9a71e39c-1e80-423e-9d87-16586687575f"), "User Management", "/security/user" },
                { new Guid("937abe6b-437d-436a-9391-36dc69b21a9c"), true, "blue", "FaDollarSign", null, "Unit Purchase", 1, new Guid("619c4866-af0a-486f-87c8-58dead9af91f"), "Unit Purchase", "/tran-management/unit-purchase" },
                { new Guid("96a3cd02-9109-4a7e-8307-31a647f5058d"), true, "blue", "FaCube", null, "Scheme Setup", 3, new Guid("bf7aef37-ac82-48c6-a02c-a793fafb34be"), "Scheme Setup", "/setup/scheme-setup" },
                { new Guid("a3dfdfe2-614d-4ccd-af89-41371aad2aff"), true, "blue", "FaSlider", null, "Scheme Parameter", 5, new Guid("bf7aef37-ac82-48c6-a02c-a793fafb34be"), "Scheme Parameter", "/setup/scheme-parameter" },
                { new Guid("b8b915d9-0f4f-4782-b476-c00735210d6f"), true, "blue", "FaIdCard", null, "KYC", 1, new Guid("11cccec7-3515-4d60-99f6-2a1e7a91bfe5"), "KYC", "/customer-management/kyc" },
                { new Guid("c30b1a5d-008f-4962-9412-98d6545dcb23"), true, "blue", "FaPiggyBank", null, "SIP Registration", 2, new Guid("11cccec7-3515-4d60-99f6-2a1e7a91bfe5"), "SIP Registration", "/customer-management/sip-registration" },
                { new Guid("d5a888fe-9cba-4cbf-af20-34744c3196da"), true, "blue", "FaFileInvoiceDollar", null, "Scheme Charge", 4, new Guid("bf7aef37-ac82-48c6-a02c-a793fafb34be"), "Scheme Charge", "/setup/scheme-charge" },
                { new Guid("e62410ef-7b40-4df1-9b06-2286927b3567"), true, "blue", "FaSackDollar", null, "Fund Collection", 4, new Guid("11cccec7-3515-4d60-99f6-2a1e7a91bfe5"), "Fund Collection", "/customer-management/fund-collection" },
                { new Guid("f413d6cf-dc5f-46b5-867f-0cef19b25323"), true, "blue", "FaUserPen", null, "SIP Amendment", 3, new Guid("11cccec7-3515-4d60-99f6-2a1e7a91bfe5"), "SIP Amendment", "/customer-management/sip-amendment" }
            });

        _ = migrationBuilder.InsertData(
            schema: "security",
            table: "modules",
            columns: new[] { "id", "application_id", "code", "description", "from_date", "menu_id", "module_id", "name", "to_date" },
            values: new object[] { new Guid("050aec59-e40b-423b-8b66-91d6f7036365"), new Guid("a91d7c3d-170f-4437-8991-e2515cc8dd15"), 12, "Verification", new DateTime(2024, 6, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("6f19e108-0047-474b-af6e-a061b937540a"), null, "Verification", null });

        _ = migrationBuilder.InsertData(
            schema: "common",
            table: "provinces",
            columns: new[] { "id", "country_id", "name" },
            values: new object[,]
            {
                { 1, 147, "Koshi Province" },
                { 2, 147, "Madhesh Province" },
                { 3, 147, "Bagmati Province" },
                { 4, 147, "Gandaki Province" },
                { 5, 147, "Lumbini Province" },
                { 6, 147, "Karnali Province" },
                { 7, 147, "Sudurpaschim Province" }
            });

        _ = migrationBuilder.InsertData(
            schema: "security",
            table: "modules",
            columns: new[] { "id", "application_id", "code", "description", "from_date", "menu_id", "module_id", "name", "to_date" },
            values: new object[,]
            {
                { new Guid("0e6a553c-8d8a-4ac8-83b7-0c599b632855"), new Guid("360fda3b-b251-4ea1-ae81-a250fdbad0d3"), 7, "Unit Redemption", new DateTime(2024, 6, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("36f80f0d-b57f-43ff-b221-3379f5f0e5b9"), null, "UnitRedemption", null },
                { new Guid("38412364-bbe7-45a1-b7f0-c531b137461f"), new Guid("08af7fbe-ff9c-4d7a-a495-d96597f4a5da"), 8, "SIP Registration", new DateTime(2024, 6, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("c30b1a5d-008f-4962-9412-98d6545dcb23"), null, "SIPRegistration", null },
                { new Guid("4358afbe-f510-4fd8-a43a-42c4e89ee234"), new Guid("edd2d802-c0a0-4d95-996c-2fd6632e63c9"), 16, "Scheme Charge Setup", new DateTime(2024, 6, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("d5a888fe-9cba-4cbf-af20-34744c3196da"), null, "SchemeChargeSetup", null },
                { new Guid("498f56f2-35ad-4af3-820f-612a9a8c5260"), new Guid("edd2d802-c0a0-4d95-996c-2fd6632e63c9"), 15, "Scheme Setup", new DateTime(2024, 6, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("96a3cd02-9109-4a7e-8307-31a647f5058d"), null, "SchemeSetup", null },
                { new Guid("5dfb5688-89f5-43d6-afa2-678e35d63acd"), new Guid("08af7fbe-ff9c-4d7a-a495-d96597f4a5da"), 11, "SIP Cancellation", new DateTime(2024, 6, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("25328828-2c74-4acc-8664-b1be37badf37"), null, "SIPCancellation", null },
                { new Guid("642cfbab-b85b-4bb0-84b3-9e65f31e575f"), new Guid("08af7fbe-ff9c-4d7a-a495-d96597f4a5da"), 10, "Fund Collection", new DateTime(2024, 6, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("e62410ef-7b40-4df1-9b06-2286927b3567"), null, "FundCollection", null },
                { new Guid("65d5de5a-3b73-4e45-8775-1b3d6f144268"), new Guid("89de1083-5d8b-401c-8914-7f6cc1363fdf"), 2, "User", new DateTime(2024, 6, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("5f35399e-05b3-42f1-8548-ab31b8cb731c"), null, "User", null },
                { new Guid("7374d8e1-b27f-4129-976e-4ac6ef3aaca5"), new Guid("360fda3b-b251-4ea1-ae81-a250fdbad0d3"), 6, "SIP Purchase", new DateTime(2024, 6, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("4ce7e6ee-322f-4537-98dc-db4eef5d1c82"), null, "SIPPurchase", null },
                { new Guid("7b31fc76-ceaf-44aa-9bf0-7f82cbf57795"), new Guid("08af7fbe-ff9c-4d7a-a495-d96597f4a5da"), 9, "SIP Amendment", new DateTime(2024, 6, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("f413d6cf-dc5f-46b5-867f-0cef19b25323"), null, "SIPAmendment", null },
                { new Guid("9d1f9141-1df7-4b9b-aee4-2452be5ec4af"), new Guid("89de1083-5d8b-401c-8914-7f6cc1363fdf"), 3, "KYC", new DateTime(2024, 6, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("b8b915d9-0f4f-4782-b476-c00735210d6f"), null, "KYC", null },
                { new Guid("a405fb8c-4ce3-46be-bcbf-afdbf8d2a68c"), new Guid("edd2d802-c0a0-4d95-996c-2fd6632e63c9"), 17, "Scheme Parameter Setup", new DateTime(2024, 6, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("a3dfdfe2-614d-4ccd-af89-41371aad2aff"), null, "SchemeParamSetup", null },
                { new Guid("ba51d83f-8c02-4fb5-922f-650b945b79b2"), new Guid("89de1083-5d8b-401c-8914-7f6cc1363fdf"), 1, "User Role", new DateTime(2024, 6, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("37878e39-c706-427e-bc86-0e7d13c76665"), null, "UserRole", null },
                { new Guid("bac691df-54d0-43cc-936c-18e973870dff"), new Guid("edd2d802-c0a0-4d95-996c-2fd6632e63c9"), 14, "Agent Setup", new DateTime(2024, 6, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("032066f9-8df4-4081-93cf-11dea614ec4d"), null, "AgentSetup", null },
                { new Guid("c58b1b7d-544c-4db4-9e08-fbd4ebe026a8"), new Guid("360fda3b-b251-4ea1-ae81-a250fdbad0d3"), 5, "Unit Purchase", new DateTime(2024, 6, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("937abe6b-437d-436a-9391-36dc69b21a9c"), null, "UnitPurchase", null },
                { new Guid("cff04689-d991-44cf-8db7-442804fc04dd"), new Guid("edd2d802-c0a0-4d95-996c-2fd6632e63c9"), 13, "Company Setup", new DateTime(2024, 6, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("55c5661b-62b7-425d-97ab-5a85810deca1"), null, "CompanySetup", null },
                { new Guid("e3c916fb-608f-42b3-87db-1c46ae5b5148"), new Guid("89de1083-5d8b-401c-8914-7f6cc1363fdf"), 0, "Collection Center Role", new DateTime(2024, 6, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("45bda341-5e70-495c-aecd-075efef1885b"), null, "AgentRole", null }
            });

        _ = migrationBuilder.InsertData(
            schema: "common",
            table: "municipalities",
            columns: new[] { "id", "name", "province_id" },
            values: new object[,]
            {
                { 401, "Bardaghat Municipality", 5 },
                { 402, "Bulingtar Rural Municipality", 4 },
                { 403, "Madhyabindu Municipality", 4 },
                { 404, "Ramgram Municipality", 5 },
                { 405, "Binayee Triveni Rural Municipality", 4 },
                { 406, "Sunwal Municipality", 5 },
                { 407, "Hupsekot Rural Municipality", 4 },
                { 408, "Omsatiya Rural Municipality", 5 },
                { 409, "Kotahimai Rural Municipality", 5 },
                { 410, "Gaidahawa Rural Municipality", 5 },
                { 411, "Tillotama Municipality", 5 },
                { 412, "Devdaha Municipality", 5 },
                { 413, "Marchawari Rural Municipality", 5 },
                { 414, "Mayadevi Rural Municipality", 5 },
                { 415, "Rohini Rural Municipality", 5 },
                { 416, "Sudhdhodhan Rural Municipality", 5 },
                { 417, "Sammarimai Rural Municipality", 5 },
                { 418, "Siddharthanagar Municipality", 5 },
                { 419, "Siyari Rural Municipality", 5 },
                { 420, "Kapilvastu Municipality", 5 },
                { 421, "Krishnanagar Municipality", 5 },
                { 422, "Banganga Municipality", 5 },
                { 423, "Buddhabhumi Municipality", 5 },
                { 424, "Mayadevi Rural Municipality", 5 },
                { 425, "Yashodhara Rural Municipality", 5 },
                { 426, "Bijayanagar Rural Municipality", 5 },
                { 427, "Sudhodhan Rural Municipality", 5 },
                { 428, "Gharapjhong Rural Municipality", 4 },
                { 429, "Thasang Rural Municipality", 4 },
                { 430, "Barha Gaun Muktikshetra Rural Municipality", 4 },
                { 431, "Lomanthang Rural Municipality", 4 },
                { 432, "Annapurna Rural Municipality", 4 },
                { 433, "Beni Municipality", 4 },
                { 434, "Mangala Rural Municipality", 4 },
                { 435, "Malika Rural Municipality", 4 },
                { 436, "Kanthekhola Rural Municipality", 4 },
                { 437, "Byas Municipality", 4 },
                { 438, "Shuklagandaki Municipality", 4 },
                { 439, "Arjunchaupari Rural Municipality", 4 },
                { 440, "Aandhikhola Rural Municipality", 4 },
                { 441, "Kaligandagi Rural Municipality", 4 },
                { 442, "Galyang Municipality", 4 },
                { 443, "Chapakot Municipality", 4 },
                { 444, "Putalibazar Municipality", 4 },
                { 445, "Phedikhola Rural Municipality", 4 },
                { 446, "Bhirkot Municipality", 4 },
                { 447, "Waling Municipality", 4 },
                { 448, "Biruwa Rural Municipality", 4 },
                { 449, "Harinas Rural Municipality", 4 },
                { 450, "Isma Rural Municipality", 5 },
                { 451, "Kaligandaki Rural Municipality", 5 },
                { 452, "Gulmidarbar Rural Municipality", 5 },
                { 453, "Chandrakot Rural Municipality", 5 },
                { 454, "Chatrakot Rural Municipality", 5 },
                { 455, "Dhurkot Rural Municipality", 5 },
                { 456, "Madane Rural Municipality", 5 },
                { 457, "Malika Rural Municipality", 5 },
                { 458, "Musikot Municipality", 5 },
                { 459, "Ruru Rural Municipality", 5 },
                { 460, "Resunga Municipality", 5 },
                { 461, "Satyawati Rural Municipality", 5 },
                { 462, "Tinau Rural Municipality", 5 },
                { 463, "Nisdi Rural Municipality", 5 },
                { 464, "Purbakhola Rural Municipality", 5 },
                { 465, "Bagnaskali Rural Municipality", 5 },
                { 466, "Mathagadhi Rural Municipality", 5 },
                { 467, "Rambha Rural Municipality", 5 },
                { 468, "Rampur Municipality", 5 },
                { 469, "Ribdikot Rural Municipality", 5 },
                { 470, "Rainadevi Chhahara Rural Municipality", 5 },
                { 471, "Chhatradev Rural Municipality", 5 },
                { 472, "Panini Rural Municipality", 5 },
                { 473, "Bhumikasthan Municipality", 5 },
                { 474, "Malarani Rural Municipality", 5 },
                { 475, "Sandhikharka Municipality", 5 },
                { 476, "Sitganga Municipality", 5 },
                { 477, "Kawasoti Municipality", 4 },
                { 478, "Gaidakot Municipality", 4 },
                { 479, "Tribenisusta Rural Municipality", 5 },
                { 480, "Devchuli Municipality", 4 },
                { 481, "Palhi Nandan Rural Municipality", 5 },
                { 482, "Pratappur Rural Municipality", 5 },
                { 483, "Galkot Municipality", 4 },
                { 484, "Jaimuni Municipality", 4 },
                { 485, "Dhorpatan Municipality", 4 },
                { 486, "Taman Khola Rural Municipality", 4 },
                { 487, "Tara Khola Rural Municipality", 4 },
                { 488, "Nisikhola Rural Municipality", 4 },
                { 489, "Baglung Municipality", 4 },
                { 490, "Badigad Rural Municipality", 4 },
                { 491, "Kushma Municipality", 4 },
                { 492, "Jaljala Rural Municipality", 4 },
                { 493, "Painyu Rural Municipality", 4 },
                { 494, "Phalebas Municipality", 4 },
                { 495, "Modi Rural Municipality", 4 },
                { 496, "Bihadi Rural Municipality", 4 },
                { 497, "Putha Uttarganga Rural Municipality", 5 },
                { 498, "Sisne Rural Municipality", 5 },
                { 499, "Thawang Rural Municipality", 5 },
                { 500, "Duikholi Rural Municipality", 5 },
                { 501, "Madi Rural Municipality", 5 },
                { 502, "Runtigadi Rural Municipality", 5 },
                { 503, "Lungri Rural Municipality", 5 },
                { 504, "Sukidaha Rural Municipality", 5 },
                { 505, "Sunchhahari Rural Municipality", 5 },
                { 506, "Ayirabati Rural Municipality", 5 },
                { 507, "Gaumukhi Rural Municipality", 5 },
                { 508, "Jhimruk Rural Municipality", 5 },
                { 509, "Pyuthan Municipality", 5 },
                { 510, "Mallarani Rural Municipality", 5 },
                { 511, "Mandavi Rural Municipality", 5 },
                { 512, "Sarumarani Rural Municipality", 5 },
                { 513, "Kapurkot Rural Municipality", 6 },
                { 514, "Kalimati Rural Municipality", 6 },
                { 515, "Kumakh Malika Rural Municipality", 6 },
                { 516, "Dhorchaur Rural Municipality", 6 },
                { 517, "Tribeni Rural Municipality", 6 },
                { 518, "Darma Rural Municipality", 6 },
                { 519, "Bangad Kupinde Municipality", 6 },
                { 520, "Sharada Mun Municipality", 6 },
                { 521, "Gadhawa Rural Municipality", 5 },
                { 522, "Ghorahi Sub Metropolitan", 5 },
                { 523, "Duduwa Rural Municipality", 5 },
                { 524, "Narainapur Rural Municipality", 5 },
                { 525, "Nepalganj Sub Metropolitan", 5 },
                { 526, "Raptisonari Rural Municipality", 5 },
                { 527, "Gulariya Municipality", 5 },
                { 528, "Geruwa Rural Municipality", 5 },
                { 529, "Thakurbaba Municipality", 5 },
                { 530, "Barbardiya Municipality", 5 },
                { 531, "Bansagadhi Municipality", 5 },
                { 532, "Aathrai Tribeni Rural Municipality", 1 },
                { 533, "Phaktanglung Rural Municipality", 1 },
                { 534, "Phungling Municipality", 1 },
                { 535, "Mikwakhola Rural Municipality", 1 },
                { 536, "Meringden Rural Municipality", 1 },
                { 537, "Maiwakhola Rural Municipality", 1 },
                { 538, "Yangwarak Rural Municipality", 1 },
                { 539, "Sidingba Rural Municipality", 1 },
                { 540, "Sirijangha Rural Municipality", 1 },
                { 541, "Kummayak Rural Municipality", 1 },
                { 542, "Tumbewa Rural Municipality", 1 },
                { 543, "Falelung Rural Municipality", 1 },
                { 544, "Falgunanda Rural Municipality", 1 },
                { 545, "Phidim Municipality", 1 },
                { 546, "Miklajung Rural Municipality", 1 },
                { 547, "Yangwarak Rural Municipality", 1 },
                { 548, "Hilihang Rural Municipality", 1 },
                { 549, "Illam Municipality", 1 },
                { 550, "Chulachuli Rural Municipality", 1 },
                { 551, "Deumai Municipality", 1 },
                { 552, "Fakphokthum Rural Municipality", 1 },
                { 553, "Mai Municipality", 1 },
                { 554, "Maijogmai Rural Municipality", 1 },
                { 555, "Mangsebung Rural Municipality", 1 },
                { 556, "Rong Rural Municipality", 1 },
                { 557, "Sandakpur Rural Municipality", 1 },
                { 558, "Suryodaya Municipality", 1 },
                { 559, "Arjundhara Municipality", 1 },
                { 560, "Kachankawal Rural Municipality", 1 },
                { 561, "Kamal Rural Municipality", 1 },
                { 562, "Gauradhaha Municipality", 1 },
                { 563, "Gauriganj Rural Municipality", 1 },
                { 564, "Damak Municipality", 1 },
                { 565, "Barhadashi Rural Municipality", 1 },
                { 566, "Buddhashanti Rural Municipality", 1 },
                { 567, "Mechinagar Municipality", 1 },
                { 568, "Birtamod Municipality", 1 },
                { 569, "Shivasataxi Municipality", 1 },
                { 570, "Haldibari Rural Municipality", 1 },
                { 571, "Chichila Rural Municipality", 1 },
                { 572, "Chainpur Municipality", 1 },
                { 573, "Dharmadevi Municipality", 1 },
                { 574, "Madhuwan Municipality", 5 },
                { 575, "Rajapur Municipality", 5 },
                { 576, "Chhededaha Rural Municipality", 7 },
                { 577, "Tribeni Municipality", 7 },
                { 578, "Pandav Gupha Rural Municipality", 7 },
                { 579, "Budhiganga Municipality", 7 },
                { 580, "Budhinanda Municipality", 7 },
                { 581, "Swami Kartik Rural Municipality", 7 },
                { 582, "Kamalbazar Municipality", 7 },
                { 583, "Chaurpati Rural Municipality", 7 },
                { 584, "Dhakari Rural Municipality", 7 },
                { 585, "Turmakhad Rural Municipality", 7 },
                { 586, "Mangalsen Municipality", 7 },
                { 587, "Mellekh Rural Municipality", 7 },
                { 588, "Ramaroshan Rural Municipality", 7 },
                { 589, "Sanphebagar Municipality", 7 },
                { 590, "Kedarseu Rural Municipality", 7 },
                { 591, "Khaptadchhanna Rural Municipality", 7 },
                { 592, "Chabispathivera Rural Municipality", 7 },
                { 593, "Talkot Rural Municipality", 7 },
                { 594, "Thalara Rural Municipality", 7 },
                { 595, "Durgathali Rural Municipality", 7 }
            });

        _ = migrationBuilder.CreateIndex(
            name: "ix_agent_roles_agent_id",
            schema: "security",
            table: "agent_roles",
            column: "agent_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_agent_roles_entry_by_id",
            schema: "security",
            table: "agent_roles",
            column: "entry_by_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_agent_roles_role_id",
            schema: "security",
            table: "agent_roles",
            column: "role_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_agent_roles_updated_by_id",
            schema: "security",
            table: "agent_roles",
            column: "updated_by_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_agents_company_id",
            schema: "security",
            table: "agents",
            column: "company_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_agents_entry_by_id",
            schema: "security",
            table: "agents",
            column: "entry_by_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_agents_referral_code",
            schema: "security",
            table: "agents",
            column: "referral_code",
            unique: true,
            filter: "[referral_code] IS NOT NULL");

        _ = migrationBuilder.CreateIndex(
            name: "ix_agents_role_id",
            schema: "security",
            table: "agents",
            column: "role_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_agents_updated_by_id",
            schema: "security",
            table: "agents",
            column: "updated_by_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_applications_name",
            schema: "security",
            table: "applications",
            column: "name",
            unique: true);

        _ = migrationBuilder.CreateIndex(
            name: "ix_asp_net_user_roles_role_id",
            table: "AspNetUserRoles",
            column: "role_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_branch_roles_branch_id",
            schema: "security",
            table: "branch_roles",
            column: "branch_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_branch_roles_entry_by_id",
            schema: "security",
            table: "branch_roles",
            column: "entry_by_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_branch_roles_role_id",
            schema: "security",
            table: "branch_roles",
            column: "role_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_branch_roles_updated_by_id",
            schema: "security",
            table: "branch_roles",
            column: "updated_by_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_branch_users_branch_id",
            schema: "security",
            table: "branch_users",
            column: "branch_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_branch_users_user_id",
            schema: "security",
            table: "branch_users",
            column: "user_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_branches_agent_id",
            schema: "security",
            table: "branches",
            column: "agent_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_branches_entry_by_id",
            schema: "security",
            table: "branches",
            column: "entry_by_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_branches_role_id",
            schema: "security",
            table: "branches",
            column: "role_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_branches_updated_by_id",
            schema: "security",
            table: "branches",
            column: "updated_by_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_company_roles_company_id",
            schema: "security",
            table: "company_roles",
            column: "company_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_company_roles_entry_by_id",
            schema: "security",
            table: "company_roles",
            column: "entry_by_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_company_roles_role_id",
            schema: "security",
            table: "company_roles",
            column: "role_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_company_roles_updated_by_id",
            schema: "security",
            table: "company_roles",
            column: "updated_by_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_document_types_company_id",
            schema: "lookup",
            table: "document_types",
            column: "company_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_institution_addresses_country_id",
            schema: "common",
            table: "institution_addresses",
            column: "country_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_institution_addresses_institution_id",
            schema: "common",
            table: "institution_addresses",
            column: "institution_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_institution_addresses_municipality_id",
            schema: "common",
            table: "institution_addresses",
            column: "municipality_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_institution_addresses_province_id",
            schema: "common",
            table: "institution_addresses",
            column: "province_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_institution_addresses_country_id",
            schema: "onboarding",
            table: "institution_addresses",
            column: "country_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_institution_addresses_institution_id",
            schema: "onboarding",
            table: "institution_addresses",
            column: "institution_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_institution_addresses_municipality_id",
            schema: "onboarding",
            table: "institution_addresses",
            column: "municipality_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_institution_addresses_province_id",
            schema: "onboarding",
            table: "institution_addresses",
            column: "province_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_institution_contact_persons_institution_designation_id",
            schema: "common",
            table: "institution_contact_persons",
            column: "institution_designation_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_institution_contact_persons_institution_id",
            schema: "common",
            table: "institution_contact_persons",
            column: "institution_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_institution_contact_persons_person_id",
            schema: "common",
            table: "institution_contact_persons",
            column: "person_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_institution_contact_persons_institution_designation_id",
            schema: "onboarding",
            table: "institution_contact_persons",
            column: "institution_designation_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_institution_contact_persons_institution_id",
            schema: "onboarding",
            table: "institution_contact_persons",
            column: "institution_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_institution_contact_persons_person_id",
            schema: "onboarding",
            table: "institution_contact_persons",
            column: "person_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_institution_contacts_country_id",
            schema: "common",
            table: "institution_contacts",
            column: "country_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_institution_contacts_institution_id",
            schema: "common",
            table: "institution_contacts",
            column: "institution_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_institution_contacts_country_id",
            schema: "onboarding",
            table: "institution_contacts",
            column: "country_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_institution_contacts_institution_id",
            schema: "onboarding",
            table: "institution_contacts",
            column: "institution_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_institution_designations_company_id",
            schema: "lookup",
            table: "institution_designations",
            column: "company_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_institution_documents_document_type_id",
            schema: "common",
            table: "institution_documents",
            column: "document_type_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_institution_documents_institution_id",
            schema: "common",
            table: "institution_documents",
            column: "institution_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_institution_documents_document_type_id",
            schema: "onboarding",
            table: "institution_documents",
            column: "document_type_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_institution_documents_institution_id",
            schema: "onboarding",
            table: "institution_documents",
            column: "institution_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_institutions_boid",
            schema: "common",
            table: "institutions",
            column: "boid",
            unique: true);

        _ = migrationBuilder.CreateIndex(
            name: "ix_institutions_pan",
            schema: "common",
            table: "institutions",
            column: "pan",
            unique: true,
            filter: "[pan] IS NOT NULL");

        _ = migrationBuilder.CreateIndex(
            name: "ix_login_logs_user_id",
            schema: "security",
            table: "login_logs",
            column: "user_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_menus_menu_id",
            schema: "security",
            table: "menus",
            column: "menu_id",
            unique: true,
            filter: "[menu_id] IS NOT NULL");

        _ = migrationBuilder.CreateIndex(
            name: "ix_menus_parent_id",
            schema: "security",
            table: "menus",
            column: "parent_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_module_permissions_module_id",
            schema: "security",
            table: "module_permissions",
            column: "module_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_module_request_processing_action_by_id",
            schema: "workflow",
            table: "module_request_processing",
            column: "action_by_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_module_request_processing_action_id",
            schema: "workflow",
            table: "module_request_processing",
            column: "action_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_module_request_processing_forward_user_id",
            schema: "workflow",
            table: "module_request_processing",
            column: "forward_user_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_module_request_processing_module_request_id",
            schema: "workflow",
            table: "module_request_processing",
            column: "module_request_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_module_requests_module_id",
            schema: "workflow",
            table: "module_requests",
            column: "module_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_modules_application_id",
            schema: "security",
            table: "modules",
            column: "application_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_modules_menu_id",
            schema: "security",
            table: "modules",
            column: "menu_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_modules_module_id",
            schema: "security",
            table: "modules",
            column: "module_id",
            unique: true,
            filter: "[module_id] IS NOT NULL");

        _ = migrationBuilder.CreateIndex(
            name: "ix_municipalities_province_id",
            schema: "common",
            table: "municipalities",
            column: "province_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_occupation_types_company_id",
            schema: "lookup",
            table: "occupation_types",
            column: "company_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_otps_user_registration_id",
            schema: "onboarding",
            table: "otps",
            column: "user_registration_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_person_addresses_country_id",
            schema: "common",
            table: "person_addresses",
            column: "country_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_person_addresses_municipality_id",
            schema: "common",
            table: "person_addresses",
            column: "municipality_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_person_addresses_person_id",
            schema: "common",
            table: "person_addresses",
            column: "person_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_person_addresses_province_id",
            schema: "common",
            table: "person_addresses",
            column: "province_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_person_addresses_country_id",
            schema: "onboarding",
            table: "person_addresses",
            column: "country_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_person_addresses_municipality_id",
            schema: "onboarding",
            table: "person_addresses",
            column: "municipality_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_person_addresses_person_id",
            schema: "onboarding",
            table: "person_addresses",
            column: "person_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_person_addresses_province_id",
            schema: "onboarding",
            table: "person_addresses",
            column: "province_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_person_bank_accounts_bank_id",
            schema: "common",
            table: "person_bank_accounts",
            column: "bank_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_person_bank_accounts_person_id",
            schema: "common",
            table: "person_bank_accounts",
            column: "person_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_person_contacts_country_id",
            schema: "common",
            table: "person_contacts",
            column: "country_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_person_contacts_person_id",
            schema: "common",
            table: "person_contacts",
            column: "person_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_person_contacts_country_id",
            schema: "onboarding",
            table: "person_contacts",
            column: "country_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_person_contacts_person_id",
            schema: "onboarding",
            table: "person_contacts",
            column: "person_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_person_documents_document_type_id",
            schema: "common",
            table: "person_documents",
            column: "document_type_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_person_documents_person_id",
            schema: "common",
            table: "person_documents",
            column: "person_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_person_documents_document_type_id",
            schema: "onboarding",
            table: "person_documents",
            column: "document_type_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_person_documents_person_id",
            schema: "onboarding",
            table: "person_documents",
            column: "person_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_person_occupations_occupation_id",
            schema: "common",
            table: "person_occupations",
            column: "occupation_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_person_occupations_person_id",
            schema: "common",
            table: "person_occupations",
            column: "person_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_person_occupations_occupation_id",
            schema: "onboarding",
            table: "person_occupations",
            column: "occupation_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_person_occupations_person_id",
            schema: "onboarding",
            table: "person_occupations",
            column: "person_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_person_relatives_person_id",
            schema: "common",
            table: "person_relatives",
            column: "person_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_person_relatives_relation_type_id",
            schema: "common",
            table: "person_relatives",
            column: "relation_type_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_person_relatives_relative_id",
            schema: "common",
            table: "person_relatives",
            column: "relative_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_person_relatives_person_id",
            schema: "onboarding",
            table: "person_relatives",
            column: "person_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_person_relatives_relation_type_id",
            schema: "onboarding",
            table: "person_relatives",
            column: "relation_type_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_person_relatives_relative_id",
            schema: "onboarding",
            table: "person_relatives",
            column: "relative_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_persons_boid",
            schema: "common",
            table: "persons",
            column: "boid",
            unique: true,
            filter: "[boid] IS NOT NULL");

        _ = migrationBuilder.CreateIndex(
            name: "ix_provinces_country_id",
            schema: "common",
            table: "provinces",
            column: "country_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_relation_types_company_id",
            schema: "lookup",
            table: "relation_types",
            column: "company_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_role_claims_role_id",
            schema: "security",
            table: "role_claims",
            column: "role_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_role_module_permissions_module_permission_id_module_permission_permission",
            schema: "security",
            table: "role_module_permissions",
            columns: new[] { "module_permission_id", "module_permission_permission" });

        _ = migrationBuilder.CreateIndex(
            name: "ix_role_steps_entry_by_id",
            schema: "workflow",
            table: "role_steps",
            column: "entry_by_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_role_steps_role_id",
            schema: "workflow",
            table: "role_steps",
            column: "role_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_role_steps_step_id",
            schema: "workflow",
            table: "role_steps",
            column: "step_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_role_steps_updated_by_id",
            schema: "workflow",
            table: "role_steps",
            column: "updated_by_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_roles_entry_by_id",
            schema: "security",
            table: "roles",
            column: "entry_by_id");

        _ = migrationBuilder.CreateIndex(
            name: "RoleNameIndex",
            schema: "security",
            table: "roles",
            column: "normalized_name",
            unique: true,
            filter: "[normalized_name] IS NOT NULL");

        _ = migrationBuilder.CreateIndex(
            name: "ix_scheme_agents_agent_id",
            schema: "mutual_fund",
            table: "scheme_agents",
            column: "agent_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_scheme_agents_entry_by_id",
            schema: "mutual_fund",
            table: "scheme_agents",
            column: "entry_by_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_scheme_agents_scheme_id",
            schema: "mutual_fund",
            table: "scheme_agents",
            column: "scheme_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_scheme_agents_updated_by_id",
            schema: "mutual_fund",
            table: "scheme_agents",
            column: "updated_by_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_scheme_charges_entry_by_id",
            schema: "mutual_fund",
            table: "scheme_charges",
            column: "entry_by_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_scheme_charges_scheme_id",
            schema: "mutual_fund",
            table: "scheme_charges",
            column: "scheme_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_scheme_charges_updated_by_id",
            schema: "mutual_fund",
            table: "scheme_charges",
            column: "updated_by_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_scheme_customer_sip_parameters_customer_sip_id",
            schema: "open_end",
            table: "scheme_customer_sip_parameters",
            column: "customer_sip_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_scheme_customer_sips_entry_by_id",
            schema: "open_end",
            table: "scheme_customer_sips",
            column: "entry_by_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_scheme_customer_sips_scheme_customer_id",
            schema: "open_end",
            table: "scheme_customer_sips",
            column: "scheme_customer_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_scheme_customer_sips_updated_by_id",
            schema: "open_end",
            table: "scheme_customer_sips",
            column: "updated_by_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_scheme_customer_sips_intervals_customer_sip_id",
            schema: "open_end",
            table: "scheme_customer_sips_intervals",
            column: "customer_sip_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_scheme_customer_sips_intervals_transaction_detail_id",
            schema: "open_end",
            table: "scheme_customer_sips_intervals",
            column: "transaction_detail_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_scheme_customer_units_entry_by_id",
            schema: "open_end",
            table: "scheme_customer_units",
            column: "entry_by_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_scheme_customer_units_scheme_customer_id",
            schema: "open_end",
            table: "scheme_customer_units",
            column: "scheme_customer_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_scheme_customer_units_updated_by_id",
            schema: "open_end",
            table: "scheme_customer_units",
            column: "updated_by_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_scheme_customers_branch_id",
            schema: "open_end",
            table: "scheme_customers",
            column: "branch_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_scheme_customers_entry_by_id",
            schema: "open_end",
            table: "scheme_customers",
            column: "entry_by_id");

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

        _ = migrationBuilder.CreateIndex(
            name: "ix_scheme_customers_scheme_id",
            schema: "open_end",
            table: "scheme_customers",
            column: "scheme_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_scheme_customers_updated_by_id",
            schema: "open_end",
            table: "scheme_customers",
            column: "updated_by_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_scheme_navs_entry_by_id",
            schema: "mutual_fund",
            table: "scheme_navs",
            column: "entry_by_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_scheme_navs_nav_date",
            schema: "mutual_fund",
            table: "scheme_navs",
            column: "nav_date");

        _ = migrationBuilder.CreateIndex(
            name: "ix_scheme_navs_scheme_id",
            schema: "mutual_fund",
            table: "scheme_navs",
            column: "scheme_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_scheme_navs_updated_by_id",
            schema: "mutual_fund",
            table: "scheme_navs",
            column: "updated_by_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_scheme_parameters_entry_by_id",
            schema: "mutual_fund",
            table: "scheme_parameters",
            column: "entry_by_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_scheme_parameters_scheme_id",
            schema: "mutual_fund",
            table: "scheme_parameters",
            column: "scheme_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_scheme_parameters_updated_by_id",
            schema: "mutual_fund",
            table: "scheme_parameters",
            column: "updated_by_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_scheme_unit_transaction_details_unit_transaction_id",
            schema: "open_end",
            table: "scheme_unit_transaction_details",
            column: "unit_transaction_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_scheme_unit_transaction_payment_unit_transaction_id",
            schema: "open_end",
            table: "scheme_unit_transaction_payment",
            column: "unit_transaction_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_scheme_unit_transactions_scheme_customer_id",
            schema: "open_end",
            table: "scheme_unit_transactions",
            column: "scheme_customer_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_schemes_company_id",
            schema: "mutual_fund",
            table: "schemes",
            column: "company_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_schemes_entry_by_id",
            schema: "mutual_fund",
            table: "schemes",
            column: "entry_by_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_schemes_updated_by_id",
            schema: "mutual_fund",
            table: "schemes",
            column: "updated_by_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_setups_entry_by_id",
            schema: "workflow",
            table: "setups",
            column: "entry_by_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_setups_module_id",
            schema: "workflow",
            table: "setups",
            column: "module_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_setups_updated_by_id",
            schema: "workflow",
            table: "setups",
            column: "updated_by_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_step_actions_entry_by_id",
            schema: "workflow",
            table: "step_actions",
            column: "entry_by_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_step_actions_next_step_id",
            schema: "workflow",
            table: "step_actions",
            column: "next_step_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_step_actions_step_id",
            schema: "workflow",
            table: "step_actions",
            column: "step_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_step_actions_updated_by_id",
            schema: "workflow",
            table: "step_actions",
            column: "updated_by_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_steps_entry_by_id",
            schema: "workflow",
            table: "steps",
            column: "entry_by_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_steps_updated_by_id",
            schema: "workflow",
            table: "steps",
            column: "updated_by_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_steps_work_flow_setup_id",
            schema: "workflow",
            table: "steps",
            column: "work_flow_setup_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_user_claims_user_id",
            schema: "security",
            table: "user_claims",
            column: "user_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_user_logins_user_id",
            schema: "security",
            table: "user_logins",
            column: "user_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_user_module_permissions_module_permission_id_module_permission_permission",
            schema: "security",
            table: "user_module_permissions",
            columns: new[] { "module_permission_id", "module_permission_permission" });

        _ = migrationBuilder.CreateIndex(
            name: "ix_user_registrations_agent_id",
            schema: "onboarding",
            table: "user_registrations",
            column: "agent_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_user_registrations_entry_by_id",
            schema: "onboarding",
            table: "user_registrations",
            column: "entry_by_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_user_registrations_institution_id",
            schema: "onboarding",
            table: "user_registrations",
            column: "institution_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_user_registrations_person_id",
            schema: "onboarding",
            table: "user_registrations",
            column: "person_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_user_registrations_scheme_id",
            schema: "onboarding",
            table: "user_registrations",
            column: "scheme_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_user_registrations_updated_by_id",
            schema: "onboarding",
            table: "user_registrations",
            column: "updated_by_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_user_roles_entry_by_id",
            schema: "security",
            table: "user_roles",
            column: "entry_by_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_user_roles_role_id",
            schema: "security",
            table: "user_roles",
            column: "role_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_user_roles_updated_by_id",
            schema: "security",
            table: "user_roles",
            column: "updated_by_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_user_roles_user_id",
            schema: "security",
            table: "user_roles",
            column: "user_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_user_statuses_user_id",
            schema: "security",
            table: "user_statuses",
            column: "user_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_user_steps_entry_by_id",
            schema: "workflow",
            table: "user_steps",
            column: "entry_by_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_user_steps_step_id",
            schema: "workflow",
            table: "user_steps",
            column: "step_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_user_steps_updated_by_id",
            schema: "workflow",
            table: "user_steps",
            column: "updated_by_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_user_steps_user_id",
            schema: "workflow",
            table: "user_steps",
            column: "user_id");

        _ = migrationBuilder.CreateIndex(
            name: "EmailIndex",
            schema: "security",
            table: "users",
            column: "normalized_email");

        _ = migrationBuilder.CreateIndex(
            name: "ix_users_company_id",
            schema: "security",
            table: "users",
            column: "company_id");

        _ = migrationBuilder.CreateIndex(
            name: "ix_users_entry_by_id",
            schema: "security",
            table: "users",
            column: "entry_by_id");

        _ = migrationBuilder.CreateIndex(
            name: "UserNameIndex",
            schema: "security",
            table: "users",
            column: "normalized_user_name",
            unique: true,
            filter: "[normalized_user_name] IS NOT NULL");

        _ = migrationBuilder.AddForeignKey(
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
        _ = migrationBuilder.DropForeignKey(
            name: "fk_menus_modules_menu_id",
            schema: "security",
            table: "menus");

        _ = migrationBuilder.DropTable(
            name: "AspNetUserRoles");

        _ = migrationBuilder.DropTable(
            name: "branch_roles",
            schema: "security");

        _ = migrationBuilder.DropTable(
            name: "branch_users",
            schema: "security");

        _ = migrationBuilder.DropTable(
            name: "institution_addresses",
            schema: "common");

        _ = migrationBuilder.DropTable(
            name: "institution_addresses",
            schema: "onboarding");

        _ = migrationBuilder.DropTable(
            name: "institution_contact_persons",
            schema: "common");

        _ = migrationBuilder.DropTable(
            name: "institution_contact_persons",
            schema: "onboarding");

        _ = migrationBuilder.DropTable(
            name: "institution_contacts",
            schema: "common");

        _ = migrationBuilder.DropTable(
            name: "institution_contacts",
            schema: "onboarding");

        _ = migrationBuilder.DropTable(
            name: "institution_documents",
            schema: "common");

        _ = migrationBuilder.DropTable(
            name: "institution_documents",
            schema: "onboarding");

        _ = migrationBuilder.DropTable(
            name: "login_logs",
            schema: "security");

        _ = migrationBuilder.DropTable(
            name: "module_request_processing",
            schema: "workflow");

        _ = migrationBuilder.DropTable(
            name: "otps",
            schema: "onboarding");

        _ = migrationBuilder.DropTable(
            name: "person_addresses",
            schema: "common");

        _ = migrationBuilder.DropTable(
            name: "person_addresses",
            schema: "onboarding");

        _ = migrationBuilder.DropTable(
            name: "person_bank_accounts",
            schema: "common");

        _ = migrationBuilder.DropTable(
            name: "person_contacts",
            schema: "common");

        _ = migrationBuilder.DropTable(
            name: "person_contacts",
            schema: "onboarding");

        _ = migrationBuilder.DropTable(
            name: "person_documents",
            schema: "common");

        _ = migrationBuilder.DropTable(
            name: "person_documents",
            schema: "onboarding");

        _ = migrationBuilder.DropTable(
            name: "person_occupations",
            schema: "common");

        _ = migrationBuilder.DropTable(
            name: "person_occupations",
            schema: "onboarding");

        _ = migrationBuilder.DropTable(
            name: "person_relatives",
            schema: "common");

        _ = migrationBuilder.DropTable(
            name: "person_relatives",
            schema: "onboarding");

        _ = migrationBuilder.DropTable(
            name: "role_claims",
            schema: "security");

        _ = migrationBuilder.DropTable(
            name: "role_module_permissions",
            schema: "security");

        _ = migrationBuilder.DropTable(
            name: "role_steps",
            schema: "workflow");

        _ = migrationBuilder.DropTable(
            name: "scheme_agents",
            schema: "mutual_fund");

        _ = migrationBuilder.DropTable(
            name: "scheme_charges",
            schema: "mutual_fund");

        _ = migrationBuilder.DropTable(
            name: "scheme_customer_sip_parameters",
            schema: "open_end");

        _ = migrationBuilder.DropTable(
            name: "scheme_customer_sips_intervals",
            schema: "open_end");

        _ = migrationBuilder.DropTable(
            name: "scheme_customer_units",
            schema: "open_end");

        _ = migrationBuilder.DropTable(
            name: "scheme_navs",
            schema: "mutual_fund");

        _ = migrationBuilder.DropTable(
            name: "scheme_parameters",
            schema: "mutual_fund");

        _ = migrationBuilder.DropTable(
            name: "scheme_unit_transaction_payment",
            schema: "open_end");

        _ = migrationBuilder.DropTable(
            name: "source_of_funds",
            schema: "lookup");

        _ = migrationBuilder.DropTable(
            name: "source_of_funds",
            schema: "onboarding");

        _ = migrationBuilder.DropTable(
            name: "user_claims",
            schema: "security");

        _ = migrationBuilder.DropTable(
            name: "user_logins",
            schema: "security");

        _ = migrationBuilder.DropTable(
            name: "user_module_permissions",
            schema: "security");

        _ = migrationBuilder.DropTable(
            name: "user_roles",
            schema: "security");

        _ = migrationBuilder.DropTable(
            name: "user_statuses",
            schema: "security");

        _ = migrationBuilder.DropTable(
            name: "user_steps",
            schema: "workflow");

        _ = migrationBuilder.DropTable(
            name: "user_tokens",
            schema: "security");

        _ = migrationBuilder.DropTable(
            name: "institution_designations",
            schema: "lookup");

        _ = migrationBuilder.DropTable(
            name: "module_requests",
            schema: "workflow");

        _ = migrationBuilder.DropTable(
            name: "step_actions",
            schema: "workflow");

        _ = migrationBuilder.DropTable(
            name: "user_registrations",
            schema: "onboarding");

        _ = migrationBuilder.DropTable(
            name: "municipalities",
            schema: "common");

        _ = migrationBuilder.DropTable(
            name: "banks",
            schema: "common");

        _ = migrationBuilder.DropTable(
            name: "document_types",
            schema: "lookup");

        _ = migrationBuilder.DropTable(
            name: "occupation_types",
            schema: "lookup");

        _ = migrationBuilder.DropTable(
            name: "relation_types",
            schema: "lookup");

        _ = migrationBuilder.DropTable(
            name: "scheme_customer_sips",
            schema: "open_end");

        _ = migrationBuilder.DropTable(
            name: "scheme_unit_transaction_details",
            schema: "open_end");

        _ = migrationBuilder.DropTable(
            name: "module_permissions",
            schema: "security");

        _ = migrationBuilder.DropTable(
            name: "steps",
            schema: "workflow");

        _ = migrationBuilder.DropTable(
            name: "institutions",
            schema: "onboarding");

        _ = migrationBuilder.DropTable(
            name: "persons",
            schema: "onboarding");

        _ = migrationBuilder.DropTable(
            name: "provinces",
            schema: "common");

        _ = migrationBuilder.DropTable(
            name: "scheme_unit_transactions",
            schema: "open_end");

        _ = migrationBuilder.DropTable(
            name: "setups",
            schema: "workflow");

        _ = migrationBuilder.DropTable(
            name: "countries",
            schema: "common");

        _ = migrationBuilder.DropTable(
            name: "scheme_customers",
            schema: "open_end");

        _ = migrationBuilder.DropTable(
            name: "branches",
            schema: "security");

        _ = migrationBuilder.DropTable(
            name: "institutions",
            schema: "common");

        _ = migrationBuilder.DropTable(
            name: "persons",
            schema: "common");

        _ = migrationBuilder.DropTable(
            name: "schemes",
            schema: "mutual_fund");

        _ = migrationBuilder.DropTable(
            name: "agent_roles",
            schema: "security");

        _ = migrationBuilder.DropTable(
            name: "agents",
            schema: "security");

        _ = migrationBuilder.DropTable(
            name: "company_roles",
            schema: "security");

        _ = migrationBuilder.DropTable(
            name: "roles",
            schema: "security");

        _ = migrationBuilder.DropTable(
            name: "users",
            schema: "security");

        _ = migrationBuilder.DropTable(
            name: "companies",
            schema: "security");

        _ = migrationBuilder.DropTable(
            name: "modules",
            schema: "security");

        _ = migrationBuilder.DropTable(
            name: "applications",
            schema: "security");

        _ = migrationBuilder.DropTable(
            name: "menus",
            schema: "security");
    }
}
