using System.Reflection;
using System.Text;

public static class OrderByQueryBuilder
{
    public static string CreateOrderQuery<T>(
        string? orderByQueryString)
    {
        if (string.IsNullOrWhiteSpace(orderByQueryString))
            return string.Empty;

        var orderParams = orderByQueryString
            .Trim()
            .Split(',', StringSplitOptions.RemoveEmptyEntries);

        var propertyInfos = typeof(T).GetProperties(
            BindingFlags.Public | BindingFlags.Instance
        );

        var orderQueryBuilder = new StringBuilder();

        foreach (var param in orderParams)
        {
            var trimmedParam = param.Trim();

            if (string.IsNullOrWhiteSpace(trimmedParam))
                continue;

            var propertyName = trimmedParam
                .Split(
                    ' ',
                    StringSplitOptions.RemoveEmptyEntries
                )
                .First();

            var objectProperty = propertyInfos.FirstOrDefault(
                property => property.Name.Equals(
                    propertyName,
                    StringComparison.InvariantCultureIgnoreCase
                )
            );

            if (objectProperty is null)
                continue;

            var direction = trimmedParam.EndsWith(
                " desc",
                StringComparison.InvariantCultureIgnoreCase
            )
                ? "descending"
                : "ascending";

            orderQueryBuilder.Append(
                $"{objectProperty.Name} {direction}, "
            );
        }

        return orderQueryBuilder
            .ToString()
            .TrimEnd(',', ' ');
    }
}