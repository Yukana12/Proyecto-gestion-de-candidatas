using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapadeDatos;
using CapadeEntidades;

namespace CapadeNegocios
{
    public class AlbumBLL
    {
        AlbumDAL conexionAlbumDAL = new AlbumDAL();
        /// <summary>
        /// Antes de agregar un nuevo album a la base de datos hace validaciones 
        /// </summary>
        /// <param name="album"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public int CrearNuevoAlbumBLL(Album album)
        {
            // Validaciones básicas del objeto album
            if (album == null)
                throw new Exception("Datos de album no proporcionados");
            if (string.IsNullOrWhiteSpace(album.Titulo))
                throw new Exception("El título del álbum no puede estar vacío");
            if (album.CandidataID <= 0)
                throw new Exception("ID de candidata inválido");
            if (album.FechaCreacion == DateTime.MinValue)
                album.FechaCreacion = DateTime.Now;
            int nuevoAlbumID = conexionAlbumDAL.CrearAlbumDAL(album);
            return nuevoAlbumID;
        }
    
        /// <summary>
        /// Obtiene el album personal por candidatas, valida y envia a la base de datos
        /// </summary>
        /// <param name="candidataID"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public Album ObtenerAlbumPersonalPorCandidata(int candidataID)
        {
            if (candidataID <= 0)
                throw new Exception("ID de candidata inválido");
            //ahora verificamos dentro de la base de datos
            return conexionAlbumDAL.ObtenerAlbumPersonalPorCandidataDAL(candidataID);
        }
        public List<AlbumPersonalCDTA> ObtenerAlbumesPersonalesConPortadaBLL()
        {
            return conexionAlbumDAL.ObtenerAlbumesPersonalesConPortadaDAL();
        }
    }
}
