// SPDX-License-Identifier: GPL-3.0-or-later
using System;
using System.IO;
using System.Windows;

namespace Kelvaroq {
internal static class ComponentTerms {
    internal static bool Accepted() {
        const string title = "FIX1BABY";
        const string revision = "test.46-v1";
        string marker = Path.Combine(Product.Local, title, "component-terms.txt");
        string folder = Path.Combine(Product.Base, "licenses");
        try {
            if (File.Exists(marker) && File.ReadAllText(marker) == revision) return true;
            foreach (string file in new[] { "NVIDIA-DLSS.txt", "NVIDIA-Reflex.txt", "D3D12-Agility-SDK-Microsoft.txt", "Intel-XeSS-SDK.txt" }) {
                if (File.Exists(Path.Combine(folder, file))) continue;
                MessageBox.Show("A license file is missing. Extract the whole ZIP and try again.", title, MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            string text = "This app includes NVIDIA DLSS and Reflex, Microsoft DirectX 12 and Intel XeSS.\n\n"
                + "You can read their terms in the licenses folder next to FIX1BABY.exe.\n\n"
                + "Do you accept those terms? Choose Yes to continue or No to quit.";
            if (MessageBox.Show(text, title, MessageBoxButton.YesNo, MessageBoxImage.Question,
                                MessageBoxResult.No) != MessageBoxResult.Yes) return false;
            Directory.CreateDirectory(Path.GetDirectoryName(marker));
            File.WriteAllText(marker, revision);
            return true;
        } catch (Exception e) {
            if (!(e is IOException || e is UnauthorizedAccessException || e is System.Security.SecurityException)) throw;
            MessageBox.Show("Windows couldn't save your choice. Check that you can write to your local app folder.", title, MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }
    }
}
}
