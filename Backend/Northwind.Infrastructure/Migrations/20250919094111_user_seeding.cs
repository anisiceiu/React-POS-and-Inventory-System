using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Northwind.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class user_seeding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Permissions",
                columns: table => new
                {
                    PermissionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PermissionName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permissions", x => x.PermissionId);
                });

            migrationBuilder.CreateTable(
                name: "UserRoles",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    RoleId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_UserRoles_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "RoleID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserRoles_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RolePermissions",
                columns: table => new
                {
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    PermissionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RolePermissions", x => new { x.RoleId, x.PermissionId });
                    table.ForeignKey(
                        name: "FK_RolePermissions_Permissions_PermissionId",
                        column: x => x.PermissionId,
                        principalTable: "Permissions",
                        principalColumn: "PermissionId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RolePermissions_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "RoleID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Permissions",
                columns: new[] { "PermissionId", "PermissionName" },
                values: new object[,]
                {
                    { 1, "VIEW_DASHBOARD" },
                    { 2, "MANAGE_PRODUCTS" },
                    { 3, "MANAGE_SALES" },
                    { 4, "CREATE_SALE" },
                    { 5, "SALE_RETURN" },
                    { 6, "MANAGE_CUSTOMERS" },
                    { 7, "CREATE_PURCHASE" },
                    { 8, "PURCHASE_RETURN" },
                    { 9, "INVENTORY_LIST" },
                    { 10, "MANAGE_ACCOUNTS" },
                    { 11, "STOCK_ADJUSTMENT" },
                    { 12, "MANAGE_CATEGORIES" },
                    { 13, "MANAGE_PURCHASES" },
                    { 14, "MANAGE_SUPPLIERS" },
                    { 15, "MANAGE_INVENTORY" },
                    { 16, "MANAGE_USERS" },
                    { 17, "MANAGE_EXPENSES" },
                    { 18, "MANAGE_PAYMENTS" },
                    { 19, "VIEW_REPORTS" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "Email", "FirstName", "IsActive", "LastLogin", "LastName", "PasswordHash", "PasswordSalt", "RoleId", "Username" },
                values: new object[] { 1, new DateTime(2025, 9, 19, 15, 0, 0, 0, DateTimeKind.Utc), "admin@example.com", null, true, null, null, new byte[] { 114, 114, 208, 32, 158, 50, 150, 95, 16, 52, 128, 219, 127, 98, 12, 50, 41, 105, 202, 217, 58, 198, 229, 108, 85, 7, 189, 31, 34, 153, 163, 239, 23, 113, 211, 110, 86, 198, 127, 152, 57, 82, 108, 168, 235, 239, 90, 58, 161, 199, 209, 219, 234, 40, 254, 253, 134, 27, 146, 227, 80, 242, 87, 232 }, new byte[] { 207, 29, 243, 66, 120, 130, 54, 229, 232, 41, 63, 87, 189, 107, 172, 46, 236, 178, 29, 36, 53, 88, 88, 239, 95, 48, 150, 137, 66, 113, 168, 104, 173, 200, 142, 72, 70, 210, 43, 130, 45, 114, 91, 197, 255, 100, 210, 1, 181, 139, 167, 19, 94, 1, 94, 103, 13, 205, 230, 3, 17, 246, 83, 81, 148, 6, 143, 195, 180, 117, 187, 164, 40, 43, 252, 84, 98, 194, 127, 122, 127, 208, 246, 249, 107, 0, 250, 24, 35, 204, 129, 160, 187, 27, 12, 105, 123, 43, 132, 15, 248, 83, 31, 239, 238, 239, 81, 242, 20, 18, 46, 240, 245, 154, 140, 186, 81, 64, 130, 36, 234, 75, 172, 229, 73, 166, 137, 130 }, 1, "admin" });

            migrationBuilder.InsertData(
                table: "RolePermissions",
                columns: new[] { "PermissionId", "RoleId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 2, 1 },
                    { 3, 1 },
                    { 4, 1 },
                    { 5, 1 },
                    { 6, 1 },
                    { 7, 1 },
                    { 8, 1 },
                    { 9, 1 },
                    { 10, 1 },
                    { 11, 1 },
                    { 12, 1 },
                    { 13, 1 },
                    { 14, 1 },
                    { 15, 1 },
                    { 16, 1 },
                    { 17, 1 },
                    { 18, 1 },
                    { 19, 1 }
                });

            migrationBuilder.InsertData(
                table: "UserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { 1, 1 });

            migrationBuilder.CreateIndex(
                name: "IX_RolePermissions_PermissionId",
                table: "RolePermissions",
                column: "PermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_RoleId",
                table: "UserRoles",
                column: "RoleId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RolePermissions");

            migrationBuilder.DropTable(
                name: "UserRoles");

            migrationBuilder.DropTable(
                name: "Permissions");

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1);
        }
    }
}
