using CodeGenerator.Assembly.Abstractions;
using CodeGenerator.Assembly.Events;
using CodeGenerator.FileSystem.Abstractions;
using MediatR;
using System.Xml.Linq;

namespace CodeGenerator.Assembly.NetStandard
{
    public class AssemblyNetStandard : IAssembly
    {
        public IMediator Mediator { get; private set; }
        public IDirectory Directory { get; private set; }
        public string AssemblyName { get; private set; }
        private XDocument _CsprojContent { get; set; }
        public XDocument CsprojContent
        {
            get
            {
                if (_CsprojContent == null)
                    _CsprojContent = XDocument.Load(CsprojFile.FullPath);
                return _CsprojContent;
            }
        }
        public IFile CsprojFile { get; private set; }

        private AssemblyNetStandard(IMediator mediator, IDirectory directory, string assemblyName)
        {
            Directory = directory;
            Mediator = mediator;
            AssemblyName = assemblyName;
        }

        public static async Task<AssemblyNetStandard> CreateAsync(
            IMediator mediator,
            IDirectory directory,
            string assemblyName,
            IEnumerable<PackageReferenceSpec>? packageReferences = null,
            IEnumerable<ProjectReferenceSpec>? projectReferences = null)
        {
            var assemblyDirectory = await directory.AddDirectoryAsync(assemblyName);
            AssemblyNetStandard assemblyProject = new(mediator, assemblyDirectory, assemblyName);
            await assemblyProject.CreateCSprojFile(packageReferences, projectReferences);
            await mediator.Publish(new AssemblyAddedNotification(assemblyProject));
            return assemblyProject;
        }

        private async Task CreateCSprojFile(
            IEnumerable<PackageReferenceSpec>? packageReferences,
            IEnumerable<ProjectReferenceSpec>? projectReferences)
        {
            var project = new XElement("Project", new XAttribute("Sdk", "Microsoft.NET.Sdk"),
                new XElement("PropertyGroup",
                    new XElement("TargetFramework", "netstandard2.0"),
                    new XElement("LangVersion", "latest"),
                    new XElement("AssemblyName", AssemblyName)
                )
            );

            var packages = packageReferences?.ToList() ?? new List<PackageReferenceSpec>();
            if (packages.Count > 0)
            {
                var itemGroup = new XElement("ItemGroup");
                foreach (var package in packages)
                {
                    itemGroup.Add(new XElement("PackageReference",
                        new XAttribute("Include", package.Name),
                        new XAttribute("Version", package.Version)));
                }
                project.Add(itemGroup);
            }

            var projects = projectReferences?.ToList() ?? new List<ProjectReferenceSpec>();
            if (projects.Count > 0)
            {
                var itemGroup = new XElement("ItemGroup");
                foreach (var projectRef in projects)
                {
                    itemGroup.Add(new XElement("ProjectReference",
                        new XAttribute("Include", projectRef.RelativeInclude)));
                }
                project.Add(itemGroup);
            }

            var projectXml = new XDocument(project);
            string csprojFileName = $"{AssemblyName}.csproj";

            using (MemoryStream stream = new MemoryStream())
            {
                projectXml.Save(stream);
                CsprojFile = await Directory.AddFileAsync(csprojFileName, stream);
            }
        }
    }
}
