
namespace yout.DTOs
{
    public class VideoUploadDto
    {
        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public IFormFile Arquivo { get; set; }

        public VideoUploadDto() { }
    }
}
