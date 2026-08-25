using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using LibreriaComun;

namespace LibreriaComun
{
    // CLASE QUE REPRESENTA UN REPOSITORIO 
    public class Repositorio
    {
        public string NombreFichero { get; set; }  // RUTA DEL FICHERO EN DISCO
        public string Nombre { get; set; }          // NOMBRE DEL REPOSITORIO
        public string Direccion { get; set; }       // DIRECCION DEL REPOSITORIO
        public List<TLibro> Libros { get; set; }    // LISTA DE LIBROS DEL REPOSITORIO

        public Repositorio()
        {
            Libros = new List<TLibro>();
        }
    }


    //SE USA [ServiceBehavior] PARA INDICAR QUE HAY UNA SOLA INSTANCIA PARA TODOS LOS CLIENTES Y QUE
    // LA CONCURRENCIA ES SINGLE (NO ATIENDE LLAMADAS SIMULTANEAS)
    [ServiceBehavior(InstanceContextMode = InstanceContextMode.Single,
                     ConcurrencyMode = ConcurrencyMode.Single)]
    public class ImplementacionBiblioteca : InterfazGestorBibliotecario
    {
        // IDENTIFICADOR DE ADMINISTRADOR 
        private int idAdmin = -1;

        // CAMPO POR EL QUE SE ORDENA LA BIBLIOTECA
        // 0=ISBN, 1=TITULO, 2=AUTOR, 3=AÑO, 4=PAIS, 5=IDIOMA,
        // 6=DISPONIBLES, 7=PRESTADOS, 8=EN ESPERA
        // EMPIEZA EN -1 
        private int campoOrdenacion = -1;

        // LISTA CON TODOS LOS REPOSITORIOS CARGADOS EN MEMORIA EN EL SERVIDOR
        private List<Repositorio> repositorios = new List<Repositorio>();

        //  VERIFICA LA CONTRASEÑA Y DEVUELVE UN IDA
        public int Conexion(string pPasswd)
        {
            // SI YA HAY UN ADMINISTRADOR CONECTADO NO PERMITIMOS OTRO
            if (idAdmin != -1)
            {
                return -1;
            }

            // VERIFICAMOS QUE LA CONTRASEÑA SEA LA CORRECTA
            if (pPasswd != "563498")
            {
                return -2;
            }

            // GENERAMOS UN NUMERO ALEATORIO COMO IDENTIFICADOR DE SESION
            Random r = new Random();
            idAdmin = r.Next(1, 1000001);
            return idAdmin;
        }


        //  CIERRA LA SESION DE ADMINISTRADOR
        public bool Desconexion(int pIda)
        {
            // VERIFICAMOS QUE EL IDA COINCIDE CON EL ALMACENADO
            if (pIda != idAdmin)
            {
                return false;
            }

            // PONEMOS EL ID A -1 PARA INDICAR QUE YA NO HAY ADMIN CONECTADO
            idAdmin = -1;
            return true;
        }


        // CARGA UN FICHERO BINARIO DE LIBROS EN MEMORIA
        public int AbrirRepositorio(int pIda, string pNomFichero)
        {
            // VERIFICAMOS 
            if (idAdmin == -1 || pIda != idAdmin)
            {
                return -1;
            }

            // COMPROBAMOS QUE NO HAYA YA UN REPOSITORIO CARGADO CON ESE MISMO FICHERO
            for (int i = 0; i < repositorios.Count; i++)
            {
                if (repositorios[i].NombreFichero == pNomFichero)
                {
                    return -2;
                }
            }

            try
            {
                // INTENTAMOS ABRIR EL FICHERO BINARIO
                // ESTRUCTURA DEL FICHERO: Nº_LIBROS -> NOMBRE_REPO -> DIRECCION -> LIBRO1 -> LIBRO2 ->.......
                FileStream fs = new FileStream(pNomFichero, FileMode.Open, FileAccess.Read);
                BinaryReader br = new BinaryReader(fs);

                // LEEMOS LA CABECERA DEL REPOSITORIO
                int numLibros = br.ReadInt32();
                string nomRepo = br.ReadString();
                string dirRepo = br.ReadString();

                // LEEMOS CADA LIBRO CAMPO A CAMPO SEGUN LA ESTRUCTURA DEL FICHERO
                Repositorio nuevoRepo = new Repositorio();
                nuevoRepo.NombreFichero = pNomFichero;
                nuevoRepo.Nombre = nomRepo;
                nuevoRepo.Direccion = dirRepo;

                for (int i = 0; i < numLibros; i++)
                {
                    TLibro libro = new TLibro();
                    libro.ISBN = br.ReadString();
                    libro.Titulo = br.ReadString();
                    libro.Autor = br.ReadString();
                    libro.Anio = br.ReadInt32();
                    libro.Pais = br.ReadString();
                    libro.Idioma = br.ReadString();
                    libro.NoLibros = br.ReadInt32();
                    libro.NoPrestados = br.ReadInt32();
                    libro.NoListaEspera = br.ReadInt32();

                    nuevoRepo.Libros.Add(libro);
                }

                br.Close();
                fs.Close();

                // AÑADIMOS EL NUEVO REPOSITORIO A LA LISTA Y LO ORDENAMOS
                repositorios.Add(nuevoRepo);
                OrdenarLista(nuevoRepo.Libros, campoOrdenacion);

                return 1;
            }
            catch
            {
                // SI OCURRE CUALQUIER ERROR AL LEER EL FICHERO DEVOLVEMOS 0
                return 0;
            }
        }

