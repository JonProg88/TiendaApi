using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using TiendaApi.Bussiness.Interfaces;
using TiendaApi.Data;
using TiendaApi.Models;

namespace TiendaApi.Bussiness.Implements
{
    public class ImpProductServices : IProductService
    {
        //private readonly DbSet<Producto> _products; /// Es una forma de trabajar en el modelo
        private readonly AppDbContext _db;
        private readonly string _conn;

        public ImpProductServices(AppDbContext db, IConfiguration cfg)
        {
            _db = db;
            _conn = cfg.GetConnectionString("DefaultConnection");
        }

        public async Task<List<Producto>> GetAll()
        {
            /// L  = listar , mapeo directo a entidad econ EF
            return await _db.Productos
                .FromSqlRaw("EXEC sp_CRUD_Productos @Accion",
                new SqlParameter("@Accion", 'L'))
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Producto?> GetById(int id)
        {
            var acc = new SqlParameter("@Accion", 'R');
            var pId = new SqlParameter("@id", id);
        

            var lista =  await _db.Productos
                .FromSqlRaw("EXEC sp_CRUD_Productos @Accion, @id", acc, pId)
                .AsNoTracking()
                .ToListAsync();

            return lista.FirstOrDefault();
        }
        public async Task<int> Create(Producto producto)
        {
            using var con = new SqlConnection(_conn);
            using var cmd = new SqlCommand("sp_CRUD_Productos", con)
            { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.Add(new SqlParameter("@Accion", 'C'));
            cmd.Parameters.Add(new SqlParameter("@id", DBNull.Value));
            cmd.Parameters.Add(new SqlParameter("@name", producto.name));
            cmd.Parameters.Add(new SqlParameter("@price", producto.price));
            cmd.Parameters.Add(new SqlParameter("@stock", producto.stock));

            await con.OpenAsync();
            int newId = 0;
            using (var rdr = await cmd.ExecuteReaderAsync())
            {
                if (await rdr.ReadAsync())
                    newId = rdr.GetInt32(rdr.GetOrdinal("NewId"));
            }
            return newId;

            }


        public async Task<int> Update(Producto producto)
        {
            using var con = new SqlConnection(_conn);
            using var cmd = new SqlCommand("sp_CRUD_Productos", con)
            { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.Add(new SqlParameter("@Accion", 'U'));
            cmd.Parameters.Add(new SqlParameter("@Id", producto.Id));
            cmd.Parameters.Add(new SqlParameter("@Name", producto.name));
            cmd.Parameters.Add(new SqlParameter("@Price", producto.price));
            cmd.Parameters.Add(new SqlParameter("@Stock", producto.stock));

            await con.OpenAsync();
            int affected = 0;
            using (var rdr = await cmd.ExecuteReaderAsync())
            {
                if (await rdr.ReadAsync())
                    affected = rdr.GetInt32(rdr.GetOrdinal("Affected"));
            }
            return affected;
        }

        public async Task<int> Delete(int id)
        {
            using var con = new SqlConnection(_conn);
            using var cmd = new SqlCommand("sp_CRUD_Productos", con)
            { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.Add(new SqlParameter("@Accion", 'D'));
            cmd.Parameters.Add(new SqlParameter("@Id", id));
            cmd.Parameters.Add(new SqlParameter("@Name", DBNull.Value));
            cmd.Parameters.Add(new SqlParameter("@Price", DBNull.Value));
            cmd.Parameters.Add(new SqlParameter("@Stock", DBNull.Value));

            await con.OpenAsync();
            int affected = 0;
            using (var rdr = await cmd.ExecuteReaderAsync())
            {
                if (await rdr.ReadAsync())
                    affected = rdr.GetInt32(rdr.GetOrdinal("Affected"));
            }
            return affected;
        }

    

      
    }
}
