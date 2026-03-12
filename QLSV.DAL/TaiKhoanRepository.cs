using Microsoft.Data.SqlClient;
using QLSV.DTO;

namespace QLSV.DAL;

public sealed class TaiKhoanRepository
{
    public TaiKhoanDto? GetByUsername(string username)
    {
        using var conn = Db.CreateConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
                          SELECT Username, PasswordHash, IsActive
                          FROM TaiKhoan
                          WHERE Username = @u
                          """;
        cmd.Parameters.AddWithValue("@u", username);

        conn.Open();
        using var rd = cmd.ExecuteReader();
        if (!rd.Read()) return null;

        return new TaiKhoanDto
        {
            Username = rd.GetString(0),
            PasswordHash = rd.GetString(1),
            IsActive = rd.GetBoolean(2),
        };
    }
}

