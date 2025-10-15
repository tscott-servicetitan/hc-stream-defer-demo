namespace StreamAndDefer.Types;

public record Book(string Title, Author Author)
{
    public async Task<string> GetLongRunningMessageAsync(CancellationToken cancellationToken)
    {
        await Task.Delay(2000, cancellationToken);
        return "This took a while";
    }

    /// <summary>
    /// Stream a list of messages
    /// </summary>
    /// <remarks>
    /// This can also return a regular IList but IAsyncEnumerable provides more features.
    ///
    /// Limitations:
    ///     * Must be an object to stream. For example, cannot stream plain string
    ///     * Cannot paginate well
    /// </remarks>
    /// <returns></returns>
    public async IAsyncEnumerable<MessageResult> GetStreamedMessagesAsync()
    {
        await Task.Delay(4000);
        for (var i = 0; i < 4; i++)
        {
            yield return new MessageResult($"This was streamed: {i + 1}");
            await Task.Delay(2000);
        }
    }
}

public record MessageResult(string Message);
