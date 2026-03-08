using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;
using Nomina.Datos.Interfaces;
using Nomina.Entidades;

namespace Nomina.Datos
{
    public class FiscalSQLRepository : IFiscalSQLRepository
    {
        private readonly string _connectionString;

        public FiscalSQLRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public DetalleImpuesto ObtenerRangoPorSueldo(decimal sueldo)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var cmd = new SqlCommand("select detaim_limiteInferior, " +
                    "detaim_cuotaFija_cantSubsidio, detaim_porcentajeExcedente " +
                    "from miscelanea.DETALLE_TABLA_IMPUESTO " +
                    " where detaim_taim_id = 3 AND " +
                    "@sueldo between detaim_limiteInferior and " +
                    "detaim_limiteSuperior ", conn);

                cmd.Parameters.AddWithValue("@sueldo", sueldo);
                conn.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new DetalleImpuesto
                        {
                            LimiteInferior = reader.GetDecimal(0),
                            CuotFija = reader.GetDecimal(1),
                            Porcentaje = reader.GetDecimal(2)
                        };
                    }
                }
            }

            return null;
        }

        public DetalleImpuesto ObtenerSubsidioPorSueldo(decimal sueldo)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var cmd = new SqlCommand("select detaim_limiteInferior, " +
                    "detaim_cuotaFija_cantSubsidio, detaim_porcentajeExcedente " +
                    "from miscelanea.DETALLE_TABLA_IMPUESTO " +
                    " where detaim_taim_id = 5 AND " +
                    "@sueldo between detaim_limiteInferior and " +
                    "detaim_limiteSuperior ", conn);

                cmd.Parameters.AddWithValue("@sueldo", sueldo);
                conn.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new DetalleImpuesto
                        {
                            LimiteInferior = reader.GetDecimal(0),
                            CuotFija = reader.GetDecimal(1)//,
                            //Porcentaje = reader.GetDecimal(2)
                        };
                    }
                }
            }

            return null;
        }
    }
}
