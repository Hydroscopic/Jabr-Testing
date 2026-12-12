using System;


using JabrAPI.Template;
using static JabrAPI.Miscellaneous;



namespace JabrAPI
{
    static public partial class Noise
    {
        static public partial class RemoveFromData
        {
            static public (Byte[] result, bool didSucceed) Safe(Byte[] noised, IReKey reKey, bool throwExceptions = false)
            {
                if (IsMessageAndReKeyAndNoisifierValid(noised, reKey, throwExceptions) &&
                    reKey.Noisifier.IsValid.ForReKey(reKey, throwExceptions))
                {
                    try { return (Noise.RemoveFromData.Fast(noised, reKey.Noisifier), true); }
                    catch { throw; }
                }
                return ([], false);
            }
            static public (Byte[] result, bool didSucceed) Safe(Byte[] noised, IReKey reKey, ref bool ignoringIsActive, bool throwExceptions = false)
            {
                if (IsMessageAndReKeyAndNoisifierValid(noised, reKey, throwExceptions) &&
                    reKey.Noisifier.IsValid.ForReKey(reKey, throwExceptions))
                {
                    try { return (Noise.RemoveFromData.Fast(noised, reKey.Noisifier, ref ignoringIsActive), true); }
                    catch { throw; }
                }
                return ([], false);
            }

            static public (Byte[] result, bool didSucceed) Safe(Byte[] noised, Noisifier noisifier, bool throwExceptions = false)
            {
                if (IsMessageAndNoisifierValid(noised, noisifier, throwExceptions))
                {
                    try { return (Noise.RemoveFromData.Fast(noised, noisifier), true); }
                    catch { throw; }
                }
                return ([], false);
            }
            static public (Byte[] result, bool didSucceed) Safe(Byte[] noised, Noisifier noisifier, ref bool ignoringIsActive, bool throwExceptions = false)
            {
                if (IsMessageAndNoisifierValid(noised, noisifier, throwExceptions))
                {
                    try { return (Noise.RemoveFromData.Fast(noised, noisifier, ref ignoringIsActive), true); }
                    catch { throw; }
                }
                return ([], false);
            }
        }
    }
}