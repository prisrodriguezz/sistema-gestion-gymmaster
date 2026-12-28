using CapaDatos;
using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace CapaNegocio
{
    public class CN_Pago
    {
        private CD_Pago objPago = new CD_Pago();
        public int ProcesarPago(Pago pago, List<PagoDetalle> detalles)
        {
            if (pago == null || detalles == null || detalles.Count == 0)
            {
                return -1;
            }

            return objPago.RegistrarPagoCompleto(pago, detalles);
        }


        public List<Pago> ListarPagos()
        {
            return objPago.ListarPagos();
        }

        public List<PagoDetalle> ListarPagoDetalles(int idPago)
        {
            return objPago.ListarPagoDetalles(idPago);
        }



        public List<FechaAdeudada> ObtenerFechasAdeudadas(int idAlumno)
        {
            return objPago.ObtenerFechasAdeudadas(idAlumno);
        }
    }
}
