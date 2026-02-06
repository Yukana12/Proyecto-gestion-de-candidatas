using CapadeDatos;
using CapadeEntidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace CapadeNegocios
{
    public class CandidataBLL
    {
        private CandidataDAL conexionCandidataDAL = new CandidataDAL();
        private AlbumDAL conexionAlbumDAL = new AlbumDAL();
        private FotosDAL conexionFotoDAL = new FotosDAL();
        private ComentarioDAL conexionComentarioDAL = new ComentarioDAL();
        private VotoDAL conexionVotoDAL = new VotoDAL();

        public int RegistrarCandidataBLL(Candidata candidata)
        {
            // Lógica para ingresar una nueva candidata
            if (candidata == null) throw new Exception("La candidata no puede ser null.");

            if (string.IsNullOrWhiteSpace(candidata.Nombres))
                throw new Exception("Nombres es obligatorio.");

            if (candidata.Promedio < 0 || candidata.Promedio > 10)
                throw new Exception("Promedio inválido (0 a 10).");

            // Si todo bien: llama DAL
            return conexionCandidataDAL.AgregarCandidataDAL(candidata);  // retorna id
        }
        /// <summary>
        /// Consulta datos con la base de datos y si existen permite modificar a una candidata
        /// </summary>
        /// <param name="candidata"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public bool ActualizarCandidataBLL(Candidata candidata)
        {

            //validación básica del objeto
            if (candidata == null)
                throw new Exception("Datos de candidata no proporcioandos");
            if (candidata.CandidataID <= 0)
                throw new Exception("id de candidata invalido");

            //ahora verificremos que la candidata exista en la base de datos
            Candidata candidataDB = conexionCandidataDAL.ObtenerCandidata(candidata.CandidataID);

            // Lógica para modificar una candidata existente
            if (candidataDB == null)
                throw new Exception("la candidata no existe en la base de datos");

            //validaciones de los campos que se pueden modificar
            if (string.IsNullOrWhiteSpace(candidata.Nombres) || string.IsNullOrWhiteSpace(candidata.Apellidos))
                return false;
            if (string.IsNullOrWhiteSpace(candidata.SemestreActual))
                return false;

            //validaciones y procesamiento de datos
            int filasAfectadas = conexionCandidataDAL.ActualizarCandidataDAL(candidata);
            // Retorna true si al menos una fila fue afectada, false en caso contrario
            return filasAfectadas > 0;
        }
        /// <summary>
        /// metodo para eliminar a una candidata sin errores en cascada
        /// </summary>
        /// <param name="idCandidata"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public bool EliminarCandidataBLL(int idCandidata)
        {
            try
            {
                if (idCandidata <= 0)
                    throw new Exception("ID de candidata inválido.");

                // 1) Verificar que exista
                Candidata candidata = conexionCandidataDAL.ObtenerCandidata(idCandidata);
                if (candidata == null)
                    throw new Exception("La candidata no existe.");

                // 2) Guardar rutas de archivos para borrarlas al FINAL (después de la BD)
                List<string> rutas = conexionFotoDAL.ObtenerRutasFotosPorCandidataDAL(idCandidata);

                // Eliminamos en orden 
                // comenzamos con comentarios 
                conexionComentarioDAL.EliminarComentariosPorCandidataDAL(idCandidata);

                //fotos 
                conexionFotoDAL.EliminarFotosPorCandidataDAL(idCandidata);

                //albumes 
                conexionAlbumDAL.ElimnarAlbumPorCandidataDAL(idCandidata);

                //votos 
                conexionVotoDAL.EliminarVotosFotogeniaPorCandidataDAL(idCandidata);
                conexionVotoDAL.EliminarVotosReinaPorCandidataDAL(idCandidata);

                int filas = conexionCandidataDAL.EliminarCandidataDAL(idCandidata);
                if (filas < 0)
                    throw new Exception("No se pudo eliminar la candidata");

                foreach (string ruta in rutas)
                {
                    try
                    {
                        if (!string.IsNullOrWhiteSpace(ruta) && File.Exists(ruta))
                            File.Delete(ruta);
                    }
                    catch { }
                }

                // (opcional) intentar borrar carpeta Fotos/{id}
                try
                {
                    string carpeta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Fotos", idCandidata.ToString());
                    if (Directory.Exists(carpeta))
                        Directory.Delete(carpeta, true);
                }
                catch { }

                return true;
            }

            catch (Exception ex)
            {
                throw new Exception("Error al eliminar la candidata: " + ex.Message, ex);
            }
        }
        /// <summary>
        /// Valida y obtiene candidatas
        /// </summary>
        /// <param name="candidataID"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public Candidata obtenerCandidatasBLL(int candidataID)
        {
            if(candidataID <= 0)
                throw new Exception("id de candidata invalido");

            return conexionCandidataDAL.ObtenerCandidata(candidataID);
        }
        /// <summary>
        /// Obtiene una lista de todas las candidatas dentro del sistema
        /// </summary>
        /// <returns></returns>
        public List<Candidata> ObtenerTodasLasCandidatasBLL()
        {
           return conexionCandidataDAL.ObtenerListaCandidatas();
        }
        /// <summary>
        /// Valida y obtiene el listado de candidatas con sus fotos
        /// </summary>
        /// <returns></returns>
        public List<ListadoCandidatas> ObtenerListadoCandidatasConFotoBLL()
        {
            return conexionCandidataDAL.ObtenerListadoCandidatasConFotoDAL();
        }
        /// <summary>
        /// valida y devuelve el conteo total de candidatas
        /// </summary>
        /// <returns></returns>
        public int ContarCandidatasBLL()
        {
            return conexionCandidataDAL.ContarCandidatasDAL();
        }
        public List<ListadoCandidatas> ObtenerUltimasCandidatasConFotoBLL(int cantidad)
        {
            return conexionCandidataDAL.ObtenerUltimasCandidatasConFotoDAL(cantidad);
        }
        public List<CandidataItemEst> ObtenerCandidatasParaVotarPorDignidadBLL(int dignidad)
        {
            return conexionCandidataDAL.ObtenerCandidatasParaVotarPorDignidadDAL(dignidad);
        }
    }
}
