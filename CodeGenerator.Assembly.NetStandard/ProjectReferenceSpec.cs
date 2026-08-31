namespace CodeGenerator.Assembly.NetStandard
{
    public sealed class ProjectReferenceSpec
    {
        public ProjectReferenceSpec(string relativeInclude)
        {
            RelativeInclude = relativeInclude;
        }

        public string RelativeInclude { get; }
    }
}
