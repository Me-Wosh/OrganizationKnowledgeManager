using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OrganizationKnowledgeManager.Backend.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddDocumentChunkMetadata : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "metadata_heading_context",
                table: "document_chunks",
                type: "character varying(1024)",
                maxLength: 1024,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "metadata_heading_context",
                table: "document_chunks");
        }
    }
}
