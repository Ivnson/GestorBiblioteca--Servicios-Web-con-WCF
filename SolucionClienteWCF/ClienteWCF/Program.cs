using System;
using System.ServiceModel;
using ClienteWCF.BIBLIOTECA;
using LibreriaComun;
// PROGRAMA CLIENTE DEL GESTOR BIBLIOTECARIO WCF
namespace ClienteWCF
{
    class Program
    {
        // ES LA REFERENCIA QUE USAMOS PARA LLAMAR A LOS METODOS DEL SERVIDOR
        static BIBLIOTECA.InterfazGestorBibliotecarioClient servicio;

        // IDENTIFICADOR DE ADMINISTRADOR, -1 SIGNIFICA QUE NO ESTAMOS IDENTIFICADOS
        static int idAdmin = -1;

        // PUNTO DE ENTRADA: CONECTA AL SERVIDOR Y ARRANCA EL MENU PRINCIPAL
        static void Main(string[] args)
        {
            /*
            try
            {
                // CREAMOS EL CANAL DE COMUNICACION CON EL SERVIDOR.
                // HAY QUE USAR EL MISMO BINDING Y LA MISMA DIRECCION QUE EL SERVIDOR
                NetTcpBinding binding = new NetTcpBinding();
                binding.Security.Mode = SecurityMode.None;

                EndpointAddress direccion = new EndpointAddress(
                    "net.tcp://localhost:2026/GestorBibliotecario");

                // ChannelFactory CREA EL PROXY TRANSPARENTE A PARTIR DE LA INTERFAZ DEL CONTRATO
                ChannelFactory<InterfazGestorBibliotecario> factory =
                    new ChannelFactory<InterfazGestorBibliotecario>(binding, direccion);

                servicio = factory.CreateChannel();

                Console.WriteLine("CONECTADO AL SERVIDOR WCF.");

                // ARRANCAMOS EL MENU PRINCIPAL
                MenuPrincipal();

                // CERRAMOS EL CANAL AL SALIR
                ((IClientChannel)servicio).Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR AL CONECTAR CON EL SERVIDOR: " + ex.Message);
            }
            */

            try
            {
                //HE CAMBIADO LO DE ARRIBA YA QUE HE UTILIZADO FICHERO DE CONFIGURACION
                servicio = new BIBLIOTECA.InterfazGestorBibliotecarioClient();
                Console.WriteLine("CONECTADO AL SERVIDOR WCF.");
                MenuPrincipal();
                servicio.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR: " + ex.Message);
            }
            
        }

        static void MenuPrincipal()
        {
            int opcion;
            do
            {
                Console.Clear();
                Console.WriteLine("GESTOR BIBLIOTECARIO 2.0 (M. PRINCIPAL)");
                Console.WriteLine("***************************************");
                Console.WriteLine("1.- M. ADMINISTRACION");
                Console.WriteLine("2.- CONSULTA DE LIBROS");
                Console.WriteLine("3.- PRESTAMO DE LIBROS");
                Console.WriteLine("4.- DEVOLUCION DE LIBROS");
                Console.WriteLine("0.- SALIR");
                Console.Write("ELIGE OPCION: ");

                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        OpcionAdministracion();
                        break;
                    case 2:
                        OpcionConsulta();
                        break;
                    case 3:
                        OpcionPrestamo();
                        break;
                    case 4:
                        OpcionDevolucion();
                        break;
                    case 0:
                        break;
                    default:
                        Console.WriteLine("OPCION NO VALIDA.");
                        Console.ReadLine();
                        break;
                }

            } while (opcion != 0);
        }

