using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Product.Migrations
{
    /// <inheritdoc />
    public partial class BackfillBookMetrics : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                @"INSERT INTO [BookMetrics] ([BookId], [ViewCount])
                  SELECT b.[Id], 0
                  FROM [Book] AS b
                  WHERE NOT EXISTS (
                      SELECT 1 FROM [BookMetrics] AS m WHERE m.[BookId] = b.[Id]
                  );");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Preserve view counts accumulated after the backfill.
        }
    }
}
