namespace BlindSpend.IntegrationTests.Persistence;

// Test classes in this collection share one PostgresFixture: the container starts only once.
[CollectionDefinition(Name)]
public sealed class PostgresCollection : ICollectionFixture<PostgresFixture>
{
    public const string Name = "Postgres";
}
