using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GestionClientes.Modelos;

namespace GestionClientes.Servicios
{
    public class ClienteService
    {
        private List<Cliente> clientes = new List<Cliente>();
        private int ultimoId = 0;

        public void AgregarCliente(string nombre, string email)
        {
            ultimoId++;

            Cliente nuevo = new Cliente
            {
                Id = ultimoId,
                Nombre = nombre,
                Email = email
            };

            clientes.Add(nuevo);
        }

        public List<Cliente> ObtenerClientes()
        {
            return clientes;
        }

        public bool EliminarCliente(int id)
        {
            var cliente = clientes.FirstOrDefault(c => c.Id == id);

            if (cliente != null)
            {
                clientes.Remove(cliente);
                return true;
            }

            return false;
        }

        public bool ModificarCliente(int id, string nuevoNombre, string nuevoEmail)
        {
            var cliente = clientes.FirstOrDefault(c => c.Id == id);

            if (cliente != null)
            {
                cliente.Nombre = nuevoNombre;
                cliente.Email = nuevoEmail;
                return true;
            }

            return false;
        }
    }
}