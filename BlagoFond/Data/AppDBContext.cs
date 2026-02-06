using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BlagoFond.Models;
using Microsoft.EntityFrameworkCore;

namespace BlagoFond.Data
{
    public class AppDbContext : Microsoft.EntityFrameworkCore.DbContext
    {
        public AppDbContext()
        {
        }

        // СПРАВОЧНИКИ
        public Microsoft.EntityFrameworkCore.DbSet<UserRole> user_roles { get; set; }
        public Microsoft.EntityFrameworkCore.DbSet<UserStatus> user_status { get; set; }
        public Microsoft.EntityFrameworkCore.DbSet<BeneficiaryCategory> beneficiary_categories { get; set; }
        public Microsoft.EntityFrameworkCore.DbSet<AssistType> assist_types { get; set; }
        public Microsoft.EntityFrameworkCore.DbSet<DonationStatus> donation_status{ get; set; }
        public Microsoft.EntityFrameworkCore.DbSet<DonationType> donation_types { get; set; }
        public Microsoft.EntityFrameworkCore.DbSet<PaymentMethod> payment_methods { get; set; }
        public Microsoft.EntityFrameworkCore.DbSet<RequestStatus> request_status { get; set; }
        public Microsoft.EntityFrameworkCore.DbSet<UrgencyLevel> urgency_level { get; set; }
        public Microsoft.EntityFrameworkCore.DbSet<EventType> event_types { get; set; }
        public Microsoft.EntityFrameworkCore.DbSet<EventStatus> event_status { get; set; }
        public Microsoft.EntityFrameworkCore.DbSet<ParticipationStatus> participation_status { get; set; }

        // ОСНОВНЫЕ ТАБЛИЦЫ
        public Microsoft.EntityFrameworkCore.DbSet<User> users { get; set; }
        public Microsoft.EntityFrameworkCore.DbSet<UserProfile> user_profiles { get; set; }
        public Microsoft.EntityFrameworkCore.DbSet<Beneficiary> beneficiaries { get; set; }
        public Microsoft.EntityFrameworkCore.DbSet<BeneficiaryContact> beneficiary_contacts { get; set; }
        public Microsoft.EntityFrameworkCore.DbSet<BeneficiaryAddress> beneficiary_address { get; set; }
        public Microsoft.EntityFrameworkCore.DbSet<AssistanceProgram> assistance_programs { get; set; }
        public Microsoft.EntityFrameworkCore.DbSet<ProgramCoordinator> program_coordinators { get; set; }
        public Microsoft.EntityFrameworkCore.DbSet<AssistanceRequest> assistance_requests { get; set; }
        public Microsoft.EntityFrameworkCore.DbSet<Donation> donations { get; set; }
        public Microsoft.EntityFrameworkCore.DbSet<DonationAssignment> donation_assignments { get; set; }
        public Microsoft.EntityFrameworkCore.DbSet<ProvidedAssistance> provided_assistances { get; set; }
        public Microsoft.EntityFrameworkCore.DbSet<Volunteer> volunteers { get; set; }
        public Microsoft.EntityFrameworkCore.DbSet<Event> events { get; set; }
        public Microsoft.EntityFrameworkCore.DbSet<EventParticipation> event_participation { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Получаем строку подключения
                string connectionString = GetConnectionString();

                // Для PostgreSQL используем Npgsql
                optionsBuilder.UseNpgsql(connectionString);
            }
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<DonationStatus>(entity =>
            {
                entity.HasKey(ds => ds.DonationStatusId);
                entity.Property(ds => ds.DonationStatusId)
                    .HasColumnName("donation_statusid");

                entity.HasMany(ds => ds.Donations)
                    .WithOne(d => d.DonationStatus)
                    .HasForeignKey(d => d.DonationStatusId)
                    .HasConstraintName("FK_Donations_DonationStatus");
            });

            // Конфигурация для Donation
            modelBuilder.Entity<Donation>(entity =>
            {
                entity.HasOne(d => d.DonationStatus)
                    .WithMany(ds => ds.Donations)
                    .HasForeignKey(d => d.DonationStatusId)
                    .HasConstraintName("FK_Donations_DonationStatus");

                entity.Property(d => d.DonationStatusId)
                    .HasColumnName("donation_statusid");
            });

            modelBuilder.Entity<Donation>(entity =>
            {
                // Связь Donor (UsersId -> User как донор)
                entity.HasOne(d => d.Donor)
                    .WithMany(u => u.Donations)
                    .HasForeignKey(d => d.UsersId)
                    .HasConstraintName("FK_Donations_Donor")
                    .OnDelete(DeleteBehavior.Restrict);

                // Связь RecordedByUser (RecordedBy -> User как записавший)
                entity.HasOne(d => d.RecordedByUser)
                    .WithMany(u => u.RecordedDonations)
                    .HasForeignKey(d => d.RecordedBy)
                    .HasConstraintName("FK_Donations_RecordedBy")
                    .OnDelete(DeleteBehavior.Restrict);

                // Связь с DonationType
                entity.HasOne(d => d.DonationType)
                    .WithMany()
                    .HasForeignKey(d => d.DonationTypesId)
                    .HasConstraintName("FK_Donations_DonationType");

                // Связь с PaymentMethod
                entity.HasOne(d => d.PaymentMethod)
                    .WithMany()
                    .HasForeignKey(d => d.PaymentMethodId)
                    .HasConstraintName("FK_Donations_PaymentMethod");

                // Связь с DonationStatus
                entity.HasOne(d => d.DonationStatus)
                    .WithMany()
                    .HasForeignKey(d => d.DonationStatusId)
                    .HasConstraintName("FK_Donations_DonationStatus");

                entity.Property(d => d.DonationStatusId)
                    .HasColumnName("donation_statusid");
            });

