using Microsoft.EntityFrameworkCore;

namespace Infrastructure
{
    public class AppDbContext : DbContext
    {
        #region constructor

        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        #endregion

        #region sets

        public DbSet<Domain.Entities.Authentication.User> Users { get; set; } = default!;
        public DbSet<Domain.Entities.Authentication.UserClaim> UserClaims { get; set; } = default!;
        public DbSet<Domain.Entities.Authentication.OAuthUser> OAuthUsers { get; set; } = default!;

        public DbSet<Domain.Entities.Configuration.AppConfig> AppConfigs { get; set; } = default!;


        public DbSet<Domain.Entities.People.Person> People { get; set; } = default!;
        public DbSet<Domain.Entities.People.Group> Groups { get; set; } = default!;
        public DbSet<Domain.Entities.People.GroupType> GroupTypes { get; set; } = default!;
        public DbSet<Domain.Entities.People.Course> Courses { get; set; } = default!;
        public DbSet<Domain.Entities.People.PersonGroupCourse> PersonGroupCourses { get; set; } = default!;

        public DbSet<Domain.Entities.Events.Event> Events { get; set; } = default!;
        public DbSet<Domain.Entities.Events.EventPerson> EventPersons { get; set; } = default!;
        public DbSet<Domain.Entities.Events.EventPersonOrder> EventPersonOrders { get; set; } = default!;

        public DbSet<Domain.Entities.EventRequests.EventRequest> EventRequests { get; set; } = default!;

        public DbSet<Domain.Entities.Orders.Order> Orders { get; set; } = default!;

        public DbSet<Domain.Entities.GoogleApi.OuGroupRelation> UoGroupRelations { get; set; } = default!;

        public DbSet<Domain.Entities.Jobs.Job> Jobs { get; set; } = default!;

        public DbSet<Domain.Entities.Logs.LogStoreInfo> LogStoreInfos { get; set; } = default!;

        #endregion

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.HasCollation("no_accent", locale: "und-u-ks-level1-kc-true", provider: "icu",
                deterministic: false);

            // Auths
            modelBuilder.Entity<Domain.Entities.Authentication.User>()
                .ToTable("user", "main")
                .HasIndex(x => x.Username).IsUnique();
            modelBuilder.Entity<Domain.Entities.Authentication.User>()
                .Property(x => x.Id).ValueGeneratedOnAdd();
            modelBuilder.Entity<Domain.Entities.Authentication.User>()
                .Property(x => x.Username)
                .HasMaxLength(100);

            modelBuilder.Entity<Domain.Entities.Authentication.UserClaim>()
                .ToTable("user_claim", "main")
                .HasKey(pc => new { pc.Type, pc.UserId });
            modelBuilder.Entity<Domain.Entities.Authentication.UserClaim>()
                .ToTable("user_claim", "main")
                .HasIndex(x => x.UserId);
            modelBuilder.Entity<Domain.Entities.Authentication.UserClaim>()
                .Property(x => x.Id).ValueGeneratedOnAdd();
            modelBuilder.Entity<Domain.Entities.Authentication.UserClaim>()
                .HasOne(x => x.User).WithMany(x => x.UserClaims);


            modelBuilder.Entity<Domain.Entities.Authentication.OAuthUser>()
                .ToTable("oauth_user", "main")
                .HasIndex(x => new { x.Subject, x.OAuthProviderCode }).IsUnique();

            // modelBuilder.Entity<Domain.Entities.Authentication.GoogleGroupClaimRelation>()
            //     .ToTable("google_group_claim_relation", "main")
            //     .HasIndex(x => x.GroupEmail).IsUnique();

