using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace SarisCC.AccesoDatos.Propiedades
{
    public static class DataTableConverter
    {
        //Nota de Edgardo: Creoque esta clase no se esta usando ya que consume toda la ram y al final no hace nada en este intento asi que weno eliminar en futuro 10/10/2025
        public static DataTable ToDataTable<T>(IEnumerable<T> items, params string[] propiedadesIncluidas)
        {
            var dt = new DataTable();
            if (items == null || !items.Any()) return dt;

            var tipo = typeof(T);
            var propiedades = propiedadesIncluidas.Any()
                ? tipo.GetProperties().Where(p => propiedadesIncluidas.Contains(p.Name)).ToList()
                : tipo.GetProperties().ToList();

            // Crear columnas
            foreach (var prop in propiedades)
            {
                var tipoProp = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
                dt.Columns.Add(prop.Name, tipoProp);
            }

            // Procesar en lotes de 1000 para evitar consumo excesivo de memoria
            const int batchSize = 1000;
            var itemList = items.ToList();
            for (int i = 0; i < itemList.Count; i += batchSize)
            {
                var batch = itemList.Skip(i).Take(batchSize);
                foreach (var item in batch)
                {
                    var valores = propiedades.Select(prop => prop.GetValue(item) ?? DBNull.Value).ToArray();
                    dt.Rows.Add(valores);
                }
                if (i % (batchSize * 10) == 0) GC.Collect(); // Forzar recolección de basura
            }

            return dt;
        }

        public static DataTable ToDataTable<T>(T item, params string[] propiedadesIncluidas)
        {
            return ToDataTable(new[] { item }, propiedadesIncluidas);
        }
    }

    public static class EnumerableExtensions
    {
        public static DataTable ToDataTable<T>(this IEnumerable<T> data)
        {
            var table = new DataTable(typeof(T).Name);
            var props = typeof(T).GetProperties()
                .Where(p =>
                    !typeof(System.Collections.IEnumerable).IsAssignableFrom(p.PropertyType)  // excluye listas
                    || p.PropertyType == typeof(string)) // pero permite string
                .ToArray();

            foreach (var prop in props)
            {
                var type = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
                table.Columns.Add(prop.Name, type);
            }

            foreach (var item in data)
            {
                var values = new object?[props.Length];
                for (int i = 0; i < props.Length; i++)
                    values[i] = props[i].GetValue(item, null) ?? DBNull.Value;
                table.Rows.Add(values);
            }

            return table;
        }
    }

}
