using Microsoft.EntityFrameworkCore;
using EstiMateDB.Models;

namespace EstiMateDB.Data
{
    public class EstiMateDbContext : DbContext
    {
        public EstiMateDbContext(DbContextOptions<EstiMateDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<Project> Projects => Set<Project>();
        public DbSet<Bid> Bids => Set<Bid>();
        public DbSet<Contract> Contracts => Set<Contract>();
        public DbSet<ProjectStage> ProjectStages => Set<ProjectStage>();
        public DbSet<Team> Teams => Set<Team>();
        public DbSet<TeamMember> TeamMembers => Set<TeamMember>();
        public DbSet<AdminAction> AdminActions => Set<AdminAction>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Define precision for decimal fields
            modelBuilder.Entity<Project>()
                .Property(p => p.InitialBudget) 
                .HasPrecision(18, 2);

            modelBuilder.Entity<Bid>()
                .Property(b => b.Price)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Contract>()
                .Property(c => c.FinalPrice)
                .HasPrecision(18, 2); 

            modelBuilder.Entity<ProjectStage>()
                .Property(s => s.Price)
                .HasPrecision(18, 2);

            // User and Role
            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleId)
                .OnDelete(DeleteBehavior.Restrict); 

            // Project and Buyer
            modelBuilder.Entity<Project>()
                .HasOne(p => p.Buyer) 
                .WithMany(u => u.Projects) 
                .HasForeignKey(p => p.BuyerId) 
                .OnDelete(DeleteBehavior.Restrict); 

            // Bid and Project & Contractor
            modelBuilder.Entity<Bid>()
                .HasOne(b => b.Project)
                .WithMany(p => p.Bids)
                .HasForeignKey(b => b.ProjectId)
                .OnDelete(DeleteBehavior.Cascade); 

            modelBuilder.Entity<Bid>()
                .HasOne(b => b.Contractor)
                .WithMany(u => u.Bids) 
                .HasForeignKey(b => b.ContractorId)
                .OnDelete(DeleteBehavior.Restrict);

