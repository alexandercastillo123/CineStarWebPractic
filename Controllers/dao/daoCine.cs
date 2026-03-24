namespace CineStarWebPractica.Controllers.dao
{
    public class daoCine
    {
        dao.clsBD clsBD = new bd.clsBD("CineStar");

        internal Cine? getCine(int idCine)
        {
            clsBD.Sentencia("sp_getCine");
            clsBD.Parametro("@id",  idCine);
            Cine? cine = new Cine().getRegistro(clsBD.getDataTable());

            if(cine! = null)
            {

            }
        }
    }
}
