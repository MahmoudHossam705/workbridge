 
using Microsoft.EntityFrameworkCore;
using WBP.Models;

namespace WBP.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Freelancer> Freelancers { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Skill> Skills { get; set; }
        public DbSet<Freelancer_Phone> Freelancer_Phones { get; set; }
        public DbSet<Client_Address> Client_Addresses { get; set; }
        public DbSet<Freelancer_Skill> Freelancer_Skills { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Job> Jobs { get; set; }
        public DbSet<JOB_SKILL> Job_Skills { get; set; }
        public DbSet<Proposal> Proposals { get; set; }
        public DbSet<Contract> Contracts { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<Milestone> Milestones { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<Review> Reviews { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

         
            modelBuilder.Entity<Contract>()
                .Property(c => c.AgreedAmount).HasPrecision(18, 2);

            modelBuilder.Entity<Freelancer>()
                .Property(f => f.HourlyRate).HasPrecision(18, 2);

            modelBuilder.Entity<Job>()
                .Property(j => j.JobBudget).HasPrecision(18, 2);

            modelBuilder.Entity<Payment>()
                .Property(p => p.Pay_Amount).HasPrecision(18, 2);

            modelBuilder.Entity<Project>()
                .Property(p => p.Pro_Budget).HasPrecision(18, 2);

            modelBuilder.Entity<Proposal>()
                .Property(p => p.Bid_Amount).HasPrecision(18, 2);


            modelBuilder.Entity<Freelancer_Phone>()
                .HasKey(x => new { x.FreelancerID, x.Phone });

            modelBuilder.Entity<Client_Address>()
                .HasKey(x => new { x.ClientID, x.AddressCompany });

            modelBuilder.Entity<Freelancer_Skill>()
                .HasKey(x => new { x.FreelancerID, x.SkillID });

            modelBuilder.Entity<JOB_SKILL>()
                .HasKey(x => new { x.Job_ID, x.SkillID });

            modelBuilder.Entity<Milestone>()
                .HasKey(x => new { x.MilestoneNo, x.ProjectID });
 
            modelBuilder.Entity<Freelancer>()
                .HasIndex(x => x.FR_Email).IsUnique();

            modelBuilder.Entity<Client>()
                .HasIndex(x => x.ClntEmail).IsUnique();

            modelBuilder.Entity<Review>()
                .ToTable(t => t.HasCheckConstraint("CK_Review_Rating", "Rating >= 1 AND Rating <= 5"));

            
            modelBuilder.Entity<Message>()
                .HasOne(m => m.SenderClient)
                .WithMany(c => c.SentMessages)
                .HasForeignKey(m => m.Sender_Client_ID)
                .OnDelete(DeleteBehavior.Restrict); 

            modelBuilder.Entity<Message>()
                .HasOne(m => m.ReceiverClient)
                .WithMany(c => c.ReceivedMessages)
                .HasForeignKey(m => m.Receiver_Client_ID)
                .OnDelete(DeleteBehavior.Restrict);
 
            modelBuilder.Entity<Message>()
                .HasOne(m => m.SenderFreelancer)
                .WithMany(f => f.SentMessages)
                .HasForeignKey(m => m.Sender_Freelancer_ID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Message>()
                .HasOne(m => m.ReceiverFreelancer)
                .WithMany(f => f.ReceivedMessages)
                .HasForeignKey(m => m.Receiver_Freelancer_ID)
                .OnDelete(DeleteBehavior.Restrict);

           modelBuilder.Entity<Notification>()
                .HasOne(n => n.Client)
                .WithMany(c => c.Notifications)
                .HasForeignKey(n => n.ClientID)
                .OnDelete(DeleteBehavior.Restrict);


            base.OnModelCreating(modelBuilder);
        }
    }
}