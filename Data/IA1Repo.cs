using A1.Models;

namespace A1.Data
{
    public interface IA1Repo
    {
        string GetVersion();
        (byte[] FileBytes, string ContentType) Logo();
        List<Artefact> AllArtefacts();
        List<Artefact> Artefacts(string term);
        (byte[] FileBytes, string ContentType) ArtefactImage(string id);
        Comment GetComment(int id);
        Comment WriteComment(CommentInput input, string ipAddress);
        List<Comment> Comments(int num);
    }
}
