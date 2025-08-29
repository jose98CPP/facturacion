using System;
using System.Windows.Forms;

namespace PedidosApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // 1) Si quieres arrancar con el formulario de login:
            // Application.Run(new FrmLogin());

            // 2) Si quieres arrancar directamente con FrmFactura
            //    (pasa el id de pedido que desees, por ejemplo 1001)
            Application.Run(new FrmFactura());
        }
    }
}