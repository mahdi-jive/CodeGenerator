using CodeGenerator.Assembly.Template.NetTiers;
using CodeGenerator.Assembly.Template.NetTiers.Configuration;
using CodeGenerator.Assembly.Template.NetTiers.Model.DatabaseInfo.DatabaseModel;
using CodeGenerator.FileSystem.Abstractions;
using MediatR;

namespace CodeGenerator.Assembly.Template.NetTiers.NetStandard
{
    public static class GenerateNetTiersNetStandardFactory
    {
        public static Task Generated(IMediator mediator, IDirectory directory, IUserConfiguration userConfiguration)
        {
            var contextModel = DataLayerGeneratorFactory.Generate(userConfiguration);
            return Generated(mediator, directory, contextModel);
        }

        public static async Task Generated(IMediator mediator, IDirectory directory, DatabaseInfoModel contextModel)
        {
            var currentAssembly = typeof(GenerateNetTiersNetStandardFactory).Assembly;
            var templatesRoot = Path.Combine(Path.GetDirectoryName(currentAssembly.Location)!, "Templates");
            var codeGeneration = new CodeGenerationManager(currentAssembly, mediator, directory, contextModel, templatesRoot);
            await codeGeneration.GenerateAllAsync();
        }
    }
}
