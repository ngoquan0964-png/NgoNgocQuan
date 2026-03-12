using Microsoft.Data.SqlClient;
using QLSV.DTO;

namespace QLSV.DAL;

public sealed class LopRepository
{
    public List<LopDto> GetAll()
    {
        var result = new List<LopDto>();

        using var conn = Db.CreateConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT MaLop, TenLop FROM Lop ORDER BY TenLop";

        conn.Open();
        using var rd = cmd.ExecuteReader();
        while (rd.Read())
        {
            result.Add(new LopDto
            {
                MaLop = rd.GetString(0),
                TenLop = rd.GetString(1),
            });
        }

        return result;
    }

    public void Insert(string maLop, string tenLop)
    {
        using var conn = Db.CreateConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "INSERT INTO Lop(MaLop, TenLop) VALUES (@id, @t);";
        cmd.Parameters.AddWithValue("@id", maLop);
        cmd.Parameters.AddWithValue("@t", tenLop);

        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public void Update(string maLop, string tenLop)
    {
        using var conn = Db.CreateConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE Lop SET TenLop=@t WHERE MaLop=@id";
        cmd.Parameters.AddWithValue("@t", tenLop);
        cmd.Parameters.AddWithValue("@id", maLop);

        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public void Delete(string maLop)
    {
        using var conn = Db.CreateConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM Lop WHERE MaLop=@id";
        cmd.Parameters.AddWithValue("@id", maLop);

        conn.Open();
        cmd.ExecuteNonQuery();
    }
}

