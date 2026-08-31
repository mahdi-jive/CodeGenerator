using CodeGenerator.Assembly.Abstractions;
using CodeGenerator.Assembly.Template.NetTiers.Model.DatabaseInfo.DatabaseModel;
using CodeGenerator.Infrastructure;

namespace CodeGenerator.Assembly.Template.NetTiers.NetStandard.Data.Bases
{
    public class NetTiersProviderCollectionTemp : CodeGeneratorBase<BasesDirectory, DatabaseInfoModel>
    {
        public override async Task<IEnumerable<ICodeFile>> Generate(ITemplateRenderer renderer, DatabaseInfoModel contextModel)
        {
            return new[]
            {
                await TemplateCodeFile.RenderAsync(renderer, "Data/Bases/NetTiersProviderCollectionTemp.cshtml", "NetTiersProviderCollection.cs", "NetTiersProviderCollection", contextModel)
            };
        }
    }
}
