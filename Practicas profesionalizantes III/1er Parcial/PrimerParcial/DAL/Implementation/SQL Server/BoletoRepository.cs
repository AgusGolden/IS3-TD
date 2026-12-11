using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using DAL.Factory;
using Dao.Helpers;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Xml.Linq;

namespace DAL.Implementation.SQL_Server
{
    public sealed class BoletoRepository : IBoletoRepository<Boleto>
    {

        // solo para getbyid y getall
        string CadenaConexion = "Data Source=.\\SQLEXPRESS;Initial Catalog=PrimerParcialPP3;Integrated Security=True";
        readonly SqlConnection SQLcon;

        public BoletoRepository()
        {
            SQLcon = new SqlConnection(CadenaConexion);
            SQLcon.Open();
        }

        public int ObtenerNuevoNumeroBoleto()
        {
            string query = "SELECT ISNULL(MAX(Numero), 0) FROM Boleto";

            int numero = 0;
            using (var reader = SqlHelper.ExecuteReader(query, CommandType.Text, new SqlParameter[] { }))
            {
                if (reader.Read())
                {
                    object[] data = new object[reader.FieldCount];
                    reader.GetValues(data);

                    numero = int.Parse(data[0].ToString());
                }
            }
            return numero + 1;
        }

        public void Add(Boleto boleto, TipoBoletoEnum tipo)
        {
            try
            {
                string query = @"
                    DECLARE @tipoBoletoId int;
                    DECLARE @idListaPrecio int;
                    DECLARE @idBoleto int;

                    -- Verificar si el tipo de boleto ya existe en la tabla Tipo_boleto
                    IF NOT EXISTS (
                        SELECT 1
                        FROM Tipo_boleto
                        WHERE tipo = @tipo
                    )
                    BEGIN
                        -- Si no existe, insertar el tipo de boleto en la tabla Tipo_boleto
                        INSERT INTO Tipo_boleto (tipo)
                        VALUES (@tipo);
                    END

                    -- Obtener el id_tipo_boleto recién insertado o existente
                    SELECT @tipoBoletoId = id_tipo_boleto
                    FROM Tipo_boleto
                    WHERE tipo = @tipo;

                    -- Verificar si ya existe un registro en Lista_precio con los mismos valores
                    IF EXISTS (
                        SELECT 1
                        FROM Lista_precio
                        WHERE costo_embarque = @costoEmbarque
                        AND costo_incremento = @costoIncremento
                        AND id_tipo_boleto = @tipoBoletoId
                    )
                    BEGIN
                        -- Si ya existe, obtener el id_lista_precio correspondiente
                        SELECT @idListaPrecio = id_lista_precio
                        FROM Lista_precio
                        WHERE costo_embarque = @costoEmbarque
                        AND costo_incremento = @costoIncremento
                        AND id_tipo_boleto = @tipoBoletoId;
                    END
                    ELSE
                    BEGIN
                        -- Si no existe, insertar un nuevo registro en Lista_precio
                        INSERT INTO Lista_precio (id_tipo_boleto, costo_embarque, costo_incremento)
                        VALUES (@tipoBoletoId, @costoEmbarque, @costoIncremento);
                        -- Obtener el id_lista_precio insertado
                        SELECT @idListaPrecio = SCOPE_IDENTITY();
                    END

                    -- Insertar el boleto en Boleto con el id_lista_precio correspondiente
                    INSERT INTO Boleto (numero, fecha_salida, dias, id_lista_precio)
                    VALUES (@numero, @fechaSalida, @dias, @idListaPrecio);

                    -- Obtener el id_boleto recién insertado
                    SELECT @idBoleto = SCOPE_IDENTITY();

                    -- Insertar un nuevo registro en Venta con el id_boleto y la fecha actual
                    INSERT INTO Venta (id_boleto, fecha)
                    VALUES (@idBoleto, GETDATE());
                ";

                int numero = boleto.Numero;
                DateTime fechaSalida = boleto.FechaSalida;
                int dias = boleto.TiempoEnDias;
                string tipoNombre = tipo.ToString();

                double costoEmbarque = 0;
                double costoIncremento = 0;

                switch (tipoNombre)
                {
                    case "Turista": // Turista
                        costoEmbarque = Turista.CostoEmbarque;
                        costoIncremento = Turista.CostoIncremento;
                        break;
                    case "Ejecutivo": // Ejecutivo
                        costoEmbarque = Ejecutivo.CostoEmbarque;
                        costoIncremento = Ejecutivo.CostoIncremento;
                        break;
                    default:
                        throw new ArgumentException("Tipo de boleto no válido");
                }

                // Ejecutar query para insertar el boleto, obtener su ID, y registrar la venta
                SqlHelper.ExecuteNonQuery(query, CommandType.Text,
                    new SqlParameter[] {
                new SqlParameter("@numero", numero),
                new SqlParameter("@fechaSalida", fechaSalida),
                new SqlParameter("@dias", dias),
                new SqlParameter("@tipo", tipoNombre),
                new SqlParameter("@costoEmbarque", costoEmbarque),
                new SqlParameter("@costoIncremento", costoIncremento)
                    });
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error en el proceso: " + ex.Message);
            }
        }

