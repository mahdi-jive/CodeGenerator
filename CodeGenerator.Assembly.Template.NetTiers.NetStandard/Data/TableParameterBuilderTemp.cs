using CodeGenerator.Assembly.Abstractions;
using CodeGenerator.Assembly.Template.NetTiers.Model.DatabaseInfo.DatabaseModel;
using CodeGenerator.Assembly.Template.NetTiers.NetStandard.Models;
using CodeGenerator.Infrastructure;

namespace CodeGenerator.Assembly.Template.NetTiers.NetStandard.Data
{
    public class TableParameterBuilderTemp : CodeGeneratorBase<DataFactory, DatabaseInfoModel>
    {
        public override async Task<IEnumerable<ICodeFile>> Generate(ITemplateRenderer renderer, DatabaseInfoModel contextModel)
        {
            var codeFiles = new List<ICodeFile>();
            foreach (var table in await contextModel.Tables)
            {
                var model = await TableGenerationModel.CreateAsync(contextModel.RootNameSpace, table);
                codeFiles.Add(await TemplateCodeFile.RenderAsync(renderer, "Data/TableParameterBuilderTemp.cshtml", $"{table.NamePascal}ParameterBuilder.cs", $"{table.NamePascal}ParameterBuilder", model));
                codeFiles.Add(await TemplateCodeFile.RenderAsync(renderer, "Data/TableFiltersTemp.cshtml", $"{table.NamePascal}Filters.cs", $"{table.NamePascal}Filters", model));
                codeFiles.Add(await TemplateCodeFile.RenderAsync(renderer, "Data/TableQueryTemp.cshtml", $"{table.NamePascal}Query.cs", $"{table.NamePascal}Query", model));
            }
            return codeFiles;
        }
    }
}
