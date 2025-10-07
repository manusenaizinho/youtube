using System.ComponentModel.DataAnnotations;

namespace yout.Models
{
    public class Video
    {
        [Key]
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public byte[] Conteudo { get; set; }
    }
}