        // ESCRIBE UNO O TODOS LOS REPOSITORIOS A FICHERO
        public int GuardarRepositorio(int pIda, int pRepo)
        {
            // VERIFICAMOS PERMISOS
            if (idAdmin == -1 || pIda != idAdmin)
            {
                return -1;
            }

            try
            {
                if (pRepo == -1)
                {
                    // GUARDAMOS TODOS LOS REPOSITORIOS UNO POR UNO
                    for (int i = 0; i < repositorios.Count; i++)
                    {
                        EscribirFichero(repositorios[i]);
                    }
                    return 1;
                }
                else
                {
                    // COMPROBAMOS QUE EL REPOSITORIO INDICADO EXISTE
                    if (pRepo < 0 || pRepo >= repositorios.Count)
                    {
                        return -2;
                    }

                    EscribirFichero(repositorios[pRepo]);
                    return 1;
                }
            }
            catch
            {
                return 0;  // ERROR AL ESCRIBIR EN DISCO
            }
        }

        // ESCRIBE UN REPOSITORIO EN UN FICHERO BINARIO
        private void EscribirFichero(Repositorio rep)
        {
            FileStream fs = new FileStream(rep.NombreFichero, FileMode.Create, FileAccess.Write);
            BinaryWriter bw = new BinaryWriter(fs);

            // ESCRIBIMOS LA CABECERA: NUMERO DE LIBROS, NOMBRE Y DIRECCION
            bw.Write(rep.Libros.Count);
            bw.Write(rep.Nombre);
            bw.Write(rep.Direccion);

            // ESCRIBIMOS CADA LIBRO CAMPO A CAMPO EN EL MISMO ORDEN QUE SE LEYO
            for (int i = 0; i < rep.Libros.Count; i++)
            {
                bw.Write(rep.Libros[i].ISBN);
                bw.Write(rep.Libros[i].Titulo);
                bw.Write(rep.Libros[i].Autor);
                bw.Write(rep.Libros[i].Anio);
                bw.Write(rep.Libros[i].Pais);
                bw.Write(rep.Libros[i].Idioma);
                bw.Write(rep.Libros[i].NoLibros);
                bw.Write(rep.Libros[i].NoPrestados);
                bw.Write(rep.Libros[i].NoListaEspera);
            }

            bw.Close();
            fs.Close();
        }


        // DEVUELVE EL NUMERO DE REPOSITORIOS CARGADOS
        public int NRepositorios(int pIda)
        {
            // SI EL IDA NO COINCIDE DEVOLVEMOS -1
            if (idAdmin != -1 && pIda != idAdmin)
            {
                return -1;
            }

            return repositorios.Count;
        }


        //DEVUELVE NOMBRE, DIRECCION Y NUM LIBROS DE UN REPOSITORIO
        public TDatosRepositorio DatosRepositorio(int pIda, int pRepo)
        {
            // VERIFICAMOS PERMISOS
            if (idAdmin == -1 || pIda != idAdmin)
            {
                return null;
            }

            TDatosRepositorio datos = new TDatosRepositorio();

            // SI EL REPOSITORIO NO EXISTE DEVOLVEMOS EL OBJETO CON NOMBRE ??? Y NUM LIBROS A 0
            if (pRepo < 0 || pRepo >= repositorios.Count)
            {
                datos.Nombre = "???";
                datos.Direccion = "";
                datos.NumLibros = 0;
                return datos;
            }

            datos.Nombre = repositorios[pRepo].Nombre;
            datos.Direccion = repositorios[pRepo].Direccion;
            datos.NumLibros = repositorios[pRepo].Libros.Count;
            return datos;
        }


