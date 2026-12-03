
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using Model;

namespace projetGestionVente.Controller
{
    public class InventaireController
    {
        // =====================================================
        // GET PRODUCTS FOR A NEW INVENTORY
        // =====================================================
        public List<LigneInventaire> GetProduitsInventaire()
        {
            List<LigneInventaire> lignes = new List<LigneInventaire>();

            using (SqlConnection conn = Connexion.GetConnection())
            {
                conn.Open();

                string query = @"
                    SELECT Reference, Quantite
                    FROM Produit
                    ORDER BY Designation";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lignes.Add(new LigneInventaire
                        {
                            ProduitRef = reader["Reference"].ToString() ?? "",
                            StockTheorique = Convert.ToInt32(reader["Quantite"]),
                            StockReel = Convert.ToInt32(reader["Quantite"])
                        });
                    }
                }
            }

            return lignes;
        }

        // =====================================================
        // GET INVENTORY HISTORY
        // =====================================================
        public List<Inventaire> GetAllInventaires()
        {
            List<Inventaire> inventaires = new List<Inventaire>();

            using (SqlConnection conn = Connexion.GetConnection())
            {
                conn.Open();

                string query = @"
                    SELECT Id, DateInventaire, Utilisateur, Statut
                    FROM Inventaire
                    ORDER BY Id DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        inventaires.Add(new Inventaire
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            DateInventaire = Convert.ToDateTime(reader["DateInventaire"]),
                            Utilisateur = reader["Utilisateur"].ToString() ?? "",
                            Statut = reader["Statut"].ToString() ?? "En cours"
                        });
                    }
                }
            }

            return inventaires;
        }

        // =====================================================
        // GET THE LINES OF A SELECTED INVENTORY
        // =====================================================
        public List<LigneInventaire> GetLignesInventaire(int inventaireId)
        {
            List<LigneInventaire> lignes = new List<LigneInventaire>();

            using (SqlConnection conn = Connexion.GetConnection())
            {
                conn.Open();

                string query = @"
                    SELECT Id, InventaireId, ProduitRef,
                           StockTheorique, StockReel
                    FROM LigneInventaire
                    WHERE InventaireId = @InventaireId
                    ORDER BY Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@InventaireId", inventaireId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lignes.Add(new LigneInventaire
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                InventaireId = Convert.ToInt32(reader["InventaireId"]),
                                ProduitRef = reader["ProduitRef"].ToString() ?? "",
                                StockTheorique = Convert.ToInt32(reader["StockTheorique"]),
                                StockReel = Convert.ToInt32(reader["StockReel"])
                            });
                        }
                    }
                }
            }

            return lignes;
        }

        // =====================================================
        // CREATE A NEW INVENTORY
        // =====================================================
        public int CreerInventaire(Inventaire inventaire)
        {
            if (inventaire.Lignes == null || inventaire.Lignes.Count == 0)
                throw new Exception("L'inventaire ne contient aucun produit.");

            using (SqlConnection conn = Connexion.GetConnection())
            {
                conn.Open();

                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        int nouvelId;

                        string queryInventaire = @"
                            INSERT INTO Inventaire
                                (DateInventaire, Utilisateur, Statut)
                            OUTPUT INSERTED.Id
                            VALUES
                                (@DateInventaire, @Utilisateur, 'En cours')";

                        using (SqlCommand cmd = new SqlCommand(
                            queryInventaire, conn, trans))
                        {
                            cmd.Parameters.AddWithValue(
                                "@DateInventaire", inventaire.DateInventaire);

                            cmd.Parameters.AddWithValue(
                                "@Utilisateur", inventaire.Utilisateur);

                            nouvelId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        string queryLigne = @"
                            INSERT INTO LigneInventaire
                                (InventaireId, ProduitRef, StockTheorique, StockReel)
                            VALUES
                                (@InventaireId, @ProduitRef, @StockTheorique, @StockReel)";

                        foreach (LigneInventaire ligne in inventaire.Lignes)
                        {
                            if (ligne.StockReel < 0)
                                throw new Exception(
                                    "Le stock réel ne peut pas être négatif.");

                            using (SqlCommand cmd = new SqlCommand(
                                queryLigne, conn, trans))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@InventaireId", nouvelId);

                                cmd.Parameters.AddWithValue(
                                    "@ProduitRef", ligne.ProduitRef);

                                cmd.Parameters.AddWithValue(
                                    "@StockTheorique", ligne.StockTheorique);

                                cmd.Parameters.AddWithValue(
                                    "@StockReel", ligne.StockReel);

                                cmd.ExecuteNonQuery();
                            }
                        }

                        trans.Commit();

                        return nouvelId;
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
        }

        // =====================================================
        // MODIFY AN EXISTING INVENTORY
        // =====================================================
        public void ModifierInventaire(
            int inventaireId,
            List<LigneInventaire> lignes)
        {
            if (lignes == null || lignes.Count == 0)
                throw new Exception("Aucune ligne à enregistrer.");

            using (SqlConnection conn = Connexion.GetConnection())
            {
                conn.Open();

                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Check inventory status
                        string checkQuery = @"
                            SELECT Statut
                            FROM Inventaire WITH (UPDLOCK, HOLDLOCK)
                            WHERE Id = @Id";

                        string? statut;

                        using (SqlCommand cmd = new SqlCommand(
                            checkQuery, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@Id", inventaireId);

                            statut = cmd.ExecuteScalar()?.ToString();
                        }

                        if (statut == null)
                            throw new Exception("Inventaire introuvable.");

                        if (statut != "En cours")
                            throw new Exception(
                                "Seul un inventaire en cours peut être modifié.");

                        // 2. Update real stock for each product
                        string updateQuery = @"
                            UPDATE LigneInventaire
                            SET StockReel = @StockReel
                            WHERE InventaireId = @InventaireId
                              AND ProduitRef = @ProduitRef";

                        foreach (LigneInventaire ligne in lignes)
                        {
                            if (ligne.StockReel < 0)
                                throw new Exception(
                                    "Le stock réel ne peut pas être négatif.");

                            using (SqlCommand cmd = new SqlCommand(
                                updateQuery, conn, trans))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@StockReel", ligne.StockReel);

                                cmd.Parameters.AddWithValue(
                                    "@InventaireId", inventaireId);

                                cmd.Parameters.AddWithValue(
                                    "@ProduitRef", ligne.ProduitRef);

                                int result = cmd.ExecuteNonQuery();

                                if (result == 0)
                                {
                                    throw new Exception(
                                        "Produit introuvable dans cet inventaire : " +
                                        ligne.ProduitRef);
                                }
                            }
                        }

                        trans.Commit();
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
        }

        // Correct a validated count in place. The saved count is adjusted by
        // the delta from its previous value, so the original approval is never
        // applied a second time to product stock.
        public void CorrigerInventaireValide(
            int inventaireId,
            List<LigneInventaire> lignes,
            string utilisateur)
        {
            if (lignes == null || lignes.Count == 0)
                throw new Exception("Aucune ligne à enregistrer.");

            using (SqlConnection conn = Connexion.GetConnection())
            {
                conn.Open();
                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        string checkQuery = @"
                            SELECT Statut
                            FROM Inventaire WITH (UPDLOCK, HOLDLOCK)
                            WHERE Id = @Id";

                        string? statut;
                        using (SqlCommand cmd = new SqlCommand(checkQuery, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@Id", inventaireId);
                            statut = cmd.ExecuteScalar()?.ToString();
                        }

                        if (statut == null)
                            throw new Exception("Inventaire introuvable.");
                        if (statut != "Validé")
                            throw new Exception("Seul un inventaire validé peut être corrigé avec cette opération.");

                        var mouvementController = new MouvementStockController();
                        foreach (LigneInventaire ligne in lignes)
                        {
                            if (ligne.StockReel < 0)
                                throw new Exception("Le stock réel ne peut pas être négatif.");

                            int ancienStockReel;
                            string selectQuery = @"
                                SELECT StockReel
                                FROM LigneInventaire WITH (UPDLOCK, HOLDLOCK)
                                WHERE InventaireId = @InventaireId
                                  AND ProduitRef = @ProduitRef";

                            using (SqlCommand cmd = new SqlCommand(selectQuery, conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@InventaireId", inventaireId);
                                cmd.Parameters.AddWithValue("@ProduitRef", ligne.ProduitRef);
                                object? result = cmd.ExecuteScalar();
                                if (result == null)
                                    throw new Exception("Produit introuvable dans cet inventaire : " + ligne.ProduitRef);
                                ancienStockReel = Convert.ToInt32(result);
                            }

                            int difference = ligne.StockReel - ancienStockReel;
                            if (difference != 0)
                            {
                                decimal prixAchat = GetPrixAchat(ligne.ProduitRef, conn, trans);
                                mouvementController.EnregistrerMouvement(
                                    ligne.ProduitRef,
                                    difference > 0 ? "Entree" : "Sortie",
                                    Math.Abs(difference),
                                    prixAchat,
                                    utilisateur,
                                    conn,
                                    trans);
                            }

                            string updateQuery = @"
                                UPDATE LigneInventaire
                                SET StockReel = @StockReel
                                WHERE InventaireId = @InventaireId
                                  AND ProduitRef = @ProduitRef";
                            using (SqlCommand cmd = new SqlCommand(updateQuery, conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@StockReel", ligne.StockReel);
                                cmd.Parameters.AddWithValue("@InventaireId", inventaireId);
                                cmd.Parameters.AddWithValue("@ProduitRef", ligne.ProduitRef);
                                if (cmd.ExecuteNonQuery() == 0)
                                    throw new Exception("Produit introuvable dans cet inventaire : " + ligne.ProduitRef);
                            }
                        }

                        trans.Commit();
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
        }

        // =====================================================
        // VALIDATE INVENTORY
        // =====================================================
        public void ValiderInventaire(int inventaireId, string utilisateur)
        {
            using (SqlConnection conn = Connexion.GetConnection())
            {
                conn.Open();

                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Check inventory status
                        string statut = "";

                        string queryStatut = @"
                            SELECT Statut
                            FROM Inventaire WITH (UPDLOCK, HOLDLOCK)
                            WHERE Id = @Id";

                        using (SqlCommand cmd = new SqlCommand(
                            queryStatut, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@Id", inventaireId);

                            object? result = cmd.ExecuteScalar();

                            if (result == null)
                                throw new Exception("Inventaire introuvable.");

                            statut = result.ToString() ?? "";
                        }

                        if (statut != "En attente de validation")
                            throw new Exception(
                                "Cet inventaire n'est pas en attente de validation.");

                        // 2. Get inventory lines
                        List<LigneInventaire> lignes =
                            new List<LigneInventaire>();

                        string queryLignes = @"
                            SELECT ProduitRef, StockTheorique, StockReel
                            FROM LigneInventaire
                            WHERE InventaireId = @InventaireId";

                        using (SqlCommand cmd = new SqlCommand(
                            queryLignes, conn, trans))
                        {
                            cmd.Parameters.AddWithValue(
                                "@InventaireId", inventaireId);

                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    lignes.Add(new LigneInventaire
                                    {
                                        ProduitRef = reader["ProduitRef"].ToString() ?? "",
                                        StockTheorique = Convert.ToInt32(
                                            reader["StockTheorique"]),
                                        StockReel = Convert.ToInt32(
                                            reader["StockReel"])
                                    });
                                }
                            }
                        }

                        // 3. Apply stock differences
                        MouvementStockController mouvementController =
                            new MouvementStockController();

                        foreach (LigneInventaire ligne in lignes)
                        {
                            int stockActuel;

                            string queryStock = @"
                                SELECT Quantite
                                FROM Produit
                                WHERE Reference = @Reference";

                            using (SqlCommand cmd = new SqlCommand(
                                queryStock, conn, trans))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@Reference", ligne.ProduitRef);

                                object? result = cmd.ExecuteScalar();

                                if (result == null)
                                    throw new Exception(
                                        "Produit introuvable : " + ligne.ProduitRef);

                                stockActuel = Convert.ToInt32(result);
                            }

                            // Prevent applying an old inventory
                            // if stock changed after it was counted.
                            if (stockActuel != ligne.StockTheorique)
                            {
                                throw new Exception(
                                    "Le stock du produit " + ligne.ProduitRef +
                                    " a changé depuis le début de l'inventaire. " +
                                    "Stock actuel : " + stockActuel +
                                    ", stock théorique enregistré : " +
                                    ligne.StockTheorique +
                                    ". Veuillez refaire l'inventaire.");
                            }

                            int difference =
                                ligne.StockReel - ligne.StockTheorique;

                            if (difference > 0)
                            {
                                decimal prixAchat = GetPrixAchat(
                                    ligne.ProduitRef, conn, trans);

                                mouvementController.EnregistrerMouvement(
                                    ligne.ProduitRef,
                                    "Entree",
                                    difference,
                                    prixAchat,
                                    utilisateur,
                                    conn,
                                    trans);
                            }
                            else if (difference < 0)
                            {
                                decimal prixAchat = GetPrixAchat(
                                    ligne.ProduitRef, conn, trans);

                                mouvementController.EnregistrerMouvement(
                                    ligne.ProduitRef,
                                    "Sortie",
                                    Math.Abs(difference),
                                    prixAchat,
                                    utilisateur,
                                    conn,
                                    trans);
                            }
                        }

                        // 4. Mark inventory as validated
                        string updateStatut = @"
                            UPDATE Inventaire
                            SET Statut = 'Validé'
                            WHERE Id = @Id";

                        using (SqlCommand cmd = new SqlCommand(
                            updateStatut, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@Id", inventaireId);
                            cmd.ExecuteNonQuery();
                        }

                        trans.Commit();
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
        }

        // =====================================================
        // REQUEST INVENTORY VALIDATION
        // =====================================================
        public void DemanderValidationInventaire(int inventaireId)
        {
            using (SqlConnection conn = Connexion.GetConnection())
            {
                conn.Open();

                string query = @"
                    UPDATE Inventaire
                    SET Statut = 'En attente de validation'
                    WHERE Id = @Id
                    AND Statut = 'En cours'";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", inventaireId);

                    int result = cmd.ExecuteNonQuery();

                    if (result == 0)
                        throw new Exception(
                            "Impossible de demander la validation. " +
                            "L'inventaire est introuvable ou n'est plus en cours.");
                }
            }
        }

        // =====================================================
        // GET PRODUCT PURCHASE PRICE
        // =====================================================
        private decimal GetPrixAchat(
            string reference,
            SqlConnection conn,
            SqlTransaction trans)
        {
            string query = @"
                SELECT PrixAchat
                FROM Produit
                WHERE Reference = @Reference";

            using (SqlCommand cmd = new SqlCommand(query, conn, trans))
            {
                cmd.Parameters.AddWithValue("@Reference", reference);

                object? result = cmd.ExecuteScalar();

                if (result == null)
                    throw new Exception("Prix d'achat introuvable.");

                return Convert.ToDecimal(result);
            }
        }
    }
}
