using System.Configuration;
using Microsoft.Data.SqlClient;

namespace QLSV.DAL;

public static class Db
{
    public static SqlConnection CreateConnection()
    {
        var cs = ConfigurationManager.ConnectionStrings["QLSV"]?.ConnectionString;
        if (string.IsNullOrWhiteSpace(cs))
            throw new InvalidOperationException("Missing connection string 'QLSV' in App.config.");

        return new SqlConnection(cs);
    }
}