        //AÑADE UN LIBRO A UN REPOSITORIO Y REORDENA
        public int NuevoLibro(int pIda, TLibro L, int pRepo)
        {
            // VERIFICAMOS PERMISOS
            if (idAdmin == -1 || pIda != idAdmin)
            {
                return -1;
            }

            // COMPROBAMOS QUE EL REPOSITORIO INDICADO EXISTE
            if (pRepo < 0 || pRepo >= repositorios.Count)
            {
                return -2;
            }

            // COMPROBAMOS QUE NO HAYA YA UN LIBRO CON EL MISMO ISBN EN CUALQUIER REPOSITORIO
            if (BuscarIndicesLibro(L.ISBN) != null)
            {
                return 0;
            }

            // AÑADIMOS EL LIBRO Y REORDENAMOS EL REPOSITORIO AFECTADO
            repositorios[pRepo].Libros.Add(L);
            OrdenarLista(repositorios[pRepo].Libros, campoOrdenacion);
            return 1;
        }

        //  AÑADE EJEMPLARES Y ATIENDE LA LISTA DE ESPERA AUTOMATICAMENTE
        public int Comprar(int pIda, string pIsbn, int pNoLibros)
        {
            // VERIFICAMOS PERMISOS
            if (idAdmin == -1 || pIda != idAdmin)
            {
                return -1;
            }

            // BUSCAMOS EL LIBRO POR ISBN EN TODOS LOS REPOSITORIOS
            int[] indices = BuscarIndicesLibro(pIsbn);
            if (indices == null)
            {
                return 0;  // LIBRO NO ENCONTRADO
            }

            TLibro libro = repositorios[indices[0]].Libros[indices[1]];

            // SUMAMOS LOS NUEVOS EJEMPLARES COMPRADOS AL STOCK DISPONIBLE
            libro.NoLibros += pNoLibros;

            // MIENTRAS HAYA USUARIOS ESPERANDO Y HAYA DISPONIBLES, LES ASIGNAMOS UN EJEMPLAR
            while (libro.NoListaEspera > 0 && libro.NoLibros > 0)
            {
                libro.NoListaEspera--;
                libro.NoLibros--;
                libro.NoPrestados++;
            }

            // REORDENAMOS EL REPOSITORIO QUE CONTIENE EL LIBRO
            OrdenarLista(repositorios[indices[0]].Libros, campoOrdenacion);
            return 1;
        }


        // ELIMINA EJEMPLARES SI HAY SUFICIENTES DISPONIBLES
        public int Retirar(int pIda, string pIsbn, int pNoLibros)
        {
            // VERIFICAMOS PERMISOS
            if (idAdmin == -1 || pIda != idAdmin)
            {
                return -1;
            }

            // BUSCAMOS EL LIBRO
            int[] indices = BuscarIndicesLibro(pIsbn);
            if (indices == null)
            {
                return 0;  // LIBRO NO ENCONTRADO
            }

            TLibro libro = repositorios[indices[0]].Libros[indices[1]];

            // COMPROBAMOS QUE HAY SUFICIENTES DISPONIBLES PARA RETIRAR
            if (libro.NoLibros < pNoLibros)
            {
                return 2;
            }

            libro.NoLibros -= pNoLibros;
            OrdenarLista(repositorios[indices[0]].Libros, campoOrdenacion);
            return 1;
        }


        //  ACTUALIZA EL CAMPO DE ORDENACION Y REORDENA TODO
        public bool Ordenar(int pIda, int pCampo)
        {
            // VERIFICAMOS PERMISOS
            if (idAdmin == -1 || pIda != idAdmin)
            {
                return false;
            }

            // GUARDAMOS EL NUEVO CAMPO DE ORDENACION EN EL SERVIDOR
            campoOrdenacion = pCampo;

            // REORDENAMOS TODOS LOS REPOSITORIOS CON EL NUEVO CAMPO
            for (int i = 0; i < repositorios.Count; i++)
            {
                OrdenarLista(repositorios[i].Libros, campoOrdenacion);
            }
            return true;
        }


