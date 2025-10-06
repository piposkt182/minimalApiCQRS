using Application.Abstractions.DispatcherQuery.Interfaz;

namespace Application.Abstractions.DispatcherQuery
{
    public class QueryDispatcher : IQueryDispatcher
    {
        private readonly IServiceProvider _serviceProvider;

        public QueryDispatcher(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public async Task<TResult> DispatchAsync<TResult>(IQuery<TResult> query, CancellationToken cancellationToken = default)
        {
            var handlerType = typeof(IQueryHandler<,>)
                .MakeGenericType(query.GetType(), typeof(TResult));

            var handler = _serviceProvider.GetService(handlerType);

            if (handler == null)
                throw new InvalidOperationException($"No handler registered for {query.GetType().Name}");

            return await (Task<TResult>)handlerType
                .GetMethod("HandleAsync")!
                .Invoke(handler, new object[] { query, cancellationToken })!;
        }
    }
}
