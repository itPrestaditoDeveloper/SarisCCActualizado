using Microsoft.AspNetCore.Identity;
using Newtonsoft.Json;
using SarisCC.AccesoDatos.Modelos;
using SarisCC.AccesoDatos.Modelos.Seguridad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace SarisCC.AccesoDatos.Repositorio.Seguridad
{
    public class RolesRepository
    {
        private readonly RoleManager<IdentityRole> _roles;
        public RolesRepository(RoleManager<IdentityRole> roles)
        {
            _roles = roles;
        }

        public async Task<IEnumerable<RolViewModel>> ListadoAsync()
        {
            /*
                no me gusta hacerlo de esta forma pero es la unica manera de tener la nomenclatura que me gusta seguir de los "f" 
                para saber el tipo de dato en concreto Edgardito 2025-08-27
             */
            var list = _roles.Roles.Select(r => new RolViewModel
            {
                fcIdRol = r.Id,
                fcNombreRol = r.Name!
            });

            return await Task.FromResult(list.ToList());
        }
        public async Task<RolViewModel?> ObtenerPorIDAsync(string fcIdRol)
        {
            var role = await _roles.FindByIdAsync(fcIdRol);
            var claims = await _roles.GetClaimsAsync(role);
            var permisos = claims.Select(c => new PermisosModel { fcRoleId = fcIdRol, fcTipo = c.Type, fcValor = c.Value });
            return role == null ? null : new RolViewModel { fcIdRol = role.Id, fcNombreRol = role.Name!, fjPermisos = JsonConvert.SerializeObject(permisos) };
        }

        public async Task<RespuestaModel<RolViewModel>> InsertarAsync(string fcNombreRol)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(fcNombreRol))
                    return BadRequest<RolViewModel>("El nombre del rol es obligatorio.");

                if (await _roles.RoleExistsAsync(fcNombreRol))
                    return BadRequest<RolViewModel>("Ya existe un rol con ese nombre.");

                var role = new IdentityRole { Name = fcNombreRol, NormalizedName = fcNombreRol.ToUpperInvariant() };
                var result = await _roles.CreateAsync(role);

                if (!result.Succeeded)
                    return ErrorIdentity<RolViewModel>(result, "No se pudo crear el rol.");

                var rol = new RolViewModel {
                    fcIdRol = role.Id,
                    fcNombreRol = role.Name
                };
                return Ok("Rol creado exitosamente.", rol);
            }
            catch (Exception ex)
            {
                return Error<RolViewModel>(ex, "Error al crear el rol.");
            }
        }

        public async Task<RespuestaModel> ActualizarAsync(string fcIdRol, string fcNombreRol)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(fcIdRol)) return BadRequest<RolViewModel>("fcIdRol es obligatorio.");
                if (string.IsNullOrWhiteSpace(fcNombreRol)) return BadRequest<RolViewModel>("El nombre del rol es obligatorio.");

                var role = await _roles.FindByIdAsync(fcIdRol);
                if (role == null) return NotFound<RolViewModel>("Rol no encontrado.");

                // Validar duplicado por nombre (distinto ID)
                var yaExiste = await _roles.FindByNameAsync(fcNombreRol);
                if (yaExiste != null && yaExiste.Id != fcIdRol)
                    return BadRequest<RolViewModel>("Ya existe otro rol con ese nombre.");

                role.Name = fcNombreRol;
                role.NormalizedName = fcNombreRol.ToUpperInvariant();

                var result = await _roles.UpdateAsync(role);
                if (!result.Succeeded)
                    return ErrorIdentity<RolViewModel>(result, "No se pudo actualizar el rol.");

                return Ok("Rol actualizado exitosamente.", new { role.Id, role.Name });
            }
            catch (Exception ex)
            {
                return Error<RolViewModel>(ex, "Error al actualizar el rol.");
            }
        }

        public async Task<RespuestaModel> EliminarAsync(string fcIdRol)
        {
            try
            {
                var role = await _roles.FindByIdAsync(fcIdRol);
                if (role == null) return NotFound<RolViewModel>("Rol no encontrado.");

                var result = await _roles.DeleteAsync(role);
                if (!result.Succeeded)
                    return ErrorIdentity<RolViewModel>(result, "No se pudo eliminar el rol.");

                return Ok("Rol eliminado correctamente.", new { role.Id });
            }
            catch (Exception ex)
            {
                return Error<RolViewModel>(ex, "Error al eliminar el rol.");
            }
        }

        // === Claims (permisos) por Rol ===
        public async Task<IEnumerable<RolClaimViewModel>> ListarClaimsAsync(string fcIdRol)
        {
            var role = await _roles.FindByIdAsync(fcIdRol);
            if (role == null) return Enumerable.Empty<RolClaimViewModel>();

            var claims = await _roles.GetClaimsAsync(role);
            return claims.Select(c => new RolClaimViewModel { fcIdRol = fcIdRol, fcTipo = c.Type, fcValor = c.Value });
        }

        //public async Task<RespuestaModel> AgregarClaimAsync(string fcIdRol, string fcTipo, string fcValor)
        //{
        //    try
        //    {
        //        var role = await _roles.FindByIdAsync(fcIdRol);
        //        if (role == null) return NotFound<RolViewModel>("Rol no encontrado.");

        //        var result = await _roles.AddClaimAsync(role, new Claim(fcTipo, fcValor));
        //        if (!result.Succeeded)
        //            return ErrorIdentity<RolViewModel>(result, "No se pudo agregar el permiso al rol.");

        //        return Ok<RolViewModel>("Permiso agregado al rol.");
        //    }
        //    catch (Exception ex)
        //    {
        //        return Error<RolViewModel>(ex, "Error al agregar permiso al rol.");
        //    }
        //}

        //public async Task<RespuestaModel> QuitarClaimAsync(string fcIdRol, string fcTipo, string fcValor)
        //{
        //    try
        //    {
        //        var role = await _roles.FindByIdAsync(fcIdRol);
        //        if (role == null) return NotFound("Rol no encontrado.");

        //        var result = await _roles.RemoveClaimAsync(role, new Claim(fcTipo, fcValor));
        //        if (!result.Succeeded)
        //            return ErrorIdentity(result, "No se pudo quitar el permiso del rol.");

        //        return Ok("Permiso quitado del rol.");
        //    }
        //    catch (Exception ex)
        //    {
        //        return Error(ex, "Error al quitar permiso del rol.");
        //    }
        //}

        // Helpers de respuesta
        private static RespuestaModel<T> Ok<T>(string msg, T data ) => new() { fiCodigo = 200, fcMensaje = msg, fbSucces = true, fjData = data != null ? JsonConvert.SerializeObject(data) : null, ModeloData = data };
        private static RespuestaModel<T> BadRequest<T>(string msg) => new() { fiCodigo = 400, fcMensaje = msg, fbSucces = false };
        private static RespuestaModel<T> NotFound<T>(string msg) => new() { fiCodigo = 404, fcMensaje = msg, fbSucces = false };
        private static RespuestaModel<T> Error<T>(Exception ex, string msg) => new() { fiCodigo = 500, fcMensaje = $"{msg} {ex.Message}", fbSucces = false };
        private static RespuestaModel<T> ErrorIdentity<T>(IdentityResult r, string msg) =>
            new() { fiCodigo = 500, fcMensaje = $"{msg} {(string.Join("; ", r.Errors.Select(e => e.Description)))}", fbSucces = false };

    }
}
