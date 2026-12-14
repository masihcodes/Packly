using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Packly.Models.Enum;

#nullable disable

namespace Packly.API.Migrations;

/// <inheritdoc />
public partial class _20261214121826_m1 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterDatabase()
            .Annotation("Npgsql:Enum:platform", "asp_net_core,blazor,next_js,node_js,react")
            .Annotation("Npgsql:Enum:role", "admin,user")
            .Annotation("Npgsql:Enum:status", "pending,private,public");

        migrationBuilder.CreateTable(
            name: "users",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                email = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                password = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                role = table.Column<Role>(type: "role", nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                is_deleted = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_users", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "libraries",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                platform = table.Column<Platform>(type: "platform", nullable: false),
                category = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                install_command = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                doc_url = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                image_url = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                is_deleted = table.Column<bool>(type: "boolean", nullable: false),
                status = table.Column<Status>(type: "status", nullable: false),
                owner_id = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_libraries", x => x.id);
                table.ForeignKey(
                    name: "FK_libraries_users_owner_id",
                    column: x => x.owner_id,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "bookmarks",
            columns: table => new
            {
                user_id = table.Column<Guid>(type: "uuid", nullable: false),
                library_id = table.Column<Guid>(type: "uuid", nullable: false),
                personal_notes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_bookmarks", x => new { x.user_id, x.library_id });
                table.ForeignKey(
                    name: "FK_bookmarks_libraries_library_id",
                    column: x => x.library_id,
                    principalTable: "libraries",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_bookmarks_users_user_id",
                    column: x => x.user_id,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_bookmarks_library_id",
            table: "bookmarks",
            column: "library_id");

        migrationBuilder.CreateIndex(
            name: "IX_libraries_owner_id",
            table: "libraries",
            column: "owner_id");

        migrationBuilder.CreateIndex(
            name: "IX_users_email",
            table: "users",
            column: "email",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "bookmarks");

        migrationBuilder.DropTable(
            name: "libraries");

        migrationBuilder.DropTable(
            name: "users");

        migrationBuilder.AlterDatabase()
            .OldAnnotation("Npgsql:Enum:platform", "asp_net_core,blazor,next_js,node_js,react")
            .OldAnnotation("Npgsql:Enum:role", "admin,user")
            .OldAnnotation("Npgsql:Enum:status", "pending,private,public");
    }
}
