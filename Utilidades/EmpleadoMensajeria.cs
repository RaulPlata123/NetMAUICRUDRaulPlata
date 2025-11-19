using CommunityToolkit.Mvvm.Messaging.Messages;

namespace MauiAppCRUD.Utilidades
{
    public class EmpleadoMensajeria : ValueChangedMessage<EmpleadoMensaje>
    {
        public EmpleadoMensajeria(EmpleadoMensaje value ) : base(value)
        {
            
        }
    }
}
