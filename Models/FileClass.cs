namespace PdfReader.Models
{
    public class FileClass
    {
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public int FileId { get; set; } = 0;
        public List<FileClass> files { get; set; }   = new List<FileClass>();
    }
}
