using System.Data;

namespace CineStarWebPractica.Models
{
    public class Pelicula
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string FechaEstreno { get; set; } = string.Empty;
        public string Director { get; set; } = string.Empty;
        public int idGenero { get; set; }
        public string Generos { get; set; } = string.Empty;
        public int idClasificacion { get; set; }
        public int idEstado { get; set; }
        public string Duracion { get; set; } = string.Empty;
        public string Link { get; set; } = string.Empty;
        public string Reparto { get; set; } = string.Empty;
        public string Sinopsis { get; set; } = string.Empty;

        public Pelicula()
        {

        }
        public Pelicula(DataRow dr)
        {
            Id = int.Parse(dr["idCine"].ToString());
            Titulo =dr["Titulo"].ToString();
            FechaEstreno = dr["FechaEstreno"].ToString();
            Director = dr["Director"].ToString();
            idGenero = int.Parse(dr["idGenero"].ToString());
            Generos = dr["Generos"].ToString();
            idClasificacion = int.Parse(dr["idClasificacion"].ToString());
            idEstado = int.Parse(dr["idEstado"].ToString());
            Duracion = dr["Duracion"].ToString();
            Link = dr["Link"].ToString();
            Reparto = dr["Reparto"].ToString();
            Sinopsis = dr["Sinopsis"].ToString();

        }
    }
}
