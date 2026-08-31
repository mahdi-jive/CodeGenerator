using CodeGenerator.Assembly.Template.NetTiers.Model.DatabaseInfo;
using CodeGenerator.Assembly.Template.NetTiers.Model.DatabaseInfo.DatabaseModel;
using CodeGenerator.Assembly.Template.NetTiers.Model.DatabaseInfo.StoredProcedure;
using CodeGenerator.Assembly.Template.NetTiers.Model.DatabaseInfo.StoredProcedure.Output;
using CodeGenerator.Assembly.Template.NetTiers.Model.DatabaseInfo.StoredProcedure.Parameter;
using CodeGenerator.Assembly.Template.NetTiers.Model.DatabaseInfo.Table;
using CodeGenerator.Assembly.Template.NetTiers.Model.DatabaseInfo.Table.Column;
using CodeGenerator.Assembly.Template.NetTiers.Model.DatabaseInfo.Table.Index;
using CodeGenerator.Assembly.Template.NetTiers.Model.DatabaseInfo.TableEnum;
using CodeGenerator.Assembly.Template.NetTiers.Model.DatabaseInfo.View;
using CodeGenerator.Assembly.Template.NetTiers.NetStandard;
using CodeGenerator.FileSystem.Physical;
using MediatR;

internal static class NetStandardSample
{
    public static async Task GenerateAsync(IMediator mediator)
    {
        string rootPath = Path.Combine(Path.GetTempPath(), "CodeGeneratorNetStandardSample");
        if (Directory.Exists(rootPath))
            Directory.Delete(rootPath, true);

        var directory = await PhysicalDirectory.CreateRootAsync(mediator, rootPath, "TestAssembly");
        var entitiesDirectory = await directory.AddDirectoryAsync("Behsaz");
        await GenerateNetTiersNetStandardFactory.Generated(mediator, entitiesDirectory, CreateFakeDatabase());
        Console.WriteLine("Generated sample at " + Path.Combine(rootPath, "TestAssembly", "Behsaz"));
    }

    public static DatabaseInfoModel CreateFakeDatabase()
    {
        var tables = new Lazy<Task<IEnumerable<ITable>>>(() => Task.FromResult<IEnumerable<ITable>>(new[] { CreateTinfRequest() }));
        var views = new Lazy<Task<IEnumerable<IView>>>(() => Task.FromResult<IEnumerable<IView>>(Array.Empty<IView>()));
        var enums = new Lazy<Task<IEnumerable<ITableEnum>>>(() => Task.FromResult<IEnumerable<ITableEnum>>(Array.Empty<ITableEnum>()));
        return new DatabaseInfoModel("sp_", "Rapco", "www.Rapco-rpk.com", "Behsaz", tables, views, enums);
    }

    private static ITable CreateTinfRequest()
    {
        var id = new ColumnTable("Id", 1, "PK", "TinfRequest", 100, "int", 4, 10, 0, null, false, true, false, false, false, null, true, null);
        var nationalCode = new ColumnTable("NationalCode", 2, "National code", "TinfRequest", 100, "nvarchar", 20, 0, 0, null, true, false, false, false, false, null, false, null);
        var name = new ColumnTable("Name", 3, "Name", "TinfRequest", 100, "nvarchar", 100, 0, 0, null, true, false, false, false, false, null, false, null);
        var statusId = new ColumnTable("StatusId", 4, "Status", "TinfRequest", 100, "int", 4, 10, 0, null, true, false, false, false, false, null, false, null);
        var columns = new IColumnTable[] { id, nationalCode, name, statusId };

        var pkIndex = new IndexTable("PK_TinfRequest", 10, null, true, new[] { 1 });
        var nationalIndex = new IndexTable("IX_TinfRequest_NationalCode", 11, null, false, new[] { 2 });

        var statusFk = new RelationTable("FK_TinfRequest_Status", 20, null, "TinfRequest", 100, "StatusId", 4);

        var getActive = new StoredProcedure(
            "sp_TinfRequest_GetActive",
            30,
            null,
            "CREATE PROCEDURE sp_TinfRequest_GetActive AS SELECT * FROM TinfRequest",
            new Lazy<Task<IEnumerable<IParameterProcedure>>>(() => Task.FromResult<IEnumerable<IParameterProcedure>>(Array.Empty<IParameterProcedure>())),
            new Lazy<Task<IDictionary<int, IEnumerable<IOutputColumnProcedure>>>>(() => Task.FromResult<IDictionary<int, IEnumerable<IOutputColumnProcedure>>>(
                new Dictionary<int, IEnumerable<IOutputColumnProcedure>>
                {
                    [0] = new[]
                    {
                        new OutputColumnProcedure("Id", "int", false, 4),
                        new OutputColumnProcedure("NationalCode", "nvarchar", true, 20),
                        new OutputColumnProcedure("Name", "nvarchar", true, 100),
                        new OutputColumnProcedure("StatusId", "int", true, 4)
                    }
                })));

        var login = new StoredProcedure(
            "sp_TinfRequest_Api_LoginBehsaz",
            31,
            null,
            "CREATE PROCEDURE sp_TinfRequest_Api_LoginBehsaz @UserName nvarchar(50), @Password nvarchar(50) AS SELECT 1 ExtraColumn",
            new Lazy<Task<IEnumerable<IParameterProcedure>>>(() => Task.FromResult<IEnumerable<IParameterProcedure>>(new IParameterProcedure[]
            {
                new ParameterProcedure("UserName", 40, null, new DataTypeSql("nvarchar"), false, 50, false, 1, "CREATE PROCEDURE sp_TinfRequest_Api_LoginBehsaz @UserName nvarchar(50), @Password nvarchar(50)"),
                new ParameterProcedure("Password", 41, null, new DataTypeSql("nvarchar"), false, 50, false, 2, "CREATE PROCEDURE sp_TinfRequest_Api_LoginBehsaz @UserName nvarchar(50), @Password nvarchar(50)")
            })),
            new Lazy<Task<IDictionary<int, IEnumerable<IOutputColumnProcedure>>>>(() => Task.FromResult<IDictionary<int, IEnumerable<IOutputColumnProcedure>>>(
                new Dictionary<int, IEnumerable<IOutputColumnProcedure>>
                {
                    [0] = new[]
                    {
                        new OutputColumnProcedure("ExtraColumn", "int", false, 4)
                    }
                })));

        return new Table(
            "TinfRequest",
            100,
            "Sample request table",
            new Lazy<Task<IEnumerable<IColumnTable>>>(() => Task.FromResult<IEnumerable<IColumnTable>>(columns)),
            new Lazy<Task<IEnumerable<IStoredProcedure>>>(() => Task.FromResult<IEnumerable<IStoredProcedure>>(new IStoredProcedure[] { getActive, login })),
            new Lazy<Task<IEnumerable<IRelationTable>>>(() => Task.FromResult<IEnumerable<IRelationTable>>(new IRelationTable[] { statusFk })),
            new Lazy<Task<IEnumerable<IRelationTable>>>(() => Task.FromResult<IEnumerable<IRelationTable>>(Array.Empty<IRelationTable>())),
            new Lazy<Task<IEnumerable<IIndexTable>>>(() => Task.FromResult<IEnumerable<IIndexTable>>(new IIndexTable[] { pkIndex, nationalIndex })));
    }
}
