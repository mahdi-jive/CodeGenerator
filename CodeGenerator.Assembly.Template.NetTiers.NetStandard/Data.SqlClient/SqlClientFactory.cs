using CodeGenerator.Abstractions;
using CodeGenerator.Assembly.Abstractions;
using CodeGenerator.Assembly.NetStandard;
using CodeGenerator.Assembly.NetStandard.Extensions;
using CodeGenerator.Assembly.Template.NetTiers;
using CodeGenerator.FileSystem.Abstractions;
using MediatR;

namespace CodeGenerator.Assembly.Template.NetTiers.NetStandard.Data.SqlClient
{
    internal class SqlClientFactory : AssemblyGeneratorBase
    {
        private static readonly string LayerNamePosfix = "Data.SqlClient";

        public override async Task<IAssembly> CreateAssemblyAsync(IMediator mediator, IDirectory directory)
        {
            var entitiesName = $"{directory.Name}.Entities";
            var dataName = $"{directory.Name}.Data";
            IAssembly assembly = await AssemblyNetStandard.CreateAsync(
                mediator,
                directory,
                $"{directory.Name}.{LayerNamePosfix}",
                packageReferences: new[]
                {
                    new PackageReferenceSpec("Microsoft.Data.SqlClient", "5.2.2")
                },
                projectReferences: new[]
                {
                    new ProjectReferenceSpec($@"..\{entitiesName}\{entitiesName}.csproj"),
                    new ProjectReferenceSpec($@"..\{dataName}\{dataName}.csproj")
                });
            return assembly;
        }

        public override async Task<IContextModel> CreateContextModelAsync()
        {
            return await Task.FromResult(DataLayerGeneratorFactory.Generate(null));
        }

        public override Task SaveFileAsync(IEnumerable<ICodeFile> codeFiles)
        {
            return SaveFileAsync(codeFiles, Directory);
        }

        public override async Task SaveFileAsync(IEnumerable<ICodeFile> codeFiles, IDirectory directory)
        {
            foreach (var item in codeFiles)
            {
                await directory.AddSourceFileAsync(Assembly, item);
            }
        }
    }
}
