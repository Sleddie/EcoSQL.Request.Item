using Dapper;
using System.Collections.Generic;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;

namespace EcoSQL.Request
{
    /// <summary>Provides static and extension methods for querying items collections from a database.</summary>
    public static class SelectItemCollection
    {
        /// <summary>Selects a collection of items from the database.</summary>
        /// <typeparam name="TItem">Type of the items in the collection.</typeparam>
        /// <param name="dbProviderFactory">The database provider factory.</param>
        /// <param name="connectionString">Connection string.</param>
        /// <param name="queryText">SQL query text.</param>
        /// <param name="resultCollectionInfoUnit">Query execution information unit.</param>
        /// <param name="commandTimeout">Query command timeout.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <param name="queryAdditionalInfo">Additional query information.</param>
        /// <returns>True if the collection was obtained successfully.</returns>
        public static bool SelectCollection<TItem>(
            this DbProviderFactory dbProviderFactory,
            string connectionString,
            string queryText,
            ResultCollectionUnit<TItem> resultCollectionInfoUnit,
            int commandTimeout,
            CancellationToken cancellationToken,
            string? queryAdditionalInfo = null)
        {
            return Select.SelectData(
                dbProviderFactory.QueryCollection<TItem>,
                connectionString,
                queryText,
                resultCollectionInfoUnit,
                commandTimeout,
                cancellationToken,
                queryAdditionalInfo: queryAdditionalInfo);
        }

        /// <summary>Selects a collection of items from the database.</summary>
        /// <typeparam name="TItem">Type of the items in the collection.</typeparam>
        /// <param name="dbProviderFactory">The database provider factory.</param>
        /// <param name="connectionString">Connection string.</param>
        /// <param name="queryInfo">Query information.</param>
        /// <param name="resultCollectionInfoUnit">Query execution information unit.</param>
        /// <param name="queryAdditionalInfo">Additional query information.</param>
        /// <returns>True if the collection was obtained successfully.</returns>
        public static bool SelectCollection<TItem>(
            this DbProviderFactory dbProviderFactory,
            string connectionString,
            QueryInfo queryInfo,
            ResultCollectionUnit<TItem> resultCollectionInfoUnit,
            string? queryAdditionalInfo = null)
        {
            if (!queryInfo.IsValid(resultCollectionInfoUnit))
                return false;

            return dbProviderFactory.SelectCollection(
                connectionString,
                queryInfo.Text,
                resultCollectionInfoUnit,
                queryInfo.CommandTimeout,
                queryInfo.CancellationToken ?? CancellationToken.None,
                queryAdditionalInfo: queryAdditionalInfo);
        }

        /// <summary>Asynchronously selects a collection of items from the database.</summary>
        /// <typeparam name="TItem">Type of the items in the collection.</typeparam>
        /// <param name="dbProviderFactory">The database provider factory.</param>
        /// <param name="connectionString">Connection string.</param>
        /// <param name="queryText">SQL query text.</param>
        /// <param name="resultCollectionInfoUnit">Query execution information unit.</param>
        /// <param name="commandTimeout">Query command timeout.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <param name="queryAdditionalInfo">Additional query information.</param>
        /// <returns>True if the collection was obtained successfully.</returns>
        public static async Task<bool> SelectCollectionAsync<TItem>(
            this DbProviderFactory dbProviderFactory,
            string connectionString,
            string queryText,
            ResultCollectionUnit<TItem> resultCollectionInfoUnit,
            int commandTimeout,
            CancellationToken cancellationToken,
            string? queryAdditionalInfo = null)
        {
            return await Select.SelectDataAsync(
                dbProviderFactory.QueryCollectionAsync<TItem>,
                connectionString,
                queryText,
                resultCollectionInfoUnit,
                commandTimeout,
                cancellationToken,
                queryAdditionalInfo: queryAdditionalInfo);
        }

        /// <summary>Asynchronously selects a collection of items from the database.</summary>
        /// <typeparam name="TItem">Type of the items in the collection.</typeparam>
        /// <param name="dbProviderFactory">The database provider factory.</param>
        /// <param name="connectionString">Connection string.</param>
        /// <param name="queryInfo">Query information.</param>
        /// <param name="resultCollectionInfoUnit">Query execution information unit.</param>
        /// <param name="queryAdditionalInfo">Additional query information.</param>
        /// <returns>True if the collection was obtained successfully.</returns>
        public static async Task<bool> SelectCollectionAsync<TItem>(
            this DbProviderFactory dbProviderFactory,
            string connectionString,
            QueryInfo queryInfo,
            ResultCollectionUnit<TItem> resultCollectionInfoUnit,
            string? queryAdditionalInfo = null)
        {
            if (!queryInfo.IsValid(resultCollectionInfoUnit))
                return false;

            return await dbProviderFactory.SelectCollectionAsync(
                connectionString,
                queryInfo.Text,
                resultCollectionInfoUnit,
                queryInfo.CommandTimeout,
                queryInfo.CancellationToken ?? CancellationToken.None,
                queryAdditionalInfo: queryAdditionalInfo);
        }

        /// <summary>Queries a collection of items from the database.</summary>
        /// <remarks>This method can be used as a <see cref="QueryData{T}"/> delegate
        /// with a <see cref="ICollection{T}"/> return type.</remarks>
        /// <typeparam name="TItem">Type of the items in the collection.</typeparam>
        /// <param name="dbProviderFactory">The database provider factory.</param>
        /// <param name="connectionString">Connection string.</param>
        /// <param name="queryText">SQL query text.</param>
        /// <param name="commandTimeout">Command timeout.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The queried collection of items, or null if the operation failed.</returns>
        public static ICollection<TItem>? QueryCollection<TItem>(
            this DbProviderFactory dbProviderFactory,
            string connectionString,
            string queryText,
            int commandTimeout,
            CancellationToken cancellationToken)
        {
            using DbConnection? connection = dbProviderFactory.CreateConnection();

            if (connection is null)
                return null;

            connection.ConnectionString = connectionString;
            cancellationToken.ThrowIfCancellationRequested();
            var command = new CommandDefinition(
                queryText,
                commandTimeout: commandTimeout,
                cancellationToken: cancellationToken);
            var resultCollection = connection.Query<TItem>(command);
            return resultCollection.AsList();
        }

        /// <summary>Asynchronously queries a collection of items from the database.</summary>
        /// <remarks>This method can be used as a <see cref="QueryDataAsync{T}"/> delegate
        /// with a <see cref="ICollection{T}"/> return type.</remarks>
        /// <typeparam name="TItem">Type of the items in the collection.</typeparam>
        /// <param name="dbProviderFactory">The database provider factory.</param>
        /// <param name="connectionString">Connection string.</param>
        /// <param name="queryText">SQL query text.</param>
        /// <param name="commandTimeout">Command timeout.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The queried collection of items, or null if the operation failed.</returns>
        public static async Task<ICollection<TItem>?> QueryCollectionAsync<TItem>(
            this DbProviderFactory dbProviderFactory,
            string connectionString,
            string queryText,
            int commandTimeout,
            CancellationToken cancellationToken)
        {
            await using DbConnection? connection = dbProviderFactory.CreateConnection();

            if (connection is null)
                return null;

            connection.ConnectionString = connectionString;
            cancellationToken.ThrowIfCancellationRequested();
            var command = new CommandDefinition(
                queryText,
                commandTimeout: commandTimeout,
                cancellationToken: cancellationToken);
            var resultCollection = await connection.QueryAsync<TItem>(command);
            return resultCollection.AsList();
        }
    }
}
