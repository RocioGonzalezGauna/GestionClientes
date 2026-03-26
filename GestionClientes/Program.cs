using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GestionClientes.Servicios;
using GestionClientes.Modelos;

namespace GestionClientes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ClienteService servicio = new ClienteService();

            int opcion;

            do
            {
                Console.WriteLine("1. Agregar cliente");
                Console.WriteLine("2. Listar clientes");
                Console.WriteLine("3. Eliminar cliente");
                Console.WriteLine("4. Modificar cliente");
                Console.WriteLine("0. Salir");

                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        Console.Write("Nombre: ");
                        string nombre;
                        do
                        {
                            Console.Write("Nombre: ");
                            nombre = Console.ReadLine();
                        } while (string.IsNullOrWhiteSpace(nombre));

                        Console.Write("Email: ");
                        string email;
                        do
                        {
                            Console.Write("Email: ");
                            email = Console.ReadLine();
                        } while (!email.Contains("@"));

                        servicio.AgregarCliente(nombre, email);
                        Console.WriteLine("Cliente agregado\n");
                        break;

                    case 2:
                        var clientes = servicio.ObtenerClientes();

                        foreach (var c in clientes)
                        {
                            Console.WriteLine($"{c.Id} - {c.Nombre} - {c.Email}");
                        }
                        break;

                    case 3:
                        Console.Write("ID a eliminar: ");
                        int id = int.Parse(Console.ReadLine());

                        if (servicio.EliminarCliente(id))
                            Console.WriteLine("Eliminado");
                        else
                            Console.WriteLine("No encontrado");

                        break;
                    
                    case 4:
                        Console.Write("ID a modificar: ");

                        if (int.TryParse(Console.ReadLine(), out int idModificar))
                        {
                            Console.Write("Nuevo nombre: ");
                            string nuevoNombre = Console.ReadLine();

                            Console.Write("Nuevo email: ");
                            string nuevoEmail = Console.ReadLine();

                            if (servicio.ModificarCliente(idModificar, nuevoNombre, nuevoEmail))
                                Console.WriteLine("Cliente modificado");
                            else
                                Console.WriteLine("Cliente no encontrado");
                        }
                        else
                        {
                            Console.WriteLine("ID inválido");
                        }
                        break;
                }

            } while (opcion != 0);
            
        }
    }
}