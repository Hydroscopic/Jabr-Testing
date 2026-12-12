using System;
using System.IO;



namespace JabrAPI
{
    static public partial class Noise
    {
        /// <summary>
        /// Removes all previously mixed Noise from the content
        /// </summary>
        static public partial class RemoveFromFile
        {
            static public string Fast(string absoluteInputDirectory,
                string fileName, string absoluteOutputDirectory, Noisifier noisifier)
            {
                //Byte[] primary = noisifier.PrimaryNoise, complex = noisifier.ComplexNoise;
                //string finalFileName;

                //Int32 chunkSize = (Int32)noisifier.settings.ChunkSize;
                //if (chunkSize < 2) chunkSize = 2;


                //if (!noisifier.settings.KeepOriginalFileExtension)
                //{
                //    finalFileName = Path.ChangeExtension(fileName, "dnoisev5");
                //    for (var i = 1; System.IO.File.Exists(Path.Combine(absoluteOutputDirectory, finalFileName)); i++)
                //        finalFileName = Path.ChangeExtension(fileName, $"dnoisev5-{i}");
                //}
                //else finalFileName = fileName + ".dnoisev5";


                //using FileStream inputStream = new(Path.Combine(absoluteInputDirectory, fileName), FileMode.Open, FileAccess.Read);
                //using FileStream outputStream = new(Path.Combine(absoluteOutputDirectory, finalFileName), FileMode.Create, FileAccess.Write);

                //using BinaryReader reader = new(inputStream);
                //using BinaryWriter writer = new(outputStream);


                //Int32 bytesRead;
                //bool ignoringIsActive = false;
                //Byte[] noisedChunk = new Byte[chunkSize];

                //while ((bytesRead = reader.Read(noisedChunk, 0, chunkSize)) > 0)
                //{
                //    writer.Write
                //    (
                //        RemovalRound
                //        (
                //            noisedChunk[0..bytesRead],
                //            ref ignoringIsActive,
                //            primary,
                //            complex
                //        )
                //    );
                //}
                //return finalFileName;
                return "";
            }
        }
    }
}