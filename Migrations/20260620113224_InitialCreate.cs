using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SmartGardeningAssistant.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Plants",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Category = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    ScientificName = table.Column<string>(type: "TEXT", nullable: false),
                    GrowingSeason = table.Column<string>(type: "TEXT", nullable: false),
                    DaysToMaturity = table.Column<int>(type: "INTEGER", nullable: false),
                    SpaceRequired = table.Column<double>(type: "REAL", nullable: false),
                    SunlightRequired = table.Column<string>(type: "TEXT", nullable: false),
                    WaterRequirement = table.Column<string>(type: "TEXT", nullable: false),
                    SoilType = table.Column<string>(type: "TEXT", nullable: false),
                    PlantingDepth = table.Column<double>(type: "REAL", nullable: false),
                    PlantSpacing = table.Column<double>(type: "REAL", nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false),
                    GrowingInstructions = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: false),
                    ImageUrl = table.Column<string>(type: "TEXT", nullable: true),
                    IsPopular = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Plants", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GrowthStages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PlantId = table.Column<int>(type: "INTEGER", nullable: false),
                    StageName = table.Column<string>(type: "TEXT", nullable: false),
                    DurationDays = table.Column<int>(type: "INTEGER", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false),
                    CareInstructions = table.Column<string>(type: "TEXT", nullable: false),
                    StageOrder = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GrowthStages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GrowthStages_Plants_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserPlants",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PlantId = table.Column<int>(type: "INTEGER", nullable: false),
                    PlantName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    DatePlanted = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CurrentStage = table.Column<string>(type: "TEXT", nullable: false),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    SpaceUsed = table.Column<double>(type: "REAL", nullable: false),
                    LastWatered = table.Column<DateTime>(type: "TEXT", nullable: true),
                    IsHarvested = table.Column<bool>(type: "INTEGER", nullable: false),
                    UserNotes = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserPlants", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserPlants_Plants_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Plants",
                columns: new[] { "Id", "Category", "DaysToMaturity", "Description", "GrowingInstructions", "GrowingSeason", "ImageUrl", "IsPopular", "Name", "PlantSpacing", "PlantingDepth", "ScientificName", "SoilType", "SpaceRequired", "SunlightRequired", "WaterRequirement" },
                values: new object[,]
                {
                    { 1, "Vegetable", 75, "Popular vegetable in Sri Lankan cuisine. Best varieties: Cherry, Beefsteak, and Local varieties.", "Start seeds in nursery beds. Transplant after 4-6 weeks. Provide support with stakes. Water consistently.", "Year-round", null, true, "Tomato (Thakkali)", 24.0, 0.25, "Solanum lycopersicum", "Well-draining loam", 2.5, "Full Sun", "Medium" },
                    { 2, "Vegetable", 80, "Common Sri Lankan vegetable. Purple variety is most popular. Also known as eggplant.", "Sow seeds in nursery. Transplant when 4-6 inches tall. Space properly. Harvest when fruits are glossy.", "Year-round", null, true, "Brinjal (Wambatu)", 18.0, 0.25, "Solanum melongena", "Rich, well-draining soil", 3.0, "Full Sun", "Medium" },
                    { 3, "Fruit", 365, "Sri Lanka's national fruit. Popular varieties: Ambalavi, Karuthakolomban, Willard.", "Plant during rainy season. Dig large hole (3ft x 3ft). Add organic compost. Prune annually.", "Yala", null, true, "Mango (Amba)", 120.0, 0.5, "Mangifera indica", "Well-draining sandy loam", 200.0, "Full Sun", "Low to Medium" },
                    { 4, "Flower", 90, "Beautiful flowering plant available in many colors. Popular for home gardens.", "Plant in well-draining soil with organic matter. Water deeply weekly. Prune in January.", "Year-round", null, true, "Rose (Rosa)", 24.0, 2.0, "Rosa spp.", "Rich, well-draining soil", 4.0, "Full Sun to Partial", "Medium" },
                    { 5, "Vegetable", 60, "Medicinal herb used in Sri Lankan salads and traditional medicine. Excellent for health.", "Plant in partial shade with moist soil. Harvest leaves regularly to encourage growth.", "Year-round", null, true, "Gotukola", 12.0, 0.25, "Centella asiatica", "Moist, well-draining", 1.0, "Partial Shade", "High" },
                    { 6, "Fruit", 270, "Fast-growing tropical fruit tree popular in Sri Lankan home gardens.", "Plant seeds directly in ground. Protect from strong winds. Fruits appear in 9-12 months.", "Year-round", null, true, "Papaya (Gaslabu)", 96.0, 0.5, "Carica papaya", "Well-draining sandy loam", 100.0, "Full Sun", "Medium" },
                    { 7, "Vegetable", 90, "Essential ingredient in Sri Lankan cuisine. Bird's eye chili is most popular.", "Sow seeds in nursery. Transplant after 6 weeks. Water regularly. Harvest when red.", "Year-round", null, true, "Chili (Miris)", 18.0, 0.25, "Capsicum annuum", "Well-draining soil", 2.0, "Full Sun", "Medium" }
                });

            migrationBuilder.InsertData(
                table: "GrowthStages",
                columns: new[] { "Id", "CareInstructions", "Description", "DurationDays", "PlantId", "StageName", "StageOrder" },
                values: new object[,]
                {
                    { 1, "Keep soil moist, maintain 25-30°C temperature", "Tomato seeds start to germinate", 7, 1, "Seed", 1 },
                    { 2, "Provide adequate light, water regularly", "First true leaves appear", 21, 1, "Seedling", 2 },
                    { 3, "Apply nitrogen-rich fertilizer, provide support", "Plant grows stems and leaves", 30, 1, "Vegetative", 3 },
                    { 4, "Switch to phosphorus-rich fertilizer", "Yellow flowers appear", 14, 1, "Flowering", 4 },
                    { 5, "Water consistently, harvest when red", "Fruits develop and ripen", 28, 1, "Fruiting", 5 },
                    { 6, "Keep soil moist and warm", "Seed germination period", 10, 2, "Seed", 1 },
                    { 7, "Transplant after 6 weeks", "Young plant development", 25, 2, "Seedling", 2 },
                    { 8, "Apply balanced fertilizer", "Purple flowers appear", 20, 2, "Flowering", 3 },
                    { 9, "Harvest when glossy and firm", "Fruits develop", 30, 2, "Fruiting", 4 },
                    { 10, "Prune in January, apply compost", "Winter rest period", 30, 4, "Dormant", 1 },
                    { 11, "Water and fertilize regularly", "New growth appears", 20, 4, "Shooting", 2 },
                    { 12, "Apply phosphorus-rich fertilizer", "Flower buds form", 15, 4, "Budding", 3 },
                    { 13, "Deadhead spent flowers for continuous bloom", "Full bloom", 25, 4, "Flowering", 4 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_GrowthStages_PlantId",
                table: "GrowthStages",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_Plants_Name",
                table: "Plants",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserPlants_PlantId",
                table: "UserPlants",
                column: "PlantId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GrowthStages");

            migrationBuilder.DropTable(
                name: "UserPlants");

            migrationBuilder.DropTable(
                name: "Plants");
        }
    }
}
