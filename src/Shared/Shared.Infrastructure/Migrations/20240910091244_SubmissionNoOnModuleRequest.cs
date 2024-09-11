using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shared.Infrastructure.Migrations;

/// <inheritdoc />
public partial class SubmissionNoOnModuleRequest : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "submission_no",
            schema: "onboarding",
            table: "user_registrations");

        migrationBuilder.DropSequence(
            name: "SubmissionNoSeq",
            schema: "onboarding");

        migrationBuilder.CreateSequence(
            name: "SubmissionNoSeq",
            schema: "workflow",
            startValue: 10000000L);

        migrationBuilder.AlterColumn<string>(
            name: "transaction_reference",
            schema: "open_end",
            table: "unit_transaction_payments",
            type: "nvarchar(100)",
            maxLength: 100,
            nullable: true,
            oldClrType: typeof(string),
            oldType: "nvarchar(100)",
            oldMaxLength: 100);

        migrationBuilder.AlterColumn<long>(
            name: "submission_no",
            schema: "workflow",
            table: "module_requests",
            type: "bigint",
            maxLength: 100,
            nullable: false,
            defaultValueSql: "NEXT VALUE FOR workflow.SubmissionNoSeq",
            oldClrType: typeof(long),
            oldType: "bigint",
            oldMaxLength: 100);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(@$"
DECLARE @tableName VARCHAR(MAX) = 'workflow.module_requests';
DECLARE @columnName VARCHAR(MAX) = 'submission_no';
DECLARE @ConstraintName nvarchar(200);

SELECT @ConstraintName = Name 
FROM SYS.DEFAULT_CONSTRAINTS
WHERE PARENT_OBJECT_ID = OBJECT_ID(@tableName)
AND PARENT_COLUMN_ID = (
    SELECT column_id FROM sys.columns
    WHERE NAME = @columnName AND object_id = OBJECT_ID(@tableName)
);
IF @ConstraintName IS NOT NULL
    EXEC('ALTER TABLE '+@tableName+' DROP CONSTRAINT ' + @ConstraintName);
        ");

        migrationBuilder.DropSequence(
            name: "SubmissionNoSeq",
            schema: "workflow");

        migrationBuilder.CreateSequence<int>(
            name: "SubmissionNoSeq",
            schema: "onboarding",
            startValue: 10000000L);

        migrationBuilder.AddColumn<long>(
            name: "submission_no",
            schema: "onboarding",
            table: "user_registrations",
            type: "bigint",
            nullable: false,
            defaultValueSql: "NEXT VALUE FOR onboarding.SubmissionNoSeq");

        migrationBuilder.AlterColumn<string>(
            name: "transaction_reference",
            schema: "open_end",
            table: "unit_transaction_payments",
            type: "nvarchar(100)",
            maxLength: 100,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(100)",
            oldMaxLength: 100,
            oldNullable: true);

        migrationBuilder.AlterColumn<long>(
            name: "submission_no",
            schema: "workflow",
            table: "module_requests",
            type: "bigint",
            maxLength: 100,
            nullable: false,
            oldClrType: typeof(long),
            oldType: "bigint",
            oldMaxLength: 100,
            oldDefaultValueSql: "NEXT VALUE FOR workflow.SubmissionNoSeq");
    }
}
