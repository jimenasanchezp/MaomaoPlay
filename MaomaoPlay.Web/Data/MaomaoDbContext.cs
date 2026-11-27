using MaomaoPlay.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace MaomaoPlay.Web.Data;

public class MaomaoDbContext : DbContext
{
    public MaomaoDbContext(DbContextOptions<MaomaoDbContext> options) : base(options)
    {
    }

    public DbSet<tbl_cat_tipos_equipo> tbl_cat_tipos_equipo => Set<tbl_cat_tipos_equipo>();
    public DbSet<tbl_cat_estatus_equipo> tbl_cat_estatus_equipo => Set<tbl_cat_estatus_equipo>();
    public DbSet<tbl_cat_categorias_juego> tbl_cat_categorias_juego => Set<tbl_cat_categorias_juego>();
    public DbSet<tbl_cat_estatus_renta> tbl_cat_estatus_renta => Set<tbl_cat_estatus_renta>();
    public DbSet<tbl_cat_metodos_pago> tbl_cat_metodos_pago => Set<tbl_cat_metodos_pago>();
    public DbSet<tbl_tarifas_tiempo> tbl_tarifas_tiempo => Set<tbl_tarifas_tiempo>();
    public DbSet<tbl_equipos> tbl_equipos => Set<tbl_equipos>();
    public DbSet<tbl_juegos> tbl_juegos => Set<tbl_juegos>();
    public DbSet<tbl_clientes> tbl_clientes => Set<tbl_clientes>();
    public DbSet<tbl_productos> tbl_productos => Set<tbl_productos>();
    public DbSet<tbl_roles> tbl_roles => Set<tbl_roles>();
    public DbSet<tbl_permisos> tbl_permisos => Set<tbl_permisos>();
    public DbSet<tbl_rol_permisos> tbl_rol_permisos => Set<tbl_rol_permisos>();
    public DbSet<tbl_usuarios_empleados> tbl_usuarios_empleados => Set<tbl_usuarios_empleados>();
    public DbSet<tbl_equipo_juegos> tbl_equipo_juegos => Set<tbl_equipo_juegos>();
    public DbSet<tbl_rentas_tiempo> tbl_rentas_tiempo => Set<tbl_rentas_tiempo>();
    public DbSet<tbl_mantenimiento> tbl_mantenimiento => Set<tbl_mantenimiento>();
    public DbSet<tbl_reportes_danos> tbl_reportes_danos => Set<tbl_reportes_danos>();
    public DbSet<tbl_ventas> tbl_ventas => Set<tbl_ventas>();
    public DbSet<tbl_detalle_venta> tbl_detalle_venta => Set<tbl_detalle_venta>();
    public DbSet<tbl_pagos> tbl_pagos => Set<tbl_pagos>();
    public DbSet<tbl_bitacora_accesos> tbl_bitacora_accesos => Set<tbl_bitacora_accesos>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuración global de las 22 entidades: Filtro de Baja Lógica y FKs de Auditoría
        ConfigureAuditableEntity<tbl_cat_tipos_equipo>(modelBuilder);
        ConfigureAuditableEntity<tbl_cat_estatus_equipo>(modelBuilder);
        ConfigureAuditableEntity<tbl_cat_categorias_juego>(modelBuilder);
        ConfigureAuditableEntity<tbl_cat_estatus_renta>(modelBuilder);
        ConfigureAuditableEntity<tbl_cat_metodos_pago>(modelBuilder);
        ConfigureAuditableEntity<tbl_tarifas_tiempo>(modelBuilder);
        ConfigureAuditableEntity<tbl_equipos>(modelBuilder);
        ConfigureAuditableEntity<tbl_juegos>(modelBuilder);
        ConfigureAuditableEntity<tbl_clientes>(modelBuilder);
        ConfigureAuditableEntity<tbl_productos>(modelBuilder);
        ConfigureAuditableEntity<tbl_roles>(modelBuilder);
        ConfigureAuditableEntity<tbl_permisos>(modelBuilder);
        ConfigureAuditableEntity<tbl_rol_permisos>(modelBuilder);
        ConfigureAuditableEntity<tbl_usuarios_empleados>(modelBuilder);
        ConfigureAuditableEntity<tbl_equipo_juegos>(modelBuilder);
        ConfigureAuditableEntity<tbl_rentas_tiempo>(modelBuilder);
        ConfigureAuditableEntity<tbl_mantenimiento>(modelBuilder);
        ConfigureAuditableEntity<tbl_reportes_danos>(modelBuilder);
        ConfigureAuditableEntity<tbl_ventas>(modelBuilder);
        ConfigureAuditableEntity<tbl_detalle_venta>(modelBuilder);
        ConfigureAuditableEntity<tbl_pagos>(modelBuilder);
        ConfigureAuditableEntity<tbl_bitacora_accesos>(modelBuilder);

