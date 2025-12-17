// <copyright file="GuardAgainstOutOfRangeExtensions.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Geaux.GuardClauses;

using System;

/// <summary>
/// Provides guard clause extension methods for validating that values fall within a specified range.
/// These methods ensure that numeric or comparable inputs are within the defined boundaries.
/// </summary>
public static partial class GuardClauseExtensions
{
    /// <summary>
    /// Ensures that the specified <paramref name="input"/> value falls within the inclusive range defined by
    /// <paramref name="rangeFrom"/> and <paramref name="rangeTo"/>.
    /// </summary>
    /// <typeparam name="T">
    /// The type of the value being validated. Must implement <see cref="IComparable{T}"/>.
    /// </typeparam>
    /// <param name="guardClause">
    /// The guard clause instance used to invoke the extension.
    /// </param>
    /// <param name="input">
    /// The value to validate. Must be greater than or equal to <paramref name="rangeFrom"/> and less than or equal to <paramref name="rangeTo"/>.
    /// </param>
    /// <param name="rangeFrom">
    /// The lower bound of the valid range. Must be less than or equal to <paramref name="rangeTo"/>.
    /// </param>
    /// <param name="rangeTo">
    /// The upper bound of the valid range. Must be greater than or equal to <paramref name="rangeFrom"/>.
    /// </param>
    /// <param name="parameterName">
    /// The name of the parameter being validated. Defaults to <c>input</c>.
    /// </param>
    /// <param name="message">
    /// An optional custom error message. If not provided, a default message is used.
    /// </param>
    /// <returns>
    /// The validated value, guaranteed to be within the specified range.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="guardClause"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="rangeFrom"/> is greater than <paramref name="rangeTo"/>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="input"/> is less than <paramref name="rangeFrom"/> or greater than <paramref name="rangeTo"/>.
    /// </exception>
    public static T OutOfRange<T>(
        this IGuardClause guardClause,
        T input,
        T rangeFrom,
        T rangeTo,
        string? parameterName = null,
        string? message = null)
        where T : IComparable<T>
    {
        _ = guardClause ?? throw new ArgumentNullException(nameof(guardClause));
        parameterName ??= nameof(input);

        if (rangeFrom.CompareTo(rangeTo) > 0)
        {
            throw new ArgumentException(
                $"Range from '{rangeFrom}' must be less than or equal to range to '{rangeTo}'.",
                nameof(rangeFrom));
        }

        if (input.CompareTo(rangeFrom) < 0 || input.CompareTo(rangeTo) > 0)
        {
            message ??= $"Parameter '{parameterName}' must be between '{rangeFrom}' and '{rangeTo}'.";
            throw new ArgumentOutOfRangeException(parameterName, input, message);
        }

        return input;
    }
}
