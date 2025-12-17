// <copyright file="GuardAgainstExpressionExtensions.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Geaux.GuardClauses;

using System;
using System.Linq.Expressions;

/// <summary>
/// Provides guard clause extension methods that work with expressions to produce richer error messages.
/// These methods allow you to reference parameter names via lambda expressions rather than string literals,
/// improving maintainability and reducing the risk of mismatched names.
/// </summary>
public static partial class GuardClauseExtensions
{
    /// <summary>
    /// Ensures that the specified <paramref name="input"/> reference type is not <see langword="null"/>.
    /// Uses the provided <paramref name="expression"/> to extract the parameter name for clearer error messages.
    /// </summary>
    /// <typeparam name="T">
    /// The type of the object being validated. Must be a reference type.
    /// </typeparam>
    /// <param name="guardClause">
    /// The guard clause instance used to invoke the extension.
    /// </param>
    /// <param name="input">
    /// The object to validate. Must not be <see langword="null"/>.
    /// </param>
    /// <param name="expression">
    /// A lambda expression pointing to the parameter being validated (e.g., <c>() => myVariable</c>).
    /// Used to extract the parameter name for error reporting.
    /// </param>
    /// <param name="message">
    /// An optional custom error message. If not provided, a default message is used.
    /// </param>
    /// <returns>
    /// The validated object, guaranteed not to be <see langword="null"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="guardClause"/> is <see langword="null"/> or when <paramref name="expression"/> is <see langword="null"/>.
    /// </exception>
    public static T Null<T>(
        this IGuardClause guardClause,
        T? input,
        Expression<Func<T?>> expression,
        string? message = null)
        where T : class
    {
        _ = guardClause ?? throw new ArgumentNullException(nameof(guardClause));
        _ = expression ?? throw new ArgumentNullException(nameof(expression));

        string name = (expression.Body as MemberExpression)?.Member.Name ?? "value";
        return guardClause.Null(input, name, message);
    }
}