            // People
            modelBuilder.Entity<Domain.Entities.People.Person>()
                .ToTable("person", "main")
                .Property(x => x.Id).ValueGeneratedOnAdd();
            modelBuilder.Entity<Domain.Entities.People.Person>()
                .HasIndex(x => x.DocumentId).IsUnique();
            modelBuilder.Entity<Domain.Entities.People.Person>()
                .HasIndex(x => x.AcademicRecordNumber).IsUnique();
            modelBuilder.Entity<Domain.Entities.People.Person>()
                .HasIndex(x => x.Name);
            modelBuilder.Entity<Domain.Entities.People.Person>()
                .HasIndex(x => x.Surname1);
            modelBuilder.Entity<Domain.Entities.People.Person>()
                .HasIndex(x => x.Surname2);
            modelBuilder.Entity<Domain.Entities.People.Person>()
                .Property(x => x.ContactMail).HasMaxLength(100);
            modelBuilder.Entity<Domain.Entities.People.Person>()
                .HasIndex(x => x.ContactMail).IsUnique();
            modelBuilder.Entity<Domain.Entities.People.Person>()
                .Property(x => x.DocumentId).HasMaxLength(50);
            modelBuilder.Entity<Domain.Entities.People.Person>()
                .Property(x => x.ContactPhone).HasMaxLength(15);

