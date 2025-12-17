// <copyright file="GuardAgainstDatelExtensions.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Geaux.GuardClauses;

using System;

/// <summary>
/// Provides guard clause extension methods for validating <see cref="DateTime"/> and <see cref="DateTimeOffset"/> values.
/// These methods ensure that date values are not in the future or past relative to the current UTC time.
/// </summary>
public static partial class GuardClauseExtensions
{
    /// <summary>
    /// Ensures that the specified <paramref name="dateTime"/> is not a future date compared to the current UTC time.
    /// </summary>
    /// <param name="guardClause">
    /// The guard clause instance used to invoke the extension.
    /// </param>
    /// <param name="dateTime">
    /// The <see cref="DateTime"/> value to validate. Must not be greater than the current UTC time.
    /// </param>
    /// <param name="parameterName">
    /// The name of the parameter being validated. Defaults to <c>dateTime</c>.
    /// </param>
    /// <param name="utcNowOverride">
    /// An optional override for the current UTC time, useful for testing scenarios.
    /// </param>
    /// <returns>
    /// The validated <see cref="DateTime"/> value, guaranteed not to be in the future.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="guardClause"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="dateTime"/> is greater than the current UTC time.
    /// </exception>
    public static DateTime FutureDate(
        this IGuardClause guardClause,
        DateTime dateTime,
        string? parameterName = null,
        DateTime? utcNowOverride = null)
    {
        _ = guardClause ?? throw new ArgumentNullException(nameof(guardClause));
        parameterName ??= nameof(dateTime);

        DateTime now = utcNowOverride ?? DateTime.UtcNow;

        if (dateTime.ToUniversalTime() > now)
        {
            throw new ArgumentOutOfRangeException(
                parameterName,
                dateTime,
                $"Parameter '{parameterName}' cannot be a future date.");
        }

        return dateTime;
    }

    /// <summary>
    /// Ensures that the specified <paramref name="dateTime"/> is not a past date compared to the current UTC time.
    /// </summary>
    /// <param name="guardClause">
    /// The guard clause instance used to invoke the extension.
    /// </param>
    /// <param name="dateTime">
    /// The <see cref="DateTime"/> value to validate. Must not be less than the current UTC time.
    /// </param>
    /// <param name="parameterName">
    /// The name of the parameter being validated. Defaults to <c>dateTime</c>.
    /// </param>
    /// <param name="utcNowOverride">
    /// An optional override for the current UTC time, useful for testing scenarios.
    /// </param>
    /// <returns>
    /// The validated <see cref="DateTime"/> value, guaranteed not to be in the past.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="guardClause"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="dateTime"/> is less than the current UTC time.
    /// </exception>
    public static DateTime PastDate(
        this IGuardClause guardClause,
        DateTime dateTime,
        string? parameterName = null,
        DateTime? utcNowOverride = null)
    {
        _ = guardClause ?? throw new ArgumentNullException(nameof(guardClause));
        parameterName ??= nameof(dateTime);

        DateTime now = utcNowOverride ?? DateTime.UtcNow;

        if (dateTime.ToUniversalTime() < now)
        {
            throw new ArgumentOutOfRangeException(
                parameterName,
                dateTime,
                $"Parameter '{parameterName}' cannot be a past date.");
        }

        return dateTime;
    }
}
