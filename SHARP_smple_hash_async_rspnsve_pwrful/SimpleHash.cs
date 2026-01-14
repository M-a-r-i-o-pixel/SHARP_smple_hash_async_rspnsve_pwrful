using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Security.Cryptography;
namespace SHARP_smple_hash_async_rspnsve_pwrful
{



    internal class SimpleHash
    {
        internal int hashIdx = 0;
        internal async Task HashFileAsync(string inputPath, string outputPath)
        {
            if (string.IsNullOrEmpty(inputPath) || string.IsNullOrWhiteSpace(inputPath)) throw new Exception("Input path is null or empty.");
            if (string.IsNullOrEmpty(outputPath) || string.IsNullOrWhiteSpace(outputPath)) throw new Exception("Output path is null or empty.");
            if (!File.Exists(inputPath)) throw new Exception("Input file does not exist.");
            if (!File.Exists(outputPath)) throw new Exception("Output file does not exist.");
            HashAlgorithm alg = MD5.Create();
            switch (hashIdx)
            {

                case 1:
                    alg = SHA256.Create();
                    break;
                case 2:
                    alg = SHA384.Create();
                    break;
                case 3:
                    alg = SHA512.Create();
                    break;

                case 4:
                    alg = SHA3_256.Create();
                    break;

                case 5:
                    alg = SHA3_384.Create();
                    break;
                case 6:
                    alg = SHA3_512.Create();
                    break;
                case 7:
                    alg = SHA1.Create();
                    break;
                default:
                    alg = MD5.Create();
                    break;

            }
            Stream inputStream = File.OpenRead(inputPath);
            byte[] hashBytes = await alg.ComputeHashAsync(inputStream);
            StringBuilder hexHash = new StringBuilder();
            foreach (byte b in hashBytes)
            {
                string hexByte = b.ToString("x2");
                hexHash.Append(hexByte);
            }
            await File.WriteAllTextAsync(outputPath, hexHash.ToString());
            return;
        }
    };
}
