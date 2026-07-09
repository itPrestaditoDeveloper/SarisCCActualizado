using Microsoft.AspNetCore.Identity;
using SarisCC.AccesoDatos.Modelos;
using SarisCC.AccesoDatos.Modelos.Administracion;
using SarisCC.AccesoDatos.Tablas_Puras;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace SarisCC.AccesoDatos.Repositorio.Seguridad
{
    public class AspIdentityUsuariosRepository
    {
        private readonly UserManager<ApplicationUser> _users;

        public AspIdentityUsuariosRepository(UserManager<ApplicationUser> users)
        {
            _users = users;
        }
        public async Task<IEnumerable<UsuariosMaestroModel>> ListadoAsync()
        {
            var data = _users.Users.Select(u => new UsuariosMaestroModel
            {
                fcIdAspNetUser = u.Id,
                fcNombreCorto = u.UserName!,
                fcCorreo = u.Email,
                fcTelefonoMovil = u.PhoneNumber,
                //fbEmailConfirmed = u.EmailConfirmed,
                //fbLockoutEnabled = u.LockoutEnabled
            })
            .ToList();

            return await Task.FromResult(data);
        }

        public async Task<ApplicationUser?> ObtenerPorIDAsync(string fcIdAspNetUser)
        {
            return await _users.FindByIdAsync(fcIdAspNetUser);
        }

        // ===== Insertar =====
        public async Task<RespuestaModel<UsuariosMaestroModel>> InsertarAsync(UsuariosMaestroModel vm)
        {
            try
            {
                //if (string.IsNullOrWhiteSpace(vm.fcNombreCorto)) return BadRequest<UsuariosMaestroModel>("El nombre de usuario es obligatorio.");

                // Validar duplicados (por nombre)
                var existente = await _users.FindByNameAsync(vm.fcNombreCorto);
                if (existente != null) return BadRequest<UsuariosMaestroModel>("Ya existe un usuario con ese UserName.");

                var user = new ApplicationUser
                {
                    Id = Guid.NewGuid().ToString(),
                    UserName = vm.fcNombreCorto,
                    NormalizedUserName = vm.fcNombreCorto.ToUpperInvariant(),
                    Email = vm.fcCorreo,
                    NormalizedEmail = string.IsNullOrWhiteSpace(vm.fcCorreo) ? null : vm.fcCorreo.ToUpperInvariant(),
                    PhoneNumber = vm.fcTelefonoMovil,
                    EmailConfirmed = false,
                    LockoutEnabled = false
                };

                IdentityResult res;
                if (!string.IsNullOrWhiteSpace(vm.fcPassword)) res = await _users.CreateAsync(user, vm.fcPassword);
                else res = await _users.CreateAsync(user); // sin password (podrás mandar reset)

                if (!res.Succeeded) return ErrorIdentity<UsuariosMaestroModel>(res, "No se pudo crear el usuario.");

                var UsuarioNuevo = new UsuariosMaestroModel
                {
                    fcIdAspNetUser = user.Id,
                    fcNombreCorto = user.UserName,
                    fcCorreo = user.Email
                };
                return Ok("Usuario creado.", UsuarioNuevo);
            }
            catch (Exception ex)
            {
                return Error<UsuariosMaestroModel>(ex, "Error al crear usuario.");
            }
        }

        // ===== Actualizar =====
        public async Task<RespuestaModel> ActualizarAsync(UsuariosMaestroModel vm)
        {
            try
            {
                var user = await _users.FindByIdAsync(vm.fcIdAspNetUser);
                if (user == null) return NotFound<UsuariosMaestroModel>("Usuario no encontrado.");

                // Duplicado de username (otro Id)
                var otro = await _users.FindByNameAsync(vm.fcNombreCorto);
                if (otro != null && otro.Id != user.Id)
                    return BadRequest<UsuariosMaestroModel>("Ya existe otro usuario con ese UserName.");

                user.UserName = vm.fcNombreCorto;
                user.NormalizedUserName = vm.fcNombreCorto.ToUpperInvariant();
                user.Email = vm.fcCorreo;
                user.NormalizedEmail = string.IsNullOrWhiteSpace(vm.fcCorreo) ? null : vm.fcCorreo.ToUpperInvariant();
                user.PhoneNumber = vm.fcTelefonoMovil;
                user.LockoutEnabled = vm.fbLockoutEnabled;

                var res = await _users.UpdateAsync(user);
                if (!res.Succeeded)
                    return ErrorIdentity<UsuariosMaestroModel>(res, "No se pudo actualizar el usuario.");

                return Ok("Usuario actualizado.", new UsuariosMaestroModel {  fcIdAspNetUser = user.Id, fcNombreCorto = user.UserName, fcCorreo= user.Email });
            }
            catch (Exception ex)
            {
                return Error<UsuariosMaestroModel>(ex, "Error al actualizar usuario.");
            }
        }

        // ===== Eliminar =====
        public async Task<RespuestaModel> EliminarAsync(string fcIdAspNetUser)
        {
            try
            {
                var user = await _users.FindByIdAsync(fcIdAspNetUser);
                if (user == null) return NotFound<UsuariosMaestroModel>("Usuario no encontrado.");

                var res = await _users.DeleteAsync(user);
                if (!res.Succeeded)
                    return ErrorIdentity<UsuariosMaestroModel>(res, "No se pudo eliminar el usuario.");

                return Ok("Usuario eliminado.", new UsuariosMaestroModel { fcIdAspNetUser = fcIdAspNetUser });
            }
            catch (Exception ex)
            {
                return Error<UsuariosMaestroModel>(ex, "Error al eliminar usuario.");
            }
        }

        public async Task<RespuestaModel> CambiarContraseniaAsync(UsuariosMaestroModel model)
        {
            try
            {
                var user = await _users.FindByIdAsync(model.fcIdAspNetUser);
                if (user == null) return NotFound<UsuariosMaestroModel>("Usuario no encontrado.");
                IdentityResult res;
                if (string.IsNullOrWhiteSpace(model.fcPasswordActual))
                {
                    var token = await _users.GeneratePasswordResetTokenAsync(user);
                    res = await _users.ResetPasswordAsync(user, token, model.fcPasswordNueva);

                    if (res.Succeeded)
                    {
                        // Opcional: invalidar tokens/refresh, limpiar intentos fallidos
                        await _users.UpdateSecurityStampAsync(user);
                        await _users.ResetAccessFailedCountAsync(user);
                    }
                    

                }
                else
                {
                    // Usuario cambia su propia contraseña con la actual
                    res = await _users.ChangePasswordAsync(user, model.fcPasswordActual, model.fcPasswordNueva);
                }
                if (!res.Succeeded)
                    return ErrorIdentity<UsuariosMaestroModel>(res, "No se pudo cambiar la contraseña.");

                var UsuarioNuevo = new UsuariosMaestroModel
                {
                    fcIdAspNetUser = user.Id,
                    fcNombreCorto = user.UserName,
                    fcCorreo = user.Email
                };
                return Ok("Contraseña actualizada correctamente.", UsuarioNuevo);
                //FindByIdAsync(model.fcIdAspNetUser);
                //var user = new ApplicationUser
                //{
                //    Id = model.fcIdAspNetUser,
                //    UserName = model.fcNombreCorto,
                //    NormalizedUserName = model.fcNombreCorto.ToUpperInvariant(),
                //    Email = model.fcCorreo,
                //    NormalizedEmail = string.IsNullOrWhiteSpace(model.fcCorreo) ? null : model.fcCorreo.ToUpperInvariant(),
                //    PhoneNumber = model.fcTelefonoMovil,
                //    EmailConfirmed = false,
                //    LockoutEnabled = false
                //};
                //var token = await _users.GeneratePasswordResetTokenAsync(user);
                //var res = await _users.ResetPasswordAsync(user, token, model.fcPassword);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private static RespuestaModel<T> Ok<T>(string msg, T data) => new() { fiCodigo = 200, fcMensaje = msg, fbSucces = true, fjData = data != null ? JsonSerializer.Serialize(data) : null, ModeloData = data };
        private static RespuestaModel<T> BadRequest<T>(string msg) => new() { fiCodigo = 400, fcMensaje = msg, fbSucces = false };
        private static RespuestaModel<T> NotFound<T>(string msg) => new() { fiCodigo = 404, fcMensaje = msg, fbSucces = false };
        private static RespuestaModel<T> Error<T>(Exception ex, string msg) => new() { fiCodigo = 500, fcMensaje = $"{msg} {ex.Message}", fbSucces = false };
        private static RespuestaModel<T> ErrorIdentity<T>(IdentityResult r, string msg)
        {

            var errores = string.Join("; ", r.Errors.Select(TraducirIdentityError));
            return new RespuestaModel<T> { fiCodigo = 400, fcMensaje = $"{msg} {errores}", fbSucces = false };

            //return new() { fiCodigo = 500, fcMensaje = $"{msg} {(string.Join("; ", r.Errors.Select(e => e.Description)))}", fbSucces = false };
        }


        ///  para traducir los errores del Identity, algunos... no todos XD        
        private static string TraducirIdentityError(IdentityError e)
        {
            return e.Code switch
            {
                // Genéricos / Concurrencia / Tokens
                "DefaultError" => "Se produjo un error.",
                "ConcurrencyFailure" => "Error de concurrencia: el registro fue modificado por otro proceso.",
                "PasswordMismatch" => "La contraseña es incorrecta.",
                "InvalidToken" => "El token es inválido o ha expirado.",

                // Logins externos / asociaciones
                "LoginAlreadyAssociated" => "El inicio de sesión externo ya está asociado a otro usuario.",
                "UserAlreadyHasLogin" => "El usuario ya tiene un inicio de sesión con este proveedor.",

                // Usuario
                "InvalidUserName" => "El nombre de usuario no es válido.",
                "DuplicateUserName" => "El nombre de usuario ya está en uso.",
                "InvalidEmail" => "El correo electrónico no es válido.",
                "DuplicateEmail" => "Ya existe un usuario con ese correo electrónico.",
                "UserAlreadyHasPassword" => "El usuario ya tiene una contraseña establecida.",
                "UserLockoutNotEnabled" => "El bloqueo (lockout) no está habilitado para este usuario.",

                // Rol
                "InvalidRoleName" => "El nombre del rol no es válido.",
                "DuplicateRoleName" => "Ya existe un rol con ese nombre.",
                "UserAlreadyInRole" => "El usuario ya pertenece a ese rol.",
                "UserNotInRole" => "El usuario no pertenece a ese rol.",

                // 2FA / Códigos de recuperación / Autenticador
                "InvalidTwoFactorToken" => "El código de verificación de dos factores es inválido.",
                "InvalidAuthenticatorCode" => "El código del autenticador es inválido.",
                "RecoveryCodeRedemptionFailed" => "El código de recuperación no es válido o ya fue utilizado.",

                // Reglas de contraseña
                "PasswordTooShort" => "La contraseña es demasiado corta.",
                "PasswordRequiresNonAlphanumeric" => "La contraseña debe contener al menos un carácter no alfanumérico.",
                "PasswordRequiresDigit" => "La contraseña debe contener al menos un dígito (0-9).",
                "PasswordRequiresLower" => "La contraseña debe contener al menos una letra minúscula (a-z).",
                "PasswordRequiresUpper" => "La contraseña debe contener al menos una letra mayúscula (A-Z).",
                "PasswordRequiresUniqueChars" => "La contraseña debe contener más caracteres únicos.",
                "PasswordRequiresLetter" => "La contraseña debe contener al menos una letra.", // Algunas versiones usan esta clave

                // Fallback: si aparece un código no contemplado, usa la descripción original
                _ => e.Description
            };
        }
    }
}
