using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace CRM.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSubjectsAndDailyGrades : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Subjects",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    GroupId = table.Column<int>(type: "integer", nullable: false),
                    TeacherUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Subjects", x => x.Id);
                    table.UniqueConstraint("AK_Subjects_Id_GroupId_TeacherUserId", x => new { x.Id, x.GroupId, x.TeacherUserId });
                    table.ForeignKey(
                        name: "FK_Subjects_AspNetUsers_TeacherUserId",
                        column: x => x.TeacherUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Subjects_Groups_GroupId",
                        column: x => x.GroupId,
                        principalTable: "Groups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Subjects_TeacherGroups_TeacherUserId_GroupId",
                        columns: x => new { x.TeacherUserId, x.GroupId },
                        principalTable: "TeacherGroups",
                        principalColumns: new[] { "TeacherUserId", "GroupId" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DailyGrades",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    StudentId = table.Column<int>(type: "integer", nullable: false),
                    SubjectId = table.Column<int>(type: "integer", nullable: false),
                    GroupId = table.Column<int>(type: "integer", nullable: false),
                    TeacherUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    Score = table.Column<int>(type: "integer", nullable: false),
                    Comment = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DailyGrades", x => x.Id);
                    table.CheckConstraint("CK_DailyGrades_Date_Monday_To_Saturday", "EXTRACT(ISODOW FROM \"Date\") BETWEEN 1 AND 6");
                    table.CheckConstraint("CK_DailyGrades_Score_Range", "\"Score\" >= 0 AND \"Score\" <= 5");
                    table.ForeignKey(
                        name: "FK_DailyGrades_AspNetUsers_TeacherUserId",
                        column: x => x.TeacherUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DailyGrades_Groups_GroupId",
                        column: x => x.GroupId,
                        principalTable: "Groups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DailyGrades_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DailyGrades_Subjects_SubjectId_GroupId_TeacherUserId",
                        columns: x => new { x.SubjectId, x.GroupId, x.TeacherUserId },
                        principalTable: "Subjects",
                        principalColumns: new[] { "Id", "GroupId", "TeacherUserId" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DailyGrades_GroupId_Date",
                table: "DailyGrades",
                columns: new[] { "GroupId", "Date" });

            migrationBuilder.CreateIndex(
                name: "IX_DailyGrades_StudentId_SubjectId_Date",
                table: "DailyGrades",
                columns: new[] { "StudentId", "SubjectId", "Date" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DailyGrades_SubjectId_GroupId_TeacherUserId",
                table: "DailyGrades",
                columns: new[] { "SubjectId", "GroupId", "TeacherUserId" });

            migrationBuilder.CreateIndex(
                name: "IX_DailyGrades_TeacherUserId_Date",
                table: "DailyGrades",
                columns: new[] { "TeacherUserId", "Date" });

            migrationBuilder.CreateIndex(
                name: "IX_Subjects_GroupId_Name",
                table: "Subjects",
                columns: new[] { "GroupId", "Name" });

            migrationBuilder.CreateIndex(
                name: "IX_Subjects_TeacherUserId",
                table: "Subjects",
                column: "TeacherUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Subjects_TeacherUserId_GroupId",
                table: "Subjects",
                columns: new[] { "TeacherUserId", "GroupId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DailyGrades");

            migrationBuilder.DropTable(
                name: "Subjects");
        }
    }
}