            modelBuilder.Entity<User>()
                .HasOne(u => u.UserProfile)
                .WithOne(p => p.User)
                .HasForeignKey<UserProfile>(p => p.UsersId)
                .OnDelete(DeleteBehavior.Cascade);

            // Настройка отношения User - UserRole (многие к одному)
            modelBuilder.Entity<User>()
                .HasOne(u => u.UserRole)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.UserRoleId)
                .OnDelete(DeleteBehavior.Restrict);

            // Настройка имен столбцов
            modelBuilder.Entity<User>()
                .Property(u => u.UsersId)
                .HasColumnName("usersid");

            modelBuilder.Entity<UserRole>()
                .Property(r => r.UserRolesId)
                .HasColumnName("user_roleid");

            modelBuilder.Entity<UserProfile>()
                .Property(p => p.UserProfilesId)
                .HasColumnName("user_profilesid");

            // Также добавьте явные указания для других столбцов Donation
            modelBuilder.Entity<Donation>()
                .Property(d => d.DonationsId)
                .HasColumnName("donationsid");

            modelBuilder.Entity<Donation>()
                .Property(d => d.DonationTypesId)
                .HasColumnName("donation_typesid");

            modelBuilder.Entity<Donation>()
                .Property(d => d.PaymentMethodId)
                .HasColumnName("payment_methodid");

            modelBuilder.Entity<Donation>()
                .Property(d => d.UsersId)
                .HasColumnName("usersid");

            modelBuilder.Entity<Donation>()
                .Property(d => d.RecordedBy)
                .HasColumnName("recorded_by");

            // Уникальные индексы
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<Beneficiary>()
                .HasIndex(b => b.IdentityNumber)
                .IsUnique();

            modelBuilder.Entity<AssistanceProgram>()
                .HasIndex(ap => ap.ProgramCode)
                .IsUnique();

            modelBuilder.Entity<AssistanceRequest>()
                .HasIndex(ar => ar.RequestNumber)
                .IsUnique();

            modelBuilder.Entity<Donation>()
                .HasIndex(d => d.DonationNumber)
                .IsUnique();

            modelBuilder.Entity<ProvidedAssistance>()
                .HasIndex(pa => pa.AssistNumber)
                .IsUnique();

            modelBuilder.Entity<Volunteer>()
                .HasIndex(v => v.UsersId)
                .IsUnique();

            modelBuilder.Entity<Event>()
                .HasIndex(e => e.EventNumber)
                .IsUnique();

            // Связи один-к-одному
            modelBuilder.Entity<User>()
                .HasOne(u => u.UserProfile)
                .WithOne(up => up.User)
                .HasForeignKey<UserProfile>(up => up.UsersId);

            modelBuilder.Entity<User>()
                .HasOne(u => u.Volunteer)
                .WithOne(v => v.User)
                .HasForeignKey<Volunteer>(v => v.UsersId);

            // Связь многие-ко-многим (через ProgramCoordinators)
            modelBuilder.Entity<ProgramCoordinator>()
                .HasIndex(pc => new { pc.UsersId, pc.AssistanceProgramsId })
                .IsUnique();

            // Связь многие-ко-многим (через EventParticipations)
            modelBuilder.Entity<EventParticipation>()
                .HasIndex(ep => new { ep.EventsId, ep.VolunteerId })
                .IsUnique();

            // Ограничения NOT NULL
            modelBuilder.Entity<User>()
                .Property(u => u.Username)
                .IsRequired();

            modelBuilder.Entity<User>()
                .Property(u => u.PasswordHash)
                .IsRequired();

            modelBuilder.Entity<User>()
                .Property(u => u.Email)
                .IsRequired();

            modelBuilder.Entity<UserProfile>()
                .Property(up => up.FirstName)
                .IsRequired();

            modelBuilder.Entity<UserProfile>()
                .Property(up => up.SecondName)
                .IsRequired();

            modelBuilder.Entity<Beneficiary>()
                .Property(b => b.IdentityNumber)
                .IsRequired();

            modelBuilder.Entity<Beneficiary>()
                .Property(b => b.FirstName)
                .IsRequired();

            modelBuilder.Entity<Beneficiary>()
                .Property(b => b.SecondName)
                .IsRequired();

            modelBuilder.Entity<AssistanceProgram>()
                .Property(ap => ap.ProgramCode)
                .IsRequired();

            modelBuilder.Entity<AssistanceProgram>()
                .Property(ap => ap.ProgramName)
                .IsRequired();

            modelBuilder.Entity<AssistanceProgram>()
                .Property(ap => ap.StartDate)
                .IsRequired();
        }
        private string GetConnectionString()
        {
            // Читаем из appsettings.json или .env
            // Возвращаем строку подключения
            return "Host=localhost;Port=5432;Database=Blago_Fond;Username=postgres;Password=frag332211!";
        }
    }
}