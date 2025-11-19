
namespace MauiAppCRUD.Utilidades
{
    public static class ConexionDB
    {
        public static string DevolverRuta(string nombreDB)
        {
            string rutaDB = string.Empty;

            if(DeviceInfo.Platform == DevicePlatform.Android)
            {
                rutaDB = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

                rutaDB = Path.Combine(rutaDB, nombreDB);
            }

            else if (DeviceInfo.Platform == DevicePlatform.iOS)
            {
                rutaDB = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

                rutaDB = Path.Combine(rutaDB,"..","Library",nombreDB);
            }

            return rutaDB;
        }
    }
}
