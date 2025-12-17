// <copyright file="GuardAgainstNotFoundExtensions.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Geaux.GuardClauses;

/// <summary>
/// Provides guard clause extension methods for "not found" situations.
/// These methods validate that entities exist and throw a <see cref="NotFoundException"/>
/// when they are missing.
/// </summary>
public static partial class GuardClauseExtensions
{
    /// <summary>
    /// Ensures that the specified <paramref name="entity"/> is not <see langword="null"/>.
    /// </summary>
    /// <typeparam name="T">The type of the entity being validated.</typeparam>
    /// <param name="guardClause">
    /// The guard clause instance used to invoke the extension.
    /// </param>
    /// <param name="entity">
    /// The entity to validate. If <see langword="null"/>, a <see cref="NotFoundException"/> is thrown.
    /// </param>
    /// <param name="entityName">
    /// The name of the entity type or collection being validated. Used in the exception message.
    /// </param>
    /// <param name="key">
    /// The key or identifier that was used to look up the entity. Included in the exception message.
    /// </param>
    /// <returns>
    /// The validated entity, guaranteed to be non‑<see langword="null"/>.
    /// </returns>
    /// <exception cref="System.ArgumentNullException">
    /// Thrown when <paramref name="guardClause"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="NotFoundException">
    /// Thrown when <paramref name="entity"/> is <see langword="null"/>.
    /// </exception>
    public static T Found<T>(
        this IGuardClause guardClause,
        T? entity,
        string entityName,
        object key)
        where T : class
    {
        _ = guardClause ?? throw new System.ArgumentNullException(nameof(guardClause));

        if (entity is null)
        {
            throw new NotFoundException(entityName, key);
        }

        return entity;
    }
}
