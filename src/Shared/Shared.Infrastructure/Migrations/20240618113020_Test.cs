using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Shared.Infrastructure.Migrations;

/// <inheritdoc />
public partial class Test : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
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

        migrationBuilder.AddColumn<string>(
            name: "pan",
            schema: "mutual_fund",
            table: "schemes",
            type: "nvarchar(9)",
            maxLength: 9,
            nullable: false,
            defaultValue: "");

        migrationBuilder.InsertData(
            schema: "security",
            table: "module_permissions",
            columns: new[] { "id", "permission", "module_id" },
            values: new object[,]
            {
                { new Guid("08d152e4-5373-48d6-98d6-7ce1bebfdeac"), 2, new Guid("c58b1b7d-544c-4db4-9e08-fbd4ebe026a8") },
                { new Guid("0f8709c0-8866-4316-b698-ddcbd04a8979"), 3, new Guid("498f56f2-35ad-4af3-820f-612a9a8c5260") },
                { new Guid("1a38772e-8627-4ba5-bacc-f1c4d50890b3"), 0, new Guid("5dfb5688-89f5-43d6-afa2-678e35d63acd") },
                { new Guid("1cc56c53-0e92-4e69-b799-ac115d9c6074"), 0, new Guid("9d1f9141-1df7-4b9b-aee4-2452be5ec4af") },
                { new Guid("1fd57058-c21b-45fd-b041-a6acd567dadd"), 0, new Guid("65d5de5a-3b73-4e45-8775-1b3d6f144268") },
                { new Guid("20932684-0299-4fa3-b0cb-19e89506b1f4"), 3, new Guid("65d5de5a-3b73-4e45-8775-1b3d6f144268") },
                { new Guid("23dc3acf-9364-4413-aa1e-e7ce6d367793"), 1, new Guid("7b31fc76-ceaf-44aa-9bf0-7f82cbf57795") },
                { new Guid("2480df30-6774-4fda-b3d2-badbc5533747"), 2, new Guid("ba51d83f-8c02-4fb5-922f-650b945b79b2") },
                { new Guid("2eb88380-0f2f-43b4-8fc0-60cac91af921"), 2, new Guid("642cfbab-b85b-4bb0-84b3-9e65f31e575f") },
                { new Guid("3394168e-d491-408c-8ed2-e3188e637df5"), 3, new Guid("bac691df-54d0-43cc-936c-18e973870dff") },
                { new Guid("35980bc5-ccb9-428c-8152-90129fedf4db"), 0, new Guid("38412364-bbe7-45a1-b7f0-c531b137461f") },
                { new Guid("40636053-2f69-4971-b698-87addd7bb646"), 3, new Guid("9d1f9141-1df7-4b9b-aee4-2452be5ec4af") },
                { new Guid("40dd3b9a-5ce9-47e9-b0b7-38babc248c82"), 0, new Guid("0e6a553c-8d8a-4ac8-83b7-0c599b632855") },
                { new Guid("46c5b5d6-21c0-4085-8fbb-1d0c8ddf9c18"), 1, new Guid("498f56f2-35ad-4af3-820f-612a9a8c5260") },
                { new Guid("4e95cdd9-c5ea-4058-9f51-f95749069d0f"), 1, new Guid("e3c916fb-608f-42b3-87db-1c46ae5b5148") },
                { new Guid("535ab203-b017-42ee-9bb3-fcd00bad22fe"), 3, new Guid("0e6a553c-8d8a-4ac8-83b7-0c599b632855") },
                { new Guid("54da5069-5d76-4832-82af-911c55ee0c4f"), 0, new Guid("050aec59-e40b-423b-8b66-91d6f7036365") },
                { new Guid("58ae713d-9984-4602-8313-ebae84f45e00"), 3, new Guid("5dfb5688-89f5-43d6-afa2-678e35d63acd") },
                { new Guid("5e42c685-2aa4-4493-8df0-f363b92c78f8"), 2, new Guid("e3c916fb-608f-42b3-87db-1c46ae5b5148") },
                { new Guid("6026a9b3-4835-4fe5-a078-639f6d83332f"), 0, new Guid("642cfbab-b85b-4bb0-84b3-9e65f31e575f") },
                { new Guid("65b6adec-ef72-493c-bb89-a63ca043c588"), 1, new Guid("5dfb5688-89f5-43d6-afa2-678e35d63acd") },
                { new Guid("65d68751-be45-4997-92f4-ecec0467486e"), 0, new Guid("bac691df-54d0-43cc-936c-18e973870dff") },
                { new Guid("6892ad98-e442-4a07-98f2-c081aa83cf02"), 1, new Guid("642cfbab-b85b-4bb0-84b3-9e65f31e575f") },
                { new Guid("68a328eb-1f17-41cb-a46b-36d770e56d71"), 1, new Guid("7374d8e1-b27f-4129-976e-4ac6ef3aaca5") },
                { new Guid("72cb2854-a02b-4e2e-871d-77edef3f9934"), 2, new Guid("7374d8e1-b27f-4129-976e-4ac6ef3aaca5") },
                { new Guid("7b42bc10-b660-47c5-9d20-efea95228f33"), 2, new Guid("65d5de5a-3b73-4e45-8775-1b3d6f144268") },
                { new Guid("7b8d85db-31e7-4b32-9241-5fd47dc8bd3d"), 2, new Guid("4358afbe-f510-4fd8-a43a-42c4e89ee234") },
                { new Guid("80d2d536-b620-4ba9-ae90-19bcd7ecfd0f"), 3, new Guid("c58b1b7d-544c-4db4-9e08-fbd4ebe026a8") },
                { new Guid("80e047ac-9f65-4bcc-b842-e99ff772cb96"), 3, new Guid("4358afbe-f510-4fd8-a43a-42c4e89ee234") },
                { new Guid("823a933d-00ef-4ab7-b783-095ace6de1aa"), 1, new Guid("0e6a553c-8d8a-4ac8-83b7-0c599b632855") },
                { new Guid("8271152b-a6c1-44c7-88da-84dee9164024"), 1, new Guid("4358afbe-f510-4fd8-a43a-42c4e89ee234") },
                { new Guid("84f5d4a3-3e45-4144-a323-4e34151573ba"), 3, new Guid("7374d8e1-b27f-4129-976e-4ac6ef3aaca5") },
                { new Guid("858d02d7-e675-4d30-8c79-915387f54800"), 3, new Guid("cff04689-d991-44cf-8db7-442804fc04dd") },
                { new Guid("85f46e4d-4c71-40bd-9e95-332c6e5fac48"), 1, new Guid("65d5de5a-3b73-4e45-8775-1b3d6f144268") },
                { new Guid("8b793b88-d34b-4593-a3f8-7a3e4c47fb01"), 1, new Guid("9d1f9141-1df7-4b9b-aee4-2452be5ec4af") },
                { new Guid("90766acf-0ba2-48c2-8cc5-eb2bab3f2591"), 2, new Guid("498f56f2-35ad-4af3-820f-612a9a8c5260") },
                { new Guid("94fe1057-1e1a-4347-9baa-f48ea224ff62"), 3, new Guid("642cfbab-b85b-4bb0-84b3-9e65f31e575f") },
                { new Guid("97a2adce-362f-430f-a513-2ba1cdb428a4"), 2, new Guid("0e6a553c-8d8a-4ac8-83b7-0c599b632855") },
                { new Guid("9e9e3c40-ed8e-4d1b-bc5c-06b22848a4e9"), 3, new Guid("e3c916fb-608f-42b3-87db-1c46ae5b5148") },
                { new Guid("a1971301-0aaa-43b5-8223-0c6395a80fb8"), 2, new Guid("bac691df-54d0-43cc-936c-18e973870dff") },
                { new Guid("a3fe37f2-bb48-4308-9675-875c91ca31f3"), 1, new Guid("050aec59-e40b-423b-8b66-91d6f7036365") },
                { new Guid("a4e9d88b-ded6-43ab-bba6-40e3d56bd0d0"), 0, new Guid("7b31fc76-ceaf-44aa-9bf0-7f82cbf57795") },
                { new Guid("a6e473f5-6ee9-4169-988a-56a9709476c0"), 1, new Guid("ba51d83f-8c02-4fb5-922f-650b945b79b2") },
                { new Guid("ace7384c-f3c3-46d5-bcec-d484ba1ea1fe"), 3, new Guid("050aec59-e40b-423b-8b66-91d6f7036365") },
                { new Guid("ae0333e2-0b57-40be-8a0b-48c5d9debf3b"), 2, new Guid("7b31fc76-ceaf-44aa-9bf0-7f82cbf57795") },
                { new Guid("b3929a99-9370-40fe-ad4b-15cc5805d912"), 3, new Guid("ba51d83f-8c02-4fb5-922f-650b945b79b2") },
                { new Guid("bff54b14-e102-41b3-9309-1d1e673e16c8"), 2, new Guid("050aec59-e40b-423b-8b66-91d6f7036365") },
                { new Guid("c1a3ddc4-5408-44eb-872c-3a41fbc02881"), 2, new Guid("cff04689-d991-44cf-8db7-442804fc04dd") },
                { new Guid("c2642f30-7ce4-44c7-b3bf-367e1e8bcaad"), 1, new Guid("c58b1b7d-544c-4db4-9e08-fbd4ebe026a8") },
                { new Guid("c5b2a003-cafc-4b38-8c2b-b820d3b348f7"), 3, new Guid("7b31fc76-ceaf-44aa-9bf0-7f82cbf57795") },
                { new Guid("ca7d6caa-9776-4078-9e0e-07f69e3d10e2"), 2, new Guid("5dfb5688-89f5-43d6-afa2-678e35d63acd") },
                { new Guid("cb3d49c9-cfbc-4623-8866-5dabcab8f665"), 2, new Guid("9d1f9141-1df7-4b9b-aee4-2452be5ec4af") },
                { new Guid("cfee65bf-9c80-43a5-b961-c04dac01560c"), 0, new Guid("4358afbe-f510-4fd8-a43a-42c4e89ee234") },
                { new Guid("d0438a6d-576b-40d7-bed6-36578d6aa15b"), 1, new Guid("38412364-bbe7-45a1-b7f0-c531b137461f") },
                { new Guid("d32f470b-f328-440b-ae97-2ded72c41f0d"), 1, new Guid("cff04689-d991-44cf-8db7-442804fc04dd") },
                { new Guid("d3bb78e5-3794-4011-835b-4a2fb8b2f5f9"), 0, new Guid("e3c916fb-608f-42b3-87db-1c46ae5b5148") },
                { new Guid("d6001bd0-5606-4767-838c-9fba06dad78b"), 0, new Guid("a405fb8c-4ce3-46be-bcbf-afdbf8d2a68c") },
                { new Guid("d6e7b21f-d863-41ab-b226-ef61dd14cec9"), 0, new Guid("cff04689-d991-44cf-8db7-442804fc04dd") },
                { new Guid("e002fba4-44fd-4114-be3a-e8df4b74b7a6"), 1, new Guid("bac691df-54d0-43cc-936c-18e973870dff") },
                { new Guid("e36b2ffe-d62d-4d0b-9f83-af4f98680d23"), 0, new Guid("ba51d83f-8c02-4fb5-922f-650b945b79b2") },
                { new Guid("e63b11fe-5b4b-4229-92dd-b392751365e8"), 3, new Guid("38412364-bbe7-45a1-b7f0-c531b137461f") },
                { new Guid("eebb9272-8022-452e-ad1c-bd6e565f61b9"), 2, new Guid("a405fb8c-4ce3-46be-bcbf-afdbf8d2a68c") },
                { new Guid("eebc74ce-9454-4edc-a799-a13468fbfd84"), 0, new Guid("498f56f2-35ad-4af3-820f-612a9a8c5260") },
                { new Guid("efd4da99-3f86-431f-8956-91c60ce9e63b"), 1, new Guid("a405fb8c-4ce3-46be-bcbf-afdbf8d2a68c") },
                { new Guid("f6563701-85d5-4824-8910-047730e7d9f2"), 2, new Guid("38412364-bbe7-45a1-b7f0-c531b137461f") },
                { new Guid("fa75095c-5f3f-4240-8adb-7c8f016fcda6"), 3, new Guid("a405fb8c-4ce3-46be-bcbf-afdbf8d2a68c") },
                { new Guid("fa956520-21ef-4fbd-8648-fa484ea9da49"), 0, new Guid("7374d8e1-b27f-4129-976e-4ac6ef3aaca5") },
                { new Guid("fc4ec871-2ffa-4a26-a784-3552e4f546a0"), 0, new Guid("c58b1b7d-544c-4db4-9e08-fbd4ebe026a8") }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("08d152e4-5373-48d6-98d6-7ce1bebfdeac"), 2 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("0f8709c0-8866-4316-b698-ddcbd04a8979"), 3 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("1a38772e-8627-4ba5-bacc-f1c4d50890b3"), 0 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("1cc56c53-0e92-4e69-b799-ac115d9c6074"), 0 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("1fd57058-c21b-45fd-b041-a6acd567dadd"), 0 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("20932684-0299-4fa3-b0cb-19e89506b1f4"), 3 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("23dc3acf-9364-4413-aa1e-e7ce6d367793"), 1 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("2480df30-6774-4fda-b3d2-badbc5533747"), 2 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("2eb88380-0f2f-43b4-8fc0-60cac91af921"), 2 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("3394168e-d491-408c-8ed2-e3188e637df5"), 3 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("35980bc5-ccb9-428c-8152-90129fedf4db"), 0 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("40636053-2f69-4971-b698-87addd7bb646"), 3 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("40dd3b9a-5ce9-47e9-b0b7-38babc248c82"), 0 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("46c5b5d6-21c0-4085-8fbb-1d0c8ddf9c18"), 1 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("4e95cdd9-c5ea-4058-9f51-f95749069d0f"), 1 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("535ab203-b017-42ee-9bb3-fcd00bad22fe"), 3 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("54da5069-5d76-4832-82af-911c55ee0c4f"), 0 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("58ae713d-9984-4602-8313-ebae84f45e00"), 3 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("5e42c685-2aa4-4493-8df0-f363b92c78f8"), 2 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("6026a9b3-4835-4fe5-a078-639f6d83332f"), 0 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("65b6adec-ef72-493c-bb89-a63ca043c588"), 1 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("65d68751-be45-4997-92f4-ecec0467486e"), 0 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("6892ad98-e442-4a07-98f2-c081aa83cf02"), 1 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("68a328eb-1f17-41cb-a46b-36d770e56d71"), 1 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("72cb2854-a02b-4e2e-871d-77edef3f9934"), 2 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("7b42bc10-b660-47c5-9d20-efea95228f33"), 2 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("7b8d85db-31e7-4b32-9241-5fd47dc8bd3d"), 2 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("80d2d536-b620-4ba9-ae90-19bcd7ecfd0f"), 3 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("80e047ac-9f65-4bcc-b842-e99ff772cb96"), 3 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("823a933d-00ef-4ab7-b783-095ace6de1aa"), 1 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("8271152b-a6c1-44c7-88da-84dee9164024"), 1 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("84f5d4a3-3e45-4144-a323-4e34151573ba"), 3 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("858d02d7-e675-4d30-8c79-915387f54800"), 3 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("85f46e4d-4c71-40bd-9e95-332c6e5fac48"), 1 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("8b793b88-d34b-4593-a3f8-7a3e4c47fb01"), 1 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("90766acf-0ba2-48c2-8cc5-eb2bab3f2591"), 2 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("94fe1057-1e1a-4347-9baa-f48ea224ff62"), 3 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("97a2adce-362f-430f-a513-2ba1cdb428a4"), 2 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("9e9e3c40-ed8e-4d1b-bc5c-06b22848a4e9"), 3 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("a1971301-0aaa-43b5-8223-0c6395a80fb8"), 2 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("a3fe37f2-bb48-4308-9675-875c91ca31f3"), 1 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("a4e9d88b-ded6-43ab-bba6-40e3d56bd0d0"), 0 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("a6e473f5-6ee9-4169-988a-56a9709476c0"), 1 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("ace7384c-f3c3-46d5-bcec-d484ba1ea1fe"), 3 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("ae0333e2-0b57-40be-8a0b-48c5d9debf3b"), 2 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("b3929a99-9370-40fe-ad4b-15cc5805d912"), 3 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("bff54b14-e102-41b3-9309-1d1e673e16c8"), 2 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("c1a3ddc4-5408-44eb-872c-3a41fbc02881"), 2 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("c2642f30-7ce4-44c7-b3bf-367e1e8bcaad"), 1 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("c5b2a003-cafc-4b38-8c2b-b820d3b348f7"), 3 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("ca7d6caa-9776-4078-9e0e-07f69e3d10e2"), 2 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("cb3d49c9-cfbc-4623-8866-5dabcab8f665"), 2 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("cfee65bf-9c80-43a5-b961-c04dac01560c"), 0 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("d0438a6d-576b-40d7-bed6-36578d6aa15b"), 1 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("d32f470b-f328-440b-ae97-2ded72c41f0d"), 1 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("d3bb78e5-3794-4011-835b-4a2fb8b2f5f9"), 0 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("d6001bd0-5606-4767-838c-9fba06dad78b"), 0 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("d6e7b21f-d863-41ab-b226-ef61dd14cec9"), 0 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("e002fba4-44fd-4114-be3a-e8df4b74b7a6"), 1 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("e36b2ffe-d62d-4d0b-9f83-af4f98680d23"), 0 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("e63b11fe-5b4b-4229-92dd-b392751365e8"), 3 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("eebb9272-8022-452e-ad1c-bd6e565f61b9"), 2 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("eebc74ce-9454-4edc-a799-a13468fbfd84"), 0 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("efd4da99-3f86-431f-8956-91c60ce9e63b"), 1 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("f6563701-85d5-4824-8910-047730e7d9f2"), 2 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("fa75095c-5f3f-4240-8adb-7c8f016fcda6"), 3 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("fa956520-21ef-4fbd-8648-fa484ea9da49"), 0 });

        migrationBuilder.DeleteData(
            schema: "security",
            table: "module_permissions",
            keyColumns: new[] { "id", "permission" },
            keyValues: new object[] { new Guid("fc4ec871-2ffa-4a26-a784-3552e4f546a0"), 0 });

        migrationBuilder.DropColumn(
            name: "pan",
            schema: "mutual_fund",
            table: "schemes");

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
