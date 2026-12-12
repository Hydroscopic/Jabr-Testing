using System;



namespace JabrAPI
{
    static public partial class RE5
    {
        public enum DataEncryptionMode
        {
            FAST,
            WITH_VALIDATION,
            FAST_WITH_NOISING,
            WITH_VALIDATION_AND_NOISING,
        }



        static public partial class EncryptData
        {
            static public (Byte[] result, bool didSucceed) Auto(DataEncryptionMode mode, Byte[] message,
                ReKey reKey, ref JabrTypes.EncryptLeftover prevId, bool throwExceptions = false)
            {
                return mode switch
                {
                    DataEncryptionMode.FAST
                        => (RE5.EncryptData.Fast(message, reKey, ref prevId), true),
                    DataEncryptionMode.WITH_VALIDATION
                        => RE5.EncryptData.Safe(message, reKey, ref prevId, throwExceptions),

                    DataEncryptionMode.FAST_WITH_NOISING
                        => (RE5.EncryptData.FastWithNoising(message, reKey, ref prevId), true),
                    DataEncryptionMode.WITH_VALIDATION_AND_NOISING
                        => RE5.EncryptData.SafeWithNoising(message, reKey, ref prevId, throwExceptions),
                    _ => ([], false)
                };
            }
            static public (Byte[] result, bool didSucceed) Auto(DataEncryptionMode mode, Byte[] message,
                ReKey reKey, bool throwExceptions = false)
            {
                JabrTypes.EncryptLeftover leftover = new();
                return Auto(mode, message, reKey, ref leftover, throwExceptions);
            }
        }
        static public partial class EncryptFile
        {
            static public void Auto(DataEncryptionMode mode, string absoluteInputDirectory, string fileName,
                string absoluteOutputDirectory, ReKey reKey, ref Int32 prevId, bool throwExceptions = false, bool deleteTempFileAfterUse = true)
            {
                switch (mode)
                {
                    case DataEncryptionMode.WITH_VALIDATION:
                        RE5.EncryptFile.Safe(absoluteInputDirectory, fileName,
                        absoluteOutputDirectory, reKey, ref prevId, throwExceptions); break;
                    case DataEncryptionMode.FAST:
                        RE5.EncryptFile.Fast(absoluteInputDirectory, fileName,
                        absoluteOutputDirectory, reKey, ref prevId); break;

                    case DataEncryptionMode.WITH_VALIDATION_AND_NOISING:
                        RE5.EncryptFile.SafeWithNoising(absoluteInputDirectory, fileName, absoluteOutputDirectory, reKey, ref prevId, throwExceptions);
                        break;
                    case DataEncryptionMode.FAST_WITH_NOISING:
                        RE5.EncryptFile.FastWithNoising(absoluteInputDirectory, fileName,
                        absoluteOutputDirectory, reKey, ref prevId); break;
                    default: break;
                };
            }
            static public void Auto(DataEncryptionMode mode, string absoluteInputDirectory, string fileName,
                string absoluteOutputDirectory, ReKey reKey, bool throwExceptions = false, bool deleteTempFileAfterUse = true)
            {
                Int32 prevId = 0;
                Auto(mode, absoluteInputDirectory, fileName, absoluteOutputDirectory,
                    reKey, ref prevId, throwExceptions, deleteTempFileAfterUse);
            }
        }
    }
}