            // Contract and Bid
            modelBuilder.Entity<Contract>()
                .HasOne(c => c.AcceptedBid)
                .WithOne() 
                .HasForeignKey<Contract>(c => c.BidId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Contract>()
                .HasOne(c => c.Contractor)
                .WithMany()
                .HasForeignKey(c => c.ContractorId)
                .OnDelete(DeleteBehavior.Restrict);

            //Team and TeamMember

            modelBuilder.Entity<TeamMember>()
                .HasOne(tm => tm.Team)
                .WithMany(t => t.Members)
                .HasForeignKey(tm => tm.TeamId);

            modelBuilder.Entity<TeamMember>()
                .HasOne(tm => tm.User)
                .WithMany(u => u.TeamMemberships) 
                .HasForeignKey(tm => tm.UserId);

            //AdminAction
            modelBuilder.Entity<AdminAction>()
                .HasOne(aa => aa.AdminUser)
                .WithMany()
                .HasForeignKey(aa => aa.AdminUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AdminAction>()
                .HasOne(aa => aa.TargetUser)
                .WithMany()
                .HasForeignKey(aa => aa.TargetUserId)
                .IsRequired(false) 
                .OnDelete(DeleteBehavior.Restrict);

            // SEED DATA - Add this to your OnModelCreating method

            // Roles
            modelBuilder.Entity<Role>().HasData(
                new Role { Id = 1, Name = "Admin" },
                new Role { Id = 2, Name = "Buyer" },
                new Role { Id = 3, Name = "Contractor" }
            );

            // Users
            modelBuilder.Entity<User>().HasData(
                // Admins
                new User { Id = 1, Email = "admin@platform.com", FullName = "System Admin", PasswordHash = "AQAAAAEAACcQAAAAEN3et3et3et3et3et", RoleId = 1 },
                new User { Id = 2, Email = "moderator@platform.com", FullName = "Maria Stepanenko", PasswordHash = "AQAAAAEAACcQAAAAEN3et3et3et3et3et", RoleId = 1 },

                // Buyers
                new User { Id = 3, Email = "buyer1@platform.com", FullName = "Anna Novak", PasswordHash = "AQAAAAEAACcQAAAAEN3et3et3et3et3et", RoleId = 2 },
                new User { Id = 4, Email = "buyer2@platform.com", FullName = "Petro Kovalenko", PasswordHash = "AQAAAAEAACcQAAAAEN3et3et3et3et3et", RoleId = 2 },
                new User { Id = 5, Email = "buyer3@platform.com", FullName = "Sophia Melnyk", PasswordHash = "AQAAAAEAACcQAAAAEN3et3et3et3et3et", RoleId = 2 },

                // Contractors
                new User { Id = 6, Email = "contractor1@platform.com", FullName = "Ivan Hnatiuk", PasswordHash = "AQAAAAEAACcQAAAAEN3et3et3et3et3et", RoleId = 3 },
                new User { Id = 7, Email = "contractor2@platform.com", FullName = "Olga Koval", PasswordHash = "AQAAAAEAACcQAAAAEN3et3et3et3et3et", RoleId = 3 },
                new User { Id = 8, Email = "contractor3@platform.com", FullName = "Dmytro Shevchenko", PasswordHash = "AQAAAAEAACcQAAAAEN3et3et3et3et3et", RoleId = 3 },
                new User { Id = 9, Email = "contractor4@platform.com", FullName = "Natalia Bondar", PasswordHash = "AQAAAAEAACcQAAAAEN3et3et3et3et3et", RoleId = 3 },
                new User { Id = 10, Email = "contractor5@platform.com", FullName = "Andriy Tkachenko", PasswordHash = "AQAAAAEAACcQAAAAEN3et3et3et3et3et", RoleId = 3 }
            );

            // Teams
            modelBuilder.Entity<Team>().HasData(
                new Team { Id = 1, Name = "Web Masters Team", LeaderUserId = 7 },
                new Team { Id = 2, Name = "Mobile Dev Squad", LeaderUserId = 8 },
                new Team { Id = 3, Name = "Full Stack Experts", LeaderUserId = 9 }
            );

            // Team Members
            modelBuilder.Entity<TeamMember>().HasData(
                // Web Masters Team
                new TeamMember { Id = 1, TeamId = 1, UserId = 7, RoleInTeam = "Team Lead" },
                new TeamMember { Id = 2, TeamId = 1, UserId = 6, RoleInTeam = "Frontend Developer" },
                new TeamMember { Id = 3, TeamId = 1, UserId = 10, RoleInTeam = "Backend Developer" },

                // Mobile Dev Squad
                new TeamMember { Id = 4, TeamId = 2, UserId = 8, RoleInTeam = "Team Lead" },
                new TeamMember { Id = 5, TeamId = 2, UserId = 9, RoleInTeam = "iOS Developer" },

                // Full Stack Experts
                new TeamMember { Id = 6, TeamId = 3, UserId = 9, RoleInTeam = "Team Lead" },
                new TeamMember { Id = 7, TeamId = 3, UserId = 6, RoleInTeam = "Full Stack Developer" }
            );

            // Projects
            modelBuilder.Entity<Project>().HasData(
                // Active project with contract
                new Project
                {
                    Id = 1,
                    BuyerId = 3,
                    Title = "Mobile App for Placing Orders",
                    Description = "Need a cross-platform application for Android/iOS with order management, payment integration, and real-time notifications.",
                    InitialBudget = 5000.00m,
                    EstimatedDeadline = DateTime.Parse("2026-03-01"),
                    Status = "In Progress",
                    PostDate = DateTime.Parse("2025-10-01")
                },

                // Open project with bids
                new Project
                {
                    Id = 2,
                    BuyerId = 4,
                    Title = "E-commerce Website Development",
                    Description = "Full-featured e-commerce platform with inventory management, shopping cart, payment gateway, and admin dashboard.",
                    InitialBudget = 8000.00m,
                    EstimatedDeadline = DateTime.Parse("2026-04-15"),
                    Status = "Open",
                    PostDate = DateTime.Parse("2025-10-20")
                },

                // Recently opened project
                new Project
                {
                    Id = 3,
                    BuyerId = 5,
                    Title = "Corporate Website Redesign",
                    Description = "Modernize existing corporate website with new design, improved UX, and CMS integration.",
                    InitialBudget = 3500.00m,
                    EstimatedDeadline = DateTime.Parse("2026-02-28"),
                    Status = "Open",
                    PostDate = DateTime.Parse("2025-11-01")
                },

                // Completed project
                new Project
                {
                    Id = 4,
                    BuyerId = 3,
                    Title = "Landing Page for Marketing Campaign",
                    Description = "Single page website with animations, contact form, and analytics integration.",
                    InitialBudget = 1500.00m,
                    EstimatedDeadline = DateTime.Parse("2025-10-30"),
                    Status = "Completed",
                    PostDate = DateTime.Parse("2025-09-15")
                },

                // Cancelled project
                new Project
                {
                    Id = 5,
                    BuyerId = 4,
                    Title = "Inventory Management System",
                    Description = "Custom system for tracking inventory, suppliers, and orders.",
                    InitialBudget = 6000.00m,
                    EstimatedDeadline = DateTime.Parse("2025-12-31"),
                    Status = "Cancelled",
                    PostDate = DateTime.Parse("2025-09-01")
                }
            );

            // Bids
            modelBuilder.Entity<Bid>().HasData(
                // Winning bid for Project 1
                new Bid
                {
                    Id = 1,
                    ProjectId = 1,
                    ContractorId = 6,
                    Price = 4800.00m,
                    DeliveryDays = 75,
                    ProposedDeadline = DateTime.Parse("2026-02-28"),
                    Message = "Ready to start immediately. Have 5+ years experience with Flutter and React Native. Portfolio available.",
                    SubmittedAt = DateTime.Parse("2025-10-03"),
                    IsAccepted = true
                },

                // Other bids for Project 1
                new Bid
                {
                    Id = 2,
                    ProjectId = 1,
                    ContractorId = 8,
                    Price = 5200.00m,
                    DeliveryDays = 60,
                    ProposedDeadline = DateTime.Parse("2026-02-15"),
                    Message = "Mobile app specialist with team support. Can deliver faster with premium quality.",
                    SubmittedAt = DateTime.Parse("2025-10-04"),
                    IsAccepted = false
                },

                // Bids for Project 2
                new Bid
                {
                    Id = 3,
                    ProjectId = 2,
                    ContractorId = 7,
                    Price = 7500.00m,
                    DeliveryDays = 90,
                    ProposedDeadline = DateTime.Parse("2026-04-10"),
                    Message = "Experienced team with proven e-commerce projects. Can provide references and previous work samples.",
                    SubmittedAt = DateTime.Parse("2025-10-22"),
                    IsAccepted = false
                },
                new Bid
                {
                    Id = 4,
                    ProjectId = 2,
                    ContractorId = 9,
                    Price = 7800.00m,
                    DeliveryDays = 85,
                    ProposedDeadline = DateTime.Parse("2026-04-05"),
                    Message = "Full-stack team specializing in e-commerce. Includes SEO optimization and marketing tools integration.",
                    SubmittedAt = DateTime.Parse("2025-10-23"),
                    IsAccepted = false
                },
                new Bid
                {
                    Id = 5,
                    ProjectId = 2,
                    ContractorId = 10,
                    Price = 7200.00m,
                    DeliveryDays = 95,
                    ProposedDeadline = DateTime.Parse("2026-04-15"),
                    Message = "Budget-friendly solution without compromising quality. Using proven frameworks and best practices.",
                    SubmittedAt = DateTime.Parse("2025-10-25"),
                    IsAccepted = false
                },

                // Bids for Project 3
                new Bid
                {
                    Id = 6,
                    ProjectId = 3,
                    ContractorId = 6,
                    Price = 3200.00m,
                    DeliveryDays = 60,
                    ProposedDeadline = DateTime.Parse("2026-02-20"),
                    Message = "Specialized in corporate website design with modern UI/UX trends. WordPress CMS integration included.",
                    SubmittedAt = DateTime.Parse("2025-11-02"),
                    IsAccepted = false
                },
                new Bid
                {
                    Id = 7,
                    ProjectId = 3,
                    ContractorId = 8,
                    Price = 3400.00m,
                    DeliveryDays = 55,
                    ProposedDeadline = DateTime.Parse("2026-02-15"),
                    Message = "Fast turnaround with dedicated team. Can start within 3 days of acceptance.",
                    SubmittedAt = DateTime.Parse("2025-11-03"),
                    IsAccepted = false
                },

                // Winning bid for completed Project 4
                new Bid
                {
                    Id = 8,
                    ProjectId = 4,
                    ContractorId = 10,
                    Price = 1400.00m,
                    DeliveryDays = 30,
                    ProposedDeadline = DateTime.Parse("2025-10-25"),
                    Message = "Landing page expert with conversion optimization focus. Includes responsive design and animations.",
                    SubmittedAt = DateTime.Parse("2025-09-17"),
                    IsAccepted = true
                }
            );

            // Contracts
            modelBuilder.Entity<Contract>().HasData(
                // Active contract for Project 1
                new Contract
                {
                    Id = 1,
                    ProjectId = 1,
                    BidId = 1,
                    ContractorId = 6,
                    FinalPrice = 4800.00m,
                    FinalDeadline = DateTime.Parse("2026-02-28"),
                    StartedAt = DateTime.Parse("2025-10-10"),
                    Status = "Active"
                },

                // Completed contract for Project 4
                new Contract
                {
                    Id = 2,
                    ProjectId = 4,
                    BidId = 8,
                    ContractorId = 10,
                    FinalPrice = 1400.00m,
                    FinalDeadline = DateTime.Parse("2025-10-25"),
                    StartedAt = DateTime.Parse("2025-09-20"),
                    FinishedAt = DateTime.Parse("2025-10-24"),
                    Status = "Completed"
                }
            );

            // Project Stages
            modelBuilder.Entity<ProjectStage>().HasData(
                // Stages for Project 1 (Active)
                new ProjectStage
                {
                    Id = 1,
                    ContractId = 1,
                    Title = "Design and UX/UI",
                    Price = 1000.00m,
                    EstimatedDate = DateTime.Parse("2025-12-15"),
                    Status = "Completed",
                    CompletionDate = DateTime.Parse("2025-12-10")
                },
                new ProjectStage
                {
                    Id = 2,
                    ContractId = 1,
                    Title = "Backend API Development",
                    Price = 2000.00m,
                    EstimatedDate = DateTime.Parse("2026-01-30"),
                    Status = "In Progress"
                },
                new ProjectStage
                {
                    Id = 3,
                    ContractId = 1,
                    Title = "Frontend Development",
                    Price = 1200.00m,
                    EstimatedDate = DateTime.Parse("2026-02-15"),
                    Status = "Pending"
                },
                new ProjectStage
                {
                    Id = 4,
                    ContractId = 1,
                    Title = "Testing and Quality Assurance",
                    Price = 400.00m,
                    EstimatedDate = DateTime.Parse("2026-02-25"),
                    Status = "Pending"
                },
                new ProjectStage
                {
                    Id = 5,
                    ContractId = 1,
                    Title = "Deployment and Release",
                    Price = 200.00m,
                    EstimatedDate = DateTime.Parse("2026-02-28"),
                    Status = "Pending"
                },

                // Stages for Project 4 (Completed)
                new ProjectStage
                {
                    Id = 6,
                    ContractId = 2,
                    Title = "Design Mockups",
                    Price = 400.00m,
                    EstimatedDate = DateTime.Parse("2025-09-25"),
                    Status = "Completed",
                    CompletionDate = DateTime.Parse("2025-09-24")
                },
                new ProjectStage
                {
                    Id = 7,
                    ContractId = 2,
                    Title = "Development and Integration",
                    Price = 700.00m,
                    EstimatedDate = DateTime.Parse("2025-10-15"),
                    Status = "Completed",
                    CompletionDate = DateTime.Parse("2025-10-14")
                },
                new ProjectStage
                {
                    Id = 8,
                    ContractId = 2,
                    Title = "Testing and Launch",
                    Price = 300.00m,
                    EstimatedDate = DateTime.Parse("2025-10-24"),
                    Status = "Completed",
                    CompletionDate = DateTime.Parse("2025-10-24")
                }
            );

            // Admin Actions
            modelBuilder.Entity<AdminAction>().HasData(
                new AdminAction
                {
                    Id = 1,
                    AdminUserId = 1,
                    TargetUserId = 6,
                    ActionType = "Warning",
                    Reason = "Missed deadline by 2 days on previous project",
                    Timestamp = DateTime.Parse("2025-11-10")
                },
                new AdminAction
                {
                    Id = 2,
                    AdminUserId = 2,
                    TargetUserId = null,
                    ActionType = "System Update",
                    Reason = "Updated platform terms and conditions",
                    Timestamp = DateTime.Parse("2025-10-15")
                },
                new AdminAction
                {
                    Id = 3,
                    AdminUserId = 1,
                    TargetUserId = 8,
                    ActionType = "Account Verification",
                    Reason = "Verified contractor credentials and portfolio",
                    Timestamp = DateTime.Parse("2025-10-05")
                },
                new AdminAction
                {
                    Id = 4,
                    AdminUserId = 2,
                    TargetUserId = 4,
                    ActionType = "Dispute Resolution",
                    Reason = "Resolved payment dispute for cancelled project",
                    Timestamp = DateTime.Parse("2025-09-20")
                }
            );
        }
       
    }
}