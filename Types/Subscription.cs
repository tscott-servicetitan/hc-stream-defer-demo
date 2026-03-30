namespace StreamAndDefer.Types;

// [SubscriptionType]
public static class Subscription
{
    [Subscribe]
    public static string QueryExecuted([EventMessage] string query) => query;
}
