using CodeGenerator.Assembly.Abstractions;
using CodeGenerator.Assembly.Template.NetTiers.Model.DatabaseInfo.DatabaseModel;
using CodeGenerator.Assembly.Template.NetTiers.NetStandard.Models;
using CodeGenerator.Infrastructure;

namespace CodeGenerator.Assembly.Template.NetTiers.NetStandard.Entities
{
    public class TableEntityGeneratedTemp : CodeGeneratorBase<EntitiesFactory, DatabaseInfoModel>
    {
        public override async Task<IEnumerable<ICodeFile>> Generate(ITemplateRenderer renderer, DatabaseInfoModel contextModel)
        {
            var codeFiles = new List<ICodeFile>();
            foreach (var table in await contextModel.Tables)
            {
                var model = await TableGenerationModel.CreateAsync(contextModel.RootNameSpace, table);
                codeFiles.Add(await TemplateCodeFile.RenderAsync(renderer, "Entities/TableEntityGeneratedTemp.cshtml", $"{table.NamePascal}Base.generated.cs", $"{table.NamePascal}Base", model));
            }
            return codeFiles;
        }
    }
}
