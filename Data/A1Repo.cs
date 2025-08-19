using A1.Models;


namespace A1.Data
{
    public class A1Repo : IA1Repo
    {
        private readonly A1DbContext _context;

        public A1Repo(A1DbContext context)
        {
            _context = context;
        }

        public string GetVersion()
        {
            return "1.0.0 (Ōpōtiki) by jmat270";
        }

        public (byte[] FileBytes, string ContentType) Logo()
        {
            string filePath = Path.Combine(Directory.GetCurrentDirectory(), "Logos", "Logo.svg");
            if (!System.IO.File.Exists(filePath))
            {
                throw new FileNotFoundException("Logo file not found.", filePath);
            }
            var fileBytes = System.IO.File.ReadAllBytes(filePath);
            return (fileBytes, "image/svg+xml");
        }

        public List<Artefact> AllArtefacts()
        {
            return _context.Artefacts.ToList();
        }

        public List<Artefact> Artefacts(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return AllArtefacts();

            term = term.ToLower();

            return _context.Artefacts
                .Where(a => a.Title.ToLower().Contains(term) || a.Description.ToLower().Contains(term))
                .ToList();
        }

        public (byte[] FileBytes, string ContentType) ArtefactImage(string id)
        {
            var imagesFolder = Path.Combine(Directory.GetCurrentDirectory(), "ArtefactsImages");

            string[] extensions = { ".png", ".jpg", ".jpeg", ".gif", ".svg" };

            string foundFilePath = null;
            string contentType = null;

            foreach (var ext in extensions)
            {
                var filePath = Path.Combine(imagesFolder, id + ext);
                if (File.Exists(filePath))
                {
                    foundFilePath = filePath;

                    contentType = ext switch
                    {
                        ".png" => "image/png",
                        ".jpg" or ".jpeg" => "image/jpeg",
                        ".gif" => "image/gif",
                        ".svg" => "image/svg+xml",
                        _ => "application/octet-stream"
                    };
                    break;
                }
            }

            if (foundFilePath == null)
            {
                foundFilePath = Path.Combine(imagesFolder, "Default.svg");
                contentType = "image/svg+xml";
            }

            var fileBytes = File.ReadAllBytes(foundFilePath);
            return (fileBytes, contentType);
        }

        public Comment GetComment(int id)
        {
            return _context.Comments.FirstOrDefault(c => c.Id == id);
        }

        public Comment WriteComment(CommentInput input, string ipAddress)
        {
            if (input == null || string.IsNullOrWhiteSpace(input.UserComment) || string.IsNullOrWhiteSpace(input.Name))
                return null;

            var comment = new Comment
            {
                UserComment = input.UserComment,
                Name = input.Name,
                Time = DateTime.UtcNow.ToString("yyyyMMdd'T'HHmmss'Z'"),
                IP = ipAddress ?? "Unknown"
            };

            _context.Comments.Add(comment);
            _context.SaveChanges();

            return comment;
        }


        public List<Comment> Comments(int num)
        {
            var allComments = _context.Comments.OrderByDescending(c => c.Id).ToList();
            if (allComments.Count < num)
            {
                return allComments;
            }

            var latestComments = allComments.Take(num).ToList();
            return latestComments;
        }
    }
}
