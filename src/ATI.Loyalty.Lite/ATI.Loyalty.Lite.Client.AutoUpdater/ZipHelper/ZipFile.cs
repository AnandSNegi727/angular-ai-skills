using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using ICSharpCode.SharpZipLib.Zip;
using System.Collections;
using System.Configuration;

namespace ATI.Loyalty.Lite.Client.AutoUpdater.ZipHelper
{
    public class ZipFile
    {
        /// <summary>
        /// Unzips the folder.
        /// </summary>
        /// <param name="zipPath">The zip path.</param>
        /// <param name="unzipFolderPath">The unzip folder path.</param>
        public static void UnzipFolder(string zipPath, string unzipFolderPath)
        {
            //Create the directory if not exists.
            if (!Directory.Exists(unzipFolderPath))
            {
                Directory.CreateDirectory(unzipFolderPath);
            }

            FileStream outputStream = null;
            FileStream fileStream = null;
            ZipInputStream inputStream = null;

            try
            {
                fileStream = File.OpenRead(zipPath);
                inputStream = new ZipInputStream(fileStream);
                ZipEntry zipEntry = inputStream.GetNextEntry();
                string configFileName = ConfigurationManager.AppSettings["ClientConfigName"];
                string configFolderName = ConfigurationManager.AppSettings["ClientConfigFolderName"];

                while (zipEntry != null)
                {
                    if (zipEntry.IsDirectory)
                    {
                        Directory.CreateDirectory(Path.Combine(unzipFolderPath, zipEntry.Name));
                    }
                    else if (zipEntry.IsFile)
                    {
                        if (!Directory.Exists(unzipFolderPath + Path.GetDirectoryName(zipEntry.Name)))
                        {
                            Directory.CreateDirectory(unzipFolderPath + Path.GetDirectoryName(zipEntry.Name));
                        }

                        //In case of config file, creating new folder and keeping config file inside that
                        if (zipEntry.Name == configFileName)
                        {
                            if (!Directory.Exists(Path.Combine(unzipFolderPath, configFolderName)))
                            {
                                Directory.CreateDirectory(Path.Combine(unzipFolderPath, configFolderName));
                            }
                            outputStream = File.Create(Path.Combine(unzipFolderPath, configFolderName, zipEntry.Name)); 
                        }
                        else
                            outputStream = File.Create(Path.Combine(unzipFolderPath, zipEntry.Name));

                        byte[] writeData = new byte[zipEntry.Size];
                        int iteration = 0;
                        while (true)
                        {
                            int size = 2048;
                            size = inputStream.Read(writeData, Convert.ToInt32(Math.Min(zipEntry.Size, (iteration * 2048))), Convert.ToInt32(Math.Min(zipEntry.Size - Math.Min(zipEntry.Size, (iteration * 2048)), 2048)));

                            if (size > 0)
                            {
                                outputStream.Write(writeData, Convert.ToInt32(Math.Min(zipEntry.Size, (iteration * 2048))), size);
                            }
                            else
                            {
                                break;
                            }

                            iteration++;
                        }

                        outputStream.Close();
                    }

                    zipEntry = inputStream.GetNextEntry();
                }

                inputStream.Close();
                fileStream.Close();
            }
            finally
            {
                if (inputStream != null)
                {
                    inputStream.Close();
                }

                if (outputStream != null)
                {
                    outputStream.Close();
                }

                if (fileStream != null)
                {
                    fileStream.Close();
                }
            }
        }

        /// <summary>
        /// Zips the folder.
        /// </summary>
        /// <param name="zipFolderPath">The zip folder path.</param>
        /// <param name="backUpFilePath">The back up file path.</param>
        public static void ZipFolder(string zipFolderPath, string backUpFilePath)
        {
            ZipOutputStream outputStream = new ZipOutputStream(File.OpenWrite(backUpFilePath));
            FileStream fileStream = null;

            try
            {
                var files = new ArrayList();

                DirectoryInfo directoryInfo = new DirectoryInfo(zipFolderPath);
                FileInfo[] childFiles = directoryInfo.GetFiles();

                foreach (FileInfo childFile in childFiles)
                {
                    files.Add(childFile.FullName);
                }

                foreach (string file in files)
                {
                    string sourceFileName = file;

                    string path = Path.GetFullPath(sourceFileName).Replace(zipFolderPath, "");

                    ZipEntry ze = new ZipEntry(path);
                    ze.CompressionMethod = CompressionMethod.Deflated;
                    outputStream.PutNextEntry(ze);

                    fileStream = File.OpenRead(sourceFileName);

                    int count = 0;
                    byte[] buffer = new byte[1024];

                    while ((count = fileStream.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        outputStream.Write(buffer, 0, count);

                    }

                    fileStream.Close();
                }

                outputStream.CloseEntry();
                outputStream.Close();
            }
            finally
            {
                if (outputStream != null)
                {
                    outputStream.Close();
                }

                if (fileStream != null)
                {
                    fileStream.Close();
                }
            }
        }
    }
}
