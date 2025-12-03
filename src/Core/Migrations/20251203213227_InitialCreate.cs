using System;

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VictorFrye.SecretSanta.Core.Migrations;

/// <inheritdoc />
public partial class InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Participants",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Email = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Participants", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Assignments",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                SenderId = table.Column<Guid>(type: "uuid", nullable: true),
                RecipientId = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Assignments", x => x.Id);
                table.ForeignKey(
                    name: "FK_Assignments_Participants_RecipientId",
                    column: x => x.RecipientId,
                    principalTable: "Participants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Assignments_Participants_SenderId",
                    column: x => x.SenderId,
                    principalTable: "Participants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Wishlists",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                ParticipantId = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Wishlists", x => x.Id);
                table.ForeignKey(
                    name: "FK_Wishlists_Participants_ParticipantId",
                    column: x => x.ParticipantId,
                    principalTable: "Participants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Gifts",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                WishlistId = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Gifts", x => x.Id);
                table.ForeignKey(
                    name: "FK_Gifts_Wishlists_WishlistId",
                    column: x => x.WishlistId,
                    principalTable: "Wishlists",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Assignments_RecipientId",
            table: "Assignments",
            column: "RecipientId");

        migrationBuilder.CreateIndex(
            name: "IX_Assignments_SenderId",
            table: "Assignments",
            column: "SenderId");

        migrationBuilder.CreateIndex(
            name: "IX_Gifts_WishlistId",
            table: "Gifts",
            column: "WishlistId");

        migrationBuilder.CreateIndex(
            name: "IX_Wishlists_ParticipantId",
            table: "Wishlists",
            column: "ParticipantId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Assignments");

        migrationBuilder.DropTable(
            name: "Gifts");

        migrationBuilder.DropTable(
            name: "Wishlists");

        migrationBuilder.DropTable(
            name: "Participants");
    }
}
