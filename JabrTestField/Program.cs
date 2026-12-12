using System;
using System.Linq;
using System.Diagnostics;
using System.Collections.Generic;
using System.IO;

using static System.Console;


using AVcontrol;
using JabrAPI;



namespace JabrTestField
{
    internal class Program
    {
        static void Main()
        {

            //RE5.ReKey abob = new();

            //Byte[] msg = new byte[1000000];

            //Write("\n\tReading...");

            //Byte[] msg = File.ReadAllBytes("C:\\Users\\egorg\\Desktop\\Payload.bin");

            //Write("\n\tReady: ");
            //ReadKey();

            //Write($"\n\tStart bytes: {msg.Length / 1000}k");

            //Stopwatch timer12 = new();
            //timer12.Start();
            //var encrypted = RE5.EncryptData.Fast(msg, abob);

            //timer12.Stop();
            //Write($"\n\tDone! Time: {timer12.ElapsedMilliseconds / 1000.0}, encLength: {encrypted.Length / 1000}k");

            //ReadKey();










            //RE5.ReKey aob = new(false);
            //Write(aob.ExportAsString());
            //ReadKey();
            //string importaaa = ReadLine()!;
            //aob.ImportFromString(importaaa, "", true, true);
            //aob.ReGenerate();

            //Write("\n\n\n\n\tOld export: " + aob.ExportAsString("", true));
            //Write("\n\n\tNew export: " + aob.ExportAsString("", false));

            //Write("\n\n\tOld shByte count: " + aob.ShCount + ", compressed: " +
            //        Numsys.FromDecimalBigInteger<Byte>
            //        (
            //            Numsys.ToDecimalBigInteger<Byte>(aob.Shifts, aob.ExAlphabet.Length),
            //            256
            //        ).Count
            //     );

            //var сompExpOld = aob.ExportAsBinary(true);
            //var compExpNew = aob.ExportAsBinary(false);
            //Write("\n\n\tOld export length: " + сompExpOld.Length + ", new export length: " + compExpNew.Length + "\n\n\n");
            //foreach (var b in сompExpOld) Write(b + " ");
            //Write("\n\n");
            //foreach (var b in compExpNew) Write(b + " ");
            //Write("\n\n");


            //double nowSmallerCoef = 1;
            //for (var i = 0; i < 10000; i++)
            //{
            //    aob.ReGenerate();
            //    сompExpOld = aob.ExportAsBinary(true);
            //    compExpNew = aob.ExportAsBinary(false);

            //    nowSmallerCoef = (nowSmallerCoef * i + (double)compExpNew.Length / сompExpOld.Length) / (i + 1);
            //}
            //Write("\n\n\tAverage new/old export length ratio: " + nowSmallerCoef + "\n\n\n");
            //ReadKey();
            
            //RE5.ReKey smKey = new();
            //smKey.ReGenerate();
            //DecryptLeftover dl = new();
            //EncryptLeftover el = new();

            //List<Byte> c1 = [0, 1, 2, 3, 4];
            //List<Byte> c2 = [5, 6, 7, 8, 9];
            //List<Byte> c3 = [10, 11, 12, 13, 14];

            //List<byte> single = [], multi = [];

            //single.AddRange(RE5.EncryptData.Fast([.. c1, .. c2, .. c3], smKey));

            //multi.AddRange(RE5.EncryptData.Fast(c1, smKey, ref el));
            //multi.AddRange(RE5.EncryptData.Fast(c2, smKey, ref el));
            //multi.AddRange(RE5.EncryptData.Fast(c3, smKey, ref el));

            //Write("\n\tS: ");
            //foreach (var b in single) Write(b + "    "[..^b.ToString().Length]);
            //Write("\n\tM: ");
            //foreach (var b in multi)  Write(b + "    "[..^b.ToString().Length]);

            //ReadKey();












            //RE5.ReKey anian = new(false);
            //anian.Set.ExLength(1);
            //anian.ReGenerate();

            //List<Byte> test33 = [0, 1, 2, 3, 4, 5, 6];

            //List<Byte> fullyEnc = RE5.EncryptData.SafeWithNoising(test33, anian, true).result;

            //Write("\n\tInitial: ");
            //for (var j = 0; j < test33.Count; j++) Write(test33[j] + " ");
            //Write("\n\tEncrypted: ");
            //for (var j = 0; j < fullyEnc.Count; j++) Write(fullyEnc[j] + " ");

            //DecryptLeftover leftover = new();

            //List<Byte> decrypt = [.. RE5.DecryptData.SafeWithDeNoising(fullyEnc[0..2], anian, ref leftover, true).result];
            ////Write("\n\tLeftover: "); foreach (var b in leftover._unsanitized) Write(b + " ");

            //decrypt.AddRange(RE5.DecryptData.SafeWithDeNoising(fullyEnc[2..8], anian, ref leftover, true).result);
            ////Write("\n\tLeftover: "); foreach (var b in leftover._unsanitized) Write(b + " ");

            //decrypt.AddRange(RE5.DecryptData.SafeWithDeNoising(fullyEnc[8..], anian, ref leftover, true).result);
            ////Write("\n\tLeftover: "); foreach (var b in leftover._unsanitized) Write(b + " ");

            //Write("\n\tDecrypted: ");
            //foreach (var b in decrypt) Write(b + " ");

            //ReadKey();


            


            SecureRandom random = new(128);
            RE5.ReKey binKey = new(true);
            binKey.Noisifier.settings.InitFromPreset(JabrAPI.JabrTypes.MasqueradePreset.HTTP_2_gRPC);
            string aboba = "aboba baobab";
            Byte[] lolinit = [0, 1, 2, 3, 3, 3, 2, 1, 0];

            Int32 EXTEND = 128, attemptCount = 0;
            double valueBias = 1.4, powerBias = 1.33;

            //List<Byte> eennenc = RE5.EncryptData.WithValidation(
            //    lolinit, binKey, true).result;

            //Stopwatch timer111 = new();
            //Write("\n\t(Base 256) Starting the export & compressed export test...\n");


            //timer111.Start();
            //Byte[] byEx = binKey.ExportAsBinary;
            //timer111.Stop();

            //string resultExportString = string.Join("_", byEx);
            //Write($"\n\tBytExport time: {timer111.ElapsedMilliseconds} ms, exportL: {resultExportString.Length}\n\t");
            //ForegroundColor = ConsoleColor.DarkRed;
            //Write(resultExportString);
            //ForegroundColor = ConsoleColor.Gray;


            //timer111.Restart();
            //string ex = binKey.ExportAsString();
            //timer111.Stop();

            //Write($"\n\n\t(COMPRESSED) StrExport time: {timer111.ElapsedMilliseconds} ms, exportL: {ex.Length}\n\t");
            //ForegroundColor = ConsoleColor.DarkGreen;
            //Write($"{ex}");
            //ForegroundColor = ConsoleColor.Gray;


            //List<Byte> reConverting = Numsys.FromDecimalBigInteger<Byte>(
            //    Numsys.ToDecimalFromCustomBigInteger(ex, JabrAPI.DEFAULT.KEY_EXPORT_CHARSET), 256);

            //resultExportString = string.Join("_", reConverting);
            //Write($"\n\n\t(DECOMPRESSED) ReConvertation exportL: {resultExportString.Length}\n\t");
            //ForegroundColor = ConsoleColor.DarkGray;
            //Write(resultExportString + "\n\n\n");
            //ForegroundColor = ConsoleColor.Gray;

            //RE5.ReKey binKeyab = new(false);
            //binKeyab.ImportFromString(binKey.ExportAsString());

            //resultExportString = string.Join("_", byEx);
            //Write($"\n\tOriginalEX: {resultExportString}\n");


            //resultExportString = string.Join("_", binKeyab.ExportAsBinary);
            //Write($"\n\tNew Import: {resultExportString}");


            //binKey.Noisifier.settings.DynamicOutputIntervals
            //    = Noise.SettingsAutoPresets.DynamicOutputIntervals(MasqueradePreset.HTTPS_DNS);
            //ReadKey();
            

            Int32 maxNonEntropy = 0;
            //binKey.Set.ExLength(9);
            for (var i = 0; i < 1_00; i++)
            {
                //Write("\n\n\tExAlphabet: ");
                //foreach (var b in binKey.PrAlphabet.ExportDirect) Write(b + " ");


                Write("\n\n\n\tAttempt: " + ++attemptCount);
                Byte[] bincrypted = RE5.EncryptData.Safe(lolinit, binKey, true).result;

                Write("\n\tInitial: ");
                for (var j = 0; j < lolinit.Length; j++)
                    Write(lolinit[j] + " ");
                Write("\n\tAdding noise to data..");

                Byte[] binoised     = Noise.AddToData.Safe(bincrypted, binKey, true).result;
                Byte[] bindenoised  = Noise.RemoveFromData.Safe(binoised, binKey, true).result;
                Byte[] bindecrypted = RE5.DecryptData.Safe(bindenoised, binKey, true).result;

                Write("\n\tNoised:  ");
                Int32 count = 0, nonEntropy = 0, thisMaxNonEntropy = 0;
                bool newWorst = false, noiseAtTheEnd = false;


                for (var j = 0; j < binoised.Length; j++)
                {
                    if (j % (Int32)binKey.Noisifier.settings.ChunkSize == 0)
                        BackgroundColor = ConsoleColor.Blue;

                    if (!noiseAtTheEnd && binoised[j] == bincrypted[count])
                    {
                        ForegroundColor = ConsoleColor.Green;
                        count++;

                        if (count >= bincrypted.Length)
                            noiseAtTheEnd = true;

                        nonEntropy++;
                        if (nonEntropy > maxNonEntropy)
                        {
                            maxNonEntropy = nonEntropy;
                            newWorst = true;
                        }
                        if (nonEntropy > thisMaxNonEntropy)
                            thisMaxNonEntropy = nonEntropy;
                    }
                    else
                    {
                        ForegroundColor = ConsoleColor.DarkGray;
                        nonEntropy = 0;
                    }

                    Write(binoised[j] + " ");
                    BackgroundColor = ConsoleColor.Black;
                }
                ForegroundColor = ConsoleColor.Gray;


                Write("\n\tDnoised: ");
                for (var j = 0; j < bindenoised.Length; j++)
                    Write(bindenoised[j] + " ");


                Write("\n\tMatches: ");
                for (var j = 0; j < Math.Min(bindenoised.Length, bincrypted.Length); j++)
                {
                    if (bindenoised[j] == bincrypted[j])
                        ForegroundColor = ConsoleColor.Green;
                    else ForegroundColor = ConsoleColor.DarkGray;

                    Write(bindenoised[j] + " ");
                }
                ForegroundColor = ConsoleColor.Red;

                var tempMinlengthHelper = Math.Min(bindenoised.Length, bincrypted.Length);
                Byte[] temp = bindenoised
                    [
                        tempMinlengthHelper
                        ..
                        (Math.Min(0, bindenoised.Length - tempMinlengthHelper)
                        + tempMinlengthHelper)
                    ];
                for (var j = 0; j < temp.Length; j++)
                    Write(temp[j]);

                tempMinlengthHelper = Math.Min(binoised.Length, bincrypted.Length);
                temp = bincrypted
                    [
                        tempMinlengthHelper..
                        (Math.Min(0, bincrypted.Length - tempMinlengthHelper)
                        + tempMinlengthHelper)
                    ];

                for (var j = 0; j < temp.Length; j++)
                    Write(temp[j] + " ");

                ForegroundColor = ConsoleColor.Gray;
                Write("\n\tDecrypted: ");
                for (var j = 0; j < bindecrypted.Length; j++)
                    Write(bindecrypted[j] + " ");


                Write($"\n\tNonEntropy: {thisMaxNonEntropy}(" +
                    $"{Math.Ceiling
                        (
                            Math.Pow
                            (
                                bincrypted.Length * valueBias /
                                (
                                    EXTEND - bincrypted.Length + 1
                                ),
                                powerBias
                            )
                        )}), MaxNon: {maxNonEntropy}" +
                    $"\n\tInitial: {bincrypted.Length}, extended: {binoised.Length}({EXTEND})" +
                    $"\n\tAvgRatio: {(double)EXTEND / bincrypted.Length}, " +
                    $"value: {(double)bincrypted.Length / (EXTEND - bincrypted.Length + 1)}" +
                    $"\n\tBiased ({valueBias}; {powerBias}) value: {bincrypted.Length * powerBias / (EXTEND - bincrypted.Length + 1)}" +
                    $"\n\n\tEnter new EXTEND length: ");


