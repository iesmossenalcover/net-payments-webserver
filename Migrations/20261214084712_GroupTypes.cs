using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace netpaymentswebserver.Migrations
{
    /// <inheritdoc />
    public partial class GroupTypes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "GroupTypeId",
                schema: "main",
                table: "group",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "group_type",
                schema: "main",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    Created = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_group_type", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_group_GroupTypeId",
                schema: "main",
                table: "group",
                column: "GroupTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_group_type_Name",
                schema: "main",
                table: "group_type",
                column: "Name",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_group_group_type_GroupTypeId",
                schema: "main",
                table: "group",
                column: "GroupTypeId",
                principalSchema: "main",
                principalTable: "group_type",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_group_group_type_GroupTypeId",
                schema: "main",
                table: "group");

            migrationBuilder.DropTable(
                name: "group_type",
                schema: "main");

            migrationBuilder.DropIndex(
                name: "IX_group_GroupTypeId",
                schema: "main",
                table: "group");

            migrationBuilder.DropColumn(
                name: "GroupTypeId",
                schema: "main",
                table: "group");
        }
    }
}
