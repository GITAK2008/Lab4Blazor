using GraphQL;
using GraphQL.Client.Http;

namespace Lab4Blazor.DataAccess
{
    /// <summary>
    /// Общая логика отправки запросов в GraphQL API (HotChocolate) через GraphQL.Client.
    /// </summary>
    public abstract class GraphQlServiceBase
    {
        private readonly GraphQLHttpClient _client;

        protected GraphQlServiceBase(GraphQLHttpClient client)
        {
            _client = client;
        }

        protected Task<T> SendQueryAsync<T>(GraphQLRequest request, CancellationToken cancellationToken = default)
            where T : class
            => ExecuteAsync(() => _client.SendQueryAsync<T>(request, cancellationToken), cancellationToken);

        protected Task<T> SendMutationAsync<T>(GraphQLRequest request, CancellationToken cancellationToken = default)
            where T : class
            => ExecuteAsync(() => _client.SendMutationAsync<T>(request, cancellationToken), cancellationToken);

        private static async Task<T> ExecuteAsync<T>(Func<Task<GraphQLResponse<T>>> send, CancellationToken cancellationToken)
            where T : class
        {
            try
            {
                var response = await send();

                if (response.Errors is { Length: > 0 })
                {
                    var messages = string.Join("; ", response.Errors.Select(e => e.Message));
                    throw new InvalidOperationException($"Ошибка GraphQL API: {messages}");
                }

                return response.Data ?? throw new InvalidOperationException("GraphQL API вернул пустой ответ.");
            }
            catch (GraphQLHttpRequestException ex)
            {
                throw new InvalidOperationException($"GraphQL API вернул HTTP-ошибку: {ex.Message}", ex);
            }
            catch (HttpRequestException ex)
            {
                throw new InvalidOperationException($"Не удалось подключиться к GraphQL API: {ex.Message}", ex);
            }
            catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
            {
                throw new InvalidOperationException("Превышено время ожидания ответа GraphQL API.", ex);
            }
        }
    }
}
