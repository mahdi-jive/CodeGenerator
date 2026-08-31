using CodeGenerator.Assembly.Abstractions;
using CodeGenerator.Assembly.Template.NetTiers.Model.DatabaseInfo.DatabaseModel;
using CodeGenerator.Infrastructure;

namespace CodeGenerator.Assembly.Template.NetTiers.NetStandard
{
    internal static class TemplateCodeFile
    {
        public static async Task<ICodeFile> RenderAsync<TModel>(ITemplateRenderer renderer, string templateName, string fileName, string className, TModel model)
        {
            var compilationUnit = await renderer.RenderAsync(templateName, model);
            return new CodeFile(fileName, className, compilationUnit);
        }
    }
}
