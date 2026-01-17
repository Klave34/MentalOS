using System;
using System.Collections.Generic;
using MentalOS.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MentalOS.Api.Infrastructure.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<JournalEntry> JournalEntries { get; set; }

    public virtual DbSet<Task> Tasks { get; set; }

    public virtual DbSet<ai_chat_message> ai_chat_messages { get; set; }

    public virtual DbSet<ai_chat_session> ai_chat_sessions { get; set; }

    public virtual DbSet<ai_chat_summary> ai_chat_summaries { get; set; }

    public virtual DbSet<coin_transaction> coin_transactions { get; set; }

    public virtual DbSet<daily_summary> daily_summaries { get; set; }

    public virtual DbSet<daily_test> daily_tests { get; set; }

    public virtual DbSet<garden> gardens { get; set; }

    public virtual DbSet<garden_plot> garden_plots { get; set; }

    public virtual DbSet<invoice> invoices { get; set; }

    public virtual DbSet<journal_entry> journal_entries { get; set; }

    public virtual DbSet<permission> permissions { get; set; }

    public virtual DbSet<personality_profile> personality_profiles { get; set; }

    public virtual DbSet<plant_catalog> plant_catalogs { get; set; }

    public virtual DbSet<planting> plantings { get; set; }

    public virtual DbSet<role> roles { get; set; }

    public virtual DbSet<role_permission> role_permissions { get; set; }

    public virtual DbSet<shop_item> shop_items { get; set; }

    public virtual DbSet<specialist> specialists { get; set; }

    public virtual DbSet<streak_history> streak_histories { get; set; }

    public virtual DbSet<subscription> subscriptions { get; set; }

    public virtual DbSet<subscription_payment> subscription_payments { get; set; }

    public virtual DbSet<subscription_plan> subscription_plans { get; set; }

    public virtual DbSet<task1> tasks1 { get; set; }

    public virtual DbSet<task_notification> task_notifications { get; set; }

    public virtual DbSet<task_recurrence> task_recurrences { get; set; }

    public virtual DbSet<user> users { get; set; }

    public virtual DbSet<user_item> user_items { get; set; }

    public virtual DbSet<user_role> user_roles { get; set; }

    public virtual DbSet<user_specialist_access> user_specialist_accesses { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ai_chat_message>(entity =>
        {
            entity.HasKey(e => e.id).HasName("ai_chat_messages_pkey");

            entity.HasIndex(e => new { e.session_id, e.created_at }, "ai_chat_messages_session_id_created_at_idx");

            entity.Property(e => e.id).ValueGeneratedNever();
            entity.Property(e => e.created_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.deleted_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.sender)
                .HasComment("enum: user, assistant, specialist")
                .HasColumnType("character varying");
            entity.Property(e => e.updated_at).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.session).WithMany(p => p.ai_chat_messages)
                .HasForeignKey(d => d.session_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ai_chat_messages_session_id_fkey");
        });

        modelBuilder.Entity<ai_chat_session>(entity =>
        {
            entity.HasKey(e => e.id).HasName("ai_chat_sessions_pkey");

            entity.HasIndex(e => new { e.user_id, e.created_at }, "ai_chat_sessions_user_id_created_at_idx");

            entity.Property(e => e.id).ValueGeneratedNever();
            entity.Property(e => e.created_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.deleted_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.title).HasColumnType("character varying");
            entity.Property(e => e.updated_at).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.user).WithMany(p => p.ai_chat_sessions)
                .HasForeignKey(d => d.user_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ai_chat_sessions_user_id_fkey");
        });

        modelBuilder.Entity<ai_chat_summary>(entity =>
        {
            entity.HasKey(e => e.id).HasName("ai_chat_summaries_pkey");

            entity.HasIndex(e => new { e.session_id, e.created_at }, "ai_chat_summaries_session_id_created_at_idx");

            entity.Property(e => e.id).ValueGeneratedNever();
            entity.Property(e => e.created_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.deleted_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.model)
                .HasComment("np. gpt-4.1 / inny")
                .HasColumnType("character varying");
            entity.Property(e => e.updated_at).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.session).WithMany(p => p.ai_chat_summaries)
                .HasForeignKey(d => d.session_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ai_chat_summaries_session_id_fkey");
        });

        modelBuilder.Entity<coin_transaction>(entity =>
        {
            entity.HasKey(e => e.id).HasName("coin_transactions_pkey");

            entity.HasIndex(e => new { e.user_id, e.created_at }, "coin_transactions_user_id_created_at_idx");

            entity.Property(e => e.id).ValueGeneratedNever();
            entity.Property(e => e.created_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.deleted_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.reason).HasColumnType("character varying");
            entity.Property(e => e.transaction_type)
                .HasComment("enum: earn, spend")
                .HasColumnType("character varying");
            entity.Property(e => e.updated_at).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.user).WithMany(p => p.coin_transactions)
                .HasForeignKey(d => d.user_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("coin_transactions_user_id_fkey");
        });

        modelBuilder.Entity<daily_summary>(entity =>
        {
            entity.HasKey(e => e.id).HasName("daily_summaries_pkey");

            entity.HasIndex(e => e.journal_entry_id, "daily_summaries_journal_entry_id_key").IsUnique();

            entity.HasIndex(e => new { e.user_id, e.summary_date }, "daily_summaries_user_id_summary_date_idx").IsUnique();

            entity.Property(e => e.id).ValueGeneratedNever();
            entity.Property(e => e.created_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.deleted_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.dominant_emotions).HasColumnType("jsonb");
            entity.Property(e => e.updated_at).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.journal_entry).WithOne(p => p.daily_summary)
                .HasForeignKey<daily_summary>(d => d.journal_entry_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("daily_summaries_journal_entry_id_fkey");

            entity.HasOne(d => d.user).WithMany(p => p.daily_summaries)
                .HasForeignKey(d => d.user_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("daily_summaries_user_id_fkey");
        });

        modelBuilder.Entity<daily_test>(entity =>
        {
            entity.HasKey(e => e.id).HasName("daily_tests_pkey");

            entity.HasIndex(e => new { e.user_id, e.test_date }, "daily_tests_user_id_test_date_idx").IsUnique();

            entity.Property(e => e.id).ValueGeneratedNever();
            entity.Property(e => e.answers).HasColumnType("jsonb");
            entity.Property(e => e.created_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.deleted_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.updated_at).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.user).WithMany(p => p.daily_tests)
                .HasForeignKey(d => d.user_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("daily_tests_user_id_fkey");
        });

        modelBuilder.Entity<garden>(entity =>
        {
            entity.HasKey(e => e.id).HasName("gardens_pkey");

            entity.HasIndex(e => e.user_id, "gardens_user_id_idx");

            entity.Property(e => e.id).ValueGeneratedNever();
            entity.Property(e => e.created_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.deleted_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.name)
                .HasComment("np. 'Mój ogród'")
                .HasColumnType("character varying");
            entity.Property(e => e.updated_at).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.user).WithMany(p => p.gardens)
                .HasForeignKey(d => d.user_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("gardens_user_id_fkey");
        });

        modelBuilder.Entity<garden_plot>(entity =>
        {
            entity.HasKey(e => e.id).HasName("garden_plots_pkey");

            entity.HasIndex(e => new { e.garden_id, e.plot_index }, "garden_plots_garden_id_plot_index_idx").IsUnique();

            entity.Property(e => e.id).ValueGeneratedNever();
            entity.Property(e => e.created_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.deleted_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.plot_index).HasComment("numer miejsca w ogrodzie");
            entity.Property(e => e.updated_at).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.garden).WithMany(p => p.garden_plots)
                .HasForeignKey(d => d.garden_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("garden_plots_garden_id_fkey");
        });

        modelBuilder.Entity<invoice>(entity =>
        {
            entity.HasKey(e => e.id).HasName("invoices_pkey");

            entity.HasIndex(e => e.invoice_number, "invoices_invoice_number_key").IsUnique();

            entity.HasIndex(e => e.payment_id, "invoices_payment_id_key").IsUnique();

            entity.Property(e => e.id).ValueGeneratedNever();
            entity.Property(e => e.buyer).HasColumnType("jsonb");
            entity.Property(e => e.created_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.currency)
                .HasDefaultValueSql("'PLN'::character varying")
                .HasColumnType("character varying");
            entity.Property(e => e.deleted_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.invoice_number).HasColumnType("character varying");
            entity.Property(e => e.issued_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.lines).HasColumnType("jsonb");
            entity.Property(e => e.pdf_url).HasColumnType("character varying");
            entity.Property(e => e.seller).HasColumnType("jsonb");
            entity.Property(e => e.updated_at).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.payment).WithOne(p => p.invoice)
                .HasForeignKey<invoice>(d => d.payment_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("invoices_payment_id_fkey");

            entity.HasOne(d => d.user).WithMany(p => p.invoices)
                .HasForeignKey(d => d.user_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("invoices_user_id_fkey");
        });

        modelBuilder.Entity<journal_entry>(entity =>
        {
            entity.HasKey(e => e.id).HasName("journal_entries_pkey");

            entity.HasIndex(e => new { e.user_id, e.created_at }, "journal_entries_user_id_created_at_idx");

            entity.HasIndex(e => new { e.user_id, e.entry_date }, "journal_entries_user_id_entry_date_idx");

            entity.Property(e => e.id).ValueGeneratedNever();
            entity.Property(e => e.audio_url).HasColumnType("character varying");
            entity.Property(e => e.created_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.deleted_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.emotions).HasColumnType("jsonb");
            entity.Property(e => e.entry_type)
                .HasComment("enum np.: text, voice, ai_note, summary")
                .HasColumnType("character varying");
            entity.Property(e => e.transcription_status)
                .HasComment("enum np.: pending, done, failed")
                .HasColumnType("character varying");
            entity.Property(e => e.updated_at).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.user).WithMany(p => p.journal_entries)
                .HasForeignKey(d => d.user_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("journal_entries_user_id_fkey");
        });

        modelBuilder.Entity<permission>(entity =>
        {
            entity.HasKey(e => e.id).HasName("permissions_pkey");

            entity.HasIndex(e => e.code, "permissions_code_key").IsUnique();

            entity.Property(e => e.id).ValueGeneratedNever();
            entity.Property(e => e.code)
                .HasComment("np. journal.read, journal.share, admin.manage_users")
                .HasColumnType("character varying");
            entity.Property(e => e.created_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.deleted_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.updated_at).HasColumnType("timestamp without time zone");
        });

        modelBuilder.Entity<personality_profile>(entity =>
        {
            entity.HasKey(e => e.id).HasName("personality_profiles_pkey");

            entity.HasIndex(e => e.user_id, "personality_profiles_user_id_key").IsUnique();

            entity.Property(e => e.id).ValueGeneratedNever();
            entity.Property(e => e.created_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.deleted_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.personality_type)
                .HasComment("enum np.: supportive, balanced, direct")
                .HasColumnType("character varying");
            entity.Property(e => e.traits).HasColumnType("jsonb");
            entity.Property(e => e.updated_at).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.user).WithOne(p => p.personality_profile)
                .HasForeignKey<personality_profile>(d => d.user_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("personality_profiles_user_id_fkey");
        });

        modelBuilder.Entity<plant_catalog>(entity =>
        {
            entity.HasKey(e => e.id).HasName("plant_catalog_pkey");

            entity.ToTable("plant_catalog");

            entity.Property(e => e.id).ValueGeneratedNever();
            entity.Property(e => e.asset_url).HasColumnType("character varying");
            entity.Property(e => e.coin_cost).HasComment("koszt sadzonki, jeśli kupowana za coins");
            entity.Property(e => e.created_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.deleted_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.name).HasColumnType("character varying");
            entity.Property(e => e.rarity)
                .HasComment("enum: common, rare, epic")
                .HasColumnType("character varying");
            entity.Property(e => e.updated_at).HasColumnType("timestamp without time zone");
        });

        modelBuilder.Entity<planting>(entity =>
        {
            entity.HasKey(e => e.id).HasName("plantings_pkey");

            entity.HasIndex(e => new { e.plot_id, e.planted_at }, "plantings_plot_id_planted_at_idx");

            entity.Property(e => e.id).ValueGeneratedNever();
            entity.Property(e => e.created_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.deleted_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.harvested_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.planted_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.ready_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.status)
                .HasComment("enum: growing, ready, harvested")
                .HasColumnType("character varying");
            entity.Property(e => e.updated_at).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.plant).WithMany(p => p.plantings)
                .HasForeignKey(d => d.plant_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("plantings_plant_id_fkey");

            entity.HasOne(d => d.plot).WithMany(p => p.plantings)
                .HasForeignKey(d => d.plot_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("plantings_plot_id_fkey");
        });

        modelBuilder.Entity<role>(entity =>
        {
            entity.HasKey(e => e.id).HasName("roles_pkey");

            entity.HasIndex(e => e.name, "roles_name_key").IsUnique();

            entity.Property(e => e.id).ValueGeneratedNever();
            entity.Property(e => e.created_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.deleted_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.name)
                .HasComment("np. user, admin, specialist")
                .HasColumnType("character varying");
            entity.Property(e => e.updated_at).HasColumnType("timestamp without time zone");
        });

        modelBuilder.Entity<role_permission>(entity =>
        {
            entity.HasKey(e => e.id).HasName("role_permissions_pkey");

            entity.HasIndex(e => new { e.role_id, e.permission_id }, "role_permissions_role_id_permission_id_idx").IsUnique();

            entity.Property(e => e.id).ValueGeneratedNever();
            entity.Property(e => e.created_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.deleted_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.updated_at).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.permission).WithMany(p => p.role_permissions)
                .HasForeignKey(d => d.permission_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("role_permissions_permission_id_fkey");

            entity.HasOne(d => d.role).WithMany(p => p.role_permissions)
                .HasForeignKey(d => d.role_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("role_permissions_role_id_fkey");
        });

        modelBuilder.Entity<shop_item>(entity =>
        {
            entity.HasKey(e => e.id).HasName("shop_items_pkey");

            entity.Property(e => e.id).ValueGeneratedNever();
            entity.Property(e => e.created_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.deleted_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.is_active).HasDefaultValue(true);
            entity.Property(e => e.name).HasColumnType("character varying");
            entity.Property(e => e.type)
                .HasComment("enum: theme, avatar, feature, practice, premium_credit")
                .HasColumnType("character varying");
            entity.Property(e => e.updated_at).HasColumnType("timestamp without time zone");
        });

        modelBuilder.Entity<specialist>(entity =>
        {
            entity.HasKey(e => e.id).HasName("specialists_pkey");

            entity.HasIndex(e => e.user_id, "specialists_user_id_key").IsUnique();

            entity.Property(e => e.id).ValueGeneratedNever();
            entity.Property(e => e.created_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.deleted_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.license_number).HasColumnType("character varying");
            entity.Property(e => e.specialization)
                .HasComment("psycholog/psychiatra/inne")
                .HasColumnType("character varying");
            entity.Property(e => e.updated_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.user_id).HasComment("specjalista to też konto user z rolą specialist");

            entity.HasOne(d => d.user).WithOne(p => p.specialist)
                .HasForeignKey<specialist>(d => d.user_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("specialists_user_id_fkey");
        });

        modelBuilder.Entity<streak_history>(entity =>
        {
            entity.HasKey(e => e.id).HasName("streak_history_pkey");

            entity.ToTable("streak_history");

            entity.HasIndex(e => new { e.user_id, e.date }, "streak_history_user_id_date_idx").IsUnique();

            entity.Property(e => e.id).ValueGeneratedNever();
            entity.Property(e => e.action)
                .HasComment("enum: increment, reset, maintain")
                .HasColumnType("character varying");
            entity.Property(e => e.created_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.deleted_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.updated_at).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.user).WithMany(p => p.streak_histories)
                .HasForeignKey(d => d.user_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("streak_history_user_id_fkey");
        });

        modelBuilder.Entity<subscription>(entity =>
        {
            entity.HasKey(e => e.id).HasName("subscriptions_pkey");

            entity.HasIndex(e => new { e.user_id, e.current_period_end }, "subscriptions_user_id_current_period_end_idx");

            entity.HasIndex(e => new { e.user_id, e.status }, "subscriptions_user_id_status_idx");

            entity.Property(e => e.id).ValueGeneratedNever();
            entity.Property(e => e.cancel_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.canceled_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.created_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.current_period_end).HasColumnType("timestamp without time zone");
            entity.Property(e => e.current_period_start).HasColumnType("timestamp without time zone");
            entity.Property(e => e.deleted_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.start_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.status)
                .HasComment("enum: active, canceled, past_due, trial")
                .HasColumnType("character varying");
            entity.Property(e => e.updated_at).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.plan).WithMany(p => p.subscriptions)
                .HasForeignKey(d => d.plan_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("subscriptions_plan_id_fkey");

            entity.HasOne(d => d.user).WithMany(p => p.subscriptions)
                .HasForeignKey(d => d.user_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("subscriptions_user_id_fkey");
        });

        modelBuilder.Entity<subscription_payment>(entity =>
        {
            entity.HasKey(e => e.id).HasName("subscription_payments_pkey");

            entity.HasIndex(e => new { e.subscription_id, e.created_at }, "subscription_payments_subscription_id_created_at_idx");

            entity.HasIndex(e => new { e.user_id, e.created_at }, "subscription_payments_user_id_created_at_idx");

            entity.Property(e => e.id).ValueGeneratedNever();
            entity.Property(e => e.created_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.currency)
                .HasDefaultValueSql("'PLN'::character varying")
                .HasColumnType("character varying");
            entity.Property(e => e.deleted_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.paid_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.provider)
                .HasComment("np. stripe/payu/mock")
                .HasColumnType("character varying");
            entity.Property(e => e.provider_payment_id).HasColumnType("character varying");
            entity.Property(e => e.status)
                .HasComment("enum: pending, paid, failed, refunded")
                .HasColumnType("character varying");
            entity.Property(e => e.updated_at).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.subscription).WithMany(p => p.subscription_payments)
                .HasForeignKey(d => d.subscription_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("subscription_payments_subscription_id_fkey");

            entity.HasOne(d => d.user).WithMany(p => p.subscription_payments)
                .HasForeignKey(d => d.user_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("subscription_payments_user_id_fkey");
        });

        modelBuilder.Entity<subscription_plan>(entity =>
        {
            entity.HasKey(e => e.id).HasName("subscription_plans_pkey");

            entity.HasIndex(e => e.code, "subscription_plans_code_key").IsUnique();

            entity.Property(e => e.id).ValueGeneratedNever();
            entity.Property(e => e.code)
                .HasComment("np. premium_monthly, premium_yearly")
                .HasColumnType("character varying");
            entity.Property(e => e.created_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.currency)
                .HasDefaultValueSql("'PLN'::character varying")
                .HasColumnType("character varying");
            entity.Property(e => e.deleted_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.interval)
                .HasComment("enum: month, year")
                .HasColumnType("character varying");
            entity.Property(e => e.is_active).HasDefaultValue(true);
            entity.Property(e => e.name).HasColumnType("character varying");
            entity.Property(e => e.updated_at).HasColumnType("timestamp without time zone");
        });

        modelBuilder.Entity<task1>(entity =>
        {
            entity.HasKey(e => e.id).HasName("tasks_pkey");

            entity.ToTable("tasks");

            entity.HasIndex(e => new { e.user_id, e.is_completed, e.task_at }, "tasks_user_id_is_completed_task_at_idx");

            entity.HasIndex(e => new { e.user_id, e.task_at }, "tasks_user_id_task_at_idx");

            entity.Property(e => e.id).ValueGeneratedNever();
            entity.Property(e => e.category).HasColumnType("character varying");
            entity.Property(e => e.completed_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.created_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.deleted_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.icon).HasColumnType("character varying");
            entity.Property(e => e.is_completed).HasDefaultValue(false);
            entity.Property(e => e.priority)
                .HasComment("enum: low, medium, high")
                .HasColumnType("character varying");
            entity.Property(e => e.task_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.title).HasColumnType("character varying");
            entity.Property(e => e.updated_at).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.user).WithMany(p => p.task1s)
                .HasForeignKey(d => d.user_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("tasks_user_id_fkey");
        });

        modelBuilder.Entity<task_notification>(entity =>
        {
            entity.HasKey(e => e.id).HasName("task_notifications_pkey");

            entity.HasIndex(e => new { e.task_id, e.notify_at }, "task_notifications_task_id_notify_at_idx");

            entity.Property(e => e.id).ValueGeneratedNever();
            entity.Property(e => e.created_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.deleted_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.is_sent).HasDefaultValue(false);
            entity.Property(e => e.notify_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.sent_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.updated_at).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.task).WithMany(p => p.task_notifications)
                .HasForeignKey(d => d.task_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("task_notifications_task_id_fkey");
        });

        modelBuilder.Entity<task_recurrence>(entity =>
        {
            entity.HasKey(e => e.id).HasName("task_recurrence_pkey");

            entity.ToTable("task_recurrence");

            entity.HasIndex(e => e.task_id, "task_recurrence_task_id_key").IsUnique();

            entity.Property(e => e.id).ValueGeneratedNever();
            entity.Property(e => e.created_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.deleted_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.rrule).HasComment("np. FREQ=WEEKLY;INTERVAL=1;BYDAY=MO,WE,FR");
            entity.Property(e => e.timezone)
                .HasComment("np. Europe/Warsaw")
                .HasColumnType("character varying");
            entity.Property(e => e.updated_at).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.task).WithOne(p => p.task_recurrence)
                .HasForeignKey<task_recurrence>(d => d.task_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("task_recurrence_task_id_fkey");
        });

        modelBuilder.Entity<user>(entity =>
        {
            entity.HasKey(e => e.id).HasName("users_pkey");

            entity.HasIndex(e => e.email, "users_email_idx").IsUnique();

            entity.HasIndex(e => e.email, "users_email_key").IsUnique();

            entity.Property(e => e.id).ValueGeneratedNever();
            entity.Property(e => e.avatar).HasColumnType("character varying");
            entity.Property(e => e.coins_balance).HasDefaultValue(0);
            entity.Property(e => e.created_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.deleted_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.email).HasColumnType("character varying");
            entity.Property(e => e.first_name).HasColumnType("character varying");
            entity.Property(e => e.is_premium).HasDefaultValue(false);
            entity.Property(e => e.last_name).HasColumnType("character varying");
            entity.Property(e => e.password_hash).HasColumnType("character varying");
            entity.Property(e => e.streak_active).HasDefaultValue(false);
            entity.Property(e => e.streak_count).HasDefaultValue(0);
            entity.Property(e => e.updated_at).HasColumnType("timestamp without time zone");
        });

        modelBuilder.Entity<user_item>(entity =>
        {
            entity.HasKey(e => e.id).HasName("user_items_pkey");

            entity.HasIndex(e => new { e.user_id, e.item_id }, "user_items_user_id_item_id_idx").IsUnique();

            entity.HasIndex(e => new { e.user_id, e.purchased_at }, "user_items_user_id_purchased_at_idx");

            entity.Property(e => e.id).ValueGeneratedNever();
            entity.Property(e => e.created_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.deleted_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.is_active).HasDefaultValue(true);
            entity.Property(e => e.purchased_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.updated_at).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.item).WithMany(p => p.user_items)
                .HasForeignKey(d => d.item_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("user_items_item_id_fkey");

            entity.HasOne(d => d.user).WithMany(p => p.user_items)
                .HasForeignKey(d => d.user_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("user_items_user_id_fkey");
        });

        modelBuilder.Entity<user_role>(entity =>
        {
            entity.HasKey(e => e.id).HasName("user_roles_pkey");

            entity.HasIndex(e => new { e.user_id, e.role_id }, "user_roles_user_id_role_id_idx").IsUnique();

            entity.Property(e => e.id).ValueGeneratedNever();
            entity.Property(e => e.created_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.deleted_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.updated_at).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.role).WithMany(p => p.user_roles)
                .HasForeignKey(d => d.role_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("user_roles_role_id_fkey");

            entity.HasOne(d => d.user).WithMany(p => p.user_roles)
                .HasForeignKey(d => d.user_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("user_roles_user_id_fkey");
        });

        modelBuilder.Entity<user_specialist_access>(entity =>
        {
            entity.HasKey(e => e.id).HasName("user_specialist_access_pkey");

            entity.ToTable("user_specialist_access");

            entity.HasIndex(e => new { e.user_id, e.specialist_id }, "user_specialist_access_user_id_specialist_id_idx").IsUnique();

            entity.Property(e => e.id).ValueGeneratedNever();
            entity.Property(e => e.access_level)
                .HasComment("enum: summaries, journal, stats, full")
                .HasColumnType("character varying");
            entity.Property(e => e.created_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.deleted_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.granted_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.revoked_at).HasColumnType("timestamp without time zone");
            entity.Property(e => e.updated_at).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.specialist).WithMany(p => p.user_specialist_accesses)
                .HasForeignKey(d => d.specialist_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("user_specialist_access_specialist_id_fkey");

            entity.HasOne(d => d.user).WithMany(p => p.user_specialist_accesses)
                .HasForeignKey(d => d.user_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("user_specialist_access_user_id_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