                binKey.ReGenerate();

                ReadKey(true);
                Clear();
            }




            RE5.ReKey initial = new(true);
            RE5.ReKey copy = new(false);
            Stopwatch timer = new();

            Byte[] exportBuffer;


            #region BENCHMARK: Import & Export
            List<Int64> ms1 = [], ms2 = [];
            const Int64 totalAttempts = 10, iterationsPerAttempt = 100_000;
            Write($"\n\n\n\t\t[i]  - Starting benchmark of {totalAttempts * iterationsPerAttempt / 1_000_000}m Key Export & Import");

            for (var attempt = 0; attempt < totalAttempts; attempt++)
            {
                if (attempt % 2 == 0)
                {
                    initial.ReGenerate();

                    Write("\n\t\t\tEXPORT     - ");
                    timer.Start();

                    for (var i = 0; i < iterationsPerAttempt; i++)
                        exportBuffer = initial.ExportAsBinary;

                    timer.Stop();
                    ms1.Add(timer.ElapsedMilliseconds);
                }
                else
                {
                    #region TRYVALIDATE
                    Write("\n\t\t\tVALID?     - ");

                    exportBuffer = initial.ExportAsBinary;
                    copy.ImportFromBinary(exportBuffer, true);
                    Byte[] import = copy.ExportAsBinary;

                    if (import.Length != exportBuffer.Length)
                    {
                        ForegroundColor = ConsoleColor.Green;
                        Write("\tFAILURE! See differences:");
                        ForegroundColor = ConsoleColor.Gray;

                        Write("\n\t\t\tInitial: ");
                        foreach (var infoByte in exportBuffer)
                            Write(infoByte + " ");

                        Write("\n\t\t\tImport:  ");
                        foreach (var infoByte in import)
                            Write(infoByte + " ");

                        ReadKey();
                    }
                    else
                    {
                        bool doesMatch = true;

                        for (var i = 0; i < exportBuffer.Length; i++)
                        {
                            if (import[i] != exportBuffer[i])
                            {
                                ForegroundColor = ConsoleColor.Green;
                                Write("\tFAILURE! See differences:");
                                ForegroundColor = ConsoleColor.Gray;

                                Write("\n\t\t\tInitial: ");
                                foreach (var infoByte in exportBuffer)
                                    Write(infoByte);

                                Write("\n\t\t\tImport:  ");
                                foreach (var infoByte in import)
                                    Write(infoByte);

                                i += exportBuffer.Length;
                                doesMatch = false;

                                ReadKey();
                            }
                        }
                        if (doesMatch)
                        {
                            ForegroundColor = ConsoleColor.Green;
                            Write("\tSUCCESS! Import matches export");
                            ForegroundColor = ConsoleColor.Gray;
                        }
                    }
                    #endregion



                    Write("\n\t\t\tIMPORT     - ");
                    timer.Start();

                    for (var i = 0; i < iterationsPerAttempt; i++)
                        copy.ImportFromBinary(exportBuffer, true);

                    timer.Stop();
                    ms2.Add(timer.ElapsedMilliseconds);
                }

                string elapsed = ((double)timer.ElapsedMilliseconds / 1000).ToString().Replace(",", ".");
                Write($"\tAttempt {(attempt >> 1) + 1})\t Exp & Imp     {iterationsPerAttempt / 1_000_000}m: {elapsed}");
                if (attempt % 2 == 1) Write('\n');
                
                timer.Reset();
            }

