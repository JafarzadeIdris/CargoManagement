using System.Linq.Expressions;

namespace CargoManagement.Persistence.Filtering
{
    public static class FilterExpressionBuilder
    {
        public static Expression<Func<TModel, bool>> Build<TModel, TFilter>(TFilter filter)
            where TModel : class
            where TFilter : class
        {
            if (filter == null)
                throw new ArgumentNullException(nameof(filter));

            var modelParam = Expression.Parameter(typeof(TModel), "x");
            Expression? expressionBody = null;

            foreach (var filterProp in typeof(TFilter).GetProperties())
            {
                var value = filterProp.GetValue(filter);

                if (value == null)
                    continue;

                if (value is string str && string.IsNullOrWhiteSpace(str))
                    continue;

                var modelProp = typeof(TModel).GetProperty(filterProp.Name);
                if (modelProp == null)
                    continue;

                var left = Expression.Property(modelParam, modelProp);
                Expression comparison;

                if (modelProp.PropertyType == typeof(string))
                {
                    var filterText = ((string)value).Trim();
                    if (string.IsNullOrWhiteSpace(filterText))
                        continue;

                    var notNull = Expression.NotEqual(
                        left,
                        Expression.Constant(null, typeof(string))
                    );

                    var toLowerMethod = typeof(string)
                        .GetMethod(nameof(string.ToLower), Type.EmptyTypes)!;
                    var leftToLower = Expression.Call(left, toLowerMethod);

                    var rightToLower = Expression.Constant(
                        filterText.ToLower(),
                        typeof(string)
                    );

                    var containsMethod = typeof(string)
                        .GetMethod(nameof(string.Contains), new[] { typeof(string) })!;

                    var contains = Expression.Call(leftToLower, containsMethod, rightToLower);

                    comparison = Expression.AndAlso(notNull, contains);
                }
                else if (modelProp.PropertyType == typeof(DateTime?) || modelProp.PropertyType == typeof(DateTime))
                {
                    var dt = (DateTime)value;
                    dt = dt.Kind switch
                    {
                        DateTimeKind.Utc => dt,
                        DateTimeKind.Local => dt.ToUniversalTime(),
                        _ => DateTime.SpecifyKind(dt, DateTimeKind.Utc)
                    };

                    var start = dt.Date;
                    var end = start.AddDays(1);

                    var ge = Expression.GreaterThanOrEqual(
                        left,
                        Expression.Constant((DateTime?)start, typeof(DateTime?))
                    );
                    var lt = Expression.LessThan(
                        left,
                        Expression.Constant((DateTime?)end, typeof(DateTime?))
                    );

                    comparison = Expression.AndAlso(ge, lt);
                }
                else
                    {
                    var right = Expression.Constant(value, modelProp.PropertyType);
                    comparison = Expression.Equal(left, right);
                }

                expressionBody = expressionBody == null
                    ? comparison
                    : Expression.AndAlso(expressionBody, comparison);
            }

            if (expressionBody == null)
            {
                return Expression.Lambda<Func<TModel, bool>>(
                    Expression.Constant(true),
                    modelParam
                );
            }

            return Expression.Lambda<Func<TModel, bool>>(expressionBody, modelParam);
        }
    }
}
