using Core.Entities;
using Core.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Infrastructure.Data
{
    public class ProductoRepository : IProductoRepository
    {
        public string? _configuration;

        public ProductoRepository(IConfiguration configuration)
        {
            var ConectionString = configuration.GetConnectionString("Surtidora");

            _configuration = ConectionString
               ?? throw new ArgumentNullException(
                   nameof(configuration),
                   "no se encontro la cadena de conexion");
        }

        public int EliminarProducto(int productoId)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration))
                {
                    SqlCommand cmd = new SqlCommand("sp_DesactivarProducto", con)
                    {
                        CommandType = CommandType.StoredProcedure
                    };
                    cmd.Parameters.AddWithValue("@ProductoId", productoId);
                    con.Open();
                    int result = cmd.ExecuteNonQuery();
                    return result;
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("ERROR DE SQL SERVER: " + ex.Message);
                throw;
            }
        }

        public int EditarProducto(Producto producto)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration))
                {
                    SqlCommand cmd = new SqlCommand("sp_EditarProducto", con)
                    {
                        CommandType = CommandType.StoredProcedure
                    };
                    cmd.Parameters.AddWithValue("@ProductoId", producto.ProductoId);
                    cmd.Parameters.AddWithValue("@Nombre", producto.NombreProducto);
                    cmd.Parameters.AddWithValue("@ProveedorId", producto.ProveedorId);
                    cmd.Parameters.AddWithValue("@IdUnidadDeMedida", producto.IdUnidadDeMedida);
                    cmd.Parameters.AddWithValue("@Presentacion", producto.Presentacion.HasValue ? (object)producto.Presentacion.Value : DBNull.Value);
                    con.Open();
                    int result = cmd.ExecuteNonQuery();
                    return result;
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("ERROR DE SQL SERVER: " + ex.Message);
                throw;
            }
        }

        public int CrearProducto(Producto producto)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration))
                {
                    SqlCommand cmd = new SqlCommand("sp_InsertarProducto", con)
                    {
                        CommandType = CommandType.StoredProcedure
                    };
                    cmd.Parameters.AddWithValue("@Nombre", producto.NombreProducto);
                    cmd.Parameters.AddWithValue("@IdUnidadDeMedida", producto.IdUnidadDeMedida);
                    cmd.Parameters.AddWithValue("@Presentacion", producto.Presentacion.HasValue ? (object)producto.Presentacion.Value : DBNull.Value);
                    con.Open();
                    int result = cmd.ExecuteNonQuery();
                    return result;
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("ERROR DE SQL SERVER: " + ex.Message);
                throw;
            }
        }
        public List<Producto> ObtenerProductos()
        {
            var productos = new List<Producto>();
            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(_configuration))
                {
                    SqlCommand cmd = new SqlCommand("dbo.Sp_MostrarProductos", sqlConnection)
                    {
                        CommandType = CommandType.StoredProcedure
                    };

                    using SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataSet ds = new DataSet();

                    sqlConnection.Open();
                    da.Fill(ds);

                    foreach (DataRow row in ds.Tables[0].Rows)
                    {
                        productos.Add(new Producto
                        {
                            ProductoId = Convert.ToInt32(row["ProductoId"]),
                            NombreProducto = (string)row["NombreProducto"],
                            Activo = Convert.ToBoolean(row["Activo"]),
                            FechaRegistro = Convert.ToDateTime(row["FechaIngreso"]),
                            IdUnidadDeMedida = Convert.ToInt32(row["IdUnidadDeMedida"]),
                            Presentacion = row["Presentacion"] != DBNull.Value ? Convert.ToDecimal(row["Presentacion"]) : null
                        });
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                Console.WriteLine($"Error de base de datos al obtener productos: {sqlEx.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error general al obtener productos: {ex.Message}");
                throw;
            }

            return productos;
        }

        public List<Producto> ObtenerProductosActivos()
        {
            var productos = new List<Producto>();
            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(_configuration))
                {
                    SqlCommand cmd = new SqlCommand("dbo.Sp_MostrarProductosActivos", sqlConnection)
                    {
                        CommandType = CommandType.StoredProcedure
                    };

                    using SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataSet ds = new DataSet();

                    sqlConnection.Open();
                    da.Fill(ds);

                    foreach (DataRow row in ds.Tables[0].Rows)
                    {
                        productos.Add(new Producto
                        {
                            ProductoId = Convert.ToInt32(row["productoId"]),
                            NombreProducto = (string)row["producto"],
                            Activo = Convert.ToBoolean(row["activo"])
                        });

                    }
                }
            }
            catch (SqlException sqlEx)
            {
                Console.WriteLine($"Error de base de datos al obtener productos activos: {sqlEx.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error general al obtener productos activos: {ex.Message}");
                throw;
            }
            return productos;
        }

        
        //lotes

        public int EditarLote(LoteProducto loteProducto)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration))
                {
                    SqlCommand cmd = new SqlCommand("Sp_EditarLote", con)
                    {
                        CommandType = CommandType.StoredProcedure
                    };
                    cmd.Parameters.AddWithValue("@LoteId", loteProducto.LoteId);
                    cmd.Parameters.AddWithValue("@ProductoId", loteProducto.ProductoId);
                    cmd.Parameters.AddWithValue("@CodigoLote", loteProducto.CodigoLote);
                    cmd.Parameters.AddWithValue("@FechaVencimiento", loteProducto.FechaVencimiento);
                    cmd.Parameters.AddWithValue("@PrecioUnitario", loteProducto.PrecioUnitario);
                    cmd.Parameters.AddWithValue("@ProveedorId", loteProducto.ProveedorId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    return loteProducto.LoteId;
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("ERROR DE SQL SERVER: " + ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR: " + ex.Message);
                throw;
            }
        }

        public int EliminarLote(int loteId)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration))
                {
                    SqlCommand cmd = new SqlCommand("Sp_EliminarLote", con)
                    {
                        CommandType = CommandType.StoredProcedure
                    };
                    cmd.Parameters.AddWithValue("@LoteId", loteId);
                    con.Open();
                    int result = cmd.ExecuteNonQuery();
                    return result;
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("ERROR DE SQL SERVER: " + ex.Message);
                throw;
            }
        }
        public LoteProducto InsertarLoteProducto(LoteProducto loteProducto)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration))
                {
                    SqlCommand cmd = new SqlCommand("Sp_InsertarLote", con)
                    {
                        CommandType = CommandType.StoredProcedure
                    };
                    cmd.Parameters.AddWithValue("@ProductoId", loteProducto.ProductoId);
                    cmd.Parameters.AddWithValue("@CodigoLote", loteProducto.CodigoLote);
                    cmd.Parameters.AddWithValue("@CantidadInicial", loteProducto.CantidadInicial);
                    cmd.Parameters.AddWithValue("@FechaVencimiento", loteProducto.FechaVencimiento);
                    cmd.Parameters.AddWithValue("@PrecioUnitario", loteProducto.PrecioUnitario);
                    cmd.Parameters.AddWithValue("@ProveedorId", loteProducto.ProveedorId);


                    con.Open();
                    cmd.ExecuteNonQuery(); 

                    return loteProducto;
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("ERROR DE SQL SERVER: " + ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR: " + ex.Message);
                throw;
            }
        }

        public List<LoteProducto> ObtenerLoteProductos()
        {
            var productos = new List<LoteProducto>();
            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(_configuration))
                {
                    SqlCommand cmd = new SqlCommand("dbo.Sp_MostrarLoteProductos", sqlConnection)
                    {
                        CommandType = CommandType.StoredProcedure
                    };

                    using SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataSet ds = new DataSet();

                    sqlConnection.Open();
                    da.Fill(ds);

                    foreach (DataRow row in ds.Tables[0].Rows)
                    {
                        productos.Add(new LoteProducto
                        {
                            LoteId = Convert.ToInt32(row["LoteId"]),
                            ProductoId = Convert.ToInt32(row["ProductoId"]),
                            Producto = (string)row["Producto"],
                            CodigoLote = (string)row["CodigoLoteFabricante"],
                            ProveedorId = Convert.ToInt32(row["ProveedorId"]),
                            CantidadInicial = Convert.ToInt32(row["CantidadInicial"]),
                            StockActual = Convert.ToInt32(row["StockActual"]),
                            Presentacion = (string)row["Presentacion"],
                            FechaVencimiento = Convert.ToDateTime(row["FechaVencimiento"]),
                            Estado = Convert.ToBoolean(row["Estado"]),
                            PrecioUnitario = Convert.ToDecimal(row["PrecioUnitario"]),
                            Proveedor = (string)row["Proveedor"]
                        });

                    }
                }
            }
            catch (SqlException sqlEx)
            {
                Console.WriteLine($"Error al obtener los lotes de productos: {sqlEx.Message}");
            }
            return productos;
        }

        //unidad de medidas
        public int InsertarUnidadDeMedida(UnidadDeMedida unidadDeMedida)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration))
                {
                    SqlCommand cmd = new SqlCommand("sp_InsertarUnidadDeMedida", con)
                    {
                        CommandType = CommandType.StoredProcedure
                    };

                    cmd.Parameters.AddWithValue("@Unidad", unidadDeMedida.Unidad);

                    con.Open();
                    int result = cmd.ExecuteNonQuery();
                    return result;
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("ERROR DE SQL SERVER: " + ex.Message);
                throw;
            }
        }

        public List<UnidadDeMedida> ObtenerUnidadesDeMedida()
        {
            var unidades = new List<UnidadDeMedida>();
            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(_configuration))
                {
                    SqlCommand cmd = new SqlCommand("dbo.Sp_MostrarUnidadesDeMedida", sqlConnection)
                    {
                        CommandType = CommandType.StoredProcedure
                    };

                    using SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataSet ds = new DataSet();

                    sqlConnection.Open();
                    da.Fill(ds);

                    foreach (DataRow row in ds.Tables[0].Rows)
                    {
                        unidades.Add(new UnidadDeMedida
                        {
                            IdUnidadDeMedida = Convert.ToInt32(row["IdUnidadDeMedida"]),
                            Unidad = row["Unidad"].ToString(),
                        });
                    }
                }
            }
            catch (SqlException sqlEx)
            {
              Console.WriteLine($"Error de base de datos: {sqlEx.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener unidades de medida: {ex.Message}");
            }

            return unidades;
        }
    }
}