            modelBuilder.Entity<Domain.Entities.People.Group>()
                .ToTable("group", "main")
                .Property(x => x.Id).ValueGeneratedOnAdd();
            modelBuilder.Entity<Domain.Entities.People.Group>()
                .HasIndex(x => x.Name).IsUnique();
            modelBuilder.Entity<Domain.Entities.People.Group>()
                .Property(x => x.Name).HasMaxLength(50);
            // No es pot eliminar un tipus mentre tingui grups (es valida abans a DeleteGroupTypeCommand).
            modelBuilder.Entity<Domain.Entities.People.Group>()
                .HasOne(x => x.GroupType).WithMany().HasForeignKey(x => x.GroupTypeId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Domain.Entities.People.GroupType>(b =>
            {
                b.ToTable("group_type", "main");
                b.Property(x => x.Id).ValueGeneratedOnAdd();
                b.Property(x => x.Name).HasMaxLength(50);
                b.HasIndex(x => x.Name).IsUnique();
            });

            modelBuilder.Entity<Domain.Entities.People.Course>()
                .ToTable("course", "main")
                .Property(x => x.Id).ValueGeneratedOnAdd();
            modelBuilder.Entity<Domain.Entities.People.Course>()
                .HasIndex(x => x.Name).IsUnique();
            modelBuilder.Entity<Domain.Entities.People.Course>()
                .HasIndex(x => x.Active);
            modelBuilder.Entity<Domain.Entities.People.Course>()
                .HasIndex(x => x.StartDate).IsDescending();
            modelBuilder.Entity<Domain.Entities.People.Course>()
                .Property(x => x.Name).HasMaxLength(50);


            modelBuilder.Entity<Domain.Entities.People.PersonGroupCourse>()
                .ToTable("person_group_course", "main")
                .Property(x => x.Id).ValueGeneratedOnAdd();
            modelBuilder.Entity<Domain.Entities.People.PersonGroupCourse>()
                .HasIndex(x => new { x.PersonId, x.GroupId, x.CourseId }).IsUnique();
            modelBuilder.Entity<Domain.Entities.People.PersonGroupCourse>()
                .HasOne(x => x.Person);
            modelBuilder.Entity<Domain.Entities.People.PersonGroupCourse>()
                .HasOne(x => x.Group);
            modelBuilder.Entity<Domain.Entities.People.PersonGroupCourse>()
                .HasOne(x => x.Course);


            //Events
            modelBuilder.Entity<Domain.Entities.Events.Event>()
                .ToTable("event", "main")
                .Property(x => x.Id).ValueGeneratedOnAdd();
            modelBuilder.Entity<Domain.Entities.Events.Event>()
                .HasIndex(x => x.Code).IsUnique();
            modelBuilder.Entity<Domain.Entities.Events.Event>()
                .Property(x => x.MaxQuantity).HasDefaultValue(1);
            modelBuilder.Entity<Domain.Entities.Events.Event>()
                .Property(x => x.Code).HasMaxLength(20);
            modelBuilder.Entity<Domain.Entities.Events.Event>()
                .HasIndex(x => x.CreationDate).IsDescending();
            modelBuilder.Entity<Domain.Entities.Events.Event>()
                .HasIndex(x => x.PublishDate).IsDescending();
            modelBuilder.Entity<Domain.Entities.Events.Event>()
                .HasIndex(x => x.UnpublishDate).IsDescending();
            modelBuilder.Entity<Domain.Entities.Events.Event>()
                .HasIndex(x => x.CourseId).IsDescending();
            modelBuilder.Entity<Domain.Entities.Events.Event>()
                .HasIndex(x => new { x.CourseId, x.UnpublishDate }).IsDescending();


            modelBuilder.Entity<Domain.Entities.Events.EventPerson>()
                .ToTable("event_person", "main")
                .Property(x => x.Id).ValueGeneratedOnAdd();
            modelBuilder.Entity<Domain.Entities.Events.EventPerson>()
                .Property(x => x.Quantity).HasDefaultValue(1);
            modelBuilder.Entity<Domain.Entities.Events.EventPerson>()
                .HasIndex(x => x.PersonId);
            modelBuilder.Entity<Domain.Entities.Events.EventPerson>()
                .HasIndex(x => new { x.PersonId, x.Paid });
            modelBuilder.Entity<Domain.Entities.Events.EventPerson>()
                .HasIndex(x => new { x.PersonId, x.EventId, OrderId = x.PaidOrderId }).IsUnique();
            modelBuilder.Entity<Domain.Entities.Events.EventPerson>()
                .HasOne(x => x.Person);
            modelBuilder.Entity<Domain.Entities.Events.EventPerson>()
                .HasOne(x => x.Event);
            modelBuilder.Entity<Domain.Entities.Events.EventPerson>()
                .HasOne(x => x.PaidOrder);


            // EventPersonOrder
            modelBuilder.Entity<Domain.Entities.Events.EventPersonOrder>()
                .ToTable("event_person_order", "main")
                .Property(x => x.Id).ValueGeneratedOnAdd();
            modelBuilder.Entity<Domain.Entities.Events.EventPersonOrder>()
                .HasIndex(x => new { x.OrderId, x.EventPersonId });
            modelBuilder.Entity<Domain.Entities.Events.EventPersonOrder>()
                .HasIndex(x => x.EventPersonId);
            modelBuilder.Entity<Domain.Entities.Events.EventPersonOrder>()
                .HasIndex(x => x.OrderId);
            modelBuilder.Entity<Domain.Entities.Events.EventPersonOrder>()
                .Property(x => x.Quantity).HasDefaultValue(1);

            // Event requests
            modelBuilder.Entity<Domain.Entities.EventRequests.EventRequest>(b =>
            {
                b.ToTable("event_request", "main");
                b.Property(x => x.Id).ValueGeneratedOnAdd();
                b.Property(x => x.Title).HasMaxLength(200);
                // UPDATE ... WHERE "Status" = <estat llegit>: si una altra acció ha canviat l'estat abans,
                // no s'actualitza cap fila i EF llança DbUpdateConcurrencyException.
                b.Property(x => x.Status).IsConcurrencyToken();
                b.HasIndex(x => x.Status);
                b.HasIndex(x => x.RequesterUserId);
                // Un esdeveniment només pot venir d'una sol·licitud (també evita crear-ne dos per la mateixa).
                b.HasIndex(x => x.EventId).IsUnique();
                b.HasOne(x => x.Requester).WithMany().HasForeignKey(x => x.RequesterUserId).OnDelete(DeleteBehavior.Restrict);
                b.HasOne(x => x.Course).WithMany().HasForeignKey(x => x.CourseId).OnDelete(DeleteBehavior.Restrict);
                b.HasOne(x => x.Event).WithMany().HasForeignKey(x => x.EventId).OnDelete(DeleteBehavior.SetNull);
                b.HasMany(x => x.Recipients).WithOne().HasForeignKey(x => x.EventRequestId).OnDelete(DeleteBehavior.Cascade);
                b.HasMany(x => x.Transitions).WithOne().HasForeignKey(x => x.EventRequestId).OnDelete(DeleteBehavior.Cascade);
            });
            modelBuilder.Entity<Domain.Entities.EventRequests.EventRequestRecipient>(b =>
            {
                b.ToTable("event_request_recipient", "main");
                b.Property(x => x.Id).ValueGeneratedOnAdd();
                b.HasIndex(x => x.EventRequestId);
            });
            modelBuilder.Entity<Domain.Entities.EventRequests.EventRequestTransition>(b =>
            {
                b.ToTable("event_request_transition", "main");
                b.Property(x => x.Id).ValueGeneratedOnAdd();
                b.HasIndex(x => x.EventRequestId);
                b.HasOne(x => x.Actor).WithMany().HasForeignKey(x => x.ActorUserId).OnDelete(DeleteBehavior.SetNull);
            });

            // Orders
            modelBuilder.Entity<Domain.Entities.Orders.Order>()
                .ToTable("order", "main")
                .Property(x => x.Id).ValueGeneratedOnAdd();
            modelBuilder.Entity<Domain.Entities.Orders.Order>()
                .HasIndex(x => x.Created).IsDescending();
            modelBuilder.Entity<Domain.Entities.Orders.Order>()
                .HasIndex(x => new { x.PaidDate, x.Status }).IsDescending();


            // App config
            modelBuilder.Entity<Domain.Entities.Configuration.AppConfig>()
                .ToTable("app_config", "main")
                .Property(x => x.Id).ValueGeneratedOnAdd();

            // GoogleApi
            modelBuilder.Entity<Domain.Entities.GoogleApi.OuGroupRelation>()
                .ToTable("uo_group_relation", "main")
                .Property(x => x.Id).ValueGeneratedOnAdd();
            modelBuilder.Entity<Domain.Entities.GoogleApi.OuGroupRelation>()
                .HasIndex(x => x.GroupId).IsDescending();

            // Tasks
            modelBuilder.Entity<Domain.Entities.Jobs.Job>()
                .ToTable("job", "main")
                .Property(x => x.Id).ValueGeneratedOnAdd();
            modelBuilder.Entity<Domain.Entities.Jobs.Job>()
                .HasOne(x => x.Log);
            modelBuilder.Entity<Domain.Entities.Jobs.Job>()
                .HasIndex(x => new { x.Type, x.Status }).IsDescending();

            // Log
            modelBuilder.Entity<Domain.Entities.Logs.LogStoreInfo>()
                .ToTable("log_info", "main")
                .Property(x => x.Id).ValueGeneratedOnAdd();
        }

