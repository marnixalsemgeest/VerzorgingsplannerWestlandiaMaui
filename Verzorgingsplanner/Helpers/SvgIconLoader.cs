using System;
using System.IO;
using System.Reflection;

namespace verzorgingsgravenzande.Helpers
{
    public class SvgIconLoader
    {
        public static Stream GetStream(Type typeInAssembly, string filePath)
        {
            return GetStream(typeInAssembly.Assembly, filePath);
        }

        public static Stream GetStream(string filePath)
        {
            return GetStream(typeof(SvgIconLoader).Assembly, filePath);
        }

        public static Stream GetStream(Assembly assembly, string filePath)
        {
           

            return assembly.GetManifestResourceStream(filePath);
        }

        
    }
}
