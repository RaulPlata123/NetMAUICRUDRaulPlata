using CommunityToolkit.Mvvm.ComponentModel;

using CommunityToolkit.Mvvm.Messaging;

using CommunityToolkit.Mvvm.Input;

using Microsoft.EntityFrameworkCore;

using MauiAppCRUD.DataAccess;

using MauiAppCRUD.DTOs;

using MauiAppCRUD.Utilidades;

using MauiAppCRUD.Modelos;

using System.Collections.ObjectModel;

using MauiAppCRUD.Views;


namespace MauiAppCRUD.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly EmpleadoDbContext _dbContext;

        [ObservableProperty]
        private ObservableCollection<EmpleadoDTO> listaEmpleado = new ObservableCollection<EmpleadoDTO>();

        public MainViewModel(EmpleadoDbContext context)
        {
            _dbContext = context;

            MainThread.BeginInvokeOnMainThread(new Action(async () => await Obtener()));

            WeakReferenceMessenger.Default.Register<EmpleadoMensajeria>(this, (r, m) =>
            {
                EmpleadoMensajeRecibido(m.Value);
            });
        }

        public async Task Obtener()
        {
            var lista = await _dbContext.Empleados.ToListAsync();

            if(lista.Any())
            {
                foreach (var item in lista)
                {
                    ListaEmpleado.Add(new EmpleadoDTO
                    {
                        IdEmpleado = item.IdEmpleado,

                        NombrePila = item.NombrePila,

                        ApellidoP = item.ApellidoP,

                        ApellidoM = item.ApellidoM,

                        Sueldo = item.Sueldo,

                        Telefono = item.Telefono,

                        Correo = item.Correo,

                        FechaContrato = item.FechaContrato,
                    });
                }
            }
        }

        private void EmpleadoMensajeRecibido(EmpleadoMensaje empleadoMensaje)
        {
            var empleadoDto =  empleadoMensaje.EmpleadoDto;

            if(empleadoMensaje.EsCrear)
            {
                ListaEmpleado.Add(empleadoDto);
            }

            else
            {
                 var encontrado  = ListaEmpleado.First(e => e.IdEmpleado == empleadoDto.IdEmpleado);

                encontrado.NombrePila = empleadoDto.NombrePila;

                encontrado.ApellidoP = empleadoDto.ApellidoP;

                encontrado.ApellidoM = empleadoDto.ApellidoM;

                encontrado.Correo = empleadoDto.Correo;

                encontrado.Telefono = empleadoDto.Telefono;

                encontrado.FechaContrato = empleadoDto.FechaContrato;

                encontrado.Sueldo = empleadoDto.Sueldo;
            }
        }

        [RelayCommand]
        private async Task Crear()
        {
            var uri =$"{nameof(EmpleadoPage)}?id=0";

            await Shell.Current.GoToAsync(uri);
        }

        [RelayCommand]
        private async Task Editar(EmpleadoDTO empleadoDto)
        {
            var uri = $"{nameof(EmpleadoPage)}?id={empleadoDto.IdEmpleado}";

            await Shell.Current.GoToAsync(uri);
        }

        [RelayCommand]
        private async Task Eliminar(EmpleadoDTO empleadoDto)
        {
            bool answer = await Shell.Current.DisplayAlert("Alerta", "Desea eliminar el empleado?", "Si", "No");

            if (answer)
            {
                var encontrado = await _dbContext.Empleados.FirstAsync(e => e.IdEmpleado == empleadoDto.IdEmpleado);

                _dbContext.Empleados.Remove(encontrado);

                await _dbContext.SaveChangesAsync();

                ListaEmpleado.Remove(empleadoDto);
            }
        }
    }
}
