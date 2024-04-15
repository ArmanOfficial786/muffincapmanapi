using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shared.Infrastructure.Migrations;

/// <inheritdoc />
public partial class Onboarding : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "common");

        migrationBuilder.EnsureSchema(
            name: "lookup");

        migrationBuilder.EnsureSchema(
            name: "onboarding");

        migrationBuilder.CreateTable(
            name: "bank",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                bank_name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                nchl_code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                swiftcode = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_bank", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "countries",
            schema: "common",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                cd2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                cd3 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                dial_code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                country_name = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Country", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "document_types",
            schema: "lookup",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                name_eng = table.Column<string>(type: "nvarchar(max)", nullable: true),
                name_alt = table.Column<string>(type: "nvarchar(max)", nullable: true),
                status = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_document_types", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "institution_designations",
            schema: "onboarding",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                name_eng = table.Column<string>(type: "nvarchar(max)", nullable: true),
                name_alt = table.Column<string>(type: "nvarchar(max)", nullable: true),
                status = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_institution_designations", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "occupation_types",
            schema: "lookup",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                name_eng = table.Column<string>(type: "nvarchar(max)", nullable: true),
                name_alt = table.Column<string>(type: "nvarchar(max)", nullable: true),
                status = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_occupation_types", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "person",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                photo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                first_name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                middle_name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                last_name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                gender = table.Column<int>(type: "int", nullable: false),
                dob = table.Column<DateOnly>(type: "date", nullable: true),
                boid = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_person", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "persons",
            schema: "onboarding",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                photo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                first_name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                middle_name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                last_name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                gender = table.Column<int>(type: "int", nullable: false),
                dob = table.Column<DateOnly>(type: "date", nullable: true),
                boid = table.Column<string>(type: "nvarchar(max)", nullable: true)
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
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                name_eng = table.Column<string>(type: "nvarchar(max)", nullable: true),
                name_alt = table.Column<string>(type: "nvarchar(max)", nullable: true),
                status = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_relation_types", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "institution_contacts",
            schema: "onboarding",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                seq_no = table.Column<int>(type: "int", nullable: false),
                contact_type = table.Column<int>(type: "int", nullable: false),
                contact_value = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
            name: "institution_documents",
            schema: "onboarding",
            columns: table => new
            {
                institution_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                seq_no = table.Column<int>(type: "int", nullable: false),
                document_type_id = table.Column<int>(type: "int", nullable: false),
                document_no = table.Column<string>(type: "nvarchar(max)", nullable: true),
                issued_by = table.Column<string>(type: "nvarchar(max)", nullable: true),
                issue_date = table.Column<DateOnly>(type: "date", nullable: true),
                file = table.Column<string>(type: "nvarchar(max)", nullable: true),
                from_date = table.Column<DateOnly>(type: "date", nullable: true),
                to_date = table.Column<DateOnly>(type: "date", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_institution_documents", x => x.institution_id);
                table.ForeignKey(
                    name: "fk_institution_documents_document_types_document_type_id",
                    column: x => x.document_type_id,
                    principalSchema: "lookup",
                    principalTable: "document_types",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "institution_contact_person",
            schema: "onboarding",
            columns: table => new
            {
                institution_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                person_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                seq_no = table.Column<int>(type: "int", nullable: false),
                from_date = table.Column<DateOnly>(type: "date", nullable: true),
                to_date = table.Column<DateOnly>(type: "date", nullable: true),
                institution_designation_id = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_institution_contact_person", x => new { x.institution_id, x.person_id });
                table.ForeignKey(
                    name: "fk_institution_contact_person_institution_designations_institution_designation_id",
                    column: x => x.institution_designation_id,
                    principalSchema: "onboarding",
                    principalTable: "institution_designations",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_institution_contact_person_person_person_id",
                    column: x => x.person_id,
                    principalTable: "person",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "person_bank_account",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                person_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                bank_id = table.Column<int>(type: "int", nullable: false),
                account_number = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_person_bank_account", x => x.id);
                table.ForeignKey(
                    name: "fk_person_bank_account_bank_bank_id",
                    column: x => x.bank_id,
                    principalTable: "bank",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_person_bank_account_person_person_id",
                    column: x => x.person_id,
                    principalTable: "person",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "person_contact",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                person_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                seq_no = table.Column<int>(type: "int", nullable: false),
                contact_type = table.Column<int>(type: "int", nullable: false),
                contact_value = table.Column<string>(type: "nvarchar(max)", nullable: true),
                country_id = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_person_contact", x => x.id);
                table.ForeignKey(
                    name: "fk_person_contact_countries_country_id",
                    column: x => x.country_id,
                    principalSchema: "common",
                    principalTable: "countries",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_person_contact_person_person_id",
                    column: x => x.person_id,
                    principalTable: "person",
                    principalColumn: "id");
            });

        migrationBuilder.CreateTable(
            name: "dirty_person_bank_account",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                person_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                bank_id = table.Column<int>(type: "int", nullable: false),
                account_number = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_dirty_person_bank_account", x => x.id);
                table.ForeignKey(
                    name: "fk_dirty_person_bank_account_bank_bank_id",
                    column: x => x.bank_id,
                    principalTable: "bank",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_dirty_person_bank_account_dirty_persons_person_id",
                    column: x => x.person_id,
                    principalSchema: "onboarding",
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
                seq_no = table.Column<int>(type: "int", nullable: false),
                contact_type = table.Column<int>(type: "int", nullable: false),
                contact_value = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                person_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                person_id1 = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                document_no = table.Column<string>(type: "nvarchar(max)", nullable: true),
                issued_by = table.Column<string>(type: "nvarchar(max)", nullable: true),
                issue_date = table.Column<DateOnly>(type: "date", nullable: true),
                file = table.Column<string>(type: "nvarchar(max)", nullable: true),
                document_type_id = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_person_documents", x => x.person_id);
                table.ForeignKey(
                    name: "fk_person_documents_document_types_document_type_id",
                    column: x => x.document_type_id,
                    principalSchema: "lookup",
                    principalTable: "document_types",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_person_documents_persons_person_id1",
                    column: x => x.person_id1,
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
                person_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                seq_no = table.Column<int>(type: "int", nullable: false),
                annual_income = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                from_date = table.Column<DateOnly>(type: "date", nullable: true),
                to_date = table.Column<DateOnly>(type: "date", nullable: true),
                occupation_id = table.Column<int>(type: "int", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_person_occupations", x => x.person_id);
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
            name: "person_relative",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                relative_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                nominee = table.Column<bool>(type: "bit", nullable: true),
                relation_type_id = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_person_relative", x => x.id);
                table.ForeignKey(
                    name: "fk_person_relative_person_relative_id",
                    column: x => x.relative_id,
                    principalTable: "person",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_person_relative_relation_types_relation_type_id",
                    column: x => x.relation_type_id,
                    principalSchema: "lookup",
                    principalTable: "relation_types",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "person_relatives",
            schema: "onboarding",
            columns: table => new
            {
                person_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                relative_person_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                nominee = table.Column<bool>(type: "bit", nullable: true),
                relation_type_id = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_person_relatives", x => x.person_id);
                table.ForeignKey(
                    name: "fk_person_relatives_persons_person_id",
                    column: x => x.person_id,
                    principalSchema: "onboarding",
                    principalTable: "persons",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_person_relatives_persons_relative_person_id",
                    column: x => x.relative_person_id,
                    principalSchema: "onboarding",
                    principalTable: "persons",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_person_relatives_relation_types_relation_type_id",
                    column: x => x.relation_type_id,
                    principalSchema: "lookup",
                    principalTable: "relation_types",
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
            name: "institution_addresses",
            schema: "onboarding",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                address_type = table.Column<int>(type: "int", nullable: false),
                country_id = table.Column<int>(type: "int", nullable: false),
                province_id = table.Column<int>(type: "int", nullable: true),
                state_name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                city = table.Column<string>(type: "nvarchar(max)", nullable: true),
                municipality_id = table.Column<int>(type: "int", nullable: true),
                ward_no = table.Column<int>(type: "int", nullable: true),
                address_line1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                address_line2 = table.Column<string>(type: "nvarchar(max)", nullable: true)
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
            name: "institutions",
            schema: "onboarding",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                first = table.Column<string>(type: "nvarchar(max)", nullable: false),
                boid = table.Column<string>(type: "nvarchar(max)", nullable: false),
                telno = table.Column<string>(type: "nvarchar(max)", nullable: true),
                pan = table.Column<string>(type: "nvarchar(max)", nullable: true),
                country_id = table.Column<int>(type: "int", nullable: false),
                province_id = table.Column<int>(type: "int", nullable: true),
                state_name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                city = table.Column<string>(type: "nvarchar(max)", nullable: true),
                muncipality_id = table.Column<int>(type: "int", nullable: true),
                ward_no = table.Column<int>(type: "int", nullable: true),
                address_line1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                address_line2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                contact_person = table.Column<string>(type: "nvarchar(max)", nullable: true),
                contact_person_number = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_institutions", x => x.id);
                table.ForeignKey(
                    name: "fk_institutions_countries_country_id",
                    column: x => x.country_id,
                    principalSchema: "common",
                    principalTable: "countries",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_institutions_municipalities_muncipality_id",
                    column: x => x.muncipality_id,
                    principalSchema: "common",
                    principalTable: "municipalities",
                    principalColumn: "id");
                table.ForeignKey(
                    name: "fk_institutions_provinces_province_id",
                    column: x => x.province_id,
                    principalSchema: "common",
                    principalTable: "provinces",
                    principalColumn: "id");
            });

        migrationBuilder.CreateTable(
            name: "person_address",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                person_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                address_type = table.Column<int>(type: "int", nullable: false),
                country_id = table.Column<int>(type: "int", nullable: false),
                province_id = table.Column<int>(type: "int", nullable: true),
                state_name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                city = table.Column<string>(type: "nvarchar(max)", nullable: true),
                municipality_id = table.Column<int>(type: "int", nullable: true),
                ward_no = table.Column<int>(type: "int", nullable: true),
                address_line1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                address_line2 = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_person_address", x => x.id);
                table.ForeignKey(
                    name: "fk_person_address_countries_country_id",
                    column: x => x.country_id,
                    principalSchema: "common",
                    principalTable: "countries",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_person_address_municipalities_municipality_id",
                    column: x => x.municipality_id,
                    principalSchema: "common",
                    principalTable: "municipalities",
                    principalColumn: "id");
                table.ForeignKey(
                    name: "fk_person_address_person_person_id",
                    column: x => x.person_id,
                    principalTable: "person",
                    principalColumn: "id");
                table.ForeignKey(
                    name: "fk_person_address_provinces_province_id",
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
                address_type = table.Column<int>(type: "int", nullable: false),
                country_id = table.Column<int>(type: "int", nullable: false),
                province_id = table.Column<int>(type: "int", nullable: true),
                state_name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                city = table.Column<string>(type: "nvarchar(max)", nullable: true),
                municipality_id = table.Column<int>(type: "int", nullable: true),
                ward_no = table.Column<int>(type: "int", nullable: true),
                address_line1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                address_line2 = table.Column<string>(type: "nvarchar(max)", nullable: true)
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
            name: "user_registrations",
            schema: "onboarding",
            columns: table => new
            {
                person_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                institution_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                submission_no = table.Column<long>(type: "bigint", nullable: false),
                boid = table.Column<string>(type: "nvarchar(450)", nullable: false),
                otp_type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                otp_contact = table.Column<string>(type: "nvarchar(max)", nullable: true),
                referrer_type_id = table.Column<int>(type: "int", nullable: true),
                status = table.Column<int>(type: "int", nullable: false),
                id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                entry_by_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                entry_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                updated_by_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                updated_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                to_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                verification_status = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_user_registrations", x => new { x.person_id, x.institution_id });
                table.ForeignKey(
                    name: "fk_user_registrations_dirty_institutions_institution_id",
                    column: x => x.institution_id,
                    principalSchema: "onboarding",
                    principalTable: "institutions",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_user_registrations_dirty_persons_person_id",
                    column: x => x.person_id,
                    principalSchema: "onboarding",
                    principalTable: "persons",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "ix_dirty_person_bank_account_bank_id",
            table: "dirty_person_bank_account",
            column: "bank_id");

        migrationBuilder.CreateIndex(
            name: "ix_dirty_person_bank_account_person_id",
            table: "dirty_person_bank_account",
            column: "person_id");

        migrationBuilder.CreateIndex(
            name: "ix_institution_addresses_country_id",
            schema: "onboarding",
            table: "institution_addresses",
            column: "country_id");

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
            name: "ix_institution_contact_person_institution_designation_id",
            schema: "onboarding",
            table: "institution_contact_person",
            column: "institution_designation_id");

        migrationBuilder.CreateIndex(
            name: "ix_institution_contact_person_person_id",
            schema: "onboarding",
            table: "institution_contact_person",
            column: "person_id");

        migrationBuilder.CreateIndex(
            name: "ix_institution_contacts_country_id",
            schema: "onboarding",
            table: "institution_contacts",
            column: "country_id");

        migrationBuilder.CreateIndex(
            name: "ix_institution_documents_document_type_id",
            schema: "onboarding",
            table: "institution_documents",
            column: "document_type_id");

        migrationBuilder.CreateIndex(
            name: "ix_institutions_country_id",
            schema: "onboarding",
            table: "institutions",
            column: "country_id");

        migrationBuilder.CreateIndex(
            name: "ix_institutions_muncipality_id",
            schema: "onboarding",
            table: "institutions",
            column: "muncipality_id");

        migrationBuilder.CreateIndex(
            name: "ix_institutions_province_id",
            schema: "onboarding",
            table: "institutions",
            column: "province_id");

        migrationBuilder.CreateIndex(
            name: "ix_municipalities_province_id",
            schema: "common",
            table: "municipalities",
            column: "province_id");

        migrationBuilder.CreateIndex(
            name: "ix_person_address_country_id",
            table: "person_address",
            column: "country_id");

        migrationBuilder.CreateIndex(
            name: "ix_person_address_municipality_id",
            table: "person_address",
            column: "municipality_id");

        migrationBuilder.CreateIndex(
            name: "ix_person_address_person_id",
            table: "person_address",
            column: "person_id");

        migrationBuilder.CreateIndex(
            name: "ix_person_address_province_id",
            table: "person_address",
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
            name: "ix_person_bank_account_bank_id",
            table: "person_bank_account",
            column: "bank_id");

        migrationBuilder.CreateIndex(
            name: "ix_person_bank_account_person_id",
            table: "person_bank_account",
            column: "person_id");

        migrationBuilder.CreateIndex(
            name: "ix_person_contact_country_id",
            table: "person_contact",
            column: "country_id");

        migrationBuilder.CreateIndex(
            name: "ix_person_contact_person_id",
            table: "person_contact",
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
            schema: "onboarding",
            table: "person_documents",
            column: "document_type_id");

        migrationBuilder.CreateIndex(
            name: "ix_person_documents_person_id1",
            schema: "onboarding",
            table: "person_documents",
            column: "person_id1");

        migrationBuilder.CreateIndex(
            name: "ix_person_occupations_occupation_id",
            schema: "onboarding",
            table: "person_occupations",
            column: "occupation_id");

        migrationBuilder.CreateIndex(
            name: "ix_person_relative_relation_type_id",
            table: "person_relative",
            column: "relation_type_id");

        migrationBuilder.CreateIndex(
            name: "ix_person_relative_relative_id",
            table: "person_relative",
            column: "relative_id");

        migrationBuilder.CreateIndex(
            name: "ix_person_relatives_relation_type_id",
            schema: "onboarding",
            table: "person_relatives",
            column: "relation_type_id");

        migrationBuilder.CreateIndex(
            name: "ix_person_relatives_relative_person_id",
            schema: "onboarding",
            table: "person_relatives",
            column: "relative_person_id");

        migrationBuilder.CreateIndex(
            name: "ix_provinces_country_id",
            schema: "common",
            table: "provinces",
            column: "country_id");

        migrationBuilder.CreateIndex(
            name: "ix_user_registrations_boid",
            schema: "onboarding",
            table: "user_registrations",
            column: "boid",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_user_registrations_institution_id",
            schema: "onboarding",
            table: "user_registrations",
            column: "institution_id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "dirty_person_bank_account");

        migrationBuilder.DropTable(
            name: "institution_addresses",
            schema: "onboarding");

        migrationBuilder.DropTable(
            name: "institution_contact_person",
            schema: "onboarding");

        migrationBuilder.DropTable(
            name: "institution_contacts",
            schema: "onboarding");

        migrationBuilder.DropTable(
            name: "institution_documents",
            schema: "onboarding");

        migrationBuilder.DropTable(
            name: "person_address");

        migrationBuilder.DropTable(
            name: "person_addresses",
            schema: "onboarding");

        migrationBuilder.DropTable(
            name: "person_bank_account");

        migrationBuilder.DropTable(
            name: "person_contact");

        migrationBuilder.DropTable(
            name: "person_contacts",
            schema: "onboarding");

        migrationBuilder.DropTable(
            name: "person_documents",
            schema: "onboarding");

        migrationBuilder.DropTable(
            name: "person_occupations",
            schema: "onboarding");

        migrationBuilder.DropTable(
            name: "person_relative");

        migrationBuilder.DropTable(
            name: "person_relatives",
            schema: "onboarding");

        migrationBuilder.DropTable(
            name: "user_registrations",
            schema: "onboarding");

        migrationBuilder.DropTable(
            name: "institution_designations",
            schema: "onboarding");

        migrationBuilder.DropTable(
            name: "bank");

        migrationBuilder.DropTable(
            name: "document_types",
            schema: "lookup");

        migrationBuilder.DropTable(
            name: "occupation_types",
            schema: "lookup");

        migrationBuilder.DropTable(
            name: "person");

        migrationBuilder.DropTable(
            name: "relation_types",
            schema: "lookup");

        migrationBuilder.DropTable(
            name: "institutions",
            schema: "onboarding");

        migrationBuilder.DropTable(
            name: "persons",
            schema: "onboarding");

        migrationBuilder.DropTable(
            name: "municipalities",
            schema: "common");

        migrationBuilder.DropTable(
            name: "provinces",
            schema: "common");

        migrationBuilder.DropTable(
            name: "countries",
            schema: "common");
    }
}
