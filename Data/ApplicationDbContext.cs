using Microsoft.EntityFrameworkCore;
using SmartGardeningAssistant.Models;

namespace SmartGardeningAssistant.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Plant> Plants { get; set; }
        public DbSet<GrowthStage> GrowthStages { get; set; }
        public DbSet<UserPlant> UserPlants { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure table names and relationships
            modelBuilder.Entity<Plant>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Category).IsRequired().HasMaxLength(50);
                entity.HasIndex(e => e.Name).IsUnique();
            });

            modelBuilder.Entity<GrowthStage>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasOne(e => e.Plant)
                      .WithMany(p => p.GrowthStages)
                      .HasForeignKey(e => e.PlantId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<UserPlant>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasOne(e => e.Plant)
                      .WithMany()
                      .HasForeignKey(e => e.PlantId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // SEED DATA - Sri Lankan Plants
            modelBuilder.Entity<Plant>().HasData(
                new Plant
                {
                    Id = 1,
                    Name = "Tomato (Thakkali)",
                    Category = "Vegetable",
                    ScientificName = "Solanum lycopersicum",
                    GrowingSeason = "Year-round",
                    DaysToMaturity = 75,
                    SpaceRequired = 2.5,
                    SunlightRequired = "Full Sun",
                    WaterRequirement = "Medium",
                    SoilType = "Well-draining loam",
                    PlantingDepth = 0.25,
                    PlantSpacing = 24,
                    Description = "Popular vegetable in Sri Lankan cuisine. Best varieties: Cherry, Beefsteak, and Local varieties.",
                    GrowingInstructions = "Start seeds in nursery beds. Transplant after 4-6 weeks. Provide support with stakes. Water consistently.",
                    IsPopular = true
                },
                new Plant
                {
                    Id = 2,
                    Name = "Brinjal (Wambatu)",
                    Category = "Vegetable",
                    ScientificName = "Solanum melongena",
                    GrowingSeason = "Year-round",
                    DaysToMaturity = 80,
                    SpaceRequired = 3.0,
                    SunlightRequired = "Full Sun",
                    WaterRequirement = "Medium",
                    SoilType = "Rich, well-draining soil",
                    PlantingDepth = 0.25,
                    PlantSpacing = 18,
                    Description = "Common Sri Lankan vegetable. Purple variety is most popular. Also known as eggplant.",
                    GrowingInstructions = "Sow seeds in nursery. Transplant when 4-6 inches tall. Space properly. Harvest when fruits are glossy.",
                    IsPopular = true
                },
                new Plant
                {
                    Id = 3,
                    Name = "Mango (Amba)",
                    Category = "Fruit",
                    ScientificName = "Mangifera indica",
                    GrowingSeason = "Yala",
                    DaysToMaturity = 365,
                    SpaceRequired = 200.0,
                    SunlightRequired = "Full Sun",
                    WaterRequirement = "Low to Medium",
                    SoilType = "Well-draining sandy loam",
                    PlantingDepth = 0.5,
                    PlantSpacing = 120,
                    Description = "Sri Lanka's national fruit. Popular varieties: Ambalavi, Karuthakolomban, Willard.",
                    GrowingInstructions = "Plant during rainy season. Dig large hole (3ft x 3ft). Add organic compost. Prune annually.",
                    IsPopular = true
                },
                new Plant
                {
                    Id = 4,
                    Name = "Rose (Rosa)",
                    Category = "Flower",
                    ScientificName = "Rosa spp.",
                    GrowingSeason = "Year-round",
                    DaysToMaturity = 90,
                    SpaceRequired = 4.0,
                    SunlightRequired = "Full Sun to Partial",
                    WaterRequirement = "Medium",
                    SoilType = "Rich, well-draining soil",
                    PlantingDepth = 2.0,
                    PlantSpacing = 24,
                    Description = "Beautiful flowering plant available in many colors. Popular for home gardens.",
                    GrowingInstructions = "Plant in well-draining soil with organic matter. Water deeply weekly. Prune in January.",
                    IsPopular = true
                },
                new Plant
                {
                    Id = 5,
                    Name = "Gotukola",
                    Category = "Vegetable",
                    ScientificName = "Centella asiatica",
                    GrowingSeason = "Year-round",
                    DaysToMaturity = 60,
                    SpaceRequired = 1.0,
                    SunlightRequired = "Partial Shade",
                    WaterRequirement = "High",
                    SoilType = "Moist, well-draining",
                    PlantingDepth = 0.25,
                    PlantSpacing = 12,
                    Description = "Medicinal herb used in Sri Lankan salads and traditional medicine. Excellent for health.",
                    GrowingInstructions = "Plant in partial shade with moist soil. Harvest leaves regularly to encourage growth.",
                    IsPopular = true
                },
                new Plant
                {
                    Id = 6,
                    Name = "Papaya (Gaslabu)",
                    Category = "Fruit",
                    ScientificName = "Carica papaya",
                    GrowingSeason = "Year-round",
                    DaysToMaturity = 270,
                    SpaceRequired = 100.0,
                    SunlightRequired = "Full Sun",
                    WaterRequirement = "Medium",
                    SoilType = "Well-draining sandy loam",
                    PlantingDepth = 0.5,
                    PlantSpacing = 96,
                    Description = "Fast-growing tropical fruit tree popular in Sri Lankan home gardens.",
                    GrowingInstructions = "Plant seeds directly in ground. Protect from strong winds. Fruits appear in 9-12 months.",
                    IsPopular = true
                },
                new Plant
                {
                    Id = 7,
                    Name = "Chili (Miris)",
                    Category = "Vegetable",
                    ScientificName = "Capsicum annuum",
                    GrowingSeason = "Year-round",
                    DaysToMaturity = 90,
                    SpaceRequired = 2.0,
                    SunlightRequired = "Full Sun",
                    WaterRequirement = "Medium",
                    SoilType = "Well-draining soil",
                    PlantingDepth = 0.25,
                    PlantSpacing = 18,
                    Description = "Essential ingredient in Sri Lankan cuisine. Bird's eye chili is most popular.",
                    GrowingInstructions = "Sow seeds in nursery. Transplant after 6 weeks. Water regularly. Harvest when red.",
                    IsPopular = true
                },
                new Plant
                {
                    Id = 8,
                    Name = "Bean (Mee)",
                    Category = "Vegetable",
                    ScientificName = "Phaseolus vulgaris",
                    GrowingSeason = "Year-round",
                    DaysToMaturity = 65,
                    SpaceRequired = 1.5,
                    SunlightRequired = "Full Sun",
                    WaterRequirement = "Medium",
                    SoilType = "Well-draining soil",
                    PlantingDepth = 1.0,
                    PlantSpacing = 12,
                    Description = "Popular climbing vegetable in Sri Lanka.",
                    GrowingInstructions = "Plant seeds directly in soil. Provide trellis for climbing. Harvest when pods are tender.",
                    IsPopular = true
                },
                new Plant
                {
                    Id = 9,
                    Name = "Pumpkin (Wattakka)",
                    Category = "Vegetable",
                    ScientificName = "Cucurbita maxima",
                    GrowingSeason = "Yala",
                    DaysToMaturity = 120,
                    SpaceRequired = 50.0,
                    SunlightRequired = "Full Sun",
                    WaterRequirement = "Medium",
                    SoilType = "Rich, well-draining soil",
                    PlantingDepth = 1.0,
                    PlantSpacing = 48,
                    Description = "Large orange vegetable, used in many Sri Lankan curries.",
                    GrowingInstructions = "Plant in mounds. Train vines to spread. Water deeply. Harvest when stem dries.",
                    IsPopular = true
                },
                new Plant
                {
                    Id = 10,
                    Name = "Breadfruit (Del)",
                    Category = "Fruit",
                    ScientificName = "Artocarpus altilis",
                    GrowingSeason = "Maha",
                    DaysToMaturity = 365,
                    SpaceRequired = 300.0,
                    SunlightRequired = "Full Sun",
                    WaterRequirement = "Low",
                    SoilType = "Well-draining soil",
                    PlantingDepth = 2.0,
                    PlantSpacing = 300,
                    Description = "Staple fruit in Sri Lanka, can be eaten as vegetable when young.",
                    GrowingInstructions = "Plant from root cuttings. Trees take 5-6 years to fruit. Low maintenance.",
                    IsPopular = false
                }
            );

            // SEED DATA - Growth Stages for Tomato
            modelBuilder.Entity<GrowthStage>().HasData(
                new GrowthStage 
                { 
                    Id = 1, 
                    PlantId = 1, 
                    StageName = "Seed", 
                    DurationDays = 7, 
                    StageOrder = 1,
                    Description = "Tomato seeds start to germinate", 
                    CareInstructions = "Keep soil moist, maintain 25-30°C temperature" 
                },
                new GrowthStage 
                { 
                    Id = 2, 
                    PlantId = 1, 
                    StageName = "Seedling", 
                    DurationDays = 21, 
                    StageOrder = 2,
                    Description = "First true leaves appear", 
                    CareInstructions = "Provide adequate light, water regularly" 
                },
                new GrowthStage 
                { 
                    Id = 3, 
                    PlantId = 1, 
                    StageName = "Vegetative", 
                    DurationDays = 30, 
                    StageOrder = 3,
                    Description = "Plant grows stems and leaves", 
                    CareInstructions = "Apply nitrogen-rich fertilizer, provide support" 
                },
                new GrowthStage 
                { 
                    Id = 4, 
                    PlantId = 1, 
                    StageName = "Flowering", 
                    DurationDays = 14, 
                    StageOrder = 4,
                    Description = "Yellow flowers appear", 
                    CareInstructions = "Switch to phosphorus-rich fertilizer" 
                },
                new GrowthStage 
                { 
                    Id = 5, 
                    PlantId = 1, 
                    StageName = "Fruiting", 
                    DurationDays = 28, 
                    StageOrder = 5,
                    Description = "Fruits develop and ripen", 
                    CareInstructions = "Water consistently, harvest when red" 
                }
            );

            // Growth stages for Brinjal
            modelBuilder.Entity<GrowthStage>().HasData(
                new GrowthStage 
                { 
                    Id = 6, 
                    PlantId = 2, 
                    StageName = "Seed", 
                    DurationDays = 10, 
                    StageOrder = 1,
                    Description = "Seed germination period", 
                    CareInstructions = "Keep soil moist and warm" 
                },
                new GrowthStage 
                { 
                    Id = 7, 
                    PlantId = 2, 
                    StageName = "Seedling", 
                    DurationDays = 25, 
                    StageOrder = 2,
                    Description = "Young plant development", 
                    CareInstructions = "Transplant after 6 weeks" 
                },
                new GrowthStage 
                { 
                    Id = 8, 
                    PlantId = 2, 
                    StageName = "Flowering", 
                    DurationDays = 20, 
                    StageOrder = 3,
                    Description = "Purple flowers appear", 
                    CareInstructions = "Apply balanced fertilizer" 
                },
                new GrowthStage 
                { 
                    Id = 9, 
                    PlantId = 2, 
                    StageName = "Fruiting", 
                    DurationDays = 30, 
                    StageOrder = 4,
                    Description = "Fruits develop", 
                    CareInstructions = "Harvest when glossy and firm" 
                }
            );

            // Growth stages for Rose
            modelBuilder.Entity<GrowthStage>().HasData(
                new GrowthStage 
                { 
                    Id = 10, 
                    PlantId = 4, 
                    StageName = "Dormant", 
                    DurationDays = 30, 
                    StageOrder = 1,
                    Description = "Winter rest period", 
                    CareInstructions = "Prune in January, apply compost" 
                },
                new GrowthStage 
                { 
                    Id = 11, 
                    PlantId = 4, 
                    StageName = "Shooting", 
                    DurationDays = 20, 
                    StageOrder = 2,
                    Description = "New growth appears", 
                    CareInstructions = "Water and fertilize regularly" 
                },
                new GrowthStage 
                { 
                    Id = 12, 
                    PlantId = 4, 
                    StageName = "Budding", 
                    DurationDays = 15, 
                    StageOrder = 3,
                    Description = "Flower buds form", 
                    CareInstructions = "Apply phosphorus-rich fertilizer" 
                },
                new GrowthStage 
                { 
                    Id = 13, 
                    PlantId = 4, 
                    StageName = "Flowering", 
                    DurationDays = 25, 
                    StageOrder = 4,
                    Description = "Full bloom", 
                    CareInstructions = "Deadhead spent flowers for continuous bloom" 
                }
            );
        }
    }
}