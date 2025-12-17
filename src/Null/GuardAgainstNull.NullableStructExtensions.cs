// <copyright file="GuardAgainstNull.NullableStructExtensions.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Geaux.GuardClauses;

using System;

/// <summary>
/// .
/// </summary>
public static partial class GuardClauseExtensions
{
    /// <summary>
    /// Throws an <see cref="ArgumentNullException"/> if <paramref name="input"/> does not contain a value.
    /// </summary>
    /// <typeparam name="T">The underlying value type.</typeparam>
    /// <param name="guardClause">The guard clause entry point.</param>
    /// <param name="input">The nullable value to check.</param>
    /// <param name="parameterName">The parameter name.</param>
    /// <param name="message">Optional custom message.</param>
    /// <param name="exceptionCreator">Optional custom exception factory.</param>
    /// <returns>The underlying value.</returns>
    public static T NullNullableStruct<T>(
        this IGuardClause guardClause,
        T? input,
        string? parameterName = null,
        string? message = null,
        Func<Exception>? exceptionCreator = null)
        where T : struct
    {
        _ = guardClause ?? throw new ArgumentNullException(nameof(guardClause));

        if (input.HasValue)
        {
            return input.Value;
        }

        parameterName ??= nameof(input);

        if (exceptionCreator is not null)
        {
            throw exceptionCreator();
        }

        message ??= $"Required parameter '{parameterName}' cannot be null.";

        throw new ArgumentNullException(parameterName, message);
    }
}
