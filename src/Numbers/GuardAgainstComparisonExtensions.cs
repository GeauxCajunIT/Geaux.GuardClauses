// <copyright file="GuardAgainstComparisonExtensions.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Geaux.GuardClauses;

using System;

/// <summary>
/// Provides guard clause extension methods for comparison-based checks.
/// These methods validate that values are not less than a minimum or greater than a maximum.
/// </summary>
public static partial class GuardClauseExtensions
{
    /// <summary>
    /// Ensures that the specified <paramref name="input"/> value is greater than or equal to <paramref name="min"/>.
    /// </summary>
    /// <typeparam name="T">
    /// The type of the value being validated. Must implement <see cref="IComparable{T}"/>.
    /// </typeparam>
    /// <param name="guardClause">
    /// The guard clause instance used to invoke the extension.
    /// </param>
    /// <param name="input">
    /// The value to validate. Must be greater than or equal to <paramref name="min"/>.
    /// </param>
    /// <param name="min">
    /// The minimum allowed value.
    /// </param>
    /// <param name="parameterName">
    /// The name of the parameter being validated. Defaults to <c>input</c>.
    /// </param>
    /// <param name="message">
    /// An optional custom error message. If not provided, a default message is used.
    /// </param>
    /// <returns>
    /// The validated value, guaranteed to be greater than or equal to <paramref name="min"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="guardClause"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="input"/> is less than <paramref name="min"/>.
    /// </exception>
    public static T LessThan<T>(
        this IGuardClause guardClause,
        T input,
        T min,
        string? parameterName = null,
        string? message = null)
        where T : IComparable<T>
    {
        _ = guardClause ?? throw new ArgumentNullException(nameof(guardClause));
        parameterName ??= nameof(input);

        if (input.CompareTo(min) < 0)
        {
            message ??= $"Parameter '{parameterName}' must be greater than or equal to '{min}'.";
            throw new ArgumentOutOfRangeException(parameterName, input, message);
        }

        return input;
    }

    /// <summary>
    /// Ensures that the specified <paramref name="input"/> value is less than or equal to <paramref name="max"/>.
    /// </summary>
    /// <typeparam name="T">
    /// The type of the value being validated. Must implement <see cref="IComparable{T}"/>.
    /// </typeparam>
    /// <param name="guardClause">
    /// The guard clause instance used to invoke the extension.
    /// </param>
    /// <param name="input">
    /// The value to validate. Must be less than or equal to <paramref name="max"/>.
    /// </param>
    /// <param name="max">
    /// The maximum allowed value.
    /// </param>
    /// <param name="parameterName">
    /// The name of the parameter being validated. Defaults to <c>input</c>.
    /// </param>
    /// <param name="message">
    /// An optional custom error message. If not provided, a default message is used.
    /// </param>
    /// <returns>
    /// The validated value, guaranteed to be less than or equal to <paramref name="max"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="guardClause"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="input"/> is greater than <paramref name="max"/>.
    /// </exception>
    public static T GreaterThan<T>(
        this IGuardClause guardClause,
        T input,
        T max,
        string? parameterName = null,
        string? message = null)
        where T : IComparable<T>
    {
        _ = guardClause ?? throw new ArgumentNullException(nameof(guardClause));
        parameterName ??= nameof(input);

        if (input.CompareTo(max) > 0)
        {
            message ??= $"Parameter '{parameterName}' must be less than or equal to '{max}'.";
            throw new ArgumentOutOfRangeException(parameterName, input, message);
        }

        return input;
    }
}
