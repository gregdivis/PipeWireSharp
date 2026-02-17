using System.Numerics;

namespace PipeWireSharp;

/// <summary>
/// Raised when PipeWire returns an error code.
/// </summary>
/// <param name="method">PipeWire method which indicated a failure.</param>
/// <param name="errorCode">Error code returned by PipeWire.</param>
public class PipeWireException(string method, int errorCode) : Exception($"{method} failed: {errorCode}")
{
    /// <summary>
    /// Gets the error code returned from PipeWire.
    /// </summary>
    public int ErrorCode { get; } = errorCode;

    internal static void ThrowIfNonZero<TValue>(TValue value, string method) where TValue : IBinaryInteger<TValue>
    {
        if (!TValue.IsZero(value))
            throw new PipeWireException(method, int.CreateTruncating(value));
    }
    internal static void ThrowIfZeroOrNegative<TValue>(TValue value, string method) where TValue : IBinaryInteger<TValue>
    {
        if (TValue.IsZero(value) || TValue.IsNegative(value))
            throw new PipeWireException(method, int.CreateTruncating(value));
    }
}
