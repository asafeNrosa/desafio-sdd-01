namespace PasswordGenerator.Tests.UnitTests;

public class ProjectStructureTests
{
    [Fact]
    public void ApiAndTestsProjectsAreUnderSrc()
    {
        var repositoryRoot = FindRepositoryRoot();

        Assert.True(File.Exists(Path.Combine(repositoryRoot, "src", "PasswordGenerator.Api", "PasswordGenerator.Api.csproj")));
        Assert.True(File.Exists(Path.Combine(repositoryRoot, "src", "PasswordGenerator.Tests", "PasswordGenerator.Tests.csproj")));
    }

    [Fact]
    public void ApiArchitectureFoldersExist()
    {
        var repositoryRoot = FindRepositoryRoot();
        var apiRoot = Path.Combine(repositoryRoot, "src", "PasswordGenerator.Api");

        Assert.True(Directory.Exists(Path.Combine(apiRoot, "Endpoints")));
        Assert.True(Directory.Exists(Path.Combine(apiRoot, "Services")));
        Assert.True(Directory.Exists(Path.Combine(apiRoot, "Data")));
    }

    private static string FindRepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "global.json")))
                return directory.FullName;

            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException("Repository root was not found.");
    }
}
