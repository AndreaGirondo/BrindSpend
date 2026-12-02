namespace BlindSpend.Infrastructure.Persistence.Seed;

// Default categories and MCC mappings, inserted by a migration (HasData).
// Ids are fixed so the migration stays stable. Names match the aggregator categories
// returned by the bank providers, which is how level 1 of the chain recognises them.
public static class ReferenceData
{
    public static class CategoryIds
    {
        public static readonly Guid Salary = new("0193a000-0000-7000-8000-000000000001");
        public static readonly Guid Transfers = new("0193a000-0000-7000-8000-000000000002");
        public static readonly Guid Housing = new("0193a000-0000-7000-8000-000000000003");
        public static readonly Guid Groceries = new("0193a000-0000-7000-8000-000000000004");
        public static readonly Guid Restaurants = new("0193a000-0000-7000-8000-000000000005");
        public static readonly Guid Transport = new("0193a000-0000-7000-8000-000000000006");
        public static readonly Guid Fuel = new("0193a000-0000-7000-8000-000000000007");
        public static readonly Guid Subscriptions = new("0193a000-0000-7000-8000-000000000008");
        public static readonly Guid Telecom = new("0193a000-0000-7000-8000-000000000009");
        public static readonly Guid Utilities = new("0193a000-0000-7000-8000-00000000000a");
        public static readonly Guid Health = new("0193a000-0000-7000-8000-00000000000b");
        public static readonly Guid Shopping = new("0193a000-0000-7000-8000-00000000000c");
    }

    public static IEnumerable<object> Categories =>
    [
        new { Id = CategoryIds.Salary, Name = "Salary", ParentId = (Guid?)null },
        new { Id = CategoryIds.Transfers, Name = "Transfers", ParentId = (Guid?)null },
        new { Id = CategoryIds.Housing, Name = "Housing", ParentId = (Guid?)null },
        new { Id = CategoryIds.Groceries, Name = "Groceries", ParentId = (Guid?)null },
        new { Id = CategoryIds.Restaurants, Name = "Restaurants", ParentId = (Guid?)null },
        new { Id = CategoryIds.Transport, Name = "Transport", ParentId = (Guid?)null },
        new { Id = CategoryIds.Fuel, Name = "Fuel", ParentId = (Guid?)CategoryIds.Transport },
        new { Id = CategoryIds.Subscriptions, Name = "Subscriptions", ParentId = (Guid?)null },
        new { Id = CategoryIds.Telecom, Name = "Telecom", ParentId = (Guid?)null },
        new { Id = CategoryIds.Utilities, Name = "Utilities", ParentId = (Guid?)null },
        new { Id = CategoryIds.Health, Name = "Health", ParentId = (Guid?)null },
        new { Id = CategoryIds.Shopping, Name = "Shopping", ParentId = (Guid?)null },
    ];

    // Standard ISO 18245 merchant category codes.
    public static IEnumerable<object> MccMappings =>
    [
        new { Mcc = "4111", CategoryId = CategoryIds.Transport },     // local commuter transport
        new { Mcc = "4112", CategoryId = CategoryIds.Transport },     // passenger railways
        new { Mcc = "4814", CategoryId = CategoryIds.Telecom },       // telecommunication services
        new { Mcc = "4899", CategoryId = CategoryIds.Subscriptions }, // cable and streaming services
        new { Mcc = "4900", CategoryId = CategoryIds.Utilities },     // electric, gas, water
        new { Mcc = "5411", CategoryId = CategoryIds.Groceries },     // grocery stores, supermarkets
        new { Mcc = "5462", CategoryId = CategoryIds.Groceries },     // bakeries
        new { Mcc = "5541", CategoryId = CategoryIds.Fuel },          // service stations
        new { Mcc = "5812", CategoryId = CategoryIds.Restaurants },   // restaurants
        new { Mcc = "5814", CategoryId = CategoryIds.Restaurants },   // fast food
        new { Mcc = "5912", CategoryId = CategoryIds.Health },        // pharmacies
    ];
}