            double min1 = (double)ms1.Min() / 1000, max1 = (double)ms1.Max() / 1000;
            double min2 = (double)ms2.Min() / 1000, max2 = (double)ms2.Max() / 1000;
            double sum1 = (double)ms1.Sum() / 1000, sum2 = (double)ms2.Sum() / 1000;
            double avg1 = ms1.Average() / 1000, avg2 = ms2.Average() / 1000, avgGlobal = (avg1 + avg2) / 2;

            bool isFirst1 = min1 < min2, isFirst2 = max1 > max2;

            string i1 = min1.ToString().Replace(",", "."), a1 = max1.ToString().Replace(",", ".");
            string i2 = min2.ToString().Replace(",", "."), a2 = max2.ToString().Replace(",", ".");
            string v1 = avg1.ToString().Replace(",", "."), v2 = avg2.ToString().Replace(",", "."), v3 = avgGlobal.ToString().Replace(",", ".");
            string s1 = sum1.ToString().Replace(",", "."), s2 = sum2.ToString().Replace(",", "."), s3 = (sum1 + sum2).ToString().Replace(",", ".");

            Write("\n\n\t\t\tBenchmark finished");
            Write($"\n\t\tEXPORT   - {iterationsPerAttempt / 1_000_000}m operations   interval: {i1}-{a1}, average: {v1}");
            Write($"\n\t\tIMPORT   - {iterationsPerAttempt / 1_000_000}m operations   interval: {i2}-{a2}, average: {v2}");
            Write($"\n\t\tGLOBAL   - {iterationsPerAttempt / 1_000_000}m operations   interval: ");

            if (isFirst1) Write($"{i1}-");
            else Write($"{i2}-");
            if (isFirst2) Write($"{a1}, average: {v3}");
            else Write($"{a2}, average: {v3}");

            Write("\n\n\n\t\t\tTotal time elapsed for");
            Write($"\n\t\tEXPORT    - {totalAttempts * iterationsPerAttempt / 1_000_000}m operations: {s1}\t[{(Int32)(sum1 / (sum1 + sum2) * 100)} %]");
            Write($"\n\t\tIMPORT    - {totalAttempts * iterationsPerAttempt / 1_000_000}m operations: {s2}\t[{(Int32)(sum2 / (sum1 + sum2) * 100)} %]");
            Write($"\n\t\tGLOBAL    - {totalAttempts * iterationsPerAttempt / 1_000_000}m operations: {s3}");

            ReadKey();
            #endregion
        }
    }
}