        // NUMERO DE LIBROS DE UN REPOSITORIO O EL TOTAL SI pRepo ES -1
        public int NLibros(int pRepo)
        {
            if (pRepo == -1)
            {
                // SUMAMOS LOS LIBROS DE TODOS LOS REPOSITORIOS
                int total = 0;
                for (int i = 0; i < repositorios.Count; i++)
                {
                    total += repositorios[i].Libros.Count;
                }
                return total;
            }

            // COMPROBAMOS QUE EL REPOSITORIO EXISTE
            if (pRepo < 0 || pRepo >= repositorios.Count)
            {
                return -1;
            }
            return repositorios[pRepo].Libros.Count;
        }


        // LOCALIZA UN LIBRO POR ISBN EN LA MEZCLA ORDENADA DE TODOS LOS REPOS
        public int Buscar(int pIda, string pIsbn)
        {
            // VERIFICAMOS PERMISOS
            if (idAdmin == -1 || pIda != idAdmin)
            {
                return -1;
            }

            // CONSTRUIMOS LA MEZCLA ORDENADA DE TODOS LOS REPOSITORIOS
            List<TLibro> mezcla = ObtenerMezclaOrdenada();

            // BUSCAMOS EL LIBRO POR ISBN Y DEVOLVEMOS SU POSICION
            for (int i = 0; i < mezcla.Count; i++)
            {
                if (mezcla[i].ISBN == pIsbn)
                {
                    return i;
                }
            }

            return -2;  // NO SE HA ENCONTRADO EL LIBRO
        }


        // DEVUELVE EL LIBRO DE UNA POSICION
        public TLibro Descargar(int pIda, int pRepo, int pPos)
        {
            List<TLibro> lista;

            if (pRepo == -1)
            {
                // USAMOS LA MEZCLA ORDENADA DE TODOS LOS REPOSITORIOS
                lista = ObtenerMezclaOrdenada();
            }
            else
            {
                // COMPROBAMOS QUE EL REPOSITORIO INDICADO EXISTE
                if (pRepo < 0 || pRepo >= repositorios.Count)
                {
                    return null;
                }
                lista = repositorios[pRepo].Libros;
            }

            // COMPROBAMOS QUE LA POSICION ES VALIDA
            if (pPos < 0 || pPos >= lista.Count)
            {
                return null;
            }

            TLibro original = lista[pPos];

            // CREAMOS UNA COPIA DEL LIBRO PARA DEVOLVER AL CLIENTE
            // SI ES ADMIN MOSTRAMOS LOS CAMPOS REALES SI NO LOS PONEMOS A 0
            TLibro copia = new TLibro();
            copia.ISBN = original.ISBN;
            copia.Titulo = original.Titulo;
            copia.Autor = original.Autor;
            copia.Anio = original.Anio;
            copia.Pais = original.Pais;
            copia.Idioma = original.Idioma;
            copia.NoLibros = original.NoLibros;

            if (idAdmin != -1 && pIda == idAdmin)
            {
                // USUARIO IDENTIFICADO COMO ADMIN -> MOSTRAMOS TODOS LOS DATOS
                copia.NoPrestados = original.NoPrestados;
                copia.NoListaEspera = original.NoListaEspera;
            }
            else
            {
                // USUARIO SIN PRIVILEGIOS -> OCULTAMOS PRESTADOS Y LISTA DE ESPERA
                copia.NoPrestados = 0;
                copia.NoListaEspera = 0;
            }

            return copia;
        }


        // PRESTA UN EJEMPLAR DEL LIBRO EN LA POSICION pPos DE LA MEZCLA
        public int Prestar(int pPos)
        {
            List<TLibro> mezcla = ObtenerMezclaOrdenada();

            // COMPROBAMOS QUE LA POSICION ES VALIDA
            if (pPos < 0 || pPos >= mezcla.Count)
            {
                return -1;
            }

            TLibro libro = mezcla[pPos];

            int resultado;
            if (libro.NoLibros > 0)
            {
                // HAY EJEMPLARES DISPONIBLES -> PRESTAMOS UNO
                libro.NoLibros--;
                libro.NoPrestados++;
                resultado = 1;
            }
            else
            {
                // NO HAY DISPONIBLES -> APUNTAMOS AL USUARIO EN LA LISTA DE ESPERA
                libro.NoListaEspera++;
                resultado = 0;
            }

            // REORDENAMOS EL REPOSITORIO QUE CONTIENE ESTE LIBRO
            ReordenarRepositorioPorLibro(libro);
            return resultado;
        }

