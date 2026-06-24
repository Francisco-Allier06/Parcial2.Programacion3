using System;
using System.Collections.Generic;
using Npgsql;
using PARCIAL2.P3.Domain;

namespace PARCIAL2.P3.Data
{
    public class AccesoPostgres
    {
        private readonly string _connectionString;

        public AccesoPostgres(string connectionString)
        {
            _connectionString = connectionString;
        }

       
        public void InicializarTablasAutomatico()
        {
            string queryCrear = @"
                CREATE TABLE IF NOT EXISTS tb_master_control (
                    id SERIAL PRIMARY KEY,
                    fecha_sistema TIMESTAMP DEFAULT CURRENT_TIMESTAMP NOT NULL,
                    terreno_n INT NOT NULL,
                    despegue_x INT NOT NULL,
                    despegue_y INT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS tb_det_log (
                    id SERIAL PRIMARY KEY,
                    master_id INT NOT NULL,
                    paso_etiqueta INT NOT NULL, 
                    posicion_x INT NOT NULL,
                    posicion_y INT NOT NULL,
                    CONSTRAINT fk_det_master FOREIGN KEY (master_id) 
                        REFERENCES tb_master_control (id) 
                        ON DELETE CASCADE
                );";

            using (NpgsqlConnection conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();
                using (NpgsqlCommand cmd = new NpgsqlCommand(queryCrear, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public int GuardarSimulacion(int terrenoN, int despegueX, int despegueY, List<Coordenada> secuencia)
        {
            using (NpgsqlConnection conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();
                using (NpgsqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        
                        int masterId;
                        string queryMaster = @"
                            INSERT INTO tb_master_control (terreno_n, despegue_x, despegue_y) 
                            VALUES (@n, @x, @y) 
                            RETURNING id;";

                        using (NpgsqlCommand cmdMaster = new NpgsqlCommand(queryMaster, conn, trans))
                        {
                            cmdMaster.Parameters.AddWithValue("@n", terrenoN);
                            cmdMaster.Parameters.AddWithValue("@x", despegueX);
                            cmdMaster.Parameters.AddWithValue("@y", despegueY);
                            masterId = Convert.ToInt32(cmdMaster.ExecuteScalar());
                        }

                        
                        string queryDetalle = @"
                            INSERT INTO tb_det_log (master_id, paso_etiqueta, posicion_x, posicion_y) 
                            VALUES (@masterId, @etiqueta, @posX, @posY);";

                        int i = 0;
                        int totalMovimientos = secuencia.Count;

                        while (i < totalMovimientos)
                        {
                            Coordenada coord = secuencia[i];
                            
                            // Lógica de ofuscación de la Parte D
                            int pasoOfuscado = (i % 2 == 0) ? (i * 2) : (-i);

                            using (NpgsqlCommand cmdDetalle = new NpgsqlCommand(queryDetalle, conn, trans))
                            {
                                cmdDetalle.Parameters.AddWithValue("@masterId", masterId);
                                cmdDetalle.Parameters.AddWithValue("@etiqueta", pasoOfuscado);
                                cmdDetalle.Parameters.AddWithValue("@posX", coord.X);
                                cmdDetalle.Parameters.AddWithValue("@posY", coord.Y);
                                cmdDetalle.ExecuteNonQuery();
                            }
                            i++;
                        }

                        trans.Commit();
                        return masterId;
                    }
                    catch (Exception)
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
        }

        public List<string> ObtenerUltimos5PasosReconstruidos(int masterId)
        {
            List<string> lineasReporte = new List<string>();
            string queryReporte = @"
                SELECT id, paso_etiqueta, posicion_x, posicion_y 
                FROM tb_det_log 
                WHERE master_id = @masterId 
                ORDER BY id DESC 
                LIMIT 5;";

            using (NpgsqlConnection conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();
                using (NpgsqlCommand cmd = new NpgsqlCommand(queryReporte, conn))
                {
                    cmd.Parameters.AddWithValue("@masterId", masterId);
                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int dbId = reader.GetInt32(0);
                            int pasoOfuscado = reader.GetInt32(1);
                            int posX = reader.GetInt32(2);
                            int posY = reader.GetInt32(3);

                            // Ingeniería Inversa matemática (Parte E)
                            int pasoReal = (pasoOfuscado < 0) ? (-pasoOfuscado) : (pasoOfuscado / 2);

                            lineasReporte.Add($"DB_ID: {dbId} | Paso Real: {pasoReal} | Posición: ({posX}, {posY})");
                        }
                    }
                }
            }
            return lineasReporte;
        }
    }
}