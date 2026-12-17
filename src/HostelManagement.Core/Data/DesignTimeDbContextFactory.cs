using Microsoft.EntityFrameworkCore.Design;

namespace HostelManagement.Core.Data;

/// <summary>
/// Lets the <c>dotnet ef</c> tool build the model when adding migrations.
/// Not used at runtime.
/// </summary>
internal sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<HostelDbContext>
{
    public HostelDbContext CreateDbContext(string[] args) =>
        HostelDbContextFactory.ForFile("design-time.db").CreateDbContext();
}
