using System;



namespace JabrAPI
{
    static public partial class RE5
    {
        static public partial class EncryptData
        {
            static public (Byte[] result, bool didSucceed) Safe(Byte[] message, ReKey reKey,
                ref JabrTypes.EncryptLeftover leftover, bool throwExceptions = false)
            {
                if (Miscellaneous.IsMessageAndReKeyValid(message, reKey, throwExceptions) &&
                    reKey.IsValid.ForEncryption(message, throwExceptions))
                {
                    try { return (RE5.EncryptData.Fast(message, reKey, ref leftover), true); }
                    catch { throw; }
                }
                return ([], false);
            }
            static public (Byte[] result, bool didSucceed) Safe(Byte[] message, ReKey reKey, bool throwExceptions = false)
            {
                JabrTypes.EncryptLeftover leftover = new();
                return EncryptData.Safe(message, reKey, ref leftover, throwExceptions);
            }


            static public (Byte[] result, bool didSucceed) SafeWithNoising(Byte[] message, ReKey reKey,
                ref JabrTypes.EncryptLeftover leftover, bool throwExceptions = false)
            {
                var (result, didSucceed) = EncryptData.Safe(message, reKey, ref leftover, throwExceptions);
                return !didSucceed ? ([], false) : Noise.AddToData.Safe(result, reKey, throwExceptions);
            }
            static public (Byte[] result, bool didSucceed) SafeWithNoising(Byte[] message, ReKey reKey, bool throwExceptions = false)
            {
                var (result, didSucceed) = EncryptData.Safe(message, reKey, throwExceptions);
                return !didSucceed ? ([], false) : Noise.AddToData.Safe(result, reKey, throwExceptions);
            }
        }
    }
}