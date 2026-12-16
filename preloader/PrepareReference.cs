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
                    // 只在编译引用中补齐 DSPCore.Preloader 在游戏启动时提供的字段。
                    for (int i = 2; i <= 4; i++)
                        assembly.AddTypeField("PlanetData", "birthResourcePoint0", "birthResourcePoint" + i);
                    assembly.Write(args[1]);
                }
            }
        }
    }
}
