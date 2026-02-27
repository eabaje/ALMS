using ALMS.Core.Interfaces.IUnitOfWork;
using ALMS.Infrastructure.DbContexts;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json;

namespace ALMS.Infrastructure.Helper
{
    public static class DynamicListSQL
    {

        private static string _connectionString = string.Empty;

        private static IUnitOfWork _unitOfWork;
       
        // Configure from Program.cs
        public static void Configure(IConfiguration config, IUnitOfWork unitOfWork)
        {
            _connectionString = config.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string not found!");
            _unitOfWork = _unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }


        public static DataTable ToDataTable<T>(this IList<T> data)
        {
            PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(typeof(T));
            DataTable table = new DataTable();
            foreach (PropertyDescriptor prop in properties)
            {
                table.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
            }

            foreach (T item in data)
            {
                DataRow row = table.NewRow();
                foreach (PropertyDescriptor prop in properties)
                {
                    // Dictionary<string, object> dict = new Dictionary<string, object>();

                    row[prop.Name] = prop.GetValue(item) ?? DBNull.Value;

                }
                table.Rows.Add(row);
            }
            return table;
        }


        private static List<T> ConvertDataTable<T>(DataTable dt)
        {



            List<T> data = new List<T>();
            foreach (DataRow row in dt.Rows)
            {
                T item = GetItem<T>(row);
                data.Add(item);
            }
            return data;
        }

        private static T GetItem<T>(DataRow dr)
        {
            Type temp = typeof(T);
            T obj = Activator.CreateInstance<T>();

            foreach (DataColumn column in dr.Table.Columns)
            {
                foreach (PropertyInfo pro in temp.GetProperties())
                {
                    if (pro.Name == column.ColumnName)
                        pro.SetValue(obj, dr[column.ColumnName], null);
                    else
                        continue;
                }
            }
            return obj;
        }


        public static List<dynamic> ToDynamic(this DataTable dt)
        {
            var dynamicDt = new List<dynamic>();
            foreach (DataRow row in dt.Rows)
            {
                dynamic dyn = new ExpandoObject();
                dynamicDt.Add(dyn);
                foreach (DataColumn column in dt.Columns)
                {
                    var dic = (IDictionary<string, object>)dyn;
                    dic[column.ColumnName] = row[column];
                }
            }
            return dynamicDt;
        }




        /// <summary>
        /// Executes a parameterized SQL query and returns an IEnumerable of dynamic objects.
        /// </summary>
        public static async Task<IEnumerable<dynamic>> ExecuteDynamicListAsync(
            
            string sql,
            Dictionary<string, object>? parameters = null
            )
        {
            var db = _unitOfWork.Context; // Use DbContext directly from UnitOfWork
            await using var connection = (NpgsqlConnection)db.Database.GetDbConnection();

            if (connection.State != ConnectionState.Open)
                await connection.OpenAsync();

            await using var command = new NpgsqlCommand(sql, connection);

            if (parameters != null)
            {
                foreach (var param in parameters)
                {
                    command.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                }
            }

            var results = new List<dynamic>();

            await using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                IDictionary<string, object> row = new ExpandoObject();
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    row[reader.GetName(i)] = await reader.IsDBNullAsync(i) ? null : reader.GetValue(i);
                }
                results.Add(row);
            }

