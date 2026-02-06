using CapadeDatos;
using CapadeEntidades;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static CapadeEntidades.DignidadCandidata;

namespace CapadeNegocios
{
    public class FotoBLL
    {
        FotosDAL conexionFotosDAL = new FotosDAL();
        public int GuardarNuevaFotoBLL(Foto foto)
        {
            if (string.IsNullOrWhiteSpace(foto.RutadeArchivo)) // sirve para ver si hay un elemento nulo o con un espacio en blando
                throw new Exception("debe selecionar una foto");

            if (foto.AlbumID <= 0)
                throw new Exception("debe seleccionar un album");

            if (foto.FechadeSubida == DateTime.MinValue)
                foto.FechadeSubida = DateTime.Now;


            return  conexionFotosDAL.InsertarFoto(foto);
        }
        public bool ActualizarRutaFotoPrincipalPorCandidataDAL(int candidataID, string NuevaRuta)
        {
            return conexionFotosDAL.ActualizarRutaFotoPrincipalPorCandidataDAL(candidataID, NuevaRuta) > 0;
        }
        public void EliminarFotoBLL(int fotoID)
        {
            try
            {
                if (fotoID <= 0)
                    throw new Exception("foto no encontrada");
                // con esta simple validacion puedo eliminar mi foto, hay mas formas de validaciones
                // pero por ahora se quedara con esta validacion 


                // ahora si queremos eliminar desde el archivo fisico 
                Foto foto = conexionFotosDAL.ObtenerFoto(fotoID);
                if (foto == null)
                {
                    throw new Exception("foto no existe o ya fue eliminada");
                }
                // eliminar archivo fisico 
                if (File.Exists(foto.RutadeArchivo))
                    File.Delete(foto.RutadeArchivo);

                // ahora eliminamos el registro dentro de la base de datos 
                int resultado = conexionFotosDAL.EliminarFoto(fotoID);
                if (resultado == 0)
                    throw new Exception("No se pudo eliminar el registro de la foto");

            }
            catch (Exception ex)
            {
                throw new Exception($"error al eliminar la foto: {ex.Message}");
            }
        }
        public void EliminarFotosSeleccionadas(List<int> fotosID)
        {
            foreach (int fotoID in fotosID)
            {
                Foto foto = conexionFotosDAL.ObtenerFoto(fotoID);
                if (foto == null) continue;

                if (File.Exists(foto.RutadeArchivo)) File.Delete(foto.RutadeArchivo);
                conexionFotosDAL.EliminarFoto(fotoID);
            }
        }
        public List<Foto> ObtenerListaDeFotosPorAlbumBLL(int albumID)
        {
            if (albumID <= 0)
                throw new Exception("ID de álbum inválido");

            return conexionFotosDAL.ObtenerListaDeFotosPorAlbum(albumID);

        }

        public Foto ObtenerFotoBLL (int fotoID)
        {
            if (fotoID <= 0)
                throw new Exception("id de foto invalido");

            // verificamos si existe la foto en la base de datos
            Foto foto = conexionFotosDAL.ObtenerFoto(fotoID);
            if (foto == null)
                throw new Exception("foto no existe en la base de datos");

            return foto; 
        }
        public List<FotoVirtualDTO> ObtenerUltimaFotoPorDignidadBLL(int dignidad)
        {
            return conexionFotosDAL.ObtenerUltimaFotoPorDignidadDAL(dignidad);
        }
        public List<FotoVirtualDTO> ObtenerPrimeraFotoPorDignidadBLL(int dignidadID)
        {
            FotosDAL dal = new FotosDAL();
            return dal.ObtenerPrimeraFotoPorDignidadDAL(dignidadID);
        }

        public string ObtenerUltimaFotoGlobalPorDignidadBLL(int dignidad)
        {
            return conexionFotosDAL.ObtenerUltimaFotoGlobalPorDignidadDAL(dignidad);
        }
        public string ObtenerPrimeraFotoPorAlbumBLL(int albumID)
        {
            return conexionFotosDAL.ObtenerPrimeraFotoPorAlbumDAL(albumID);
        }
        public string ObtenerRutaFotoPrincipalPorCandidataBLL(int candidataID)
        {
            return conexionFotosDAL.ObtenerRutaFotoPrincipalPorCandidataDAL(candidataID);
        }

        public List<Foto> ObtenerFotosPorAlbumBLL(int albumID)
        {
            return conexionFotosDAL.ObtenerFotosPorAlbumDAL(albumID);
        }
        
        public int ContarFotosBLL()
        {
            return conexionFotosDAL.ContarFotosDAL();
        }
        public List<string> ObtenerUltimasRutasFotosBLL(int cantidad)
        {
            return conexionFotosDAL.ObtenerUltimasRutasFotosDAL(cantidad);
        }
    }
}

