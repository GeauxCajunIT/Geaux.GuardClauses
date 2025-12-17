// <copyright file="GuardAgainstNegativeExtensions.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Geaux.GuardClauses;

using System;

/// <summary>
/// Provides guard clause extension methods to prevent negative numeric values.
/// These methods validate numeric inputs and throw exceptions if the value is less than zero.
/// </summary>
public static partial class GuardClauseExtensions
{
    /// <summary>
    /// Ensures that the specified <paramref name="input"/> integer is not negative.
    /// </summary>
    /// <param name="guardClause">
    /// The guard clause instance used to invoke the extension.
    /// </param>
    /// <param name="input">
    /// The integer value to validate. Must not be negative.
    /// </param>
    /// <param name="parameterName">
    /// The name of the parameter being validated. Defaults to <c>input</c>.
    /// </param>
    /// <param name="message">
    /// An optional custom error message. If not provided, a default message is used.
    /// </param>
    /// <returns>
    /// The validated integer value, guaranteed not to be negative.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="guardClause"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="input"/> is less than zero.
    /// </exception>
    public static int Negative(
        this IGuardClause guardClause,
        int input,
        string? parameterName = null,
        string? message = null)
    {
        _ = guardClause ?? throw new ArgumentNullException(nameof(guardClause));
        parameterName ??= nameof(input);

        if (input < 0)
        {
            message ??= $"Parameter '{parameterName}' cannot be negative.";
            throw new ArgumentOutOfRangeException(parameterName, input, message);
        }

        return input;
    }

    /// <summary>
    /// Ensures that the specified <paramref name="input"/> long value is not negative.
    /// </summary>
    /// <param name="guardClause">
    /// The guard clause instance used to invoke the extension.
    /// </param>
    /// <param name="input">
    /// The long value to validate. Must not be negative.
    /// </param>
    /// <param name="parameterName">
    /// The name of the parameter being validated. Defaults to <c>input</c>.
    /// </param>
    /// <param name="message">
    /// An optional custom error message. If not provided, a default message is used.
    /// </param>
    /// <returns>
    /// The validated long value, guaranteed not to be negative.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="guardClause"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="input"/> is less than zero.
    /// </exception>
    public static long Negative(
        this IGuardClause guardClause,
        long input,
        string? parameterName = null,
        string? message = null)
    {
        _ = guardClause ?? throw new ArgumentNullException(nameof(guardClause));
        parameterName ??= nameof(input);

        if (input < 0)
        {
            message ??= $"Parameter '{parameterName}' cannot be negative.";
            throw new ArgumentOutOfRangeException(parameterName, input, message);
        }

        return input;
    }

    /// <summary>
    /// Ensures that the specified <paramref name="input"/> decimal value is not negative.
    /// </summary>
    /// <param name="guardClause">
    /// The guard clause instance used to invoke the extension.
    /// </param>
    /// <param name="input">
    /// The decimal value to validate. Must not be negative.
    /// </param>
    /// <param name="parameterName">
    /// The name of the parameter being validated. Defaults to <c>input</c>.
    /// </param>
    /// <param name="message">
    /// An optional custom error message. If not provided, a default message is used.
    /// </param>
    /// <returns>
    /// The validated decimal value, guaranteed not to be negative.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="guardClause"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="input"/> is less than zero.
    /// </exception>
    public static decimal Negative(
        this IGuardClause guardClause,
        decimal input,
        string? parameterName = null,
        string? message = null)
    {
        _ = guardClause ?? throw new ArgumentNullException(nameof(guardClause));
        parameterName ??= nameof(input);

        if (input < 0)
        {
            message ??= $"Parameter '{parameterName}' cannot be negative.";
            throw new ArgumentOutOfRangeException(parameterName, input, message);
        }

        return input;
    }
}
