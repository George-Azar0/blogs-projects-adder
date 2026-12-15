
using Xunit;

// Voorkomt dat tests tegelijkertijd dezelfde testdatabase en seeder gebruiken.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
