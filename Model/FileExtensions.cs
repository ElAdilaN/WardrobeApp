using Microsoft.AspNetCore.StaticFiles;

namespace Wardrobe.Model
{
    public static class FileExtensions
    {
        private static readonly FileExtensionContentTypeProvider Provider = new FileExtensionContentTypeProvider();

        public static String GetContentType(this string fileName)
        {
            if(!Provider.TryGetContentType(fileName , out var contentType))
            {
                contentType = "application/octet-stream";
            }
            return contentType;
        }

    }
}
