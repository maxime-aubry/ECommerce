using FastEndpoints;
using Microsoft.Extensions.Primitives;

namespace Catalog.API.Binding
{
    public sealed class NullableQueryRequestBinder<TRequest> : RequestBinder<TRequest>
        where TRequest : notnull
    {
        private readonly HashSet<string> _nullableFields;

        public NullableQueryRequestBinder(params string[] nullableFields)
        {
            ArgumentNullException.ThrowIfNull(nullableFields);
            _nullableFields = new HashSet<string>(nullableFields, StringComparer.OrdinalIgnoreCase);
        }

        public override ValueTask<TRequest> BindAsync(BinderContext context, CancellationToken cancellationToken)
        {
            return BindWithNullableFiltersAsync(context, context.HttpContext.Request.Query, cancellationToken);
        }

        private async ValueTask<TRequest> BindWithNullableFiltersAsync(
            BinderContext context,
            IQueryCollection originalQuery,
            CancellationToken cancellationToken)
        {
            try
            {
                // Treat empty/null text as omitted for the explicitly configured query fields.
                Dictionary<string, StringValues> store = originalQuery
                    .Where((KeyValuePair<string, StringValues> parameter) => !IsNullFilter(parameter.Key, parameter.Value.ToString()))
                    .ToDictionary(parameter => parameter.Key, parameter => parameter.Value, StringComparer.OrdinalIgnoreCase);
                context.HttpContext.Request.Query = new QueryCollection(store);

                return await base.BindAsync(context, cancellationToken);
            }
            finally
            {
                context.HttpContext.Request.Query = originalQuery;
            }
        }

        private bool IsNullFilter(string name, string value)
        {
            return _nullableFields.Contains(name) &&
                (string.IsNullOrWhiteSpace(value) || string.Equals(value, "null", StringComparison.OrdinalIgnoreCase));
        }
    }
}