        // Llaves primarias compuestas (Tablas N:M)
        modelBuilder.Entity<tbl_rol_permisos>()
            .HasKey(rp => new { rp.id_rol, rp.id_permiso });

        modelBuilder.Entity<tbl_equipo_juegos>()
            .HasKey(ej => new { ej.id_equipo, ej.id_juego });

        // Tipos de datos estándar compatibles entre SQL Server y PostgreSQL
        modelBuilder.Entity<tbl_tarifas_tiempo>(e =>
        {
            e.Property(x => x.precio).HasPrecision(10, 2);
            e.HasIndex(x => x.nombre_tarifa).IsUnique();
        });

        modelBuilder.Entity<tbl_equipos>(e =>
        {
            e.Property(x => x.fecha_adquisicion).HasColumnType("date");
            e.HasIndex(x => x.codigo_equipo).IsUnique();
            e.HasIndex(x => x.direccion_ip).IsUnique();
            e.HasIndex(x => x.direccion_mac).IsUnique();
            e.HasOne(x => x.TipoEquipo)
                .WithMany(t => t.Equipos)
                .HasForeignKey(x => x.id_tipo_equipo)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.EstatusEquipo)
                .WithMany(s => s.Equipos)
                .HasForeignKey(x => x.id_estatus_equipo)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<tbl_juegos>(e =>
        {
            e.HasIndex(x => x.titulo).IsUnique();
            e.HasOne(x => x.CategoriaJuego)
                .WithMany(c => c.Juegos)
                .HasForeignKey(x => x.id_categoria_juego)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<tbl_clientes>(e =>
        {
            e.Property(x => x.horas_totales_jugadas).HasPrecision(7, 2);
            e.HasIndex(x => x.gamertag).IsUnique();
        });

        modelBuilder.Entity<tbl_productos>(e =>
        {
            e.Property(x => x.precio_venta).HasPrecision(10, 2);
            e.Property(x => x.costo_unitario).HasPrecision(10, 2);
            e.HasIndex(x => x.codigo_barras).IsUnique();
        });

        modelBuilder.Entity<tbl_roles>(e =>
        {
            e.HasIndex(x => x.nombre_rol).IsUnique();
        });

        modelBuilder.Entity<tbl_permisos>(e =>
        {
            e.HasIndex(x => x.clave_permiso).IsUnique();
        });

        modelBuilder.Entity<tbl_rol_permisos>(e =>
        {
            e.HasOne(x => x.Rol)
                .WithMany(r => r.RolPermisos)
                .HasForeignKey(x => x.id_rol)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Permiso)
                .WithMany(p => p.RolPermisos)
                .HasForeignKey(x => x.id_permiso)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<tbl_usuarios_empleados>(e =>
        {
            e.HasIndex(x => x.nombre_usuario).IsUnique();
            e.HasIndex(x => x.correo_institucional).IsUnique();
            e.HasOne(x => x.Rol)
                .WithMany(r => r.Usuarios)
                .HasForeignKey(x => x.id_rol)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<tbl_equipo_juegos>(e =>
        {
            e.Property(x => x.fecha_instalacion).HasColumnType("date");
            e.HasOne(x => x.Equipo)
                .WithMany(eq => eq.EquipoJuegos)
                .HasForeignKey(x => x.id_equipo)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Juego)
                .WithMany(j => j.EquipoJuegos)
                .HasForeignKey(x => x.id_juego)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<tbl_rentas_tiempo>(e =>
        {
            e.Property(x => x.monto_tiempo).HasPrecision(10, 2);
            e.HasIndex(x => x.folio_renta).IsUnique();
            e.HasOne(x => x.Equipo)
                .WithMany(eq => eq.Rentas)
                .HasForeignKey(x => x.id_equipo)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Cliente)
                .WithMany(c => c.Rentas)
                .HasForeignKey(x => x.id_cliente)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Tarifa)
                .WithMany(t => t.Rentas)
                .HasForeignKey(x => x.id_tarifa)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.UsuarioCajero)
                .WithMany(u => u.RentasCajero)
                .HasForeignKey(x => x.id_usuario_cajero)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.EstatusRenta)
                .WithMany(s => s.Rentas)
                .HasForeignKey(x => x.id_estatus_renta)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<tbl_mantenimiento>(e =>
        {
            e.Property(x => x.costo_reparacion).HasPrecision(10, 2);
            e.HasOne(x => x.Equipo)
                .WithMany(eq => eq.Mantenimientos)
                .HasForeignKey(x => x.id_equipo)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.UsuarioTecnico)
                .WithMany(u => u.MantenimientosTecnico)
                .HasForeignKey(x => x.id_usuario_tecnico)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<tbl_reportes_danos>(e =>
        {
            e.Property(x => x.monto_cobrado).HasPrecision(10, 2);
            e.HasOne(x => x.Equipo)
                .WithMany(eq => eq.ReportesDanos)
                .HasForeignKey(x => x.id_equipo)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Cliente)
                .WithMany(c => c.ReportesDanos)
                .HasForeignKey(x => x.id_cliente)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.UsuarioReporta)
                .WithMany(u => u.ReportesDanosReporta)
                .HasForeignKey(x => x.id_usuario_reporta)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<tbl_ventas>(e =>
        {
            e.Property(x => x.subtotal).HasPrecision(10, 2);
            e.Property(x => x.total_descuento).HasPrecision(10, 2);
            e.Property(x => x.total_neto).HasPrecision(10, 2);
            e.HasIndex(x => x.folio_venta).IsUnique();
            e.HasOne(x => x.Cliente)
                .WithMany(c => c.Ventas)
                .HasForeignKey(x => x.id_cliente)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.UsuarioCajero)
                .WithMany(u => u.VentasCajero)
                .HasForeignKey(x => x.id_usuario_cajero)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Renta)
                .WithMany(r => r.Ventas)
                .HasForeignKey(x => x.id_renta)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<tbl_detalle_venta>(e =>
        {
            e.Property(x => x.precio_unitario).HasPrecision(10, 2);
            e.Property(x => x.subtotal_linea).HasPrecision(10, 2);
            e.HasOne(x => x.Venta)
                .WithMany(v => v.DetallesVenta)
                .HasForeignKey(x => x.id_venta)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Producto)
                .WithMany(p => p.DetallesVenta)
                .HasForeignKey(x => x.id_producto)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<tbl_pagos>(e =>
        {
            e.Property(x => x.monto_pagado).HasPrecision(10, 2);
            e.Property(x => x.cambio_entregado).HasPrecision(10, 2);
            e.HasOne(x => x.Venta)
                .WithMany(v => v.Pagos)
                .HasForeignKey(x => x.id_venta)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.MetodoPago)
                .WithMany(m => m.Pagos)
                .HasForeignKey(x => x.id_metodo_pago)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<tbl_bitacora_accesos>(e =>
        {
            e.HasOne(x => x.Usuario)
                .WithMany(u => u.BitacoraAccesos)
                .HasForeignKey(x => x.id_usuario)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureAuditableEntity<TEntity>(ModelBuilder modelBuilder)
        where TEntity : AuditableEntity
    {
        modelBuilder.Entity<TEntity>(entity =>
        {
            entity.HasQueryFilter(e => !e.eliminado);

            entity.HasOne(e => e.UsuarioCrea)
                .WithMany()
                .HasForeignKey(e => e.id_usuario_crea)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.UsuarioModifica)
                .WithMany()
                .HasForeignKey(e => e.id_usuario_modifica)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.UsuarioElimina)
                .WithMany()
                .HasForeignKey(e => e.id_usuario_elimina)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
