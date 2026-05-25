

using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Mvc;
using SimuT3.Models;

namespace SimuT3.Controllers
{
    public class PedidosController : Controller
    {
        string cn = ConfigurationManager.ConnectionStrings["cn"].ConnectionString;
        public ActionResult Consulta()
        {
            return View(new List<PedidoViewModel>());
        }
        [HttpPost]
        public ActionResult Consulta(int anio)
        {
            List<PedidoViewModel> lista = new List<PedidoViewModel>();

            using (SqlConnection con = new SqlConnection(cn))
            {
                SqlCommand cmd = new SqlCommand("usp_ListarPedidosPorAnio", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Anio", anio);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    lista.Add(new PedidoViewModel
                    {
                        IdPedido = dr.GetInt32(0),
                        FechaPedido = dr.GetDateTime(1),
                        Empleado = dr.GetString(2),
                        Direccion = dr.GetString(3),
                        Ciudad = dr.GetString(4)

                    });
                }
            }
            return View(lista);
        }
    }
}