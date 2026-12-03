using Microsoft.Data.SqlClient;
using System;

namespace projetGestionVente.Controller
{
    internal static class TvaSchema
    {
        public static string GetPrimaryKeyColumn(SqlConnection conn, SqlTransaction trans)
        {
            const string sql = @"
                SELECT c.name, ty.name AS DataType,
                       (SELECT COUNT(*)
                        FROM sys.index_columns allKeys
                        WHERE allKeys.object_id = i.object_id
                          AND allKeys.index_id = i.index_id
                          AND allKeys.key_ordinal > 0) AS KeyColumnCount
                FROM sys.indexes i
                INNER JOIN sys.index_columns ic
                    ON ic.object_id = i.object_id
                   AND ic.index_id = i.index_id
                   AND ic.key_ordinal = 1
                INNER JOIN sys.columns c
                    ON c.object_id = ic.object_id
                   AND c.column_id = ic.column_id
                INNER JOIN sys.types ty ON ty.user_type_id = c.user_type_id
                WHERE i.object_id = OBJECT_ID(N'dbo.TVA')
                  AND i.is_primary_key = 1";

            using var cmd = new SqlCommand(sql, conn, trans);
            using var reader = cmd.ExecuteReader();
            if (!reader.Read())
                throw new Exception("La table dbo.TVA doit avoir une clé primaire.");

            string columnName = Convert.ToString(reader["name"]) ?? "";
            string dataType = Convert.ToString(reader["DataType"]) ?? "";
            int keyColumnCount = Convert.ToInt32(reader["KeyColumnCount"]);

            if (keyColumnCount != 1)
                throw new Exception("La clé primaire de dbo.TVA doit contenir une seule colonne.");
            if (!string.Equals(dataType, "int", StringComparison.OrdinalIgnoreCase))
                throw new Exception("La clé primaire de dbo.TVA doit être de type INT pour être enregistrée dans TVAId.");

            return columnName;
        }

        public static string QuoteIdentifier(string identifier) =>
            "[" + identifier.Replace("]", "]]", StringComparison.Ordinal) + "]";
    }
}
