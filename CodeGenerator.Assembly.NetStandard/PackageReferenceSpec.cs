namespace CodeGenerator.Assembly.NetStandard
{
    public sealed class PackageReferenceSpec
    {
        public PackageReferenceSpec(string name, string version)
        {
            Name = name;
            Version = version;
        }

        public string Name { get; }
        public string Version { get; }
    }
}
