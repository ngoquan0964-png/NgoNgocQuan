using Microsoft.Data.SqlClient;
using QLSV.DTO;

namespace QLSV.DAL;

public sealed class SinhVienRepository
{
    public List<SinhVienDto> GetAll(string? maLop = null, string? keyword = null)
    {
        var result = new List<SinhVienDto>();

        using var conn = Db.CreateConnection();
        using var cmd = conn.CreateCommand();

        cmd.CommandText = """
                          SELECT sv.MaSV, sv.HoTen, sv.NgaySinh, sv.GioiTinh, sv.DiaChi, sv.MaLop, l.TenLop
                          FROM SinhVien sv
                          INNER JOIN Lop l ON l.MaLop = sv.MaLop
                          WHERE (@maLop IS NULL OR sv.MaLop = @maLop)
                            AND (
                                  @kw IS NULL
                               OR sv.HoTen LIKE @kwLike
                               OR sv.DiaChi LIKE @kwLike
                               OR l.TenLop LIKE @kwLike
                            )
                          ORDER BY sv.MaSV DESC
                          """;

        cmd.Parameters.AddWithValue("@maLop", (object?)maLop ?? DBNull.Value);
        if (string.IsNullOrWhiteSpace(keyword))
        {
            cmd.Parameters.AddWithValue("@kw", DBNull.Value);
            cmd.Parameters.AddWithValue("@kwLike", DBNull.Value);
        }
        else
        {
            cmd.Parameters.AddWithValue("@kw", keyword);
            cmd.Parameters.AddWithValue("@kwLike", $"%{keyword}%");
        }

        conn.Open();
        using var rd = cmd.ExecuteReader();
        while (rd.Read())
        {
            result.Add(new SinhVienDto
            {
                MaSV = rd.GetString(0),
                HoTen = rd.GetString(1),
                NgaySinh = rd.GetDateTime(2),
                GioiTinh = rd.GetBoolean(3),
                DiaChi = rd.IsDBNull(4) ? "" : rd.GetString(4),
                MaLop = rd.GetString(5),
                TenLop = rd.GetString(6),
            });
        }

        return result;
    }

    public void Insert(SinhVienDto sv)
    {
        using var conn = Db.CreateConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
                          INSERT INTO SinhVien(MaSV, HoTen, NgaySinh, GioiTinh, DiaChi, MaLop)
                          VALUES (@id, @ht, @ns, @gt, @dc, @ml);
                          """;
        cmd.Parameters.AddWithValue("@id", sv.MaSV);
        cmd.Parameters.AddWithValue("@ht", sv.HoTen);
        cmd.Parameters.AddWithValue("@ns", sv.NgaySinh);
        cmd.Parameters.AddWithValue("@gt", sv.GioiTinh);
        cmd.Parameters.AddWithValue("@dc", string.IsNullOrWhiteSpace(sv.DiaChi) ? DBNull.Value : sv.DiaChi);
        cmd.Parameters.AddWithValue("@ml", sv.MaLop);

        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public void Update(SinhVienDto sv)
    {
        using var conn = Db.CreateConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
                          UPDATE SinhVien
                          SET HoTen=@ht, NgaySinh=@ns, GioiTinh=@gt, DiaChi=@dc, MaLop=@ml
                          WHERE MaSV=@id
                          """;
        cmd.Parameters.AddWithValue("@ht", sv.HoTen);
        cmd.Parameters.AddWithValue("@ns", sv.NgaySinh);
        cmd.Parameters.AddWithValue("@gt", sv.GioiTinh);
        cmd.Parameters.AddWithValue("@dc", string.IsNullOrWhiteSpace(sv.DiaChi) ? DBNull.Value : sv.DiaChi);
        cmd.Parameters.AddWithValue("@ml", sv.MaLop);
        cmd.Parameters.AddWithValue("@id", sv.MaSV);

        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public void Delete(string maSv)
    {
        using var conn = Db.CreateConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM SinhVien WHERE MaSV=@id";
        cmd.Parameters.AddWithValue("@id", maSv);

        conn.Open();
        cmd.ExecuteNonQuery();
    }
}

