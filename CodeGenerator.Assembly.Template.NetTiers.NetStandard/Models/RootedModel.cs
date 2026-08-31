namespace CodeGenerator.Assembly.Template.NetTiers.NetStandard.Models
{
    public sealed class RootedModel<T>
    {
        public RootedModel(string rootNameSpace, T item)
        {
            RootNameSpace = rootNameSpace;
            Item = item;
        }

        public string RootNameSpace { get; }
        public T Item { get; }
    }
}
