using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using PerpustakaanAPI.Models;

namespace PerpustakaanAPI.Models
{
    [Route("api/[controller]")]
    [ApiController]
    public class BukuController : ControllerBase
    {
        private readonly string connnectionString =
            "YOUR_CONNECTION_STRING";
        [HttpDelete]
        public IActionResult GetBuku()
        {
            List<Buku> daftarBuku = new List<Buku>();
            try
            {
                using (SqlConnection conn = new SqlConnection(connnectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT id_buku,judul,penulis,stok 
                        FROM buku 
                        ORDER BY id_buku ASC"
                        ;
                    using (SqlCommand cmd = new SqlCommand(connnectionString))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Buku buku = new Buku();

                            buku.Id_buku = Convert.ToInt32(reader["id_buku"]);
                            buku.Judul = reader["judul"].ToString();
                            buku.Penulis = reader["penulis"].ToString();
                            buku.Stok = Convert.ToInt32(reader["stok"]);

                            daftarBuku.Add(buku);

                        }
                    }

                }
                return Ok(daftarBuku);

            }
            catch (Exception ex) 
            {
                return StatusCode(500, new
                {
                    status = false,
                    message = ex.Message
                });
            }
        }
        [HttpGet("{id}")]
        public IActionResult GetBukuById(int id)
        { 
            try
            {
                using (SqlConnection conn = new SqlConnection(connnectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT id_buku, judul, penulis, stok 
                        FROM buku 
                        ORDER BY id_buku = @id";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Buku buku = new Buku();
                                buku.Id_buku = Convert.ToInt32(reader["id_buku"]);
                                buku.Judul = reader["judul"].ToString();
                                buku.Penulis = reader["penulis"].ToString();
                                buku.Stok = Convert.ToInt32(reader["stok"]);

                                return Ok(buku);
                            }
                        }
                    }
                }
                return NotFound(new
                {
                    status = false,
                    message = "data tidak ditemukan"
                });
            }
            catch(Exception Ex)
            {
                return StatusCode(500, new
                {
                    status = false,
                    message = Ex.Message  
                });
            }
        }
        [HttpPost]
        public IActionResult TambahBuku (Buku buku)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connnectionString))
                {
                    conn.Open();
                    string query = @"
                        INSERT INTO buku (judul,penulis,stok)
                        VALUES (@judul, @penulis,@stok)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@judul",buku.Judul);
                        cmd.Parameters.AddWithValue("@penulis", buku.Penulis);
                        cmd.Parameters.AddWithValue("@stok", buku.Stok);

                        cmd.ExecuteNonQuery();
                    }
                }
                return Ok(new
                {
                    status = true,
                    message = "data berhasil ditambahkan"
                });
            }
            catch (Exception Ex)
            {
                return StatusCode(500, new
                {
                    status = false,
                    message = Ex.Message
                });
            }
            
        }
        [HttpPut("id")]
        public IActionResult UpdateBuku(int id, Buku buku)
        {
            try
            {
                using (SqlConnection conn =new SqlConnection(connnectionString))
                {
                    conn.Open();
                    string query = @"
                        UPDATE buku  
                        SET judul = @judul 
                            penulis = @penulis 
                            stok =@stok 
                        WHERE id_buku =@id";
                    using (SqlCommand cmd =new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.Parameters.AddWithValue("@judul", buku.Judul);
                        cmd.Parameters.AddWithValue("@penulis", buku.Penulis);
                        cmd.Parameters.AddWithValue("@stok", buku.Stok);

                        int hasil = cmd.ExecuteNonQuery();

                        if (hasil == 0)
                        {
                            return NotFound(new
                            {
                                status = false,
                                message = "data buku tidak ditemukan"
                            });
                        }
                    }
                }
                return Ok(new
                {
                    status = true,
                    message = "data berhasil di update"
                });
            }
            catch (SqlException Ex)
            {
                return StatusCode(500, new
                {
                    status = false,
                    message = Ex.Message
                });
            }
        }

        [HttpDelete("id")]
        public IActionResult DelateBuku(int id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connnectionString))
                {
                    conn.Open();
                    string query = @"
                        DELETE FROM buku 
                        WHERE id_buku = @id";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("id", id);
                        int hasil = cmd.ExecuteNonQuery();

                        if (hasil == 0)
                        {
                            return NotFound(new
                            {
                                status = false,
                                message = "data buku tidak ditemukan "
                            });
                        }

                    }
                }
                return Ok(new
                {
                    status = true,
                    message = "data berhasil dihapus;"
                });
            }
            catch (Exception Ex)
            { 
                return StatusCode(500,new
                {
                    status = false,
                    message = Ex.Message
                });
            }
        }
        


    }
}
