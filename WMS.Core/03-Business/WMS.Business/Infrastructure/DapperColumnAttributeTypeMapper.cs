using Dapper;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;

namespace WMS.Business.Infrastructure;

/// <summary>
/// Custom Type Mapper สำหรับให้ Dapper รู้จัก [Column] attribute
/// ใช้ map property names กับ database column names
/// </summary>
public class DapperColumnAttributeTypeMapper : SqlMapper.ITypeMap
{
    private readonly Type _type;

    public DapperColumnAttributeTypeMapper(Type type)
    {
        _type = type ?? throw new ArgumentNullException(nameof(type));
    }

    public ConstructorInfo? FindConstructor(string[] names, Type[] types)
    {
        return _type.GetConstructors().FirstOrDefault();
    }

    public ConstructorInfo? FindExplicitConstructor()
    {
        return _type.GetConstructors().FirstOrDefault();
    }

    public SqlMapper.IMemberMap? GetConstructorParameter(ConstructorInfo constructor, string columnName)
    {
        // Return null เพราะไม่ใช้ constructor injection
        return null;
    }

    public SqlMapper.IMemberMap? GetMember(string columnName)
    {
        var properties = _type.GetProperties(BindingFlags.Public | BindingFlags.Instance);
        
        // ลองหา property ที่มี [Column] attribute ตรงกับ columnName
        var property = properties.FirstOrDefault(p =>
        {
            var columnAttr = p.GetCustomAttribute<ColumnAttribute>();
            return columnAttr != null && string.Equals(columnAttr.Name, columnName, StringComparison.OrdinalIgnoreCase);
        });

        // ถ้าไม่เจอ ลอง match แบบ case-insensitive ธรรมดา
        property ??= properties.FirstOrDefault(p => string.Equals(p.Name, columnName, StringComparison.OrdinalIgnoreCase));

        return property != null ? new SimpleMemberMap(columnName, property) : null;
    }

    /// <summary>
    /// Simple implementation of IMemberMap
    /// </summary>
    private class SimpleMemberMap : SqlMapper.IMemberMap
    {
        private readonly PropertyInfo _property;

        public SimpleMemberMap(string columnName, PropertyInfo property)
        {
            ColumnName = columnName;
            _property = property;
            Member = property;
            MemberType = property.PropertyType;
        }

        public string ColumnName { get; }
        public Type MemberType { get; }
        public PropertyInfo Property => _property;
        public FieldInfo? Field => null;
        public ParameterInfo? Parameter => null;
        public MemberInfo Member { get; }
    }
}