        public async override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            foreach (var entry in ChangeTracker.Entries<Domain.Entities.People.Person>())
            {
                if (entry.State == EntityState.Modified || entry.State == EntityState.Added)
                {
                    entry.Entity.Name = entry.Entity.Name.Trim().ToUpperInvariant();
                    entry.Entity.Surname1 = entry.Entity.Surname1.Trim().ToUpperInvariant();
                    entry.Entity.DocumentId = entry.Entity.DocumentId.Trim().ToUpperInvariant();
                    entry.Entity.Surname2 = !string.IsNullOrEmpty(entry.Entity.Surname2)
                        ? entry.Entity.Surname2.Trim().ToUpperInvariant()
                        : null;
                    entry.Entity.ContactMail = !string.IsNullOrEmpty(entry.Entity.ContactMail)
                        ? entry.Entity.ContactMail.Trim()
                        : null;
                }
            }

            foreach (var entry in ChangeTracker.Entries<Domain.Entities.People.PersonGroupCourse>())
            {
                if (entry.State == EntityState.Modified || entry.State == EntityState.Added)
                {
                    entry.Entity.SubjectsInfo = !string.IsNullOrEmpty(entry.Entity.SubjectsInfo)
                        ? entry.Entity.SubjectsInfo.Trim()
                        : null;
                }
            }

            return await base.SaveChangesAsync(cancellationToken);
        }
    }
}