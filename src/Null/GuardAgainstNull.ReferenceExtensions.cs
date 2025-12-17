// <copyright file="GuardAgainstNull.ReferenceExtensions.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Geaux.GuardClauses;

using System;
using System.Diagnostics.CodeAnalysis;

/// <summary>
/// Guard clauses for reference-type null checks.
/// </summary>
public static partial class GuardClauseExtensions
{
    /// <summary>
    /// Throws an <see cref="ArgumentNullException"/> if <paramref name="input"/> is <see langword="null"/>.
    /// </summary>
    /// <typeparam name="T">The reference type being validated.</typeparam>
    /// <param name="guardClause">The guard clause entry point.</param>
    /// <param name="input">The value to check.</param>
    /// <param name="parameterName">The parameter name. If <see langword="null"/>, uses the argument name.</param>
    /// <param name="message">Optional custom error message.</param>
    /// <param name="exceptionCreator">
    /// Optional factory for a custom exception. If provided this is used instead of <see cref="ArgumentNullException"/>.
    /// </param>
    /// <returns>The non-null <paramref name="input"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="input"/> is null.</exception>
    public static T Null<T>(
        this IGuardClause guardClause,
        [ValidatedNotNull][NotNull] T? input,
        string? parameterName = null,
        string? message = null,
        Func<Exception>? exceptionCreator = null)
        where T : class
    {
        _ = guardClause ?? throw new ArgumentNullException(nameof(guardClause));

        if (input is not null)
        {
            return input;
        }

        parameterName ??= nameof(input);

        if (exceptionCreator is not null)
        {
            throw exceptionCreator();
        }

        message ??= $"Required parameter '{parameterName}' cannot be null.";

        throw new ArgumentNullException(parameterName, message);
    }

    /// <summary>
    /// Throws if the string is <see langword="null"/> or empty.
    /// </summary>
    /// <param name="guardClause">The guard clause entry point.</param>
    /// <param name="input">The string value to check.</param>
    /// <param name="parameterName">The parameter name.</param>
    /// <param name="message">Optional custom error message.</param>
    /// <param name="exceptionCreator">Optional custom exception factory.</param>
    /// <returns>The validated non-null, non-empty string.</returns>
    public static string NullOrEmpty(
        this IGuardClause guardClause,
        [ValidatedNotNull] string? input,
        string? parameterName = null,
        string? message = null,
        Func<Exception>? exceptionCreator = null)
    {
        guardClause.Null(input, parameterName, message, exceptionCreator);

        parameterName ??= nameof(input);

        if (input!.Length == 0)
        {
            if (exceptionCreator is not null)
            {
                throw exceptionCreator();
            }

            message ??= $"Required string parameter '{parameterName}' cannot be empty.";

            throw new ArgumentException(message, parameterName);
        }

        return input!;
    }

    /// <summary>
    /// Throws if the string is <see langword="null"/>, empty, or whitespace-only.
    /// </summary>
    /// <param name="guardClause">The guard clause entry point.</param>
    /// <param name="input">The string value to check.</param>
    /// <param name="parameterName">The parameter name.</param>
    /// <param name="message">Optional custom error message.</param>
    /// <param name="exceptionCreator">Optional custom exception factory.</param>
    /// <returns>The validated non-null, non-whitespace string.</returns>
    public static string NullOrWhiteSpace(
        this IGuardClause guardClause,
        [ValidatedNotNull] string? input,
        string? parameterName = null,
        string? message = null,
        Func<Exception>? exceptionCreator = null)
    {
        guardClause.Null(input, parameterName, message, exceptionCreator);

        parameterName ??= nameof(input);

        if (string.IsNullOrWhiteSpace(input))
        {
            if (exceptionCreator is not null)
            {
                throw exceptionCreator();
            }

            message ??= $"Required string parameter '{parameterName}' cannot be null, empty, or whitespace.";

            throw new ArgumentException(message, parameterName);
        }

        return input!;
    }
}
