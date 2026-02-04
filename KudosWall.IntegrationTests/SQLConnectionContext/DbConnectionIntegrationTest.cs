using Kudos_Wall.Data;
using Kudos_Wall.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace KudosWall.IntegrationTests;

public abstract class DbConnectionIntegrationTest
{
    protected AppKudosDbContext DbContext = null!;
    protected KudosRepository KudosRepoTest = null!;

    [SetUp]
    public void SetupDbConnection()
    {
        var configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();

        var dbConnnection = new DbContextOptionsBuilder<AppKudosDbContext>().UseSqlServer(configuration.GetConnectionString("KudosDb")).Options;

        DbContext = new AppKudosDbContext(dbConnnection);
        KudosRepoTest = new KudosRepository(DbContext);
    }

    [TearDown]
    public void DbConnectionClose()
    {
        DbContext.Dispose();
    }
}
