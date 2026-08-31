using CodeGenerator.Assembly.Abstractions;
using CodeGenerator.Assembly.NetFx48;
using CodeGenerator.Assembly.NetStandard;
using CodeGenerator.Assembly.Template.NetTiers;
using CodeGenerator.Assembly.Template.NetTiers.Configuration;
using CodeGenerator.Assembly.Template.NetTiers.NetStandard;
using CodeGenerator.FileSystem.Abstractions;
using CodeGenerator.FileSystem.Physical;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Diagnostics;

internal class Program
{
    private static IHost host;
    private static IMediator Mediator;
    private static void RegistryService(string[] args)
    {
        host = Host.CreateDefaultBuilder(args)
    .ConfigureServices((context, services) =>
    {
        services.AddMediatR(cfg =>
   cfg.RegisterServicesFromAssemblies(
       typeof(IAssembly).Assembly,
       typeof(IDirectory).Assembly,
       typeof(AssemblyNetFx48).Assembly,
       typeof(AssemblyNetStandard).Assembly,
       typeof(Program).Assembly
   ));
    })
    .Build();
        Mediator = host.Services.GetRequiredService<IMediator>();
    }
    private static async Task Main(string[] args)
    {

        RegistryService(args);
        if (args.Contains("--sample", StringComparer.OrdinalIgnoreCase))
            await NetStandardSample.GenerateAsync(Mediator);
        else
            await testGenerateProjectAsync();
        //GetDatabaseModel();
        await host.StopAsync();
        host.Dispose();
    }

    private static async Task testGenerateProjectAsync()
    {
        string rootPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
        var directory = await PhysicalDirectory.CreateRootAsync(Mediator, rootPath, "TestAssembly");
        var entitiesDirectory = await directory.AddDirectoryAsync("Behsaz");
        Stopwatch stopwatch = Stopwatch.StartNew();
        // await GenerateNetTiersFactory.Generated(Mediator, entitiesDirectory, null);
        await GenerateNetTiersNetStandardFactory.Generated(Mediator, entitiesDirectory, (IUserConfiguration)null!);
        stopwatch.Stop();
        Console.WriteLine(stopwatch.Elapsed);
    }
}
