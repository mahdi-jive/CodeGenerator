using CodeGenerator.Assembly.Abstractions;
using CodeGenerator.Assembly.Template.NetTiers.Model.DatabaseInfo.DatabaseModel;
using CodeGenerator.Infrastructure;

namespace CodeGenerator.Assembly.Template.NetTiers.NetStandard.Data
{
    public class ParameterizedSqlFilterBuilderTemp : CodeGeneratorBase<DataFactory, DatabaseInfoModel>
    {
        public override async Task<IEnumerable<ICodeFile>> Generate(ITemplateRenderer renderer, DatabaseInfoModel contextModel)
        {
            return new[]
            {
                await TemplateCodeFile.RenderAsync(renderer, "Data/ParameterizedSqlFilterBuilderTemp.cshtml", "ParameterizedSqlFilterBuilder.cs", "ParameterizedSqlFilterBuilder", contextModel)
            };
        }
    }
}
