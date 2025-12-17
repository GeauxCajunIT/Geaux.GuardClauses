// <copyright file="GuardAgainstStringLengthExtensions.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Geaux.GuardClauses;

using System;

/// <summary>
/// Provides guard clause extension methods related to string length validation.
/// These methods ensure that string parameters meet minimum and maximum length requirements.
/// </summary>
public static partial class GuardClauseExtensions
{
    /// <summary>
    /// Ensures that the specified <paramref name="input"/> string is not shorter than the given <paramref name="minLength"/>.
    /// </summary>
    /// <param name="guardClause">
    /// The guard clause instance used to invoke the extension.
    /// </param>
    /// <param name="input">
    /// The string to validate. Must not be shorter than <paramref name="minLength"/>.
    /// </param>
    /// <param name="minLength">
    /// The minimum allowed length for the string.
    /// </param>
    /// <param name="parameterName">
    /// The name of the parameter being validated. Defaults to <c>input</c>.
    /// </param>
    /// <param name="message">
    /// An optional custom error message. If not provided, a default message is used.
    /// </param>
    /// <returns>
    /// The validated string, guaranteed to be at least <paramref name="minLength"/> characters long.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="guardClause"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="input"/> is shorter than <paramref name="minLength"/>.
    /// </exception>
    public static string TooShort(
        this IGuardClause guardClause,
        string input,
        int minLength,
        string? parameterName = null,
        string? message = null)
    {
        _ = guardClause ?? throw new ArgumentNullException(nameof(guardClause));
        parameterName ??= nameof(input);

        if (input.Length < minLength)
        {
            message ??= $"String parameter '{parameterName}' must be at least {minLength} characters long.";
            throw new ArgumentException(message, parameterName);
        }

        return input;
    }

    /// <summary>
    /// Ensures that the specified <paramref name="input"/> string does not exceed the given <paramref name="maxLength"/>.
    /// </summary>
    /// <param name="guardClause">
    /// The guard clause instance used to invoke the extension.
    /// </param>
    /// <param name="input">
    /// The string to validate. Must not be longer than <paramref name="maxLength"/>.
    /// </param>
    /// <param name="maxLength">
    /// The maximum allowed length for the string.
    /// </param>
    /// <param name="parameterName">
    /// The name of the parameter being validated. Defaults to <c>input</c>.
    /// </param>
    /// <param name="message">
    /// An optional custom error message. If not provided, a default message is used.
    /// </param>
    /// <returns>
    /// The validated string, guaranteed not to exceed <paramref name="maxLength"/> characters.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="guardClause"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="input"/> exceeds <paramref name="maxLength"/>.
    /// </exception>
    public static string TooLong(
        this IGuardClause guardClause,
        string input,
        int maxLength,
        string? parameterName = null,
        string? message = null)
    {
        _ = guardClause ?? throw new ArgumentNullException(nameof(guardClause));
        parameterName ??= nameof(input);

        if (input.Length > maxLength)
        {
            message ??= $"String parameter '{parameterName}' must not be longer than {maxLength} characters.";
            throw new ArgumentException(message, parameterName);
        }

        return input;
    }
}
