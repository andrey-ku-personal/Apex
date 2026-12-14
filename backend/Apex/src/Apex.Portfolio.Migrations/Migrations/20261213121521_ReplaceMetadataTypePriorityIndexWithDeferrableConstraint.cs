using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Apex.Portfolio.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class ReplaceMetadataTypePriorityIndexWithDeferrableConstraint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_metadata_type_priority",
                table: "metadata");

            migrationBuilder.Sql("""
                ALTER TABLE metadata ADD CONSTRAINT uq_metadata_type_priority UNIQUE (type, priority) DEFERRABLE INITIALLY DEFERRED;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("ALTER TABLE metadata DROP CONSTRAINT uq_metadata_type_priority;");

            migrationBuilder.CreateIndex(
                name: "ix_metadata_type_priority",
                table: "metadata",
                columns: new[] { "type", "priority" },
                unique: true);
        }
    }
}
