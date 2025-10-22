using Microsoft.EntityFrameworkCore;
using KronbarAPI.Models.Entities;
using KronbarAPI.Services;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Microsoft.Extensions.Configuration;

namespace KronbarAPI.Data
{

    public class KronbarContext : DbContext
    {
        
        /* TODO:doesn't work!
        public IConfiguration Configuration { get; }
        public IDBAuthTokenService AuthTokenService { get; set; }

        public KronbarContext(IConfiguration configuration, IDBAuthTokenService tokenService, DbContextOptions<KronbarContext> options)
            : base(options)
        {
            Configuration = configuration;
            AuthTokenService = tokenService;
        }

        protected override async void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var connection = new SqlConnection();
            connection.ConnectionString = Configuration.GetConnectionString("AZURE_SQL_CONNECTIONSTRING"); 
            connection.AccessToken = await AuthTokenService.GetToken();
            optionsBuilder.UseSqlServer(connection);
        }*/
        
        public KronbarContext(DbContextOptions<KronbarContext> options) : base(options)
        {
        
        }
        



        public DbSet<User> Users { get; set; }
        public DbSet<Role> Role { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Post> Posts { get; set; }
        public DbSet<EventType> EventTypes { get; set; }
        public DbSet <EventAttendance> EventAttendances { get; set; }
        public DbSet<ShiftRequest> ShiftRequests { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<UserRecoveryTokens> UserRecoveryTokens { get; set; }
        
        public DbSet<EventTemplate> EventTemplates { get; set; }
        public DbSet<EventTemplateRole> EventTemplateRoles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
                {
                    entity.ToTable("user");

                    entity.Property(u => u.Priveledge)
                        .HasConversion<int>();
                    
                    entity.HasMany(u => u.UserRole)
                        .WithOne(ur => ur.User)
                        .HasForeignKey(ur => ur.Phone);
                    
                    entity.HasOne(u => u.TempleaveByFk)
                        .WithMany()
                        .HasForeignKey(u => u.TempleaveBy)
                        .HasConstraintName("FK_User_TempleaveBy")
                        .OnDelete(DeleteBehavior.Cascade);
                });

            modelBuilder.Entity<UserRole>(entity =>
            {
                
                entity.HasKey(ur => new { ur.Phone, ur.Role });

                entity.HasOne(ur => ur.User)
                    .WithMany(u => u.UserRole)
                    .HasForeignKey(ur => ur.Phone)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(ur => ur.TheRole)
                    .WithMany(u => u.UserRoles)
                    .HasForeignKey(ur => ur.Role)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Role>(entity =>
            {
                entity.HasKey(r => r.RoleId)
                    .HasName("Role_pk");

                entity.HasMany(u => u.UserRoles)
                    .WithOne(ur => ur.TheRole)
                    .HasForeignKey(ur => ur.Role)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Event>(entity =>
            {
                entity.HasKey(e => e.Id)
                    .HasName("Event_pk");
                
                entity.HasOne(e => e.EventTypeNavigation)
                    .WithMany()
                    .HasForeignKey(e => e.EventType);
                
                entity.HasOne(e => e.EventTemplate)
                    .WithMany(et => et.Events)
                    .HasForeignKey(e => e.EventTemplateId);
                
                entity.HasMany(e => e.EventAttendances)
                    .WithOne(ea => ea.Event)
                    .HasForeignKey(ea => ea.EventId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<EventType>(entity =>
            {
                entity.HasKey(e => e.Id)
                    .HasName("EventType_pk");
            });
            
          modelBuilder.Entity<EventAttendance>(entity =>
            {
                entity.HasKey(ea => ea.Id) 
                    .HasName("EventAttendance_pk");
                
                entity.Property(ea => ea.UserPhone)
                    .HasColumnName("user_phone")
                    .IsRequired(false);
                
                
                entity.Property(ea => ea.EventId).HasColumnName("event");
                entity.Property(ea => ea.Role).HasColumnName("role");



                // Configuring foreign key constraints
                entity.HasOne(ea => ea.User)
                    .WithMany(u => u.EventAttendances)
                    .HasForeignKey(ea => ea.UserPhone)
                    .HasConstraintName("EventAttendance_User_phone_fk")
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(ea => ea.Event)
                    .WithMany(e => e.EventAttendances)
                    .HasForeignKey(ea => ea.EventId)
                    .HasConstraintName("EventAttendance_Event_id_fk");

                entity.HasOne(ea => ea.RoleNavigation)
                    .WithMany(r => r.EventAttendances)
                    .HasForeignKey(ea => ea.Role)
                    .HasConstraintName("EventAttendance_Role_roleID_fk")
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<ShiftRequest>(entity =>
            {
                entity.HasKey(e => e.Id)
                    .HasName("id");
                
                entity.Property(ea => ea.UserPhone)
                    .HasColumnName("user_phone");
                
                
                entity.Property(r => r.ShiftId)
                    .HasColumnName("shift");
                
                entity.HasOne<EventAttendance>()
                    .WithMany()
                    .HasForeignKey(sr => sr.ShiftId)
                    .HasConstraintName("FK_RequestShift")
                    .OnDelete(DeleteBehavior.Cascade);
                
                entity.HasOne<User>()
                    .WithMany()
                    .HasForeignKey(sr => sr.UserPhone)
                    .HasConstraintName("ShiftRequest_User_phone_fk")
                    .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<Post>(entity =>
                {
                    entity.HasOne(e => e.ThePoster)
                        .WithMany(u => u.Posts)
                        .HasForeignKey(e => e.Poster)
                        .HasConstraintName("Post_User_phone_fk")
                        .OnDelete(DeleteBehavior.Cascade);

                }
            );
            
            modelBuilder.Entity<UserRecoveryTokens>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Token).IsUnique();

                entity.HasOne<User>()
                    .WithMany()
                    .HasForeignKey(e => e.UserPhone)
                    .HasConstraintName("UserRecoveryTokens_User_phone_fk")
                    .OnDelete(DeleteBehavior.Cascade);
            });
            
            modelBuilder.Entity<EventTemplate>(entity =>
            {
                entity.HasKey(et => et.Id)
                    .HasName("EventTemplate_pk");
    
                entity.HasMany(et => et.RequiredRoles)
                    .WithOne(etr => etr.EventTemplate)
                    .HasForeignKey(etr => etr.EventTemplateId)
                    .OnDelete(DeleteBehavior.Cascade);
    
                entity.HasMany(et => et.Events)
                    .WithOne(e => e.EventTemplate)
                    .HasForeignKey(e => e.EventTemplateId);
            });

            modelBuilder.Entity<EventTemplateRole>(entity =>
            {
                entity.HasKey(etr => etr.Id)
                    .HasName("EventTemplateRole_pk");
    
                entity.HasOne(etr => etr.EventTemplate)
                    .WithMany(et => et.RequiredRoles)
                    .HasForeignKey(etr => etr.EventTemplateId)
                    .HasConstraintName("EventTemplateRole_EventTemplate_id_fk");
    
                entity.HasOne(etr => etr.Role)
                    .WithMany()
                    .HasForeignKey(etr => etr.RoleId)
                    .HasConstraintName("EventTemplateRole_Role_roleID_fk");
            });
        }
        
    }
}