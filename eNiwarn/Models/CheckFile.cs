using eNiwarn.Domain.Entities.PP;
using MetadataExtractor;
using Microsoft.Extensions.Options;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace eNiwarn.Models
{
    public static class CheckFile
    {
        public static bool IsPdfFile(string FileName, IFormFile FormFile)
        {
            try
            {
                if (FileName != "" && FileName != null)
                {
                    String fileExtension = System.IO.Path.GetExtension(FileName).ToLower();
                    System.IO.BinaryReader br = new System.IO.BinaryReader(FormFile.OpenReadStream());
                    byte[] buffer;
                    buffer = br.ReadBytes(5);
                    var enc = new ASCIIEncoding();
                    var header = enc.GetString(buffer);
                    if (header.Trim() == "%PDF" || header.Trim() == "%PDF-")
                    {
                        return true;
                    }
                    return false;
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static bool IsExcelOrCSVFile(string FileName, IFormFile FormFile)
        {
            try
            {
                if (FileName != "" && FileName != null)
                {
                    // Check MIME type
                    if (IsExcelMimeType(FormFile.ContentType))
                    {
                        if (FormFile.ContentType.Contains("csv"))
                        {
                            using (var reader = new StreamReader(FormFile.OpenReadStream()))
                            {
                                // Read the first line
                                string line = reader.ReadLine();
                                if (line != null)
                                {
                                    // Check if the line contains commas (or other delimiters)
                                    return line.Contains(",");
                                }
                            }
                        }
                        else
                        {
                            // Alternatively, check the file signature
                            using (var stream = FormFile.OpenReadStream())
                            {
                                if (IsExcelFileSignature(stream))
                                {
                                    return true;
                                }
                            }
                        }
                        return false;
                    }
                    return false;
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static string Decrypt(string cipherText)
        {
            try
            {
                string EncryptionKey = "JUIGFD78Y789";
                if (cipherText != null)
                {
                    byte[] cipherBytes = Convert.FromBase64String(cipherText);
                    using (Aes encryptor = Aes.Create())
                    {
                        Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                        encryptor.Key = pdb.GetBytes(32);
                        encryptor.IV = pdb.GetBytes(16);
                        using (MemoryStream ms = new MemoryStream())
                        {
                            using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                            {
                                cs.Write(cipherBytes, 0, cipherBytes.Length);
                                cs.Close();
                            }
                            cipherText = Encoding.Unicode.GetString(ms.ToArray());
                        }
                    }
                }
                return cipherText;
            }
            catch (Exception ex)
            {
                return "";
            }


        }
        public static string Encrypt(string clearText)
        {
            try
            {
                string EncryptionKey = "JUIGFD78Y789";
                if (clearText != null)
                {
                    byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
                    using (Aes encryptor = Aes.Create())
                    {
                        Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                        encryptor.Key = pdb.GetBytes(32);
                        encryptor.IV = pdb.GetBytes(16);
                        using (MemoryStream ms = new MemoryStream())
                        {
                            using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                            {
                                cs.Write(clearBytes, 0, clearBytes.Length);
                                cs.Close();
                            }
                            clearText = Convert.ToBase64String(ms.ToArray());
                        }
                    }
                }
                return clearText;
            }
            catch (Exception)
            {
                return "";
            }

        }

        public static async Task<(string, string, int, string)> GetLatLongOfImage(IFormFile formFile)
        {
            if (formFile != null)
            {

                Stream streamData = formFile.OpenReadStream();
                string Latitude = "";
                string Longitude = "";
                int ReturnValue = 0;
                string ReturnMessage = "";
                try
                {
                    var allowedExtensions = new HashSet<string> { ".png", ".jpeg", ".jpg", ".gif" };
                    var fileExtension = Path.GetExtension(formFile.FileName).ToLower();

                    if (!allowedExtensions.Contains(fileExtension))
                    {
                        return ("", "", 0, "Please upload a .png,.gif, .jpeg, or .jpg file.");
                    }
                    foreach (MetadataExtractor.Directory dir in ImageMetadataReader.ReadMetadata(streamData))
                    {
                        foreach (Tag tag in dir.Tags)
                        {
                            if (tag.Name == "GPS Longitude")
                            {
                                MetadataExtractor.Rational[] d = dir.GetRationalArray(tag.Type);
                                Longitude = (d[0].ToDouble() + (d[1].ToDouble() / 60) + (d[2].ToDouble() / 3600)).ToString();

                            }
                            else if (tag.Name == "GPS Latitude")
                            {
                                MetadataExtractor.Rational[] d = dir.GetRationalArray(tag.Type);
                                Latitude = (d[0].ToDouble() + (d[1].ToDouble() / 60) + (d[2].ToDouble() / 3600)).ToString();
                            }
                        }
                    }
                    if (Latitude == "" || Latitude == "0" || Longitude == "" || Longitude == "0")
                    {
                        ReturnValue = 0;
                        ReturnMessage = "Latitude and Longitude not found in Uploaded file please upload with Geo location Image";
                    }
                    else
                    {
                        ReturnValue = 1;
                        ReturnMessage = "Success";
                    }
                    return (Latitude, Longitude, ReturnValue, ReturnMessage);
                }
                catch (Exception ex)
                {
                    ReturnValue = 0;
                    ReturnMessage = "Latitude and Longitude not found in Uploaded file please upload with Geo location Image " + ex.Message;
                    return (Latitude, Longitude, ReturnValue, ReturnMessage);
                }
            }
            return ("", "", 0, "File Not Found");
        }

        public static async Task<(int, string, string)> UploadFileForSelfCompliance(string AppCode, string SelfComplianceId, string Prefix, string StateCode, IFormFile objFile, IOptions<AppSettings> appSettings)
        {
            try
            {
                if (objFile.FileName.Length > 0)
                {
                    string FolderNameForSelfCompliance = "SELF_COMPLIANCE";
                    string folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), AppCode, FolderNameForSelfCompliance);

                    if (!System.IO.Directory.Exists(folderpath))
                    {
                        System.IO.Directory.CreateDirectory(folderpath);
                    }
                    string FileExtension = Path.GetExtension(objFile.FileName);
                    string FileName = Prefix + "_" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss") + FileExtension;
                    string FilePathToSave = Path.Combine(appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), AppCode, FolderNameForSelfCompliance, FileName);
                    string ReturnFilePathForDB = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), AppCode, FolderNameForSelfCompliance, FileName);
                    if (!System.IO.File.Exists(appSettings.Value.DriveLocation + "\\" + FilePathToSave))
                    {
                        using (var stream = new FileStream(appSettings.Value.DriveLocation + "\\" + FilePathToSave, FileMode.Create))
                        {
                            objFile.CopyTo(stream);
                        }
                    }
                    return (1, "Success", ReturnFilePathForDB);
                }
                else
                {
                    return (0, "File Not Found", "");
                }
            }
            catch (Exception ex)
            {
                return (0, ex.Message + " " + ex.InnerException?.ToString(), "");
            }
        }
        public static async Task<(int, string, string)> UploadFileForRevivalWOff(string AppCode, string Prefix, string StateCode, IFormFile objFile, IOptions<AppSettings> appSettings)
        {
            try
            {
                if (objFile.FileName.Length > 0)
                {
                    string FolderNameForRevivalWO = "RevivalWaiveoff";
                    string folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), AppCode, FolderNameForRevivalWO);

                    if (!System.IO.Directory.Exists(folderpath))
                    {
                        System.IO.Directory.CreateDirectory(folderpath);
                    }
                    string FileExtension = Path.GetExtension(objFile.FileName);
                    string FileName = Prefix + "_" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss") + FileExtension;
                    string FilePathToSave = Path.Combine(appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), AppCode, FolderNameForRevivalWO, FileName);
                    string ReturnFilePathForDB = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), AppCode, FolderNameForRevivalWO, FileName);
                    if (!System.IO.File.Exists(appSettings.Value.DriveLocation + "\\" + FilePathToSave))
                    {
                        using (var stream = new FileStream(appSettings.Value.DriveLocation + "\\" + FilePathToSave, FileMode.Create))
                        {
                            objFile.CopyTo(stream);
                        }
                    }
                    return (1, "Success", ReturnFilePathForDB);
                }
                else
                {
                    return (0, "File Not Found", "");
                }
            }
            catch (Exception ex)
            {
                return (0, ex.Message + " " + ex.InnerException?.ToString(), "");
            }
        }

        public static async Task<(int, string, string)> GeneralUploadFile(string AppCode, string Prefix, string StateCode, IFormFile objFile,string FolderName, IOptions<AppSettings> appSettings)
        {
            try
            {
                if (objFile.FileName.Length > 0)
                { 
                    string folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), AppCode, FolderName);

                    if (!System.IO.Directory.Exists(folderpath))
                    {
                        System.IO.Directory.CreateDirectory(folderpath);
                    }
                    string FileExtension = Path.GetExtension(objFile.FileName);
                    string FileName = Prefix + "_" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss") + FileExtension;
                    string FilePathToSave = Path.Combine(appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), AppCode, FolderName, FileName);
                    string ReturnFilePathForDB = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), AppCode, FolderName, FileName);
                    if (!System.IO.File.Exists(appSettings.Value.DriveLocation + "\\" + FilePathToSave))
                    {
                        using (var stream = new FileStream(appSettings.Value.DriveLocation + "\\" + FilePathToSave, FileMode.Create))
                        {
                            objFile.CopyTo(stream);
                        }
                    }
                    return (1, "Success", ReturnFilePathForDB);
                }
                else
                {
                    return (0, "File Not Found", "");
                }
            }
            catch (Exception ex)
            {
                return (0, ex.Message + " " + ex.InnerException?.ToString(), "");
            }
        }
        private static bool IsExcelMimeType(string contentType)
        {
            return contentType == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" ||
                    contentType == "text/csv" ||
                   contentType == "application/vnd.ms-excel";
        }

        private static bool IsExcelFileSignature(Stream stream)
        {
            byte[] buffer = new byte[4];
            stream.Read(buffer, 0, 4);
            stream.Seek(0, SeekOrigin.Begin); // Reset the stream position

            // Check for XLSX signature (ZIP format)
            if (buffer[0] == 0x50 && buffer[1] == 0x4B && buffer[2] == 0x03 && buffer[3] == 0x04)
            {
                return true;
            }

            // Check for XLS signature (Compound File Binary format)
            if (buffer[0] == 0xD0 && buffer[1] == 0xCF && buffer[2] == 0x11 && buffer[3] == 0xE0)
            {
                return true;
            }

            return false;
        }

        private static bool IsCsvFile(string filePath)
        {
            try
            {
                using (var reader = new StreamReader(filePath))
                {
                    // Read the first line
                    string line = reader.ReadLine();
                    if (line != null)
                    {
                        // Check if the line contains commas (or other delimiters)
                        return line.Contains(",");
                    }
                }
            }
            catch
            {
                return false;
            }
            return false;
        }

        private static bool IsTxtFile(string filePath)
        {
            try
            {
                using (var reader = new StreamReader(filePath))
                {
                    // Read the file and check if it contains plain text
                    string content = reader.ReadToEnd();
                    // Assume it's a TXT file if it has readable content
                    return !string.IsNullOrWhiteSpace(content);
                }
            }
            catch
            {
                return false;
            }
        }
        private static bool IsExcelFile(string filePath)
        {
            try
            {
                byte[] header = new byte[8];
                using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                {
                    stream.Read(header, 0, 8);
                }

                // Check for XLS (binary format)
                if (header[0] == 0xD0 && header[1] == 0xCF &&
                    header[2] == 0x11 && header[3] == 0xE0 &&
                    header[4] == 0xA1 && header[5] == 0xB1 &&
                    header[6] == 0x1A && header[7] == 0xE1)
                {
                    return true;
                }

                // Check for XLSX (Open XML format)
                if (header[0] == 0x50 && header[1] == 0x4B)
                {
                    return true;
                }
            }
            catch
            {
                return false;
            }
            return false;
        }


        public static bool IsJpegFile(string FileName, IFormFile FormFile)
        {
            try
            {
                if (FileName != "" && FileName != null)
                {
                    string fileExtension = System.IO.Path.GetExtension(FileName).ToLower();
                    if (fileExtension == ".jpg" || fileExtension == ".jpeg")
                    {
                        System.IO.BinaryReader br = new System.IO.BinaryReader(FormFile.OpenReadStream());
                        byte[] buffer = br.ReadBytes(3);
                        // JPEG files start with FF D8 FF
                        if (buffer.Length >= 3 && buffer[0] == 0xFF && buffer[1] == 0xD8 && buffer[2] == 0xFF)
                        {
                            return true;
                        }
                    }
                    return false;
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public static async Task<(int, string, string)> UploadFileForHelpDesk(string AppCode, string Prefix, IFormFile objFile, IOptions<AppSettings> appSettings)
        {
            try
            {
                if (objFile.FileName.Length > 0)
                {
                    string FolderNameForSelfCompliance = "HelpDesk";
                    string folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, DateTime.Now.Year.ToString(), AppCode, FolderNameForSelfCompliance);

                    if (!System.IO.Directory.Exists(folderpath))
                    {
                        System.IO.Directory.CreateDirectory(folderpath);
                    }
                    string FileExtension = Path.GetExtension(objFile.FileName);
                    string FileName = Prefix + "_" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss") + FileExtension;
                    string FilePathToSave = Path.Combine(appSettings.Value.FolderLocation, DateTime.Now.Year.ToString(), AppCode, FolderNameForSelfCompliance, FileName);
                    string ReturnFilePathForDB = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, DateTime.Now.Year.ToString(), AppCode, FolderNameForSelfCompliance, FileName);
                    if (!System.IO.File.Exists(appSettings.Value.DriveLocation + "\\" + FilePathToSave))
                    {
                        using (var stream = new FileStream(appSettings.Value.DriveLocation + "\\" + FilePathToSave, FileMode.Create))
                        {
                            objFile.CopyTo(stream);
                        }
                    }
                    return (1, "Success", ReturnFilePathForDB);
                }
                else
                {
                    return (0, "File Not Found", "");
                }
            }
            catch (Exception ex)
            {
                return (0, ex.Message + " " + ex.InnerException?.ToString(), "");
            }
        }

		public static async Task<(int, string, string)> UploadFileForAdditionalDoc(string AppCode, string Prefix, IFormFile objFile, IOptions<AppSettings> appSettings)
		{
			try
			{
				if (objFile.FileName.Length > 0)
				{
					string FolderNameForSelfCompliance = "AdditionalDoc";
					string folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, DateTime.Now.Year.ToString(), AppCode, FolderNameForSelfCompliance);

					if (!System.IO.Directory.Exists(folderpath))
					{
						System.IO.Directory.CreateDirectory(folderpath);
					}
					string FileExtension = Path.GetExtension(objFile.FileName);
					string FileName = Prefix + "_" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss") + FileExtension;
					string FilePathToSave = Path.Combine(appSettings.Value.FolderLocation, DateTime.Now.Year.ToString(), AppCode, FolderNameForSelfCompliance, FileName);
					string ReturnFilePathForDB = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, DateTime.Now.Year.ToString(), AppCode, FolderNameForSelfCompliance, FileName);
					if (!System.IO.File.Exists(appSettings.Value.DriveLocation + "\\" + FilePathToSave))
					{
						using (var stream = new FileStream(appSettings.Value.DriveLocation + "\\" + FilePathToSave, FileMode.Create))
						{
							objFile.CopyTo(stream);
						}
					}
					return (1, "Success", ReturnFilePathForDB);
				}
				else
				{
					return (0, "File Not Found", "");
				}
			}
			catch (Exception ex)
			{
				return (0, ex.Message + " " + ex.InnerException?.ToString(), "");
			}
		}
	}
}
