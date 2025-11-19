using System.ComponentModel.DataAnnotations;

namespace MauiAppCRUD.Modelos
{
    public class Empleado
    {
        [Key]
        public int IdEmpleado { get; set; }

        public string NombrePila { get; set; }

        public string ApellidoP {  get; set; }

        public string ApellidoM {  get; set; }

        public string Correo { get; set; }

        public string Telefono { get; set; }

        public decimal Sueldo { get; set; }

        public DateTime FechaContrato { get; set; }


    }
}
