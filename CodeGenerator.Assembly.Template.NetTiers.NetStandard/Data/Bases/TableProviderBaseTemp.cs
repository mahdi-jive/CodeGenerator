using CodeGenerator.Assembly.Abstractions;
using CodeGenerator.Assembly.Template.NetTiers.Model.DatabaseInfo.DatabaseModel;
using CodeGenerator.Assembly.Template.NetTiers.NetStandard.Models;
using CodeGenerator.Infrastructure;

namespace CodeGenerator.Assembly.Template.NetTiers.NetStandard.Data.Bases
{
    public class TableProviderBaseTemp : CodeGeneratorBase<BasesDirectory, DatabaseInfoModel>
    {
        public override async Task<IEnumerable<ICodeFile>> Generate(ITemplateRenderer renderer, DatabaseInfoModel contextModel)
        {
            var codeFiles = new List<ICodeFile>();
            foreach (var table in await contextModel.Tables)
            {
                var model = await TableGenerationModel.CreateAsync(contextModel.RootNameSpace, table);
                codeFiles.Add(await TemplateCodeFile.RenderAsync(renderer, "Data/Bases/TableProviderBaseStubTemp.cshtml", $"{table.NamePascal}ProviderBase.cs", $"{table.NamePascal}ProviderBase", model));
                codeFiles.Add(await TemplateCodeFile.RenderAsync(renderer, "Data/Bases/TableProviderBaseTemp.cshtml", $"{table.NamePascal}ProviderBase.generated.cs", $"{table.NamePascal}ProviderBase", model));
            }
            return codeFiles;
        }
    }
}
