using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.Extensions.Options;

namespace eNiwarn.Models
{
    public static class FileAttachment
    {
        public static async Task<Attachments> FileUpload(IFormFile objFile, string StateCode, long ApplicationCode, IOptions<AppSettings> appSettings, int UserId, string FilePrefix)
        {            
            Attachments attachment = new Attachments();
            string filename;
            string newPath1;
            string newPath;
            string filePath1;
            try
            {
                if (objFile.FileName != "" && objFile.FileName != null && objFile.FileName.Length > 0)
                {
                    var workingDirectory = Environment.CurrentDirectory;
                    var folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, StateCode.ToString(), DateTime.Now.Year.ToString(), ApplicationCode.ToString());
                    if (!Directory.Exists(folderpath))
                    {
                        Directory.CreateDirectory(folderpath);
                    }
                    string FileExtensionName1 = Path.GetExtension(objFile.FileName);
                    filename = FilePrefix + "_" + ApplicationCode + "_" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss") + "_" + FileExtensionName1;
                    filePath1 = Path.Combine(folderpath, filename);
                    using (var stream = new FileStream(filePath1, FileMode.Create))
                    {
                        objFile.CopyTo(stream);
                    }
                    newPath = folderpath + @"\" + filename;
                    newPath1 = appSettings.Value.FolderLocation + @"\" + StateCode + @"\" + DateTime.Now.Year + @"\" + ApplicationCode.ToString() + @"\" + filename;
                    attachment.ApplicationCode = ApplicationCode;
                    attachment.NewFileName = filename;
                    attachment.FilePath = "";
                    attachment.uploadFile.FileType = FilePrefix;
                    attachment.isActive = true;
                    attachment.CreatedBy = UserId;
                    attachment.uploadFile.FolderPath = newPath1;
                    attachment.uploadFile.FileDrive = appSettings.Value.DriveLocation;
                    return attachment;
                }
                return attachment;
            }
            catch (Exception ex)
            {
                return attachment;
            }
        }
    }
}
