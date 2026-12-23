// SPDX-License-Identifier: GPL-3.0-or-later
using System;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace Kelvaroq {
// Only called after a user requests the optional benchmark. No game or profile
// data is sent. Each upstream file must match the immutable test.46 tree.
internal static class BenchmarkDownload {
    const string Source = "https://raw.githubusercontent.com/fablinoo/kelvaroq/233b89f471d19053ba3a5dbb10b76ae06cf6e372/bin/native/benchmark/virage/";

    internal static void Get(string directory) {
        string destination = Path.GetFullPath(directory);
        if (Directory.Exists(destination)) throw new IOException("Existing benchmark folder");
        string parent = Path.GetDirectoryName(destination);
        Directory.CreateDirectory(parent);
        string staging = Path.Combine(parent, "download-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(staging);
        try {
            Parallel.ForEach(BenchmarkFiles.All, new ParallelOptions { MaxDegreeOfParallelism = 4 }, entry => {
                var request = (HttpWebRequest)WebRequest.Create(Source + entry.Item1);
                request.UserAgent = "FIX1BABY/1";
                request.AllowAutoRedirect = false;
                request.Timeout = 20000;
                request.ReadWriteTimeout = 20000;
                using (var response = (HttpWebResponse)request.GetResponse()) {
                    if (response.StatusCode != HttpStatusCode.OK) throw new InvalidDataException("Unexpected response");
                    using (var stream = response.GetResponseStream()) {
                        byte[] data = Verified(stream,entry.Item2,entry.Item3);
                        string path = Path.Combine(staging,entry.Item1.Replace('/','\\'));
                        Directory.CreateDirectory(Path.GetDirectoryName(path));
                        File.WriteAllBytes(path,data);
                    }
                }
            });
            Directory.Move(staging,destination);
        } finally {
            if (Directory.Exists(staging)) Directory.Delete(staging,true);
        }
    }

    internal static byte[] Verified(Stream stream, int size, string expected) {
        byte[] data = new byte[size];
        for (int pos = 0; pos < size;) {
            int n = stream.Read(data,pos,size-pos);
            if (n <= 0) throw new EndOfStreamException();
            pos += n;
        }
        if (stream.ReadByte() != -1) throw new InvalidDataException("Size mismatch");
        using (var sha = SHA256.Create()) {
            if (!String.Equals(BitConverter.ToString(sha.ComputeHash(data)).Replace("-",""),
                 expected,StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("Checksum mismatch");
        }
        return data;
    }
}
}
