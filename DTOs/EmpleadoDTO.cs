using CommunityToolkit.Mvvm.ComponentModel;

namespace MauiAppCRUD.DTOs
{
    public partial class EmpleadoDTO : ObservableObject 
    {
        [ObservableProperty]
        public int idEmpleado;

        [ObservableProperty]
        public string nombrePila;

        [ObservableProperty]
        public string apellidoP;

        [ObservableProperty]
        public string apellidoM;

        [ObservableProperty]
        public string correo;

        [ObservableProperty]
        public string telefono;

        [ObservableProperty]
        public decimal sueldo;

        [ObservableProperty]
        public DateTime fechaContrato;

    }
}
