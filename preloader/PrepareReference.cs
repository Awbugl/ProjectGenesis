using System.IO;
using Mono.Cecil;

namespace ProjectGenesis
{
    internal static class PrepareReference
    {
        private static void Main(string[] args)
        {
            using (var resolver = new DefaultAssemblyResolver())
            {
                resolver.AddSearchDirectory(Path.GetDirectoryName(args[0]));
                using (var assembly = AssemblyDefinition.ReadAssembly(args[0], new ReaderParameters { AssemblyResolver = resolver }))
                {
                    Preloader.Patch(assembly);
                    assembly.Write(args[1]);
                }
            }
        }
    }
}
