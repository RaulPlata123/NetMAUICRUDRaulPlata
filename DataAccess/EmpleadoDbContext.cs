using MauiAppCRUD.Modelos;
using MauiAppCRUD.Utilidades;
using Microsoft.EntityFrameworkCore;

namespace MauiAppCRUD.DataAccess
{
    public  class EmpleadoDbContext : DbContext
    {
        public DbSet<Empleado> Empleados { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string conexionDB = $"Filename = {ConexionDB.DevolverRuta("empleados.db")}";

            optionsBuilder.UseSqlite(conexionDB);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Empleado>(entity =>
            {
                entity.HasKey(col => col.IdEmpleado);

                entity.Property(col => col.IdEmpleado).IsRequired().ValueGeneratedOnAdd();
            });
        }
    }
}
