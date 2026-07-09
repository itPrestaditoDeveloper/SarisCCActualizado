using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace SarisCC.AccesoDatos.Modelos
{
    public class RespuestaModel
    {
        public int fiCodigo { get; set; }
        public string? fcMensaje { get; set; }
        public string? fjData { get; set; }
        public string? Data { get => fjData; }
        public bool fbSucces { get; set; }

        public T? Modelo<T>()
        {
            if (string.IsNullOrWhiteSpace(fjData))
                return default;

            try
            {
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                // Caso cuando el JSON viene escapado dentro de comillas
                if (fjData.StartsWith("\"") && fjData.EndsWith("\""))
                {
                    fjData = JsonSerializer.Deserialize<string>(fjData, options);
                }

                return JsonSerializer.Deserialize<T>(fjData, options);
            }
            catch (JsonException ex)
            {
                Console.WriteLine("Error al deserializar fjData: " + ex.Message);
                Console.WriteLine("Contenido fjData: " + fjData);
                return default;
            }
        }
    }
    public class RespuestaModel<T> : RespuestaModel
    {
        public T? ModeloData { get; set; }
    }
}