        public DataTable GetById(int numero)
        {
            try
            {
                DataTable tabla = new DataTable();

                string query = @"
                    SELECT 
                        dbo.Boleto.id_boleto AS ID,
                        dbo.Boleto.numero AS Numero,
                        dbo.Boleto.fecha_salida AS [Fecha de Salida],
                        dbo.Boleto.dias AS Duración,
                        dbo.Tipo_boleto.tipo AS [Tipo de Boleto],
                        dbo.Lista_precio.costo_embarque AS Embarque,
                        dbo.Lista_precio.costo_incremento AS Incremento,
                        dbo.Lista_precio.costo_embarque + dbo.Lista_precio.costo_incremento AS Total,
                        dbo.Venta.fecha AS [Fecha de Venta]
                    FROM   
                        dbo.Boleto 
                        INNER JOIN dbo.Lista_precio ON dbo.Boleto.id_lista_precio = dbo.Lista_precio.id_lista_precio 
                        INNER JOIN dbo.Tipo_boleto ON dbo.Lista_precio.id_tipo_boleto = dbo.Tipo_boleto.id_tipo_boleto 
                        INNER JOIN dbo.Venta ON dbo.Boleto.id_boleto = dbo.Venta.id_boleto
                    WHERE 
                        dbo.Boleto.numero = @numero
                ";
                using (SqlConnection con = new SqlConnection(CadenaConexion))
                {
                    using (SqlCommand sqlCommand = new SqlCommand(query, con))
                    {
                        sqlCommand.Parameters.Add(new SqlParameter("@numero", numero));
                        SqlDataAdapter adapter = new SqlDataAdapter(sqlCommand);
                        adapter.Fill(tabla);
                    }
                }
                return tabla;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error en el proceso: " + ex.Message);
                return null;
            }
        }

