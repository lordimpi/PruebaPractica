using PruebaSD.Common.Configurations;
using PruebaSD.Common.IOptionPattern;
using Microsoft.Data.SqlClient;

namespace PruebaSD.DataAccess.Utilities.ADO;

public interface ISqlConnectionFactory
{
    SqlConnection Create();
}

public sealed class SqlConnectionFactory : ISqlConnectionFactory
{
    private readonly string _cs;

    public SqlConnectionFactory(IGenericOptionsService<DbOptions> genericOptionsService) => _cs = genericOptionsService.GetSnapshotOptions().DefaultConnection;

    public SqlConnection Create() => new SqlConnection(_cs);
}