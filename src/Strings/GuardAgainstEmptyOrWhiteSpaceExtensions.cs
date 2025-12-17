// <copyright file="GuardAgainstEmptyOrWhiteSpaceExtensions.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Geaux.GuardClauses;

using System;

/// <summary>
/// Provides guard clause extension methods for validating empty or whitespace-only strings.
/// These methods ensure that string parameters are not empty or composed solely of whitespace characters.
/// </summary>
public static partial class GuardClauseExtensions
{
    /// <summary>
    /// Ensures that the specified <paramref name="input"/> string is not empty.
    /// </summary>
    /// <param name="guardClause">
    /// The guard clause instance used to invoke the extension.
    /// </param>
    /// <param name="input">
    /// Throws if <paramref name="input"/> is empty.
    /// or <see cref="GuardClauseExtensions.NullOrEmpty{T}(IGuardClause, IEnumerable{T}?, string?, string?, Func{Exception}?)"/>.
    /// </param>
    /// <param name="parameterName">
    /// The name of the parameter being validated. Defaults to <c>input</c>.
    /// </param>
    /// <param name="message">
    /// An optional custom error message. If not provided, a default message is used.
    /// </param>
    /// <param name="exceptionCreator">
    /// An optional delegate to create a custom exception. If provided, this exception is thrown instead of the default.
    /// </param>
    /// <returns>
    /// The validated string, guaranteed not to be empty.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="guardClause"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="input"/> is empty.
    /// </exception>
    public static string Empty(
        this IGuardClause guardClause,
        string input,
        string? parameterName = null,
        string? message = null,
        Func<Exception>? exceptionCreator = null)
    {
        _ = guardClause ?? throw new ArgumentNullException(nameof(guardClause));
        parameterName ??= nameof(input);

        if (input.Length == 0)
        {
            if (exceptionCreator is not null)
            {
                throw exceptionCreator();
            }

            message ??= $"String parameter '{parameterName}' cannot be empty.";
            throw new ArgumentException(message, parameterName);
        }

        return input;
    }

    /// <summary>
    /// Ensures that the specified <paramref name="input"/> string is not <see langword="null"/>, empty,
    /// or composed solely of whitespace characters.
    /// </summary>
    /// <param name="guardClause">
    /// The guard clause instance used to invoke the extension.
    /// </param>
    /// <param name="input">
    /// The string to validate. Must not be <see langword="null"/>, empty, or whitespace-only.
    /// </param>
    /// <param name="parameterName">
    /// The name of the parameter being validated. Defaults to <c>input</c>.
    /// </param>
    /// <param name="message">
    /// An optional custom error message. If not provided, a default message is used.
    /// </param>
    /// <param name="exceptionCreator">
    /// An optional delegate to create a custom exception. If provided, this exception is thrown instead of the default.
    /// </param>
    /// <returns>
    /// The validated string, guaranteed not to be <see langword="null"/>, empty, or whitespace-only.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="guardClause"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="input"/> is empty or consists only of whitespace characters.
    /// </exception>
    public static string EmptyOrWhiteSpace(
        this IGuardClause guardClause,
        string? input,
        string? parameterName = null,
        string? message = null,
        Func<Exception>? exceptionCreator = null)
    {
        return guardClause.NullOrWhiteSpace(input, parameterName, message, exceptionCreator);
    }
}
