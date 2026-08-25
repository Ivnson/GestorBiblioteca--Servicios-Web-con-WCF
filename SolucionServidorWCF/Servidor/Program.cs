using System;
using System.ServiceModel;
using LibreriaComun;

// PROGRAMA PRINCIPAL DEL SERVIDOR 
// SE ENCARGA DE CREAR EL HOST DEL SERVICIO, REGISTRAR EL ENDPOINT
// Y MANTENER EL SERVIDOR ACTIVO HASTA QUE EL USUARIO PULSE ENTER.
namespace Servidor
{
    class Program
    {
        static void Main(string[] args)
        {
            /*
            // CREAMOS EL HOST DEL SERVICIO INDICANDO LA CLASE QUE LO IMPLEMENTA
            // Y LA DIRECCION  DONDE VA A ESCUCHAR 
            Uri direccionBase = new Uri("net.tcp://localhost:2026/GestorBibliotecario");
            ServiceHost host = new ServiceHost(typeof(ImplementacionBiblioteca), direccionBase);

            try
            {
                // USAMOS NetTcpBinding ES MEJOR PARA
                // COMUNICACIONES EN RED LOCAL --> LO DICE EN LA TEORIA 
                NetTcpBinding binding = new NetTcpBinding();
                binding.Security.Mode = SecurityMode.None; // SIN SEGURIDAD

                // REGISTRAMOS EL ENDPOINT -> INDICAMOS LA INTERFAZ DEL CONTRATO,
                // EL BINDING Y LA DIRECCION (CADENA VACIA = USA LA DIRECCION BASE)
                host.AddServiceEndpoint(typeof(InterfazGestorBibliotecario), binding, "");

                // ABRIMOS EL HOST PARA QUE EMPIECE A ACEPTAR PETICIONES
                host.Open();

                Console.WriteLine("Servidor WCF GestorBibliotecario iniciado.");
                Console.WriteLine("Escuchando en: net.tcp://localhost:8000/GestorBibliotecario");
                Console.WriteLine("Pulsa Enter para detener el servidor...");
                Console.ReadLine();

                // CERRAMOS EL HOST CORRECTAMENTE AL SALIR
                host.Close();
            }
            catch (Exception ex)
            {
                // SI HAY ALGUN ERROR AL ARRANCAR MOSTRAMOS EL MENSAJE Y ABORTAMOS
                Console.WriteLine("Error al iniciar el servidor: " + ex.Message);
                host.Abort();
            }
            */

            ServiceHost host = null;
            using (host = new ServiceHost(typeof(ImplementacionBiblioteca)))
            {
                try
                {
                    host.Open();
                    Console.WriteLine("Servidor de biblioteca leyendo desde App.config...");
                    Console.WriteLine("Pulsa ENTER para cerrar el servidor.");
                    Console.ReadLine();
                    host.Close();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error crítico: " + ex.Message);
                    Console.ReadLine();
                }
            }

            
            

        }
    }
}
