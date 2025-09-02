using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace API.Models
{
    public partial class AssPrnContext : DbContext
    {
        public AssPrnContext()
        {
        }

        public AssPrnContext(DbContextOptions<AssPrnContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Admin> Admins { get; set; } = null!;
        public virtual DbSet<Category> Categories { get; set; } = null!;
        public virtual DbSet<Product> Products { get; set; } = null!;
        public virtual DbSet<Rating> Ratings { get; set; } = null!;
        public virtual DbSet<Report> Reports { get; set; } = null!;
        public virtual DbSet<Suggestion> Suggestions { get; set; } = null!;
        public virtual DbSet<User> Users { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var config = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
                String ConnectionStr = config.GetConnectionString("DB");

                optionsBuilder.UseSqlServer(ConnectionStr);
            }

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Admin>(entity =>
            {
                entity.ToTable("Admin");

                entity.HasIndex(e => e.AdminEmail, "UQ__Admin__C2C731F057DB1F75")
                    .IsUnique();

                entity.Property(e => e.AdminId).HasColumnName("admin_id");

                entity.Property(e => e.AdminEmail)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("admin_email");

                entity.Property(e => e.AdminName)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("admin_name");

                entity.Property(e => e.AdminPassword)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("admin_password");
            });

            modelBuilder.Entity<Category>(entity =>
            {
                entity.Property(e => e.CategoryId).HasColumnName("category_id");

                entity.Property(e => e.CategoryName)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("category_name");
            });

            modelBuilder.Entity<Product>(entity =>
            {
                entity.Property(e => e.ProductId).HasColumnName("product_id");

                entity.Property(e => e.AdminId).HasColumnName("admin_id");

                entity.Property(e => e.CategoryId).HasColumnName("category_id");

                entity.Property(e => e.ImageDetail1)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("image_detail1");

                entity.Property(e => e.ImageDetail2)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("image_detail2");

                entity.Property(e => e.ImageDetail3)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("image_detail3");

                entity.Property(e => e.Price)
                    .HasColumnType("decimal(10, 2)")
                    .HasColumnName("price");

                entity.Property(e => e.ProductDescription)
                    .HasColumnType("text")
                    .HasColumnName("product_description");

                entity.Property(e => e.ProductImageUrl)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("product_image_url");

                entity.Property(e => e.ProductName)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("product_name");

                entity.Property(e => e.Text1)
                    .HasColumnType("text")
                    .HasColumnName("text1");

                entity.Property(e => e.Text2)
                    .HasColumnType("text")
                    .HasColumnName("text2");

                entity.Property(e => e.Text3)
                    .HasColumnType("text")
                    .HasColumnName("text3");

                entity.Property(e => e.UploadDate)
                    .HasColumnType("datetime")
                    .HasColumnName("upload_date");

                entity.HasOne(d => d.Admin)
                    .WithMany(p => p.Products)
                    .HasForeignKey(d => d.AdminId)
                    .HasConstraintName("FK__Products__admin___29572725");

                entity.HasOne(d => d.Category)
                    .WithMany(p => p.Products)
                    .HasForeignKey(d => d.CategoryId)
                    .HasConstraintName("FK__Products__catego__2A4B4B5E");
            });

            modelBuilder.Entity<Rating>(entity =>
            {
                entity.Property(e => e.RatingId).HasColumnName("rating_id");

                entity.Property(e => e.Comment)
                    .HasColumnType("text")
                    .HasColumnName("comment");

                entity.Property(e => e.ProductId).HasColumnName("product_id");

                entity.Property(e => e.Rating1).HasColumnName("rating");

                entity.Property(e => e.RatingDate)
                    .HasColumnType("datetime")
                    .HasColumnName("rating_date")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.UserId).HasColumnName("user_id");

                entity.HasOne(d => d.Product)
                    .WithMany(p => p.Ratings)
                    .HasForeignKey(d => d.ProductId)
                    .HasConstraintName("FK__Ratings__product__32E0915F");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.Ratings)
                    .HasForeignKey(d => d.UserId)
                    .HasConstraintName("FK__Ratings__user_id__31EC6D26");
            });

            modelBuilder.Entity<Report>(entity =>
            {
                entity.ToTable("Report");

                entity.Property(e => e.ReportId).HasColumnName("report_id");

                entity.Property(e => e.RatingId).HasColumnName("rating_id");

                entity.Property(e => e.ReportDate)
                    .HasColumnType("datetime")
                    .HasColumnName("report_date")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.UserId).HasColumnName("user_id");

                entity.HasOne(d => d.Rating)
                    .WithMany(p => p.Reports)
                    .HasForeignKey(d => d.RatingId)
                    .HasConstraintName("FK_Report_Rating");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.Reports)
                    .HasForeignKey(d => d.UserId)
                    .HasConstraintName("FK_Report_User");
            });

            modelBuilder.Entity<Suggestion>(entity =>
            {
                entity.Property(e => e.SuggestionId).HasColumnName("suggestion_id");

                entity.Property(e => e.ProductId).HasColumnName("product_id");

                entity.Property(e => e.StoreUrl)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("store_url");

                entity.Property(e => e.SuggestedStore)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("suggested_store");

                entity.HasOne(d => d.Product)
                    .WithMany(p => p.Suggestions)
                    .HasForeignKey(d => d.ProductId)
                    .HasConstraintName("FK__Suggestio__produ__35BCFE0A");
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(e => e.UserEmail, "UQ__Users__B0FBA212A0AAE4AF")
                    .IsUnique();

                entity.Property(e => e.UserId).HasColumnName("user_id");

                entity.Property(e => e.UserEmail)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("user_email");

                entity.Property(e => e.UserName)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("user_name");

                entity.Property(e => e.UserPassword)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("user_password");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
