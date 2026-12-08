using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LearnAI.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialEnterpriseSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "t_curriculum_weeks",
                columns: table => new
                {
                    f_uid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    f_week_key = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    f_title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    f_sort_order = table.Column<int>(type: "int", nullable: false),
                    f_iid = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    f_create_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    f_create_by = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    f_update_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    f_update_by = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    f_delete_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    f_delete_by = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    f_is_active = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_t_curriculum_weeks", x => x.f_uid);
                });

            migrationBuilder.CreateTable(
                name: "t_users",
                columns: table => new
                {
                    f_uid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    f_fname = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    f_lname = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    f_email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    f_password_hash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    f_phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    f_iid = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    f_create_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    f_create_by = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    f_update_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    f_update_by = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    f_delete_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    f_delete_by = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    f_is_active = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_t_users", x => x.f_uid);
                });

            migrationBuilder.CreateTable(
                name: "t_curriculum_days",
                columns: table => new
                {
                    f_uid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    f_week_uid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    f_day_num = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    f_day_title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    f_sort_order = table.Column<int>(type: "int", nullable: false),
                    f_iid = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    f_create_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    f_create_by = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    f_update_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    f_update_by = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    f_delete_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    f_delete_by = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    f_is_active = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_t_curriculum_days", x => x.f_uid);
                    table.ForeignKey(
                        name: "FK_t_curriculum_days_t_curriculum_weeks_f_week_uid",
                        column: x => x.f_week_uid,
                        principalTable: "t_curriculum_weeks",
                        principalColumn: "f_uid",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "t_curriculum_sections",
                columns: table => new
                {
                    f_uid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    f_day_uid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    f_title = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    f_icon = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    f_text_color = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    f_sort_order = table.Column<int>(type: "int", nullable: false),
                    f_iid = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    f_create_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    f_create_by = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    f_update_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    f_update_by = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    f_delete_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    f_delete_by = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    f_is_active = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_t_curriculum_sections", x => x.f_uid);
                    table.ForeignKey(
                        name: "FK_t_curriculum_sections_t_curriculum_days_f_day_uid",
                        column: x => x.f_day_uid,
                        principalTable: "t_curriculum_days",
                        principalColumn: "f_uid",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "t_curriculum_items",
                columns: table => new
                {
                    f_uid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    f_section_uid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    f_label = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    f_answer = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    f_sort_order = table.Column<int>(type: "int", nullable: false),
                    f_iid = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    f_create_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    f_create_by = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    f_update_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    f_update_by = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    f_delete_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    f_delete_by = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    f_is_active = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_t_curriculum_items", x => x.f_uid);
                    table.ForeignKey(
                        name: "FK_t_curriculum_items_t_curriculum_sections_f_section_uid",
                        column: x => x.f_section_uid,
                        principalTable: "t_curriculum_sections",
                        principalColumn: "f_uid",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "t_user_item_progress",
                columns: table => new
                {
                    f_uid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    f_user_uid = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    f_user_key = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    f_item_uid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    f_is_completed = table.Column<bool>(type: "bit", nullable: false),
                    f_completed_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    f_iid = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    f_create_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    f_create_by = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    f_update_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    f_update_by = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    f_delete_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    f_delete_by = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    f_is_active = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_t_user_item_progress", x => x.f_uid);
                    table.ForeignKey(
                        name: "FK_t_user_item_progress_t_curriculum_items_f_item_uid",
                        column: x => x.f_item_uid,
                        principalTable: "t_curriculum_items",
                        principalColumn: "f_uid",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_t_user_item_progress_t_users_f_user_uid",
                        column: x => x.f_user_uid,
                        principalTable: "t_users",
                        principalColumn: "f_uid");
                });

            migrationBuilder.CreateIndex(
                name: "IX_t_curriculum_days_f_iid",
                table: "t_curriculum_days",
                column: "f_iid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_t_curriculum_days_f_week_uid",
                table: "t_curriculum_days",
                column: "f_week_uid");

            migrationBuilder.CreateIndex(
                name: "IX_t_curriculum_items_f_iid",
                table: "t_curriculum_items",
                column: "f_iid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_t_curriculum_items_f_section_uid",
                table: "t_curriculum_items",
                column: "f_section_uid");

            migrationBuilder.CreateIndex(
                name: "IX_t_curriculum_sections_f_day_uid",
                table: "t_curriculum_sections",
                column: "f_day_uid");

            migrationBuilder.CreateIndex(
                name: "IX_t_curriculum_sections_f_iid",
                table: "t_curriculum_sections",
                column: "f_iid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_t_curriculum_weeks_f_iid",
                table: "t_curriculum_weeks",
                column: "f_iid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_t_curriculum_weeks_f_week_key",
                table: "t_curriculum_weeks",
                column: "f_week_key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_t_user_item_progress_f_iid",
                table: "t_user_item_progress",
                column: "f_iid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_t_user_item_progress_f_item_uid",
                table: "t_user_item_progress",
                column: "f_item_uid");

            migrationBuilder.CreateIndex(
                name: "IX_t_user_item_progress_f_user_key_f_item_uid",
                table: "t_user_item_progress",
                columns: new[] { "f_user_key", "f_item_uid" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_t_user_item_progress_f_user_uid",
                table: "t_user_item_progress",
                column: "f_user_uid");

            migrationBuilder.CreateIndex(
                name: "IX_t_users_f_email",
                table: "t_users",
                column: "f_email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_t_users_f_iid",
                table: "t_users",
                column: "f_iid",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "t_user_item_progress");

            migrationBuilder.DropTable(
                name: "t_curriculum_items");

            migrationBuilder.DropTable(
                name: "t_users");

            migrationBuilder.DropTable(
                name: "t_curriculum_sections");

            migrationBuilder.DropTable(
                name: "t_curriculum_days");

            migrationBuilder.DropTable(
                name: "t_curriculum_weeks");
        }
    }
}
