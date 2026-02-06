using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapadeEntidades;
using CapadeDatos;

namespace CapadeNegocios
{
    public class VotoBLL
    {
        VotoDAL conexionVotoDAL = new VotoDAL();

        ///---------------------------------------------------------------------------------//
        // --------------METODOS PARA AGREGAR VOTO PARA MISS FOTOGENIA Y MÁS---------------//
 
        public bool YaVotoBLL(string cedulaEstudiante, int dignidad)
        {
            return conexionVotoDAL.YaVotoDAL(cedulaEstudiante, dignidad);
        }
        public bool RegistrarVotoBLL(int candidataID, string cedulaEstudiante, int dignidad)
        {
            Voto voto = new Voto
            {
                CandidataID = candidataID,
                CedulaAutorVoto = cedulaEstudiante,
                Dignidad = (DignidadVotada)dignidad
            };
            return conexionVotoDAL.RegistrarVotoDAL(voto);
        }

        public int ContarVotosTotalesBLL()
        {
            return conexionVotoDAL.ContarVotosTotalesDAL();
        }
        public List<ResultadoDignidad> ObtenerResultadosPorDignidadBLL(int dignidadID)
        {
            return conexionVotoDAL.ObtenerResultadosPorDignidadDAL(dignidadID);
        }

        public ResultadoDignidad ObtenerGanadoraPorDignidadBLL(int dignidadID)
        {
            return conexionVotoDAL.ObtenerGanadoraPorDignidadDAL(dignidadID);
        }
    }
}
