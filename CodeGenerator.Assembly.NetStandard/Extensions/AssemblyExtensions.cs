using CodeGenerator.Assembly.Abstractions;
using CodeGenerator.FileSystem.Abstractions;

namespace CodeGenerator.Assembly.NetStandard.Extensions
{
    public static class AssemblyExtensions
    {
        public static async Task AddSourceFileAsync(this IDirectory directory, IAssembly assembly, ICodeFile codeFile)
        {
            var code = codeFile.CompilationUnit.ToFullString();
            string fileName = codeFile.FileName;
            await directory.AddFileAsync(fileName, code);
        }
    }
}
