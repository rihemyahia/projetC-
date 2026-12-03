
using System;
using System.Linq;

namespace Model
{
    public sealed class Role
    {
        public string Code { get; }
        public string DisplayName { get; }

        private Role(string code, string displayName)
        {
            Code = code;
            DisplayName = displayName;
        }

        public static readonly Role Admin =
            new("Admin", "Administrateur");

        public static readonly Role GestionnaireStock =
            new("GestionnaireStock", "Gestionnaire de stock");

        public static readonly Role Caissier =
            new("Caissier", "Caissier");

        // Roles that exist in the application
        public static readonly Role[] All =
        {
            Admin,
            GestionnaireStock,
            Caissier
        };

        // Roles an administrator can assign
        public static readonly Role[] Assignable =
        {
            Caissier,
            GestionnaireStock
        };

        public bool IsAdmin => Equals(Admin);

        public static bool IsAssignable(Role? role) =>
            role != null && Assignable.Contains(role);

        public static Role? FromCode(string? code) =>
            string.IsNullOrWhiteSpace(code)
                ? null
                : All.FirstOrDefault(r =>
                    string.Equals(
                        r.Code,
                        code,
                        StringComparison.OrdinalIgnoreCase));

        public override string ToString() => Code;

        public override bool Equals(object? obj) =>
            obj is Role other &&
            string.Equals(
                Code,
                other.Code,
                StringComparison.OrdinalIgnoreCase);

        public override int GetHashCode() =>
            Code.ToLowerInvariant().GetHashCode();
    }
}
