using CodeGenerator.Assembly.Abstractions;
using CodeGenerator.Assembly.Template.NetTiers.Model.DatabaseInfo.DatabaseModel;
using CodeGenerator.Infrastructure;

namespace CodeGenerator.Assembly.Template.NetTiers.NetStandard.Data.SqlClient
{
    internal class SqlNetTiersProviderTemp : CodeGeneratorBase<SqlClientFactory, DatabaseInfoModel>
    {
        public override async Task<IEnumerable<ICodeFile>> Generate(ITemplateRenderer renderer, DatabaseInfoModel contextModel)
        {
            return new[]
            {
                await TemplateCodeFile.RenderAsync(renderer, "SqlClient/SqlNetTiersProviderTemp.cshtml", "SqlNetTiersProvider.cs", "SqlNetTiersProvider", contextModel)
            };
        }
    }
}
