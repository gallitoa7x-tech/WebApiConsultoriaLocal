using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace WebApiConsultoriaLocal.Models;

public partial class SistemalegalContext : DbContext
{
    public SistemalegalContext()
    {
    }

    public SistemalegalContext(DbContextOptions<SistemalegalContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Abogado> Abogados { get; set; }

    public virtual DbSet<Caso> Casos { get; set; }

    public virtual DbSet<Citum> Cita { get; set; }

    public virtual DbSet<Cliente> Clientes { get; set; }

    public virtual DbSet<Documento> Documentos { get; set; }

    public virtual DbSet<Especialidad> Especialidads { get; set; }

    public virtual DbSet<Estado> Estados { get; set; }

    public virtual DbSet<Factura> Facturas { get; set; }

    public virtual DbSet<Metodopago> Metodopagos { get; set; }

    public virtual DbSet<Pago> Pagos { get; set; }

    public virtual DbSet<Persona> Personas { get; set; }

    public virtual DbSet<Servicio> Servicios { get; set; }

    public virtual DbSet<Tipocaso> Tipocasos { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=localhost;port=3306;database=sistemalegal;uid=root;password=V2027_blackmt", Microsoft.EntityFrameworkCore.ServerVersion.Parse("12.2.1-mariadb"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_unicode_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Abogado>(entity =>
        {
            entity.HasKey(e => e.IdPersona).HasName("PRIMARY");

            entity.ToTable("abogado");

            entity.HasIndex(e => e.IdEspecialidad, "FK_Abogado_Especialidad");

            entity.HasIndex(e => e.NumCedula, "NumCedula").IsUnique();

            entity.Property(e => e.IdPersona)
                .ValueGeneratedNever()
                .HasColumnType("int(11)")
                .HasColumnName("ID_Persona");
            entity.Property(e => e.AniosExperiencia).HasColumnType("int(11)");
            entity.Property(e => e.IdEspecialidad)
                .HasColumnType("int(11)")
                .HasColumnName("ID_Especialidad");
            entity.Property(e => e.NumCedula).HasMaxLength(30);

            entity.HasOne(d => d.IdEspecialidadNavigation).WithMany(p => p.Abogados)
                .HasForeignKey(d => d.IdEspecialidad)
                .HasConstraintName("FK_Abogado_Especialidad");

            entity.HasOne(d => d.IdPersonaNavigation).WithOne(p => p.Abogado)
                .HasForeignKey<Abogado>(d => d.IdPersona)
                .HasConstraintName("FK_Abogado_Persona");
        });

        modelBuilder.Entity<Caso>(entity =>
        {
            entity.HasKey(e => e.IdCaso).HasName("PRIMARY");

            entity.ToTable("caso");

            entity.HasIndex(e => e.IdAbogado, "FK_Caso_Abogado");

            entity.HasIndex(e => e.IdCliente, "FK_Caso_Cliente");

            entity.HasIndex(e => e.IdEstado, "FK_Caso_Estado");

            entity.HasIndex(e => e.IdTipoCaso, "FK_Caso_Tipo");

            entity.Property(e => e.IdCaso)
                .HasColumnType("int(11)")
                .HasColumnName("ID_Caso");
            entity.Property(e => e.IdAbogado)
                .HasColumnType("int(11)")
                .HasColumnName("ID_Abogado");
            entity.Property(e => e.IdCliente)
                .HasColumnType("int(11)")
                .HasColumnName("ID_Cliente");
            entity.Property(e => e.IdEstado)
                .HasColumnType("int(11)")
                .HasColumnName("ID_Estado");
            entity.Property(e => e.IdTipoCaso)
                .HasColumnType("int(11)")
                .HasColumnName("ID_TipoCaso");

            entity.HasOne(d => d.IdAbogadoNavigation).WithMany(p => p.Casos)
                .HasForeignKey(d => d.IdAbogado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Caso_Abogado");

            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.Casos)
                .HasForeignKey(d => d.IdCliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Caso_Cliente");

            entity.HasOne(d => d.IdEstadoNavigation).WithMany(p => p.Casos)
                .HasForeignKey(d => d.IdEstado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Caso_Estado");

            entity.HasOne(d => d.IdTipoCasoNavigation).WithMany(p => p.Casos)
                .HasForeignKey(d => d.IdTipoCaso)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Caso_Tipo");
        });

        modelBuilder.Entity<Citum>(entity =>
        {
            entity.HasKey(e => e.IdCita).HasName("PRIMARY");

            entity.ToTable("cita");

            entity.HasIndex(e => e.IdCaso, "FK_Cita_Caso");

            entity.HasIndex(e => e.IdEstado, "FK_Cita_Estado");

            entity.Property(e => e.IdCita)
                .HasColumnType("int(11)")
                .HasColumnName("ID_Cita");
            entity.Property(e => e.Hora).HasColumnType("time");
            entity.Property(e => e.IdCaso)
                .HasColumnType("int(11)")
                .HasColumnName("ID_Caso");
            entity.Property(e => e.IdEstado)
                .HasColumnType("int(11)")
                .HasColumnName("ID_Estado");

            entity.HasOne(d => d.IdCasoNavigation).WithMany(p => p.Cita)
                .HasForeignKey(d => d.IdCaso)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Cita_Caso");

            entity.HasOne(d => d.IdEstadoNavigation).WithMany(p => p.Cita)
                .HasForeignKey(d => d.IdEstado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Cita_Estado");
        });

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(e => e.IdPersona).HasName("PRIMARY");

            entity.ToTable("cliente");

            entity.Property(e => e.IdPersona)
                .ValueGeneratedNever()
                .HasColumnType("int(11)")
                .HasColumnName("ID_Persona");
            entity.Property(e => e.NombreEmpresa).HasMaxLength(100);

            entity.HasOne(d => d.IdPersonaNavigation).WithOne(p => p.Cliente)
                .HasForeignKey<Cliente>(d => d.IdPersona)
                .HasConstraintName("FK_Cliente_Persona");
        });

        modelBuilder.Entity<Documento>(entity =>
        {
            entity.HasKey(e => e.IdDocumento).HasName("PRIMARY");

            entity.ToTable("documento");

            entity.HasIndex(e => e.IdCaso, "FK_Documento_Caso");

            entity.Property(e => e.IdDocumento)
                .HasColumnType("int(11)")
                .HasColumnName("ID_Documento");
            entity.Property(e => e.FechaSubida).HasColumnType("datetime");
            entity.Property(e => e.IdCaso)
                .HasColumnType("int(11)")
                .HasColumnName("ID_Caso");
            entity.Property(e => e.NombreArchivo).HasMaxLength(100);
            entity.Property(e => e.TipoArchivo).HasMaxLength(20);

            entity.HasOne(d => d.IdCasoNavigation).WithMany(p => p.Documentos)
                .HasForeignKey(d => d.IdCaso)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Documento_Caso");
        });

        modelBuilder.Entity<Especialidad>(entity =>
        {
            entity.HasKey(e => e.IdEspecialidad).HasName("PRIMARY");

            entity.ToTable("especialidad");

            entity.Property(e => e.IdEspecialidad)
                .HasColumnType("int(11)")
                .HasColumnName("ID_Especialidad");
            entity.Property(e => e.Nombre).HasMaxLength(50);
        });

        modelBuilder.Entity<Estado>(entity =>
        {
            entity.HasKey(e => e.IdEstado).HasName("PRIMARY");

            entity.ToTable("estado");

            entity.Property(e => e.IdEstado)
                .HasColumnType("int(11)")
                .HasColumnName("ID_Estado");
            entity.Property(e => e.Nombre).HasMaxLength(30);
        });

        modelBuilder.Entity<Factura>(entity =>
        {
            entity.HasKey(e => e.IdFactura).HasName("PRIMARY");

            entity.ToTable("factura");

            entity.HasIndex(e => e.IdCaso, "FK_Factura_Caso");

            entity.Property(e => e.IdFactura)
                .HasColumnType("int(11)")
                .HasColumnName("ID_Factura");
            entity.Property(e => e.IdCaso)
                .HasColumnType("int(11)")
                .HasColumnName("ID_Caso");
            entity.Property(e => e.MontoTotal).HasPrecision(10, 2);

            entity.HasOne(d => d.IdCasoNavigation).WithMany(p => p.Facturas)
                .HasForeignKey(d => d.IdCaso)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Factura_Caso");
        });

        modelBuilder.Entity<Metodopago>(entity =>
        {
            entity.HasKey(e => e.IdMetodoPago).HasName("PRIMARY");

            entity.ToTable("metodopago");

            entity.Property(e => e.IdMetodoPago)
                .HasColumnType("int(11)")
                .HasColumnName("ID_MetodoPago");
            entity.Property(e => e.Nombre).HasMaxLength(30);
        });

        modelBuilder.Entity<Pago>(entity =>
        {
            entity.HasKey(e => e.IdPago).HasName("PRIMARY");

            entity.ToTable("pago");

            entity.HasIndex(e => e.IdFactura, "FK_Pago_Factura");

            entity.HasIndex(e => e.IdMetodoPago, "FK_Pago_Metodo");

            entity.Property(e => e.IdPago)
                .HasColumnType("int(11)")
                .HasColumnName("ID_Pago");
            entity.Property(e => e.IdFactura)
                .HasColumnType("int(11)")
                .HasColumnName("ID_Factura");
            entity.Property(e => e.IdMetodoPago)
                .HasColumnType("int(11)")
                .HasColumnName("ID_MetodoPago");
            entity.Property(e => e.Monto).HasPrecision(10, 2);

            entity.HasOne(d => d.IdFacturaNavigation).WithMany(p => p.Pagos)
                .HasForeignKey(d => d.IdFactura)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Pago_Factura");

            entity.HasOne(d => d.IdMetodoPagoNavigation).WithMany(p => p.Pagos)
                .HasForeignKey(d => d.IdMetodoPago)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Pago_Metodo");
        });

        modelBuilder.Entity<Persona>(entity =>
        {
            entity.HasKey(e => e.IdPersona).HasName("PRIMARY");

            entity.ToTable("persona");

            entity.HasIndex(e => e.IdUsuario, "ID_Usuario").IsUnique();

            entity.Property(e => e.IdPersona)
                .HasColumnType("int(11)")
                .HasColumnName("ID_Persona");
            entity.Property(e => e.Curp)
                .HasMaxLength(18)
                .IsFixedLength()
                .HasColumnName("CURP");
            entity.Property(e => e.Domicilio).HasMaxLength(150);
            entity.Property(e => e.IdUsuario)
                .HasColumnType("int(11)")
                .HasColumnName("ID_Usuario");
            entity.Property(e => e.Nombre).HasMaxLength(50);
            entity.Property(e => e.Rfc)
                .HasMaxLength(13)
                .IsFixedLength()
                .HasColumnName("RFC");
            entity.Property(e => e.Telefono).HasMaxLength(20);

            entity.HasOne(d => d.IdUsuarioNavigation).WithOne(p => p.Persona)
                .HasForeignKey<Persona>(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Persona_Usuario");
        });

        modelBuilder.Entity<Servicio>(entity =>
        {
            entity.HasKey(e => e.IdServicio).HasName("PRIMARY");

            entity.ToTable("servicio");

            entity.Property(e => e.IdServicio)
                .HasColumnType("int(11)")
                .HasColumnName("ID_Servicio");
            entity.Property(e => e.Costo).HasPrecision(10, 2);
            entity.Property(e => e.Descripcion).HasMaxLength(150);
            entity.Property(e => e.NombreServicio).HasMaxLength(50);
        });

        modelBuilder.Entity<Tipocaso>(entity =>
        {
            entity.HasKey(e => e.IdTipoCaso).HasName("PRIMARY");

            entity.ToTable("tipocaso");

            entity.Property(e => e.IdTipoCaso)
                .HasColumnType("int(11)")
                .HasColumnName("ID_TipoCaso");
            entity.Property(e => e.Nombre).HasMaxLength(50);
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PRIMARY");

            entity.ToTable("usuario");

            entity.HasIndex(e => e.Email, "Email").IsUnique();

            entity.Property(e => e.IdUsuario)
                .HasColumnType("int(11)")
                .HasColumnName("ID_Usuario");
            entity.Property(e => e.Contrasena).HasMaxLength(255);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.Rol).HasMaxLength(20);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