        //  GESTIONA LA DEVOLUCION DE UN EJEMPLAR
        public int Devolver(int pPos)
        {
            List<TLibro> mezcla = ObtenerMezclaOrdenada();

            // COMPROBAMOS QUE LA POSICION ES VALIDA
            if (pPos < 0 || pPos >= mezcla.Count)
            {
                return -1;
            }

            TLibro libro = mezcla[pPos];
            int resultado;

            if (libro.NoListaEspera > 0)
            {
                // HAY USUARIOS EN LISTA DE ESPERA -> EL LIBRO VA DIRECTAMENTE A ELLOS
                libro.NoListaEspera--;
                resultado = 0;
            }
            else if (libro.NoPrestados > 0)
            {
                // NO HAY LISTA DE ESPERA -> EL LIBRO VUELVE A DISPONIBLES
                libro.NoPrestados--;
                libro.NoLibros++;
                resultado = 1;
            }
            else
            {
                // NI HAY PRESTADOS NI LISTA DE ESPERA -> NO SE PUEDE DEVOLVER
                return 2;
            }

            // REORDENAMOS EL REPOSITORIO QUE CONTIENE ESTE LIBRO
            ReordenarRepositorioPorLibro(libro);
            return resultado;
        }


        // METODOS AUXILIARES 


        // BUSCA UN LIBRO POR ISBN EN TODOS LOS REPOSITORIOS
        // DEVUELVE [INDICE_REPOSITORIO, INDICE_LIBRO] O NULL SI NO EXISTE
        private int[] BuscarIndicesLibro(string isbn)
        {
            for (int i = 0; i < repositorios.Count; i++)
            {
                List<TLibro> libros = repositorios[i].Libros;
                for (int j = 0; j < libros.Count; j++)
                {
                    if (libros[j].ISBN == isbn)
                    {
                        return new int[] { i, j };
                    }
                }
            }
            return null;  // NO SE HA ENCONTRADO NINGUN LIBRO CON ESE ISBN
        }

        // CONSTRUYE Y DEVUELVE LA MEZCLA ORDENADA DE TODOS LOS REPOSITORIOS
        private List<TLibro> ObtenerMezclaOrdenada()
        {
            List<TLibro> mezcla = new List<TLibro>();

            for (int i = 0; i < repositorios.Count; i++)
            {
                for (int j = 0; j < repositorios[i].Libros.Count; j++)
                {
                    mezcla.Add(repositorios[i].Libros[j]);
                }
            }

            // ORDENAMOS LA MEZCLA CON EL CAMPO 
            OrdenarLista(mezcla, campoOrdenacion);
            return mezcla;
        }

        // BUSCA EN QUE REPOSITORIO ESTA UN LIBRO CONCRETO Y LO REORDENA
        private void ReordenarRepositorioPorLibro(TLibro libro)
        {
            for (int i = 0; i < repositorios.Count; i++)
            {
                if (repositorios[i].Libros.Contains(libro))
                {
                    OrdenarLista(repositorios[i].Libros, campoOrdenacion);
                    break;
                }
            }
        }

        // ORDENA UNA LISTA DE LIBROS SEGUN EL CAMPO INDICADO
        private void OrdenarLista(List<TLibro> libros, int campo)
        {
            // SI EL CAMPO NO ES VALIDO NO HACEMOS NADA
            if (campo < 0 || campo > 8) return;

            libros.Sort((TLibro l1, TLibro l2) =>
            {
                int c = 0;

                switch (campoOrdenacion)
                {
                    case 0:
                        c = l1.ISBN.CompareTo(l2.ISBN);
                        break;
                    case 1:
                        c = l1.Titulo.CompareTo(l2.Titulo);
                        break;
                    case 2:
                        c = l1.Autor.CompareTo(l2.Autor);
                        break;
                    case 3:
                        c = l1.Anio.CompareTo(l2.Anio);
                        break;
                    case 4:
                        c = l1.Pais.CompareTo(l2.Pais);
                        break;
                    case 5:
                        c = l1.Idioma.CompareTo(l2.Idioma);
                        break;
                    case 6:
                        c = l1.NoLibros.CompareTo(l2.NoLibros);
                        break;
                    case 7:
                        c = l1.NoPrestados.CompareTo(l2.NoPrestados);
                        break;
                    case 8:
                        c = l1.NoListaEspera.CompareTo(l2.NoListaEspera);
                        break;
                }
                return c;
            });
        }
    }
    
}