        public DataTable GetAll()
        {
            /*Boleto boleto = null;
            DataTable tabla = new DataTable();

            string query = "SELECT numero AS Numero, fecha_salida AS [Fecha de Salida], dias " +
                "AS [Duración (días)] FROM Boleto";

            int numero = boleto.Numero;
            DateTime fecha_salida = boleto.FechaSalida;
            int dias = boleto.TiempoEnDias;

            using (var reader = SqlHelper.ExecuteReader(query, CommandType.Text,
              new SqlParameter[] { new SqlParameter("@numero", numero), new SqlParameter("@fecha_salida", fecha_salida), new SqlParameter("@dias", dias) }))
            {
                while (reader.Read())
                {
                    object[] data = new object[reader.FieldCount];
                    reader.GetValues(data);

                    // chequear que se añada a la tabla

                    numero = int.Parse(data[0].ToString());
                    fecha_salida = DateTime.Parse(data[1].ToString());
                    dias = int.Parse(data[2].ToString());
                }
            }
            return tabla;
            */
            try
            {
                DataTable tabla = new DataTable();

                string query = @"
                    SELECT 
                        dbo.Boleto.id_boleto AS ID,
                        dbo.Boleto.numero AS Numero,
                        dbo.Boleto.fecha_salida AS [Fecha de Salida],
                        dbo.Boleto.dias AS Duración,
                        dbo.Tipo_boleto.tipo AS [Tipo de Boleto],
                        dbo.Lista_precio.costo_embarque AS Embarque,
                        dbo.Lista_precio.costo_incremento AS Incremento,
                        dbo.Lista_precio.costo_embarque + dbo.Lista_precio.costo_incremento AS Total,
                        dbo.Venta.fecha AS [Fecha de Venta]
                    FROM   
                        dbo.Boleto 
                        INNER JOIN dbo.Lista_precio ON dbo.Boleto.id_lista_precio = dbo.Lista_precio.id_lista_precio 
                        INNER JOIN dbo.Tipo_boleto ON dbo.Lista_precio.id_tipo_boleto = dbo.Tipo_boleto.id_tipo_boleto 
                        INNER JOIN dbo.Venta ON dbo.Boleto.id_boleto = dbo.Venta.id_boleto"
                ;

                SqlCommand sqlCommand = new SqlCommand(query, SQLcon);
                SqlDataAdapter ada = new SqlDataAdapter(sqlCommand);

                ada.Fill(tabla);
                return tabla;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al intentar leer los datos de la base de datos", ex);
            }
        }

        public void Update(object[] fila)
        {
            try
            {
                string query = @"
                    DECLARE @tipoBoletoId int;
                    DECLARE @idListaPrecio int;

                    -- Obtener el tipo de boleto
                    SELECT @tipoBoletoId = id_tipo_boleto
                    FROM Tipo_boleto
                    WHERE tipo = @tipo;

                    -- Verificar si ya existe un registro en Lista_precio con los mismos valores
                    IF EXISTS (
                        SELECT 1
                        FROM Lista_precio
                        WHERE costo_embarque = @costoEmbarque
                        AND costo_incremento = @costoIncremento
                        AND id_tipo_boleto = @tipoBoletoId
                    )
                    BEGIN
                        -- Si ya existe, obtener el id_lista_precio correspondiente
                        SELECT @idListaPrecio = id_lista_precio
                        FROM Lista_precio
                        WHERE costo_embarque = @costoEmbarque
                        AND costo_incremento = @costoIncremento
                        AND id_tipo_boleto = @tipoBoletoId;
                    END
                    ELSE
                    BEGIN
                        -- Si no existe, insertar un nuevo registro en Lista_precio
                        INSERT INTO Lista_precio (id_tipo_boleto, costo_embarque, costo_incremento)
                        VALUES (@tipoBoletoId, @costoEmbarque, @costoIncremento);
                        -- Obtener el id_lista_precio insertado
                        SELECT @idListaPrecio = SCOPE_IDENTITY();
                    END

                    -- Actualizar el boleto en Boleto con el id_lista_precio correspondiente
                    UPDATE Boleto 
                    SET numero = @numero,
                        fecha_salida = @fechaSalida,
                        dias = @dias,
                        id_lista_precio = @idListaPrecio
                    WHERE id_boleto = @idBoleto;

                    -- Actualizar el tipo de boleto en Tipo_boleto
                    UPDATE Tipo_boleto 
                    SET tipo = @tipo
                    WHERE id_tipo_boleto = @tipoBoletoId;

                    -- Actualizar la fecha de venta en Venta
                    UPDATE Venta 
                    SET fecha = @fechaVenta
                    WHERE id_boleto = @idBoleto;
                ";

                SqlHelper.ExecuteScalar(query, CommandType.Text, 
                    new SqlParameter[]
                {
                    new SqlParameter("@idBoleto", (int)fila[0]),
                    new SqlParameter("@numero", (int)fila[1]),
                    new SqlParameter("@fechaSalida", (DateTime)fila[2]),
                    new SqlParameter("@dias", (int)fila[3]),
                    new SqlParameter("@tipo", (string)fila[4]),
                    new SqlParameter("@costoEmbarque", (decimal)fila[5]),
                    new SqlParameter("@costoIncremento", (decimal)fila[6]),
                    // fila[7] = total (valor calculable, no lo almaceno)
                    new SqlParameter("@fechaVenta", (DateTime)fila[8])
                });
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al actualizar los datos dentro de la base de datos: {ex.Message}");
            }
        }

