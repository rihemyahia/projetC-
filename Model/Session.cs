using Model;

namespace projetGestionVente
{
    public static class Session
    {
        public static Utilisateur? CurrentUser { get; set; }

        public static bool HasRole(Role role) =>
            CurrentUser?.Role is not null && CurrentUser.Role.Equals(role);

        public static bool IsAdmin => HasRole(Role.Admin);
        public static bool IsGestionnaireStock => HasRole(Role.GestionnaireStock);
        public static bool IsCaissier => HasRole(Role.Caissier);
    }
}