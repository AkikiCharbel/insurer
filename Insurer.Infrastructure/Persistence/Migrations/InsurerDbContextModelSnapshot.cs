using System;
using Insurer.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Insurer.Infrastructure.Persistence.Migrations
{
    [DbContext(typeof(InsurerDbContext))]
    partial class InsurerDbContextModelSnapshot : ModelSnapshot
    {
        protected override void BuildModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "9.0.8")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);

            modelBuilder.Entity("Insurer.Domain.Entities.Policy", b =>
            {
                b.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("int")
                    .HasAnnotation("SqlServer:Identity", "1, 1");

                b.Property<DateTime>("CreationDate")
                    .HasColumnType("datetime2");

                b.Property<string>("Description")
                    .HasMaxLength(1000)
                    .HasColumnType("nvarchar(1000)");

                b.Property<DateTime>("EffectiveDate")
                    .HasColumnType("datetime2");

                b.Property<DateTime>("ExpiryDate")
                    .HasColumnType("datetime2");

                b.Property<string>("Name")
                    .IsRequired()
                    .HasMaxLength(200)
                    .HasColumnType("nvarchar(200)");

                b.Property<Guid>("PolicyType")
                    .HasColumnType("uniqueidentifier");

                b.HasKey("Id");

                b.ToTable("Policies");
            });

            modelBuilder.Entity("Insurer.Domain.Entities.PolicyMember", b =>
            {
                b.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("int")
                    .HasAnnotation("SqlServer:Identity", "1, 1");

                b.Property<DateTime>("CreatedAt")
                    .HasColumnType("datetime2");

                b.Property<DateTime?>("DateOfBirth")
                    .HasColumnType("datetime2");

                b.Property<string>("FullName")
                    .IsRequired()
                    .HasMaxLength(200)
                    .HasColumnType("nvarchar(200)");

                b.Property<bool>("IsPrimary")
                    .HasColumnType("bit");

                b.Property<int>("PolicyId")
                    .HasColumnType("int");

                b.Property<string>("Relationship")
                    .HasColumnType("nvarchar(max)");

                b.HasKey("Id");

                b.HasIndex("PolicyId");

                b.ToTable("PolicyMembers");
            });

            modelBuilder.Entity("Insurer.Domain.Entities.SubmittedClaim", b =>
            {
                b.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("int")
                    .HasAnnotation("SqlServer:Identity", "1, 1");

                b.Property<decimal>("Amount")
                    .HasColumnType("decimal(18,2)");

                b.Property<DateTime>("ClaimDate")
                    .HasColumnType("datetime2");

                b.Property<DateTime>("CreatedAt")
                    .HasColumnType("datetime2");

                b.Property<string>("Description")
                    .HasColumnType("nvarchar(max)");

                b.Property<int>("PolicyId")
                    .HasColumnType("int");

                b.Property<int?>("PolicyMemberId")
                    .HasColumnType("int");

                b.Property<int>("Status")
                    .HasColumnType("int");

                b.HasKey("Id");

                b.HasIndex("PolicyId");

                b.HasIndex("PolicyMemberId");

                b.ToTable("SubmittedClaims");
            });

            modelBuilder.Entity("Insurer.Domain.Entities.PolicyMember", b =>
            {
                b.HasOne("Insurer.Domain.Entities.Policy", "Policy")
                    .WithMany("Members")
                    .HasForeignKey("PolicyId")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();

                b.Navigation("Policy");
            });

            modelBuilder.Entity("Insurer.Domain.Entities.SubmittedClaim", b =>
            {
                b.HasOne("Insurer.Domain.Entities.Policy", "Policy")
                    .WithMany("Claims")
                    .HasForeignKey("PolicyId")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();

                b.HasOne("Insurer.Domain.Entities.PolicyMember", "PolicyMember")
                    .WithMany()
                    .HasForeignKey("PolicyMemberId")
                    .OnDelete(DeleteBehavior.NoAction);

                b.Navigation("Policy");

                b.Navigation("PolicyMember");
            });

            modelBuilder.Entity("Insurer.Domain.Entities.Policy", b =>
            {
                b.Navigation("Claims");

                b.Navigation("Members");
            });
#pragma warning restore 612, 618
        }
    }
}
