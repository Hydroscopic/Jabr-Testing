using System;



namespace JabrAPI
{
    static public partial class Noise
    {
        /// <summary>
        /// Removes all previously mixed Noise from the content
        /// </summary>
        static public partial class RemoveFromData
        {
            static public Byte[] Fast(Byte[] message, Noisifier noisifier)
            {
                bool ignoringIsActive = false;
                return Fast(message, noisifier, ref ignoringIsActive);
            }
            static public Byte[] Fast(Byte[] message, Noisifier noisifier, ref bool ignoringIsActive)
            {
                Int32 chunkSize = (Int32)noisifier.settings.ChunkSize, usedPtr = 0;
                if (chunkSize < 1) chunkSize = 1;

                Byte[] finalised = new Byte[message.Length];

                for (var offset = 0; offset < message.Length; offset += chunkSize)
                {
                    Byte[] denoised = Internal.RemovalRound
                        (
                            message[offset..(offset + Math.Min(chunkSize, message.Length - offset))],
                            ref ignoringIsActive,
                            noisifier.NoiseTable
                        );

                    Int32 resultLength = denoised.Length;
                    if (resultLength > 0)
                    {
                        Array.Copy(denoised, 0, finalised, usedPtr, resultLength);
                        usedPtr += resultLength;
                    }
                }

                return usedPtr == finalised.Length ? finalised : finalised[..usedPtr];
            }
        }
    }
}