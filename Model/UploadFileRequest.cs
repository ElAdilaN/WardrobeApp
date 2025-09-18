using Microsoft.AspNetCore.Mvc;

namespace Wardrobe.Model
{
    public class UploadFileRequest
    {
        [FromForm]  public string FilePath { get; set; }
        [FromForm] public string FileName { get; set; }
    }
}
