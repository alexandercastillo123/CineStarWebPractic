using Microsoft.AspNetCore.Http.HttpResults;
using System.Data;

namespace CineStarWebPractica.Models
{
    public class Cine
    {
        public int Id { get; set; }
        public string RazonSocial { get; set; } = string.Empty;
        public int Salas { get; set; }
        public int idDistrito { get; set; }
        public string Direccion { get; set; } = string.Empty;
        public string Telefonos {  get; set; } = string.Empty;

        public Cine(DataRow dr)
        {
            Id = int.Parse(dr["id"].ToString());
            RazonSocial = dr["RazonSocial"].ToString();
            Salas = int.Parse(dr["Salas"].ToString());
            idDistrito = int.Parse(dr["idDistrito"].ToString()) ;
            Direccion = dr["Direccion"].ToString();
            Telefonos = dr["Telefonos"].ToString();
        }
    }
    public class CinePelicula
    {
        public int IdCine { get; set; }
        public int idPelicula { get; set; }
        public int Sala { get; set; }
        public string Horarios { get; set; } = string.Empty;

        public CinePelicula(DataRow dr)
        {
            IdCine = int.Parse(dr["idCine"].ToString());
            idPelicula = int.Parse(dr["RazonSocial"].ToString());
            Horarios = dr["Horarios"].ToString();
        }
    }

    public class CineTarifa
    {
        public int IdCine { get; set; }
        public string DiasSemana { get; set; } = string.Empty;
        public double Precio {  get; set; }

        public CineTarifa(DataRow dr)
        {
            IdCine = int.Parse(dr["idCine"].ToString());
            DiasSemana = dr["DiasSemana"].ToString();
            Precio = int.Parse(dr["Precio"].ToString());
        }
    }
}
