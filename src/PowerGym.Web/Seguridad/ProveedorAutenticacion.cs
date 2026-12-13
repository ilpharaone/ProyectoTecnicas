using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components.Authorization;

namespace PowerGym.Web.Seguridad
{
    public class ProveedorAutenticacion : AuthenticationStateProvider
    {
        private readonly ServicioSesion _sesion;

        public ProveedorAutenticacion(ServicioSesion sesion)
        {
            _sesion = sesion;
        }

        public override Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            return Task.FromResult(new AuthenticationState(CrearUsuario()));
        }

        public void NotificarCambio()
        {
            NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
        }

        private ClaimsPrincipal CrearUsuario()
        {
            if (!_sesion.HaIniciado)
                return new ClaimsPrincipal(new ClaimsIdentity());   // anónimo

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, _sesion.Persona.NombreUsuario),
                new Claim(ClaimTypes.NameIdentifier, _sesion.Persona.Id.ToString()),
                new Claim(ClaimTypes.Role, _sesion.Rol)   // con esto funciona [Authorize(Roles = "...")]
            };
            // El texto "PowerGym" hace que la identidad cuente como autenticada.
            return new ClaimsPrincipal(new ClaimsIdentity(claims, "PowerGym"));
        }
    }
}
