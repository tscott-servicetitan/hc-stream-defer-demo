using HotChocolate.Subscriptions;

namespace StreamAndDefer.Types;

[QueryType]
public static class Query
{
    public static async Task<Book> GetBookAsync()
    {
        return new Book("C# in depth.", new Author("Jon Skeet"));
    }
}
