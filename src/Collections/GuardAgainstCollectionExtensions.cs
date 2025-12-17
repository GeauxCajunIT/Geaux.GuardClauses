// <copyright file="GuardAgainstCollectionExtensions.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Geaux.GuardClauses;

using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Provides guard clause extension methods for collections, enumerables, and dictionaries.
/// These methods validate inputs and throw appropriate exceptions when invalid values are encountered.
/// </summary>
public static partial class GuardClauseExtensions
{
    /// <summary>
    /// Ensures that the provided enumerable is not <c>null</c> or empty.
    /// </summary>
    /// <typeparam name="T">The type of elements in the enumerable.</typeparam>
    /// <param name="guardClause">The guard clause instance used to invoke the extension.</param>
    /// <param name="input">The enumerable to validate.</param>
    /// <param name="parameterName">The name of the parameter being validated. Defaults to <c>input</c>.</param>
    /// <param name="message">An optional custom error message.</param>
    /// <param name="exceptionCreator">An optional delegate to create a custom exception.</param>
    /// <returns>The validated enumerable.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="input"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="input"/> is empty.</exception>
    public static IEnumerable<T> NullOrEmpty<T>(
        this IGuardClause guardClause,
        IEnumerable<T>? input,
        string? parameterName = null,
        string? message = null,
        Func<Exception>? exceptionCreator = null)
    {
        _ = guardClause ?? throw new ArgumentNullException(nameof(guardClause));
        parameterName ??= nameof(input);

        if (input is null)
        {
            if (exceptionCreator is not null)
            {
                throw exceptionCreator();
            }

            message ??= $"Required collection parameter '{parameterName}' cannot be null.";
            throw new ArgumentNullException(parameterName, message);
        }

        if (!input.Any())
        {
            if (exceptionCreator is not null)
            {
                throw exceptionCreator();
            }

            message ??= $"Collection parameter '{parameterName}' cannot be empty.";
            throw new ArgumentException(message, parameterName);
        }

        return input;
    }

    /// <summary>
    /// Ensures that the provided collection is not <c>null</c> or empty.
    /// </summary>
    /// <typeparam name="T">The type of elements in the collection.</typeparam>
    /// <param name="guardClause">The guard clause instance used to invoke the extension.</param>
    /// <param name="input">The collection to validate.</param>
    /// <param name="parameterName">The name of the parameter being validated. Defaults to <c>input</c>.</param>
    /// <param name="message">An optional custom error message.</param>
    /// <param name="exceptionCreator">An optional delegate to create a custom exception.</param>
    /// <returns>The validated collection.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="input"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="input"/> is empty.</exception>
    public static ICollection<T> NullOrEmpty<T>(
        this IGuardClause guardClause,
        ICollection<T>? input,
        string? parameterName = null,
        string? message = null,
        Func<Exception>? exceptionCreator = null)
    {
        _ = guardClause ?? throw new ArgumentNullException(nameof(guardClause));
        parameterName ??= nameof(input);

        if (input is null)
        {
            if (exceptionCreator is not null)
            {
                throw exceptionCreator();
            }

            message ??= $"Required collection parameter '{parameterName}' cannot be null.";
            throw new ArgumentNullException(parameterName, message);
        }

        if (input.Count == 0)
        {
            if (exceptionCreator is not null)
            {
                throw exceptionCreator();
            }

            message ??= $"Collection parameter '{parameterName}' cannot be empty.";
            throw new ArgumentException(message, parameterName);
        }

        return input;
    }

    /// <summary>
    /// Ensures that the specified key exists in the given dictionary.
    /// </summary>
    /// <typeparam name="TKey">The type of keys in the dictionary.</typeparam>
    /// <typeparam name="TValue">The type of values in the dictionary.</typeparam>
    /// <param name="guardClause">The guard clause instance used to invoke the extension.</param>
    /// <param name="dictionary">The dictionary to validate.</param>
    /// <param name="key">The key to check for existence.</param>
    /// <param name="dictionaryName">The name of the dictionary parameter. Defaults to <c>dictionary</c>.</param>
    /// <param name="exceptionCreator">An optional delegate to create a custom exception.</param>
    /// <returns>The value associated with the specified key.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="dictionary"/> is <c>null</c>.</exception>
    /// <exception cref="KeyNotFoundException">Thrown when <paramref name="key"/> is not found in <paramref name="dictionary"/>.</exception>
    public static TValue ExistingKey<TKey, TValue>(
        this IGuardClause guardClause,
        IDictionary<TKey, TValue>? dictionary,
        TKey key,
        string? dictionaryName = null,
        Func<Exception>? exceptionCreator = null)
        where TKey : notnull
    {
        _ = guardClause ?? throw new ArgumentNullException(nameof(guardClause));
        dictionaryName ??= nameof(dictionary);

        if (dictionary is null)
        {
            throw new ArgumentNullException(dictionaryName);
        }

        if (!dictionary.TryGetValue(key, out TValue? value))
        {
            if (exceptionCreator is not null)
            {
                throw exceptionCreator();
            }

            throw new KeyNotFoundException(
                $"Key '{key}' was not found in dictionary '{dictionaryName}'.");
        }

        return value!;
    }
}
