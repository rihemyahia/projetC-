
using Microsoft.Data.SqlClient;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace projetGestionVente.Controller
{
    public class BonEntreeController
    {
        private string GenererNumeroBonEntree(
    SqlConnection conn,
    SqlTransaction trans,
    DateTime dateDoc)
        {
            string prefix = "BE-" + dateDoc.ToString("yyyy-MM-dd") + "-";

            string sql = @"
        SELECT ISNULL(
            MAX(TRY_CONVERT(INT,
                SUBSTRING(Numero, LEN(@prefix) + 1, 20)
            )), 0) + 1
        FROM BonEntree WITH (UPDLOCK, HOLDLOCK)
        WHERE Numero LIKE @pattern";

            using (SqlCommand cmd = new SqlCommand(sql, conn, trans))
            {
                cmd.Parameters.AddWithValue("@prefix", prefix);
                cmd.Parameters.AddWithValue("@pattern", prefix + "%");

                int prochainNumero = Convert.ToInt32(cmd.ExecuteScalar());

                return prefix + prochainNumero.ToString("D3");
            }
        }
        // =====================================================
        // 1. GET PURCHASE ORDERS THAT STILL HAVE PRODUCTS
        // =====================================================
        public List<BonAchat> GetBonsAchatDisponibles()
        {
            List<BonAchat> bons = new List<BonAchat>();

            string sqlBons = @"
                SELECT b.Id, b.Numero, b.DateAchat,
                       b.FournisseurId, f.Nom AS NomFournisseur,
                       b.Utilisateur, b.Statut
                FROM BonAchat b
                LEFT JOIN Fournisseur f ON b.FournisseurId = f.Id
                WHERE b.Statut <> 'Annulé'
                ORDER BY b.DateAchat DESC";

            DataTable dtBons = Connexion.Rdd(sqlBons);

            foreach (DataRow row in dtBons.Rows)
            {
                BonAchat bon = new BonAchat
                {
                    Id = Convert.ToInt32(row["Id"]),
                    Numero = row["Numero"].ToString() ?? "",
                    DateAchat = Convert.ToDateTime(row["DateAchat"]),
                    FournisseurId = Convert.ToInt32(row["FournisseurId"]),
                    NomFournisseur = row["NomFournisseur"]?.ToString() ?? "",
                    Utilisateur = row["Utilisateur"]?.ToString() ?? "",
                    Statut = row["Statut"]?.ToString() ?? "En attente",
                    Lignes = new List<LigneBonAchat>()
                };

                // Get ordered quantities and subtract quantities
                // already received for this purchase order.
                string sqlLignes = @"
                    SELECT
                        l.ProduitRef,
                        SUM(l.Quantite) AS QuantiteCommandee,
                        SUM(l.Quantite * l.PrixAchat) /
                            NULLIF(SUM(l.Quantite), 0) AS PrixAchat,
                        ISNULL(r.QuantiteRecue, 0) AS QuantiteRecue
                    FROM LigneBonAchat l
                    LEFT JOIN
                    (
                        SELECT le.ProduitRef, SUM(le.Quantite) AS QuantiteRecue
                        FROM LigneBonEntree le
                        INNER JOIN BonEntree be
                            ON be.Id = le.BonEntreeId
                        WHERE be.BonAchatId = @id
                        GROUP BY le.ProduitRef
                    ) r ON r.ProduitRef = l.ProduitRef
                    WHERE l.NumeroBon = @num
                    GROUP BY l.ProduitRef, r.QuantiteRecue
                    HAVING SUM(l.Quantite) > ISNULL(r.QuantiteRecue, 0)";

                DataTable dtLignes = Connexion.Rdd(
                    sqlLignes,
                    new SqlParameter("@id", bon.Id),
                    new SqlParameter("@num", bon.Numero)
                );

                foreach (DataRow ligneRow in dtLignes.Rows)
                {
                    int commandee = Convert.ToInt32(
                        ligneRow["QuantiteCommandee"]
                    );

                    int recue = Convert.ToInt32(
                        ligneRow["QuantiteRecue"]
                    );

                    bon.Lignes.Add(new LigneBonAchat
                    {
                        ProduitRef = ligneRow["ProduitRef"].ToString() ?? "",

                        // Quantite represents the REMAINING quantity.
                        Quantite = commandee - recue,

                        PrixAchat = Convert.ToDecimal(ligneRow["PrixAchat"])
                    });
                }

                // Don't display orders that are completely received.
                if (bon.Lignes.Count > 0)
                {
                    bons.Add(bon);
                }
            }

            return bons;
        }

        // =====================================================
        // 2. CREATE A RECEPTION (BON D'ENTREE)
        // =====================================================
        public void CreerBonEntree(BonEntree bon)
        {
            if (bon.Lignes == null || bon.Lignes.Count == 0)
                throw new Exception("Ajoutez au moins un produit à réceptionner.");

            // Combine duplicate product references so that a user
            // cannot bypass the remaining-quantity validation.
            var lignesGroupees = bon.Lignes
                .GroupBy(l => l.ProduitRef)
                .Select(g => new LigneBonEntree
                {
                    ProduitRef = g.Key,
                    Quantite = g.Sum(l => l.Quantite),
                    PrixUnitaire = g.Last().PrixUnitaire
                })
                .ToList();

            using (SqlConnection conn = Connexion.GetConnection())
            {
                conn.Open();

                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        // -----------------------------------------
                        // A. Verify the purchase order
                        // -----------------------------------------
                        string sqlBonAchat = @"
                            SELECT b.Numero, b.Statut, f.Nom
                            FROM BonAchat b
                            INNER JOIN Fournisseur f
                                ON f.Id = b.FournisseurId
                            WHERE b.Id = @id";

                        string numeroAchat = "";
                        string statutAchat = "";
                        string fournisseur = "";

                        using (SqlCommand cmd = new SqlCommand(
                            sqlBonAchat, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@id", bon.BonAchatId);

                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (!reader.Read())
                                    throw new Exception("Bon d'achat introuvable.");

                                numeroAchat = reader["Numero"].ToString() ?? "";
                                statutAchat = reader["Statut"].ToString() ?? "";
                                fournisseur = reader["Nom"].ToString() ?? "";
                            }
                        }

                        if (statutAchat == "Annulé")
                            throw new Exception("Ce bon d'achat est annulé.");

                        // -----------------------------------------
                        // B. Validate received quantities
                        // -----------------------------------------
                        foreach (var ligne in lignesGroupees)
                        {
                            if (ligne.Quantite <= 0)
                                throw new Exception(
                                    "La quantité réceptionnée doit être supérieure à zéro."
                                );

                            if (ligne.PrixUnitaire < 0)
                                throw new Exception(
                                    "Le prix unitaire ne peut pas être négatif."
                                );

                            int quantiteCommandee = 0;
                            int quantiteDejaRecue = 0;

                            string sqlQuantites = @"
                                SELECT
                                    ISNULL(
                                        (SELECT SUM(Quantite)
                                         FROM LigneBonAchat
                                         WHERE NumeroBon = @num
                                         AND ProduitRef = @ref), 0
                                    ) AS Commandee,

                                    ISNULL(
                                        (SELECT SUM(le.Quantite)
                                         FROM LigneBonEntree le
                                         INNER JOIN BonEntree be
                                             ON be.Id = le.BonEntreeId
                                         WHERE be.BonAchatId = @id
                                         AND le.ProduitRef = @ref), 0
                                    ) AS Recue";

                            using (SqlCommand cmd = new SqlCommand(
                                sqlQuantites, conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@num", numeroAchat);
                                cmd.Parameters.AddWithValue("@ref", ligne.ProduitRef);
                                cmd.Parameters.AddWithValue("@id", bon.BonAchatId);

                                using (SqlDataReader reader = cmd.ExecuteReader())
                                {
                                    if (reader.Read())
                                    {
                                        quantiteCommandee =
                                            Convert.ToInt32(reader["Commandee"]);

                                        quantiteDejaRecue =
                                            Convert.ToInt32(reader["Recue"]);
                                    }
                                }
                            }

                            if (quantiteCommandee == 0)
                            {
                                throw new Exception(
                                    "Le produit " + ligne.ProduitRef +
                                    " ne figure pas dans ce bon d'achat."
                                );
                            }

                            int reste = quantiteCommandee - quantiteDejaRecue;

                            if (ligne.Quantite > reste)
                            {
                                throw new Exception(
                                    "Quantité trop élevée pour le produit " +
                                    ligne.ProduitRef +
                                    ". Quantité restante à recevoir : " + reste
                                );
                            }
                        }
                        DateTime dateReception =
    bon.DateDoc == DateTime.MinValue
        ? DateTime.Now
        : bon.DateDoc;

                        bon.Numero = GenererNumeroBonEntree(
                            conn,
                            trans,
                            dateReception
                        );
                        // -----------------------------------------
                        // C. Insert BonEntree header
                        // -----------------------------------------
                        string sqlEntree = @"
                            INSERT INTO BonEntree
                                (Numero, BonAchatId, Fournisseur,
                                 DateDoc, Utilisateur, Statut)
                            OUTPUT INSERTED.Id
                            VALUES
                                (@num, @achatId, @fournisseur,
                                 @date, @user, @statut)";

                        int bonEntreeId;

                        using (SqlCommand cmd = new SqlCommand(
                            sqlEntree, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@num", bon.Numero);
                            cmd.Parameters.AddWithValue("@achatId", bon.BonAchatId);
                            cmd.Parameters.AddWithValue("@fournisseur", fournisseur);
                            cmd.Parameters.AddWithValue("@date", dateReception);
                            cmd.Parameters.AddWithValue("@user", bon.Utilisateur);
                            cmd.Parameters.AddWithValue("@statut", "Reçu");

                            bonEntreeId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // -----------------------------------------
                        // D. Insert lines and update stock
                        // -----------------------------------------
                        MouvementStockController stockCtrl =
                            new MouvementStockController();

                        foreach (var ligne in lignesGroupees)
                        {
                            string sqlLigne = @"
                                INSERT INTO LigneBonEntree
                                    (BonEntreeId, ProduitRef, Quantite, PrixUnitaire)
                                VALUES
                                    (@id, @ref, @qte, @prix)";

                            using (SqlCommand cmd = new SqlCommand(
                                sqlLigne, conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@id", bonEntreeId);
                                cmd.Parameters.AddWithValue("@ref", ligne.ProduitRef);
                                cmd.Parameters.AddWithValue("@qte", ligne.Quantite);
                                cmd.Parameters.AddWithValue("@prix", ligne.PrixUnitaire);

                                cmd.ExecuteNonQuery();
                            }

                            // Stock increases ONLY for the quantity received.
                            // CMP is recalculated by MouvementStockController.
                            stockCtrl.EnregistrerMouvement(
                                ligne.ProduitRef,
                                "Entree",
                                ligne.Quantite,
                                ligne.PrixUnitaire,
                                bon.Utilisateur,
                                conn,
                                trans
                            );
                        }

                        // -----------------------------------------
                        // E. Update purchase order status
                        // -----------------------------------------
                        string sqlStatut = @"
                            UPDATE BonAchat
                            SET Statut =
                                CASE
                                    WHEN EXISTS
                                    (
                                        SELECT 1
                                        FROM LigneBonAchat l
                                        WHERE l.NumeroBon = @num
                                        GROUP BY l.ProduitRef
                                        HAVING SUM(l.Quantite) >
                                        ISNULL(
                                            (
                                                SELECT SUM(le.Quantite)
                                                FROM LigneBonEntree le
                                                INNER JOIN BonEntree be
                                                    ON be.Id = le.BonEntreeId
                                                WHERE be.BonAchatId = @id
                                                AND le.ProduitRef = l.ProduitRef
                                            ), 0
                                        )
                                    )
                                    THEN
                                        CASE
                                            WHEN EXISTS
                                            (
                                                SELECT 1
                                                FROM BonEntree
                                                WHERE BonAchatId = @id
                                            )
                                            THEN 'Partiellement reçu'
                                            ELSE 'En attente'
                                        END
                                    ELSE 'Reçu'
                                END
                            WHERE Id = @id";

                        using (SqlCommand cmd = new SqlCommand(
                            sqlStatut, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@num", numeroAchat);
                            cmd.Parameters.AddWithValue("@id", bon.BonAchatId);
                            cmd.ExecuteNonQuery();
                        }

                        trans.Commit();
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();

                        throw new Exception(
                            "Erreur lors de la réception : " + ex.Message
                        );
                    }
                }
            }
        }
    }
}
