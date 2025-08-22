using System.Net.Http.Headers;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography;

namespace Trabajo7
{
    internal class Program
    {
        private static int idproducto;
        static void Main(string[] args)
        {
            int opcion;
            string[,] productos = new string[10, 3];

            Console.WriteLine("Seleccione una opcion");
            do
            {
                Console.WriteLine("1. Ingresar producto");
                Console.WriteLine("2. Mostrar producto");
                Console.WriteLine("3. Buscar producto");
                Console.WriteLine("4. Actualizar producto");
                Console.WriteLine("5. Borrar producto");
                Console.WriteLine("6. Salir");
                opcion = int.Parse(Console.ReadLine());
                switch (opcion)
                {
                    case 1:
                        AgregarProducto(productos);
                        break;
                    case 2:
                        MostrarProducto(productos);
                        break;
                    case 3:
                        Console.WriteLine("Ingrese el id del producto a buscar");
                        string buscar = Console.ReadLine();
                        Console.WriteLine(BuscarProducto(productos, buscar));
                        break;
                    case 4:
                        Console.WriteLine("Ingrese el id del producto a actualizar");
                        int id = int.Parse(Console.ReadLine());
                        ActualizarProducto(productos, id);
                        break;
                    case 5:
                        Console.WriteLine("Ingrese el id del producto a borrar");
                        int ide = int.Parse(Console.ReadLine());
                        BorrarProducto(productos, ide);
                        break;
                    case 6:
                        Console.WriteLine("Saliendo...");
                        break;
                }

            } while (opcion != 6);
        }
        static void AgregarProducto(String[,] productos)
        {
            productos[idproducto, 0] = idproducto.ToString();
            Console.WriteLine("Ingrese el nombre del producto");
            productos[idproducto, 1] = Console.ReadLine();
            Console.WriteLine("Ingrese el precio del producto");
            productos[idproducto, 2] = Console.ReadLine();
            idproducto++;
        }
        static void MostrarProducto(String[,] productos)
        {
            for(int i = 0; i < idproducto; i++)
            {
                Console.WriteLine($"Id:{productos[i, 0]}| Nombre: {productos[i, 1]} | Precio: ${productos[i, 2]}");
            }
        }

        static string BuscarProducto(string[,] productos, string buscar)
        {
            for (int i = 0;i < idproducto; i++)
            {
                if (productos[i, 0] == buscar)
                {
                    return $"Id:{productos[i, 0]}| Nombre: {productos[i, 1]} | Precio: ${productos[i, 2]}";
                }
            }
            return "Producto no existente";
        }
        static void ActualizarProducto(string[,] productos, int id)
        {
            if(id<0 || id > idproducto)
            {
                return;
            }
            else
            {
                Console.WriteLine("Ingrese el nuevo nombre");
                productos[id, 1] = Console.ReadLine();
                Console.WriteLine("Ingrese el nuevo precio");
                productos[id, 2] = Console.ReadLine();
            }
        }
        static void BorrarProducto(string[,] productos , int ide)
        {
            if (ide < 0 || ide > idproducto)
            {
                return;
            }
            else
            {
                for(int i = ide; i<idproducto-1; i++)
                {
                    productos[i, 0] = productos[i + 1, 0];
                    productos[i, 1] = productos[i + 1, 1];
                    productos[i, 2] = productos[i + 1, 2];

                }

                productos[idproducto - 1, 0] = null;
                productos[idproducto - 1, 1] = null;
                productos[idproducto - 1, 2] = null;
                idproducto--;
            }
        }
    }
}