            return results;
        }

        /// <summary>
        /// Executes SQL and returns a DataTable (for flexible legacy data handling).
        /// </summary>
        public static async Task<DataTable> ExecuteDataTableAsync(
            
            string sql,
            Dictionary<string, object>? parameters = null)
        {
            var db = _unitOfWork.Context;
            await using var connection = (NpgsqlConnection)db.Database.GetDbConnection();

            if (connection.State != ConnectionState.Open)
                await connection.OpenAsync();

            await using var command = new NpgsqlCommand(sql, connection);

            if (parameters != null)
            {
                foreach (var param in parameters)
                    command.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
            }

            var dataTable = new DataTable();
            // Use synchronous using because NpgsqlDataAdapter is not async
            using (var adapter = new NpgsqlDataAdapter(command))
            {
                adapter.Fill(dataTable);
            }
           // await using var reader = await command.ExecuteReaderAsync();
          
          //  dataTable.Load(reader);
            ;

            return dataTable;
        }

        /// <summary>
        /// Converts a SQL query to JSON directly.
        /// </summary>
        public static async Task<string> ExecuteToJsonAsync(
            string sql,
            Dictionary<string, object>? parameters = null,
            string? displayItem = null)
        {
            var dataTable = await ExecuteDataTableAsync( sql, parameters);

            if (dataTable.Rows.Count == 0)
                return "0";

            var list = new List<Dictionary<string, object>>();
            foreach (DataRow row in dataTable.Rows)
            {
                var dict = new Dictionary<string, object>();
                foreach (DataColumn col in dataTable.Columns)
                {
                    dict[col.ColumnName] = row[col];
                }
                list.Add(dict);
            }

            return JsonSerializer.Serialize(list, new JsonSerializerOptions
            {
                WriteIndented = false
            });
        }

        /// <summary>
        /// Executes a SQL query that returns a single comma-separated string (e.g., for chart labels).
        /// </summary>
        public static async Task<string> ExecuteGraphSqlAsync(
           
            string sql,
            Dictionary<string, object>? parameters = null)
        {
            var dataTable = await ExecuteDataTableAsync(sql, parameters);

            var values = dataTable.AsEnumerable()
                .Select(row => row[0]?.ToString() ?? string.Empty)
                .ToArray();

            return string.Join(",", values);
        }

        /// <summary>
        /// Executes a SQL scalar (single-value) query.
        /// </summary>
        public static async Task<object?> ExecuteScalarAsync(
            
            string sql,
            Dictionary<string, object>? parameters = null)
        {
            var db = _unitOfWork.Context;
            await using var connection = (NpgsqlConnection)db.Database.GetDbConnection();

            if (connection.State != ConnectionState.Open)
                await connection.OpenAsync();

            await using var command = new NpgsqlCommand(sql, connection);

            if (parameters != null)
            {
                foreach (var param in parameters)
                    command.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
            }

            return await command.ExecuteScalarAsync();
        }

        public static async Task<object?> RunSqlToDatatableAsync(string sql)
        {
            var db = _unitOfWork.Context;
            await using var connection = (NpgsqlConnection)db.Database.GetDbConnection();

            if (connection.State != ConnectionState.Open)
                await connection.OpenAsync();

            await using var command = new NpgsqlCommand(sql, connection);


            var dataTable = new DataTable();
            // Use synchronous using because NpgsqlDataAdapter is not async
            using (var adapter = new NpgsqlDataAdapter(command))
            {
                adapter.Fill(dataTable);
            }
            // await using var reader = await command.ExecuteReaderAsync();

            //  dataTable.Load(reader);
            ;

            return dataTable;
        }
        public static async Task<string?> RunSqlAsync(string sql)
        {
            var db = _unitOfWork.Context;
            await using var connection = (NpgsqlConnection)db.Database.GetDbConnection();

            if (connection.State != ConnectionState.Open)
                await connection.OpenAsync();

            await using var command = new NpgsqlCommand(sql, connection);

          
            var result = await command.ExecuteScalarAsync();

            return result?.ToString();
        }

        public static async Task<string> RunSQLAsync(string sql, IConfiguration configuration)
        {
            var db = _unitOfWork.Context;
            await using var connection = (NpgsqlConnection)db.Database.GetDbConnection();

            if (connection.State != ConnectionState.Open)
                await connection.OpenAsync();

            await using var command = new NpgsqlCommand(sql, connection);


            var result = await command.ExecuteScalarAsync();

            return result?.ToString() ?? string.Empty;
        }

        public static string getDisplayName(string item, string fieldName)
        {
            string displayName = "";
            //  string binPath = System.IO.Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "bin\\QHSEv1Data.dll");
            //var parentFolder = Path.GetDirectoryName(System.Reflection.Assembly.GetEntryAssembly().Location);



            //// Load the DLL using the absolute path
            //Assembly testAssembly = Assembly.LoadFile(absolutePath);

            //   Assembly testAssembly = Assembly.LoadFile(binPath);


            //  Type type = testAssembly.GetType(item,true);
            Type type = Type.GetType(item, true);
            object o = Activator.CreateInstance(type);

            var memInfo = type.GetMember(fieldName);

            //var type = item.GetType();
            //var memInfo = type.GetMember(fieldName); // your member
            //var displayName = "";
            try
            {
                displayName = DynamicListSQL.GetAttributeDisplayNames(memInfo[0]);


            }
            catch (Exception)
            {
                displayName = fieldName;

            }
            return displayName;



        }


        public static string TryGetDisplayName(PropertyInfo propertyInfo)
        {
            string result = null;
            try
            {
                object[] attrs = propertyInfo.GetCustomAttributes(typeof(DisplayAttribute), true);
                if (attrs.Any())
                    result = ((DisplayAttribute)attrs[0]).Name;
            }
            catch (Exception)
            {
                //eat the exception
            }
            return result;
        }



        public static string GetDisplayNames(object value)
        {
            FieldInfo field = value.GetType().GetField("company_name", BindingFlags.Instance | BindingFlags.NonPublic);
            //FieldInfo fi = obj.GetType().GetField(fieldName, (BindingFlags.Instance
            //                 | (BindingFlags.Public | BindingFlags.NonPublic)));
            //if (field == null)
            //    return String.Empty;

            object[] attribs = field.GetCustomAttributes(typeof(DisplayAttribute), true);
            if (attribs.Length == 0)
                return null;
            return (attribs[0] as DisplayNameAttribute).DisplayName;
        }
        public static string GetMetaDisplayName(PropertyInfo property)
        {
            var atts = property.DeclaringType.GetCustomAttributes(
                typeof(MetadataTypeAttribute), true);
            if (atts.Length == 0)
                return null;

            var metaAttr = atts[0] as MetadataTypeAttribute;
            var metaProperty =
                metaAttr.MetadataClassType.GetProperty(property.Name);
            if (metaProperty == null)
                return null;
            return GetAttributeDisplayName(metaProperty);
        }
        public static string GetAttributeDisplayNames(MemberInfo m)
        {
            var atts = m.GetCustomAttributes(
                typeof(DisplayNameAttribute), true);
            if (atts.Length == 0)
                return null;
            return (atts[0] as DisplayNameAttribute).DisplayName;
        }

        public static string GetAttributeDisplayName(PropertyInfo property)
        {
            var atts = property.GetCustomAttributes(
                typeof(DisplayNameAttribute), true);
            if (atts.Length == 0)
                return null;
            return (atts[0] as DisplayNameAttribute).DisplayName;
        }


        public static String GetDisplayName(Type type, PropertyInfo info, bool hasMetaDataAttribute)
        {
            if (!hasMetaDataAttribute)
            {
                object[] attributes = info.GetCustomAttributes(typeof(DisplayNameAttribute), false);
                if (attributes != null && attributes.Length > 0)
                {
                    var displayName = (DisplayNameAttribute)attributes[0];
                    return displayName.DisplayName;
                }
                return info.Name;
            }
            PropertyDescriptor propDesc = TypeDescriptor.GetProperties(type).Find(info.Name, true);
            DisplayNameAttribute displayAttribute =
                propDesc.Attributes.OfType<DisplayNameAttribute>().FirstOrDefault();
            return displayAttribute != null ? displayAttribute.DisplayName : null;
        }
    }

    public static class ObjectToDictionaryHelper
    {
        public static IDictionary<string, object> ToDictionary(this object source)
        {
            return source.ToDictionary<object>();
        }

        public static IDictionary<string, T> ToDictionary<T>(this object source)
        {
            if (source == null)
                ThrowExceptionWhenSourceArgumentIsNull();

            var dictionary = new Dictionary<string, T>();
            foreach (PropertyDescriptor property in TypeDescriptor.GetProperties(source))
                AddPropertyToDictionary<T>(property, source, dictionary);

            return dictionary;
        }

        private static void AddPropertyToDictionary<T>(PropertyDescriptor property, object source, Dictionary<string, T> dictionary)
        {
            object value = property.GetValue(source);
            if (IsOfType<T>(value))
                dictionary.Add(property.Name, (T)value);
        }

        private static bool IsOfType<T>(object value)
        {
            return value is T;
        }

        private static void ThrowExceptionWhenSourceArgumentIsNull()
        {
            throw new ArgumentNullException("source", "Unable to convert object to a dictionary. The source object is null.");
        }
    }
}
