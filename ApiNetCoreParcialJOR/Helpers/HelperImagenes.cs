using ApiNetCoreParcialJOR.Models;

namespace ApiNetCoreParcialJOR.Helpers
{
    public class HelperImagenes
    {
        private IWebHostEnvironment webHostEnvironment;
        private IHttpContextAccessor httpContextAccessor;

        public HelperImagenes(IWebHostEnvironment webHostEnvironment, IHttpContextAccessor httpContextAccessor)
        {
            this.webHostEnvironment = webHostEnvironment;
            this.httpContextAccessor = httpContextAccessor;
        }

        public void SaveImagen(FileModel fileModel)
        {
            string path = Path.Combine(webHostEnvironment.WebRootPath, "images");

            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            byte[] imageData = Convert.FromBase64String(fileModel.FileContent);

            string filePath = Path.Combine(path, fileModel.FileName);

            File.WriteAllBytes(filePath, imageData);
        }

        public List<FileInformation> GetListImagenes()
        {
            List<FileInformation> imagenes = new List<FileInformation>();

            string path = Path.Combine(webHostEnvironment.WebRootPath, "images");

            if (!Directory.Exists(path))
            {
                return imagenes;
            }

            DirectoryInfo directoryInfo = new DirectoryInfo(path);
            FileInfo[] files = directoryInfo.GetFiles();

            var httpContext = httpContextAccessor.HttpContext;
            var baseUrl = $"{httpContext.Request.Scheme}://{httpContext.Request.Host}";

            foreach (FileInfo file in files)
            {
                imagenes.Add(new FileInformation
                {
                    FileName = file.Name,
                    UrlPath = $"{baseUrl}/images/{file.Name}"
                });
            }

            return imagenes;
        }
    }
}