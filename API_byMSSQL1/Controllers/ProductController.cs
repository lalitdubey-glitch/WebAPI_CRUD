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
        public async Task<APIResponse> GetAll()
        {
            var Response = new APIResponse();
            try
            {
                using IDbConnection con = new SqlConnection(_config);
                var data = await con.QueryAsync<productResponse>("sp_GetAllProduct", commandType: CommandType.StoredProcedure);
                Response.data = data;
                Response.message = "Products Retrieved Successfully";
                Response.code = 200;
                Response.success = true;
            }
            catch (Exception ex)
            {
                Response.message = ex.Message;
                Response.code = 999;
                Response.success = false;
            }
            return Response;

        }

        [HttpGet("{id}")]
        public async Task<APIResponse> GetOne(int? id)
        {
            var response = new APIResponse();
            try
            {
                var parameter = new DynamicParameters();
                parameter.Add("@id", id, DbType.Int32);

                using IDbConnection con = new SqlConnection(_config);
                var data = await con.QueryFirstOrDefaultAsync<productResponse>("sp_GetOneProduct", parameter, commandType: CommandType.StoredProcedure);
                if (data != null)
                {
                    response.data = data;
                    response.message = "Product Retrieved Successfully";
                    response.success = true;
                    response.code = 200;
                }
                else
                {
                    response.message = "Product Not Found";
                    response.success = false;
                    response.code = 404;
                    return response;
                }
            }
            catch (Exception ex) 
            {
                response.message = ex.Message;
                response.code = 999;
                response.success = false;
            }
            return response;
        }

        [HttpPost]
        public async Task<APIResponse> Insert(ProductModel p)
        {
            var response = new APIResponse();
            try
            {
                var parameter = new DynamicParameters();
                parameter.Add("@name", p.name, DbType.String);
                parameter.Add("@price", p.price, DbType.Decimal);
                parameter.Add("@stock", p.stock, DbType.Int32);

                using IDbConnection con = new SqlConnection(_config);
                await con.ExecuteAsync("sp_insert", parameter, commandType: CommandType.StoredProcedure);

                response.message = "Product Added Successfully";
                response.success = true;
                response.code = 200;

            }
            catch (Exception ex)
            {
                response.message = ex.Message;
                response.code = 999;
                response.success = false;
            }
            return response;
        }

        [HttpPut]
        public async Task<APIResponse> Update(productUpdate u)
        {
            var response = new APIResponse();
            try
            {
                var parameter = new DynamicParameters();
                parameter.Add("@id", u.id, DbType.Int32);
                parameter.Add("@name", u.name, DbType.String);
                parameter.Add("@price", u.price, DbType.Decimal);
                parameter.Add("@stock", u.stock, DbType.Int32);

                using IDbConnection con = new SqlConnection(_config);
                await con.ExecuteAsync("sp_UpdateProduct",parameter, commandType: CommandType.StoredProcedure);

                response.message = "Product Updated Successfully";
                response.success = true;
                response.code = 200;
            }
            catch(Exception ex)
            {
                response.message = ex.Message;
                response.code = 999;
                response.success = false;
            }
            return response;
        }

        [HttpDelete("{id}")]
        public async Task<APIResponse> Delete(int? id)
        {
            var response = new APIResponse();
           
            try
            {
                var parameter = new DynamicParameters();
                parameter.Add("@id", id, DbType.Int32);
                using IDbConnection con = new SqlConnection(_config);
                var data = await con.ExecuteAsync("sp_delete", parameter, commandType: CommandType.StoredProcedure);
                response.message = "Product Deleted Successfully";
                response.success = true;
                response.code = 200;
            }
            catch (Exception ex) 
            {
                response.message = ex.Message;
                response.code = 999;
                response.success = false;
            }
            return response;
        }
    }
}
