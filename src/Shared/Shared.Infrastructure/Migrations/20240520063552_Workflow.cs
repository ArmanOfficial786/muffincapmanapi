using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shared.Infrastructure.Migrations;

/// <inheritdoc />
public partial class Workflow : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "fk_steps_role_steps_step_role_id",
            schema: "workflow",
            table: "steps");

        migrationBuilder.DropForeignKey(
            name: "fk_steps_user_steps_step_user_id",
            schema: "workflow",
            table: "steps");

        migrationBuilder.DropIndex(
            name: "ix_steps_step_role_id",
            schema: "workflow",
            table: "steps");

        migrationBuilder.DropIndex(
            name: "ix_steps_step_user_id",
            schema: "workflow",
            table: "steps");

        migrationBuilder.DropColumn(
            name: "step_role_id",
            schema: "workflow",
            table: "steps");

        migrationBuilder.DropColumn(
            name: "step_user_id",
            schema: "workflow",
            table: "steps");

        migrationBuilder.AddColumn<Guid>(
            name: "work_flow_step_id",
            schema: "workflow",
            table: "user_steps",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "work_flow_step_id",
            schema: "workflow",
            table: "role_steps",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "ix_user_steps_work_flow_step_id",
            schema: "workflow",
            table: "user_steps",
            column: "work_flow_step_id");

        migrationBuilder.CreateIndex(
            name: "ix_role_steps_work_flow_step_id",
            schema: "workflow",
            table: "role_steps",
            column: "work_flow_step_id");

        migrationBuilder.AddForeignKey(
            name: "fk_role_steps_work_flow_step_work_flow_step_id",
            schema: "workflow",
            table: "role_steps",
            column: "work_flow_step_id",
            principalSchema: "workflow",
            principalTable: "steps",
            principalColumn: "id");

        migrationBuilder.AddForeignKey(
            name: "fk_user_steps_work_flow_step_work_flow_step_id",
            schema: "workflow",
            table: "user_steps",
            column: "work_flow_step_id",
            principalSchema: "workflow",
            principalTable: "steps",
            principalColumn: "id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "fk_role_steps_work_flow_step_work_flow_step_id",
            schema: "workflow",
            table: "role_steps");

        migrationBuilder.DropForeignKey(
            name: "fk_user_steps_work_flow_step_work_flow_step_id",
            schema: "workflow",
            table: "user_steps");

        migrationBuilder.DropIndex(
            name: "ix_user_steps_work_flow_step_id",
            schema: "workflow",
            table: "user_steps");

        migrationBuilder.DropIndex(
            name: "ix_role_steps_work_flow_step_id",
            schema: "workflow",
            table: "role_steps");

        migrationBuilder.DropColumn(
            name: "work_flow_step_id",
            schema: "workflow",
            table: "user_steps");

        migrationBuilder.DropColumn(
            name: "work_flow_step_id",
            schema: "workflow",
            table: "role_steps");

        migrationBuilder.AddColumn<Guid>(
            name: "step_role_id",
            schema: "workflow",
            table: "steps",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "step_user_id",
            schema: "workflow",
            table: "steps",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "ix_steps_step_role_id",
            schema: "workflow",
            table: "steps",
            column: "step_role_id");

        migrationBuilder.CreateIndex(
            name: "ix_steps_step_user_id",
            schema: "workflow",
            table: "steps",
            column: "step_user_id");

        migrationBuilder.AddForeignKey(
            name: "fk_steps_role_steps_step_role_id",
            schema: "workflow",
            table: "steps",
            column: "step_role_id",
            principalSchema: "workflow",
            principalTable: "role_steps",
            principalColumn: "id");

        migrationBuilder.AddForeignKey(
            name: "fk_steps_user_steps_step_user_id",
            schema: "workflow",
            table: "steps",
            column: "step_user_id",
            principalSchema: "workflow",
            principalTable: "user_steps",
            principalColumn: "id");
    }
}