        public void Delete(object[] fila)
        {
            try
            {
                string query = @"
                    DECLARE @idListaPrecio int;
                    DECLARE @idTipoBoleto int;

                    -- Obtener el id_lista_precio correspondiente al id_boleto
                    SELECT @idListaPrecio = id_lista_precio
                    FROM Boleto
                    WHERE id_boleto = @idBoleto;

                    -- Obtener el id_tipo_boleto correspondiente al id_lista_precio
                    SELECT @idTipoBoleto = id_tipo_boleto
                    FROM Lista_precio
                    WHERE id_lista_precio = @idListaPrecio;

                    -- Verificar si el id_boleto tiene registros asociados en Venta
                    IF EXISTS (
                        SELECT 1
                        FROM Venta
                        WHERE id_boleto = @idBoleto
                    )
                    BEGIN
                        -- Si hay registros asociados en Venta, eliminarlos
                        DELETE FROM Venta
                        WHERE id_boleto = @idBoleto;
                    END

                    -- Eliminar el registro de Boleto
                    DELETE FROM Boleto
                    WHERE id_boleto = @idBoleto;

                    -- Verificar si hay otros boletos asociados al id_lista_precio
                    IF NOT EXISTS (
                        SELECT 1
                        FROM Boleto
                        WHERE id_lista_precio = @idListaPrecio
                    )
                    BEGIN
                        -- Si no hay otros boletos asociados al id_lista_precio, eliminar el registro correspondiente en Lista_precio
                        DELETE FROM Lista_precio
                        WHERE id_lista_precio = @idListaPrecio;
                    END

                    -- Verificar si hay otros boletos asociados al id_tipo_boleto
                    IF NOT EXISTS (
                        SELECT 1
                        FROM Lista_precio
                        WHERE id_tipo_boleto = @idTipoBoleto
                    )
                    BEGIN
                        -- Si no hay otros boletos asociados al id_tipo_boleto, eliminar el registro correspondiente en Tipo_boleto
                        DELETE FROM Tipo_boleto
                        WHERE id_tipo_boleto = @idTipoBoleto;
                    END
                ";

                SqlHelper.ExecuteScalar(query, CommandType.Text,
                    new SqlParameter[]
                {
                    new SqlParameter("@idBoleto", (int)fila[0]),
                    new SqlParameter("@numero", (int)fila[1]),
                    new SqlParameter("@fechaSalida", (DateTime)fila[2]),
                    new SqlParameter("@dias", (int)fila[3]),
                    new SqlParameter("@tipo", (string)fila[4]),
                    new SqlParameter("@costoEmbarque", (decimal)fila[5]),
                    new SqlParameter("@costoIncremento", (decimal)fila[6]),
                    // fila[7] = total (valor calculable, no lo almaceno)
                    new SqlParameter("@fechaVenta", (DateTime)fila[8])
                });
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al eliminar los datos dentro de la base de datos: {ex.Message}");
            }
        }

        
        /* sin implementar
        public Boleto GetByCode(int code)
        {
            throw new NotImplementedException();
        }
        public List<Boleto> GetByName(string name)
        {
            throw new NotImplementedException();
        }
        */
    }
}