using Microsoft.AspNetCore.Mvc;
using A1.Data;
using A1.Models;

namespace A1.Controllers
{
    [ApiController]
    [Route("webapi")]
    public class A1Controller : ControllerBase
    {
        private readonly IA1Repo _repo;
        public A1Controller(IA1Repo repo)
        {
            _repo = repo;
        }


        [HttpGet("GetVersion")]
        public ActionResult<string>GetVersion()
        {
            var version = _repo.GetVersion();
            return Ok(version);
        }

        [HttpGet("Logo")]
        public IActionResult Logo()
        {
            var logo = _repo.Logo();
            return File(logo.FileBytes, logo.ContentType);
        }

        [HttpGet("AllArtefacts")]
        public ActionResult<List<Artefact>> AllArtefacts()
        {
            var artefacts = _repo.AllArtefacts();
            return Ok(artefacts);
        }

        [HttpGet("Artefacts/{term}")]
        public ActionResult<List<Artefact>> Artefacts(string term)
        {
            var artefacts = _repo.Artefacts(term);
            return Ok(artefacts);
        }

        [HttpGet("ArtefactImage/{id}")]
        public IActionResult ArtefactImage(string id)
        {
            var image = _repo.ArtefactImage(id);
            return File(image.FileBytes, image.ContentType);
        }
        [HttpGet("GetComment/{id}")]
        public ActionResult<Comment> GetComment(int id)
        {
            var comment = _repo.GetComment(id);
            if (comment == null)
            {
                return BadRequest($"Comment {id} does not exist.");
            }
            return Ok(comment);
        }

        [HttpPost("WriteComment")]
        public ActionResult<Comment> WriteComment([FromBody] CommentInput input)
        {
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
            var comment = _repo.WriteComment(input, ip);
            return CreatedAtAction(nameof(GetComment), new { id = comment.Id }, comment);
        }


        [HttpGet("Comments/{num}")]
        public ActionResult<List<Comment>> Comments(int num=5)
        {
            var comments = _repo.Comments(num);
            return Ok(comments);
        }
        }
}