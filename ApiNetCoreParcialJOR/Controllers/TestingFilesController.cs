using ApiNetCoreParcialJOR.Helpers;
using ApiNetCoreParcialJOR.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApiNetCoreParcialJOR.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestingFilesController : ControllerBase
    {
        private readonly HelperImagenes helper;

        public TestingFilesController(HelperImagenes helper)
        {
            this.helper = helper;
        }

        [HttpGet]
        [Route("[action]")]
        public ActionResult<List<FileInformation>> Images()
        {
            List<FileInformation> imagenes = this.helper.GetListImagenes();
            return imagenes;
        }

        [HttpPost]
        public ActionResult Post([FromBody] FileModel file)
        {
            this.helper.SaveImagen(file);
            return Ok();
        }
    }
}
