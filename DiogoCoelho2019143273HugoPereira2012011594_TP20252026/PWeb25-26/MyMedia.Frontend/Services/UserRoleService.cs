using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;

namespace MyMedia.Frontend.Services
{
    public class UserRoleService : IDisposable
    {
        private readonly AuthenticationStateProvider _authProvider;
        private ClaimsPrincipal _currentUser = new ClaimsPrincipal();
        public event Action? RolesChanged;

        public UserRoleService(AuthenticationStateProvider authProvider)
        {
            _authProvider = authProvider;
            _authProvider.AuthenticationStateChanged += OnAuthStateChanged;
        }

        private async void OnAuthStateChanged(Task<AuthenticationState> task)
        {
            var state = await task;
            _currentUser = state.User;
            RolesChanged?.Invoke();
        }

        

        public bool IsAdmin() => _currentUser.IsInRole("Admin");
        public bool HasRole(string role) => _currentUser.IsInRole(role);

        public List<string> GetRoles() => _currentUser.Claims
            .Where(c => c.Type == ClaimTypes.Role)
            .Select(c => c.Value)
            .ToList();

        public void OnRolesChanged() => RolesChanged?.Invoke();

        public void Dispose()
        {
            _authProvider.AuthenticationStateChanged -= OnAuthStateChanged;
        }






































        //public List<string> Roles { get; private set; } = new List<string>();
        //public event Action? RolesChanged;

        //public void SetRoles(IEnumerable<string> roles)
        //{
        //    Roles = roles.ToList();
        //    //foreach (var role in Roles)
        //    //{
        //    //    Console.WriteLine(role);
        //    //}
        //    RolesChanged?.Invoke();
        //}
        //public List<string> getRoles()
        //{
        //    return Roles;
        //}
        //public bool IsAdmin()
        //{
        //    //Console.WriteLine("Checking if user is admin...");
        //    //Console.WriteLine($"Current roles: {string.Join(", ", Roles)}");
        //    //Console.WriteLine($"IsAdmin result: {Roles.Contains("Admin")}");
        //    return Roles.Contains("Admin");
        //}

        //public void ClearRoles()
        //{
        //    Roles.Clear();
        //    RolesChanged?.Invoke(); // notifica os componentes
        //}
    }
}
