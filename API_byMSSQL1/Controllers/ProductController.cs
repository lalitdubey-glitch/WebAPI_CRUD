using API_byMSSQL1.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using Microsoft.Data.SqlClient;
using Dapper;
using System.Net.Security;

namespace API_byMSSQL1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly string _config;
        public ProductController(IConfiguration config)
        {
            _config = config.GetConnectionString("constr");
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                using IDbConnection con = new SqlConnection(_config);
                var data = await con.QueryAsync<productResponse>("sp_GetAllProduct", commandType: CommandType.StoredProcedure);
                return Ok(new APIResponse { data = data, message = "Products Retrieved Successfully", code = 200, success = true });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new APIResponse { message = ex.Message, code = 500, success = false });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOne(int? id)
        {
            try
            {
                var parameter = new DynamicParameters();
                parameter.Add("@id", id, DbType.Int32);

                using IDbConnection con = new SqlConnection(_config);
                var data = await con.QueryFirstOrDefaultAsync<productResponse>("sp_GetOneProduct", parameter, commandType: CommandType.StoredProcedure);

                if (data != null)
                    return Ok(new APIResponse { data = data, message = "Product Retrieved Successfully", code = 200, success = true });
                else
                    return NotFound(new APIResponse { message = "Product Not Found", code = 404, success = false });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new APIResponse { message = ex.Message, code = 500, success = false });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Insert(ProductModel p)
        {
            try
            {
                var parameter = new DynamicParameters();
                parameter.Add("@name", p.name, DbType.String);
                parameter.Add("@price", p.price, DbType.Decimal);
                parameter.Add("@stock", p.stock, DbType.Int32);

                using IDbConnection con = new SqlConnection(_config);
                await con.ExecuteAsync("sp_insert", parameter, commandType: CommandType.StoredProcedure);

                return Ok(new APIResponse { message = "Product Added Successfully", code = 200, success = true });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new APIResponse { message = ex.Message, code = 500, success = false });
            }
        }

        [HttpPut]
        public async Task<IActionResult> Update(productUpdate u)
        {
            try
            {
                var parameter = new DynamicParameters();
                parameter.Add("@id", u.id, DbType.Int32);
                parameter.Add("@name", u.name, DbType.String);
                parameter.Add("@price", u.price, DbType.Decimal);
                parameter.Add("@stock", u.stock, DbType.Int32);

                using IDbConnection con = new SqlConnection(_config);
                await con.ExecuteAsync("sp_UpdateProduct", parameter, commandType: CommandType.StoredProcedure);

                return Ok(new APIResponse { message = "Product Updated Successfully", code = 200, success = true });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new APIResponse { message = ex.Message, code = 500, success = false });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int? id)
        {
            try
            {
                var parameter = new DynamicParameters();
                parameter.Add("@id", id, DbType.Int32);

                using IDbConnection con = new SqlConnection(_config);
                var rowsAffected = await con.ExecuteAsync("sp_delete", parameter, commandType: CommandType.StoredProcedure);

                if (rowsAffected > 0)
                    return Ok(new APIResponse { message = "Product Deleted Successfully", code = 200, success = true });
                else
                    return NotFound(new APIResponse { message = "Product Not Found", code = 404, success = false });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new APIResponse { message = ex.Message, code = 500, success = false });
            }
        }
    }
}
