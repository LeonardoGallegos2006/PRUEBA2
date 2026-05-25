using System;

namespace SimuT3.Models
{
    public class PedidoViewModel
    {
        public int IdPedido { get; set; }
        public DateTime FechaPedido { get; set; }
        public string Empleado { get; set; }   
        public string Direccion { get; set; }
        public string Ciudad {  get; set; }

        public PedidoViewModel()
        {

        }
        public PedidoViewModel(int idPedido, DateTime fechaPedido, string empleado, string direccion, string ciudad)
        {
            IdPedido = idPedido;
            FechaPedido = fechaPedido;
            Empleado = empleado;
            Direccion = direccion;
            Ciudad = ciudad;
        }
    }
}