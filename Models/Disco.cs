namespace EstanteDigitalPrevia.Models
{
    public class Disco
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Artista { get; set; }
        public string Genero { get; set; }
        public string Productor { get; set; }
        public string CaratulaUrl { get; set; }
        public DateTime FechaLanzamiento {get; set;}
        public List<Tema> Temas { get; set; } = new();
    }


}