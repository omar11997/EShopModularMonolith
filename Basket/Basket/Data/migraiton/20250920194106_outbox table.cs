using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Basket.Data.migraiton
{
    /// <inheritdoc />
    public partial class outboxtable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "basket");

            migrationBuilder.RenameTable(
                name: "ShoppingCarts",
                schema: "basktet",
                newName: "ShoppingCarts",
                newSchema: "basket");

            migrationBuilder.RenameTable(
                name: "ShoppingCartItems",
                schema: "basktet",
                newName: "ShoppingCartItems",
                newSchema: "basket");

            migrationBuilder.CreateTable(
                name: "OutboxMessages",
                schema: "basket",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Type = table.Column<string>(type: "text", nullable: false),
                    Content = table.Column<string>(type: "text", nullable: false),
                    OccurredOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ProcessedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    LastModified = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OutboxMessages", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OutboxMessages",
                schema: "basket");

            migrationBuilder.EnsureSchema(
                name: "basktet");

            migrationBuilder.RenameTable(
                name: "ShoppingCarts",
                schema: "basket",
                newName: "ShoppingCarts",
                newSchema: "basktet");

            migrationBuilder.RenameTable(
                name: "ShoppingCartItems",
                schema: "basket",
                newName: "ShoppingCartItems",
                newSchema: "basktet");
        }
    }
}