        // OPCION 1 
        static void OpcionAdministracion()
        {
            // SI YA ESTAMOS IDENTIFICADOS COMO ADMIN VAMOS DIRECTAMENTE AL SUBMENU
            if (idAdmin != -1)
            {
                MenuAdministracion();
                return;
            }

            // SI NO, PEDIMOS LA CONTRASEÑA
            Console.Write("POR FAVOR INSERTE LA CONTRASENA DE ADMINISTRACION: ");
            string passwd = Console.ReadLine();

            int resultado = servicio.Conexion(passwd);

            if (resultado == -1)
            {
                Console.WriteLine("YA HAY UN ADMINISTRADOR CONECTADO AL SISTEMA.");
            }
            else if (resultado == -2)
            {
                Console.WriteLine("CONTRASENA INCORRECTA.");
            }
            else
            {
                // GUARDAMOS EL IDA QUE NOS HA DEVUELTO EL SERVIDOR
                idAdmin = resultado;
                Console.WriteLine("CONTRASENA CORRECTA, PUEDE ACCEDER AL MENU DE ADMINISTRACION.");
                Console.WriteLine("PULSA LA TECLA RETURN PARA CONTINUAR.....");
                Console.ReadLine();
                MenuAdministracion();
            }

            Console.WriteLine("PULSA LA TECLA RETURN PARA CONTINUAR.....");
            Console.ReadLine();
        }

