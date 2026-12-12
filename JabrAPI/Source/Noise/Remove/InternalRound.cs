using System;



namespace JabrAPI
{
    static public partial class Noise
    {
        static internal partial class Internal
        {
            static internal Byte[] RemovalRound(
                Byte[] noised, ref bool ignoringIsActive, JabrTypes.NoiseType[] noiseType)
            {
                Byte[] result = new Byte[noised.Length];
                Int32 writtenCount = 0;

                for (var i = 0; i < noised.Length; i++)
                {
                    var curChar = noised[i];

                    switch (noiseType[curChar])
                    {
                        case JabrTypes.NoiseType.UNNOISED:
                            if (!ignoringIsActive) result[writtenCount++] = curChar;
                            break;
                        case JabrTypes.NoiseType.COMPLEX_NOISE:
                            ignoringIsActive = !ignoringIsActive;
                            break;
                        //  Primary noised is ignored completely
                    }
                }

                return writtenCount == result.Length ? result
                     : writtenCount == 0 ? [] : result[..writtenCount];
            }
        }
    }
}