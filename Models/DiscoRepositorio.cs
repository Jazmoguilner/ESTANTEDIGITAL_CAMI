using Dapper;
using EstanteDigitalPrevia.Models;
using Microsoft.Data.SqlClient;



public static class DiscoRepositorio
{

    private static  string _connectionString = @"server=localhost;Database=PREVIA_BASEdeDATOS;Trusted_Connection=True;TrustServerCertificate=True;";


    //para trear todos los discos, para luego mostrarlo.
    public static List<Disco> ObtenerTodos()
    {
        List <Disco> ListaDiscos = new List<Disco> ();
        using (SqlConnection db = new SqlConnection(_connectionString))
        {
            string sql = "Select * FROM DISCOS";
            ListaDiscos = db.Query<Disco> (sql).ToList();

        }
        return ListaDiscos;
    }
    
    public static Disco ObtenerPorId(int Id)
    {
        using (var db = new SqlConnection(_connectionString))
        {
            Disco disco = db.QueryFirst<Disco>("Select * FROM discos WHERE id=@Id", new{ Id });

            return disco;
        }
    }

    //apartir de los datos ingresados por el usuario, carga un nuevo disco
    public static void GuardarDisco(Disco disco){
        using (var db = new SqlConnection(_connectionString))
        {
            string query = @"INSERT INTO discos(titulo, artista, genero, productor, caratulaUrl, fechalanzamineto)
                            VALUES (@Titulo, @Artista, @Genero, @Productor, @CaratulaUrl, @FechaLanzamiento )";
        
            db.Execute(query, disco);
        } 
    }
    //chequea que no haya dos titulos con el mismo nombre
    public static bool ExisteTituloDisco(string tituloDisco){
         using (var db = new SqlConnection(_connectionString)){
            bool existeDisco = db.QuerySingle<int>("SELECT COUNT(*) FROM Discos WHERE titulo = @Titulo", new { Titulo = tituloDisco }) > 0;

            return existeDisco;
         }
    }

    public static Disco ObtenerTemas (int id)
    {
         using (var db = new SqlConnection(_connectionString))
    {
        // el disco por ID
        Disco disco = db.QueryFirstOrDefault<Disco>(
            "SELECT * FROM Discos WHERE id = @id", new { id });

        if (disco != null)
        {
            List<Tema> temas = db.Query<Tema>(
                "SELECT * FROM Temas WHERE id_disco = @id", new { id }).ToList();
            disco.Temas = temas;
        }

        return disco;
    }
    }

}