        static void MenuAdministracion()
        {
            int opcion;
            do
            {
                Console.Clear();
                Console.WriteLine("GESTOR BIBLIOTECARIO 2.0 (M. ADMINISTRACION)");
                Console.WriteLine("********************************************");
                Console.WriteLine("1.- CARGAR REPOSITORIO");
                Console.WriteLine("2.- GUARDAR REPOSITORIO");
                Console.WriteLine("3.- NUEVO LIBRO");
                Console.WriteLine("4.- COMPRAR LIBROS");
                Console.WriteLine("5.- RETIRAR LIBROS");
                Console.WriteLine("6.- ORDENAR LIBROS");
                Console.WriteLine("7.- BUSCAR LIBROS");
                Console.WriteLine("8.- LISTAR LIBROS");
                Console.WriteLine("0.- SALIR");
                Console.Write("ELIGE OPCION: ");

                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        AdminCargarRepositorio();
                        break;
                    case 2:
                        AdminGuardarRepositorio();
                        break;
                    case 3:
                        AdminNuevoLibro();
                        break;
                    case 4:
                        AdminComprarLibros();
                        break;
                    case 5:
                        AdminRetirarLibros();
                        break;
                    case 6:
                        AdminOrdenarLibros();
                        break;
                    case 7:
                        AdminBuscarLibros();
                        break;
                    case 8:
                        AdminListarLibros();
                        break;
                    case 0:
                        // AL SALIR DEL MENU ADMIN DESCONECTAMOS LA SESION DEL SERVIDOR
                        servicio.Desconexion(idAdmin);
                        idAdmin = -1;
                        break;
                    default:
                        Console.WriteLine("OPCION NO VALIDA.");
                        Console.ReadLine();
                        break;
                }

            } while (opcion != 0);
        }


        // OPCION 1 ADMIN
        static void AdminCargarRepositorio()
        {
            Console.Write("INTRODUCE EL NOMBRE DEL FICHERO DE DATOS: ");
            string nomFichero = Console.ReadLine();

            int resultado = servicio.AbrirRepositorio(idAdmin, nomFichero);

            switch (resultado)
            {
                case 1:
                    Console.WriteLine("EL REPOSITORIO HA SIDO CARGADO.");
                    break;
                case 0:
                    Console.WriteLine("ERROR: NO SE HA PODIDO ABRIR EL FICHERO.");
                    break;
                case -1:
                    Console.WriteLine("ERROR: NO TIENE PERMISOS DE ADMINISTRADOR.");
                    break;
                case -2:
                    Console.WriteLine("ERROR: YA EXISTE UN REPOSITORIO CON ESE NOMBRE.");
                    break;
            }

            Console.WriteLine("PULSA LA TECLA RETURN PARA CONTINUAR.....");
            Console.ReadLine();
        }


        // OPCION 2 ADMIN
        static void AdminGuardarRepositorio()
        {
            int nRepos = servicio.NRepositorios(idAdmin);

            if (nRepos <= 0)
            {
                Console.WriteLine("NO HAY REPOSITORIOS CARGADOS.");
                Console.ReadLine();
                return;
            }

            // MOSTRAMOS LOS REPOSITORIOS DISPONIBLES
            int totalLibros = 0;
            MostrarCabeceraRepositorios();
            for (int i = 0; i < nRepos; i++)
            {
                LibreriaComun.TDatosRepositorio datos = servicio.DatosRepositorio(idAdmin, i);
                MostrarRepositorio(i + 1, datos);
                totalLibros += datos.NumLibros;
            }

            // OPCION 0 = GUARDAR TODOS LOS REPOSITORIOS
            Console.WriteLine(String.Format("{0,-5}{1,-30}{2,-30}{3,-10}", "0", "TODOS LOS REPOSITORIOS", "", totalLibros));

            Console.Write("ELIGE REPOSITORIO: ");
            int eleccion = int.Parse(Console.ReadLine());

            // CONVERTIMOS LA ELECCION DEL USUARIO AL INDICE DEL SERVIDOR.
            // EL USUARIO  1..N Y EL SERVIDOR 0..N-1.
            // SI ELIGE 0 QUEREMOS GUARDAR TODOS, LO QUE EN EL SERVIDOR ES -1
            int repoServidor;
            if (eleccion == 0)
            {
                repoServidor = -1;
            }
            else
            {
                repoServidor = eleccion - 1;
            }

            int resultado = servicio.GuardarRepositorio(idAdmin, repoServidor);

            switch (resultado)
            {
                case 1:
                    Console.WriteLine("SE HAN GUARDADO LOS REPOSITORIOS SELECCIONADOS.");
                    break;
                case 0:
                    Console.WriteLine("ERROR: NO SE HA PODIDO GUARDAR EL FICHERO.");
                    break;
                case -1:
                    Console.WriteLine("ERROR: NO TIENE PERMISOS DE ADMINISTRADOR.");
                    break;
                case -2:
                    Console.WriteLine("ERROR: EL REPOSITORIO NO EXISTE.");
                    break;
            }

            Console.WriteLine("PULSA LA TECLA RETURN PARA CONTINUAR.....");
            Console.ReadLine();
        }


        // OPCION 3 ADMIN
        static void AdminNuevoLibro()
        {
            // PEDIMOS LOS DATOS DEL NUEVO LIBRO AL USUARIO
            LibreriaComun.TLibro libro = new TLibro();

            Console.Write("INTRODUCE EL ISBN: ");
            libro.ISBN = Console.ReadLine();

            Console.Write("INTRODUCE EL AUTOR: ");
            libro.Autor = Console.ReadLine();

            Console.Write("INTRODUCE EL TITULO: ");
            libro.Titulo = Console.ReadLine();

            Console.Write("INTRODUCE EL ANIO: ");
            libro.Anio = int.Parse(Console.ReadLine());

            Console.Write("INTRODUCE EL PAIS: ");
            libro.Pais = Console.ReadLine();

            Console.Write("INTRODUCE EL IDIOMA: ");
            libro.Idioma = Console.ReadLine();

            Console.Write("INTRODUCE NUMERO DE LIBROS INICIAL: ");
            libro.NoLibros = int.Parse(Console.ReadLine());
            libro.NoPrestados = 0;
            libro.NoListaEspera = 0;

            // MOSTRAMOS LOS REPOSITORIOS PARA QUE ELIJA DONDE AÑADIR EL LIBRO
            int nRepos = servicio.NRepositorios(idAdmin);
            MostrarCabeceraRepositorios();
            for (int i = 0; i < nRepos; i++)
            {
                MostrarRepositorio(i + 1, servicio.DatosRepositorio(idAdmin, i));
            }

            Console.Write("ELIGE REPOSITORIO: ");
            int eleccion = int.Parse(Console.ReadLine());
            int repoServidor = eleccion - 1;

            int resultado = servicio.NuevoLibro(idAdmin, libro, repoServidor);

            switch (resultado)
            {
                case 1:
                    Console.WriteLine("EL LIBRO HA SIDO ANIADIDO CORRECTAMENTE.");
                    break;
                case 0:
                    Console.WriteLine("ERROR: YA EXISTE UN LIBRO CON ESE ISBN.");
                    break;
                case -1:
                    Console.WriteLine("ERROR: NO TIENE PERMISOS DE ADMINISTRADOR.");
                    break;
                case -2:
                    Console.WriteLine("ERROR: EL REPOSITORIO NO EXISTE.");
                    break;
            }

            Console.WriteLine("PULSA LA TECLA RETURN PARA CONTINUAR.....");
            Console.ReadLine();
        }

        // OPCION 4 ADMIN
        static void AdminComprarLibros()
        {
            Console.Write("INTRODUCE ISBN A BUSCAR: ");
            string isbn = Console.ReadLine();

            // BUSCAMOS EL LIBRO POR ISBN Y LO MOSTRAMOS PARA CONFIRMACION
            int pos = servicio.Buscar(idAdmin, isbn);

            if (pos == -1)
            {
                Console.WriteLine("ERROR: SIN PERMISOS.");
                Console.ReadLine();
                return;
            }

            if (pos == -2)
            {
                Console.WriteLine("NO SE HA ENCONTRADO NINGUN LIBRO CON ESE ISBN.");
                Console.ReadLine();
                return;
            }

            // MOSTRAMOS EL LIBRO ENCONTRADO CON CABECERA
            LibreriaComun.TLibro libro = servicio.Descargar(idAdmin, -1, pos);
            Mostrar(libro, pos, true);

            Console.Write("ES ESTE EL LIBRO DEL QUE DESEA COMPRAR MAS UNIDADES (S/N)? ");
            string respuesta = Console.ReadLine();

            if (respuesta.ToUpper() == "S")
            {
                Console.Write("INTRODUCE NUMERO DE LIBROS COMPRADOS: ");
                int cantidad = int.Parse(Console.ReadLine());

                int resultado = servicio.Comprar(idAdmin, isbn, cantidad);

                if (resultado == 1)
                {
                    Console.WriteLine("SE HAN ANIADIDO EL NUMERO DE LIBROS INDICADOS.");
                }
                else
                {
                    Console.WriteLine("ERROR AL COMPRAR LIBROS.");
                }
            }

            Console.WriteLine("PULSA LA TECLA RETURN PARA CONTINUAR.....");
            Console.ReadLine();
        }


        // OPCION 5 ADMIN
        static void AdminRetirarLibros()
        {
            Console.Write("INTRODUCE ISBN A BUSCAR: ");
            string isbn = Console.ReadLine();

            int pos = servicio.Buscar(idAdmin, isbn);

            if (pos == -1)
            {
                Console.WriteLine("ERROR: SIN PERMISOS.");
                Console.ReadLine();
                return;
            }

            if (pos == -2)
            {
                Console.WriteLine("NO SE HA ENCONTRADO NINGUN LIBRO CON ESE ISBN.");
                Console.ReadLine();
                return;
            }

            // MOSTRAMOS EL LIBRO ENCONTRADO CON CABECERA
            LibreriaComun.TLibro libro = servicio.Descargar(idAdmin, -1, pos);
            Mostrar(libro, pos, true);

            Console.Write("ES ESTE EL LIBRO DEL QUE DESEA RETIRAR UNIDADES (S/N)? ");
            string respuesta = Console.ReadLine();

            if (respuesta.ToUpper() == "S")
            {
                Console.Write("INTRODUCE NUMERO DE UNIDADES A RETIRAR: ");
                int cantidad = int.Parse(Console.ReadLine());

                int resultado = servicio.Retirar(idAdmin, isbn, cantidad);

                switch (resultado)
                {
                    case 1:
                        Console.WriteLine("SE HAN RETIRADO EL NUMERO DE LIBROS INDICADOS.");
                        break;
                    case 2:
                        Console.WriteLine("ERROR: NO HAY SUFICIENTES EJEMPLARES DISPONIBLES.");
                        break;
                    case 0:
                        Console.WriteLine("ERROR: LIBRO NO ENCONTRADO.");
                        break;
                    case -1:
                        Console.WriteLine("ERROR: SIN PERMISOS.");
                        break;
                }
            }

            Console.WriteLine("PULSA LA TECLA RETURN PARA CONTINUAR.....");
            Console.ReadLine();
        }


        // OPCION 6 ADMIN
        static void AdminOrdenarLibros()
        {
            Console.WriteLine("CODIGO DE ORDENACION");
            Console.WriteLine("0.- POR ISBN");
            Console.WriteLine("1.- POR TITULO");
            Console.WriteLine("2.- POR AUTOR");
            Console.WriteLine("3.- POR ANIO");
            Console.WriteLine("4.- POR PAIS");
            Console.WriteLine("5.- POR IDIOMA");
            Console.WriteLine("6.- POR N DE LIBROS DISPONIBLES");
            Console.WriteLine("7.- POR N DE LIBROS PRESTADOS");
            Console.WriteLine("8.- POR N DE LIBROS EN ESPERA");
            Console.Write("INTRODUCE CODIGO: ");

            int campo = int.Parse(Console.ReadLine());

            bool resultado = servicio.Ordenar(idAdmin, campo);

            if (resultado)
            {
                Console.WriteLine("LA BIBLIOTECA HA SIDO ORDENADA CORRECTAMENTE.");
            }
            else
            {
                Console.WriteLine("ERROR: NO TIENE PERMISOS DE ADMINISTRADOR.");
            }

            Console.WriteLine("PULSA LA TECLA RETURN PARA CONTINUAR.....");
            Console.ReadLine();
        }


        // OPCION 7 ADMIN
        static void AdminBuscarLibros()
        {
            Console.Write("INTRODUCE EL TEXTO A BUSCAR: ");
            string texto = Console.ReadLine().ToLower();

            Console.WriteLine("CODIGO DE BUSQUEDA");
            Console.WriteLine("I.- POR ISBN");
            Console.WriteLine("T.- POR TITULO");
            Console.WriteLine("A.- POR AUTOR");
            Console.WriteLine("P.- POR PAIS");
            Console.WriteLine("D.- POR IDIOMA");
            Console.WriteLine("*.- POR TODOS LOS CAMPOS.");
            Console.Write("INTRODUCE CODIGO: ");
            string campo = Console.ReadLine().ToUpper();

            // MOSTRAMOS LOS REPOSITORIOS Y PEDIMOS EN CUAL BUSCAR (0 = TODOS)
            int nRepos = servicio.NRepositorios(idAdmin);
            int totalLibros = 0;
            MostrarCabeceraRepositorios();

            for (int i = 0; i < nRepos; i++)
            {
                LibreriaComun.TDatosRepositorio datos = servicio.DatosRepositorio(idAdmin, i);
                MostrarRepositorio(i + 1, datos);
                totalLibros += datos.NumLibros;
            }
            Console.WriteLine(String.Format("{0,-5}{1,-30}{2,-30}{3,-10}", "0", "TODOS LOS REPOSITORIOS", "", totalLibros));

            Console.Write("ELIGE REPOSITORIO: ");
            int eleccion = int.Parse(Console.ReadLine());

            // CONVERTIMOS LA ELECCION: 0 SIGNIFICA TODOS (= -1 EN EL SERVIDOR)
            int repoServidor;
            if (eleccion == 0)
            {
                repoServidor = -1;
            }
            else
            {
                repoServidor = eleccion - 1;
            }

            int numLibros = servicio.NLibros(repoServidor);

            // DESCARGAMOS TODOS LOS LIBROS Y FILTRAMOS POR EL TEXTO BUSCADO
            bool hayResultados = false;
            bool cabecera = true;

            for (int i = 0; i < numLibros; i++)
            {
                LibreriaComun.TLibro libro = servicio.Descargar(idAdmin, repoServidor, i);

                if (libro == null)
                {
                    continue;
                }

                if (LibroCoincide(libro, texto, campo))
                {
                    // CALCULAMOS LA POSICION GLOBAL DEL LIBRO EN LA MEZCLA ORDENADA
                    int pos;
                    if (repoServidor == -1)
                    {
                        pos = i;
                    }
                    else
                    {
                        pos = ObtenerPosicion(libro.ISBN);
                    }

                    // LA PRIMERA VEZ MOSTRAMOS CON CABECERA, EL RESTO SIN ELLA
                    Mostrar(libro, pos, cabecera);
                    cabecera = false;
                    hayResultados = true;
                }
            }

            if (!hayResultados)
            {
                Console.WriteLine("NO SE HAN ENCONTRADO LIBROS CON ESE CRITERIO DE BUSQUEDA.");
            }

            Console.WriteLine("PULSA LA TECLA RETURN PARA CONTINUAR.....");
            Console.ReadLine();
        }


        // OPCION 8 ADMIN
        static void AdminListarLibros()
        {
            int numLibros = servicio.NLibros(-1);

            if (numLibros <= 0)
            {
                Console.WriteLine("NO HAY LIBROS CARGADOS EN LA BIBLIOTECA.");
                Console.ReadLine();
                return;
            }

            // DESCARGAMOS Y MOSTRAMOS TODOS LOS LIBROS DE LA MEZCLA ORDENADA
            bool cabecera = true;
            for (int i = 0; i < numLibros; i++)
            {
                LibreriaComun.TLibro libro = servicio.Descargar(idAdmin, -1, i);
                if (libro != null)
                {
                    Mostrar(libro, i, cabecera);
                    cabecera = false;
                }
            }

            Console.WriteLine("PULSA LA TECLA RETURN PARA CONTINUAR.....");
            Console.ReadLine();
        }


        // OPCION 2 MENU PRINCIPAL
        static void OpcionConsulta()
        {
            Console.Write("INTRODUCE EL TEXTO A BUSCAR: ");
            string texto = Console.ReadLine().ToLower();

            Console.WriteLine("CODIGO DE CONSULTA");
            Console.WriteLine("I.- POR ISBN");
            Console.WriteLine("T.- POR TITULO");
            Console.WriteLine("A.- POR AUTOR");
            Console.WriteLine("P.- POR PAIS");
            Console.WriteLine("D.- POR IDIOMA");
            Console.WriteLine("*.- POR TODOS LOS CAMPOS.");
            Console.Write("INTRODUCE CODIGO: ");
            string campo = Console.ReadLine().ToUpper();

            int numLibros = servicio.NLibros(-1);
            bool cabecera = true;
            bool hayResultados = false;

            for (int i = 0; i < numLibros; i++)
            {
                // PASAMOS idAdmin = -1 PARA QUE EL SERVIDOR DEVUELVA
                // NoPrestados Y NoListaEspera A 0 
                LibreriaComun.TLibro libro = servicio.Descargar(-1, -1, i);

                if (libro == null)
                {
                    continue;
                }

                if (LibroCoincide(libro, texto, campo))
                {
                    Mostrar(libro, i, cabecera);
                    cabecera = false;
                    hayResultados = true;
                }
            }

            if (!hayResultados)
            {
                Console.WriteLine("NO SE HAN ENCONTRADO LIBROS CON ESE CRITERIO.");
            }

            Console.WriteLine("PULSA LA TECLA RETURN PARA CONTINUAR.....");
            Console.ReadLine();
        }


        // OPCION 3 MENU PRINCIPAL
        static void OpcionPrestamo()
        {
            Console.Write("INTRODUCE EL TEXTO A BUSCAR: ");
            string texto = Console.ReadLine().ToLower();

            Console.WriteLine("CODIGO DE CONSULTA");
            Console.WriteLine("I.- POR ISBN");
            Console.WriteLine("T.- POR TITULO");
            Console.WriteLine("A.- POR AUTOR");
            Console.WriteLine("P.- POR PAIS");
            Console.WriteLine("D.- POR IDIOMA");
            Console.WriteLine("*.- POR TODOS LOS CAMPOS.");
            Console.Write("INTRODUCE CODIGO: ");
            string campo = Console.ReadLine().ToUpper();

            int numLibros = servicio.NLibros(-1);
            bool cabecera = true;
            bool hayResultados = false;

            for (int i = 0; i < numLibros; i++)
            {
                LibreriaComun.TLibro libro = servicio.Descargar(-1, -1, i);

                if (libro == null)
                {
                    continue;
                }

                if (LibroCoincide(libro, texto, campo))
                {
                    Mostrar(libro, i, cabecera);
                    cabecera = false;
                    hayResultados = true;
                }
            }

            if (!hayResultados)
            {
                Console.WriteLine("NO SE HAN ENCONTRADO LIBROS.");
                Console.ReadLine();
                return;
            }

            Console.Write("QUIERES SACAR ALGUN LIBRO DE LA BIBLIOTECA (S/N)? ");
            string respuesta = Console.ReadLine();

            if (respuesta.ToUpper() == "S")
            {
                Console.Write("INTRODUCE LA POSICION DEL LIBRO A SOLICITAR SU PRESTAMO: ");
                int pos = int.Parse(Console.ReadLine());

                // EL USUARIO VE 1..N Y EL SERVIDOR 0..N-1
                int resultado = servicio.Prestar(pos - 1);

                switch (resultado)
                {
                    case 1:
                        Console.WriteLine("EL PRESTAMO SE HA CONCEDIDO, RECOGE EL LIBRO EN EL MOSTRADOR.");
                        break;
                    case 0:
                        Console.WriteLine("NO HAY EJEMPLARES DISPONIBLES, HAS SIDO ANIADIDO A LA LISTA DE ESPERA.");
                        break;
                    case -1:
                        Console.WriteLine("ERROR: POSICION FUERA DE RANGO.");
                        break;
                }
            }

            Console.WriteLine("PULSA LA TECLA RETURN PARA CONTINUAR.....");
            Console.ReadLine();
        }


        // OPCION 4 MENU PRINCIPA
        static void OpcionDevolucion()
        {
            Console.Write("INTRODUCE EL ISBN A BUSCAR: ");
            string isbn = Console.ReadLine().ToLower();

            int numLibros = servicio.NLibros(-1);
            bool cabecera = true;
            bool hayResultados = false;

            // BUSCAMOS LIBROS CUYO ISBN CONTENGA EL TEXTO INTRODUCIDO
            for (int i = 0; i < numLibros; i++)
            {
                LibreriaComun.TLibro libro = servicio.Descargar(-1, -1, i);

                if (libro == null)
                {
                    continue;
                }

                if (libro.ISBN.ToLower().Contains(isbn))
                {
                    Mostrar(libro, i, cabecera);
                    cabecera = false;
                    hayResultados = true;
                }
            }

            if (!hayResultados)
            {
                Console.WriteLine("NO SE HAN ENCONTRADO LIBROS CON ESE ISBN.");
                Console.ReadLine();
                return;
            }

            Console.Write("QUIERES DEVOLVER ALGUN LIBRO DE LA BIBLIOTECA (S/N)? ");
            string respuesta = Console.ReadLine();

            if (respuesta.ToUpper() == "S")
            {
                Console.Write("INTRODUCE LA POSICION DEL LIBRO A DEVOLVER: ");
                int pos = int.Parse(Console.ReadLine());

                int resultado = servicio.Devolver(pos - 1);

                switch (resultado)
                {
                    case 1:
                        Console.WriteLine("SE HA DEVUELTO CORRECTAMENTE EL LIBRO.");
                        break;
                    case 0:
                        Console.WriteLine("SE HA DEVUELTO, UN USUARIO EN ESPERA RECIBIRA EL LIBRO.");
                        break;
                    case 2:
                        Console.WriteLine("ERROR: EL LIBRO NO PUEDE DEVOLVERSE, NO HAY PRESTADOS NI LISTA DE ESPERA.");
                        break;
                    case -1:
                        Console.WriteLine("ERROR: POSICION FUERA DE RANGO.");
                        break;
                }
            }

            Console.WriteLine("PULSA LA TECLA RETURN PARA CONTINUAR.....");
            Console.ReadLine();
        }


        // METODOS AUXILIARES


        // MUESTRA LA CABECERA DE LA TABLA DE REPOSITORIOS
        static void MostrarCabeceraRepositorios()
        {
            Console.WriteLine(String.Format("{0,-5}{1,-30}{2,-30}{3,-10}",
                "POS", "NOMBRE", "DIRECCION", "N LIBROS"));
            for (int i = 0; i < 93; i++)
            {
                Console.Write("*");
            }
            Console.Write("\n");
        }

        // MUESTRA UNA FILA CON LOS DATOS DE UN REPOSITORIO
        static void MostrarRepositorio(int pos, LibreriaComun.TDatosRepositorio datos)
        {
            Console.WriteLine(String.Format("{0,-5}{1,-30}{2,-30}{3,-10}",
                pos, datos.Nombre, datos.Direccion, datos.NumLibros));
        }

        // COMPRUEBA SI UN LIBRO COINCIDE CON EL TEXTO EN EL CAMPO INDICADO
        // LA BUSQUEDA ES POR Contains
        static bool LibroCoincide(LibreriaComun.TLibro libro, string texto, string campo)
        {
            switch (campo)
            {
                case "I":
                    return libro.ISBN.ToLower().Contains(texto);
                case "T":
                    return libro.Titulo.ToLower().Contains(texto);
                case "A":
                    return libro.Autor.ToLower().Contains(texto);
                case "P":
                    return libro.Pais.ToLower().Contains(texto);
                case "D":
                    return libro.Idioma.ToLower().Contains(texto);
                case "*":
                    return libro.ISBN.ToLower().Contains(texto) ||
                           libro.Titulo.ToLower().Contains(texto) ||
                           libro.Autor.ToLower().Contains(texto) ||
                           libro.Pais.ToLower().Contains(texto) ||
                           libro.Idioma.ToLower().Contains(texto);
                default:
                    return false;
            }
        }

        // OBTIENE LA POSICION DE UN LIBRO EN LA MEZCLA ORDENADA USANDO SU ISBN
        static int ObtenerPosicion(string isbn)
        {
            int pos = servicio.Buscar(idAdmin, isbn);

            if (pos >= 0)
            {
                return pos;
            }
            else
            {
                return 0;
            }
        }


        static void Mostrar(LibreriaComun.TLibro libro, int Pos, bool Cabecera)
        {
            if (Cabecera)
            {
                Console.WriteLine(String.Format("{0,-5}{1,-58}{2,-18}{3,-4}{4,-4}{5,-4}",
                                                "POS", "TITULO", "ISBN", "DIS", "PRE", "RES"));
                Console.WriteLine(String.Format("     {0,-30}{1,-28}{2,-12}",
                                                "AUTOR", "PAIS (IDIOMA)", "AÑO"));
                for (int i = 0; i < 93; i++)
                {
                    Console.Write("*");
                }
                Console.Write("\n");
            }
            Console.WriteLine(String.Format("{0,-5}{1,-58}{2,-18}{3,-4}{4,-4}{5,-4}",
                                            Pos + 1, libro.Titulo, libro.ISBN, libro.NoLibros, libro.NoPrestados, libro.NoListaEspera));
            Console.WriteLine(String.Format("     {0,-30}{1,-28}{2,-12}",
                                            libro.Autor, libro.Pais + " (" + libro.Idioma + ")", libro.Anio));
        }
    }
}
