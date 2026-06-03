using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Object_Entity_Model.Models;

public partial class JoinsContext : DbContext
{
    //default constructor
    public JoinsContext()
    {
    }

    //parameterized constructor
    public JoinsContext(DbContextOptions<JoinsContext> options)
        : base(options)
    {
    }

    //entity classes => Represent my db tables => a connection b/w my class and database.

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    //method that will configure my DbContext Class => it will specify the configuration parameters to tell this class will connect to which database
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server = localhost; Database = joins; TrustServerCertificate = true; Integrated Security = true;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.DeptId).HasName("PK__Departme__DCA659741CE93A9D");

            entity.ToTable("Department");

            entity.HasIndex(e => e.DeptCode, "UQ__Departme__799C94D51239C139").IsUnique();

            entity.HasIndex(e => new { e.DeptId, e.DeptName }, "compositeIndexONDept");

            entity.HasIndex(e => e.DeptName, "dept_name_index");

            entity.Property(e => e.DeptId)
                .ValueGeneratedNever()
                .HasColumnName("dept_id");
            entity.Property(e => e.DeptCode)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("dept_code");
            entity.Property(e => e.DeptName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("dept_name");
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.EmpId).HasName("PK__Employee__1299A861E59D1EBB");

            entity.ToTable("Employee", tb => tb.HasTrigger("Employee_insert_trigger"));

            entity.HasIndex(e => e.EmailId, "filtered_index").HasFilter("([email_id] IS NOT NULL)");

            entity.HasIndex(e => e.PhoneNumber, "phoneNumber");

            entity.Property(e => e.EmpId)
                .ValueGeneratedNever()
                .HasColumnName("emp_id");
            entity.Property(e => e.DeptId).HasColumnName("dept_id");
            entity.Property(e => e.EmailId)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("email_id");
            entity.Property(e => e.EmpName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("emp_name");
            entity.Property(e => e.ManagerId).HasColumnName("manager_id");
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("phoneNumber");
            entity.Property(e => e.Salary)
                .HasDefaultValue(10000m)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("salary");

            entity.HasOne(d => d.Dept).WithMany(p => p.Employees)
                .HasForeignKey(d => d.DeptId)
                .HasConstraintName("FK__Employee__dept_i__5812160E");

            entity.HasOne(d => d.Manager).WithMany(p => p.InverseManager)
                .HasForeignKey(d => d.ManagerId)
                .HasConstraintName("foreign_key_manager");
        });
        modelBuilder.HasSequence<int>("enrollment_sequence")
            .HasMin(1L)
            .HasMax(20L)
            .IsCyclic();

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
