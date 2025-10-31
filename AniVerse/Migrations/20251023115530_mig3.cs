using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AniVerse.Migrations
{
    /// <inheritdoc />
    public partial class mig3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CategoryMovie_Categories_CategoriesCategoryId",
                table: "CategoryMovie");

            migrationBuilder.DropForeignKey(
                name: "FK_CategoryMovie_Movies_MoviesMovieId",
                table: "CategoryMovie");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CategoryMovie",
                table: "CategoryMovie");

            migrationBuilder.RenameTable(
                name: "CategoryMovie",
                newName: "CategoryMovies");

            migrationBuilder.RenameIndex(
                name: "IX_CategoryMovie_MoviesMovieId",
                table: "CategoryMovies",
                newName: "IX_CategoryMovies_MoviesMovieId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CategoryMovies",
                table: "CategoryMovies",
                columns: new[] { "CategoriesCategoryId", "MoviesMovieId" });

            migrationBuilder.AddForeignKey(
                name: "FK_CategoryMovies_Categories_CategoriesCategoryId",
                table: "CategoryMovies",
                column: "CategoriesCategoryId",
                principalTable: "Categories",
                principalColumn: "CategoryId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CategoryMovies_Movies_MoviesMovieId",
                table: "CategoryMovies",
                column: "MoviesMovieId",
                principalTable: "Movies",
                principalColumn: "MovieId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CategoryMovies_Categories_CategoriesCategoryId",
                table: "CategoryMovies");

            migrationBuilder.DropForeignKey(
                name: "FK_CategoryMovies_Movies_MoviesMovieId",
                table: "CategoryMovies");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CategoryMovies",
                table: "CategoryMovies");

            migrationBuilder.RenameTable(
                name: "CategoryMovies",
                newName: "CategoryMovie");

            migrationBuilder.RenameIndex(
                name: "IX_CategoryMovies_MoviesMovieId",
                table: "CategoryMovie",
                newName: "IX_CategoryMovie_MoviesMovieId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CategoryMovie",
                table: "CategoryMovie",
                columns: new[] { "CategoriesCategoryId", "MoviesMovieId" });

            migrationBuilder.AddForeignKey(
                name: "FK_CategoryMovie_Categories_CategoriesCategoryId",
                table: "CategoryMovie",
                column: "CategoriesCategoryId",
                principalTable: "Categories",
                principalColumn: "CategoryId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CategoryMovie_Movies_MoviesMovieId",
                table: "CategoryMovie",
                column: "MoviesMovieId",
                principalTable: "Movies",
                principalColumn: "MovieId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
