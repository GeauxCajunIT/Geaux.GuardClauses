// <copyright file="GuardAgainstEqualityExtensions.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Geaux.GuardClauses;

using System;

/// <summary>
/// Provides guard clause extension methods for equality-related validations.
/// These methods ensure that values meet or do not meet equality conditions,
/// and that enum values are defined within their type.
/// </summary>
public static partial class GuardClauseExtensions
{
    /// <summary>
    /// Ensures that the specified <paramref name="actual"/> value is not equal to <paramref name="expected"/>.
    /// </summary>
    /// <typeparam name="T">
    /// The type of the values being compared. Must implement <see cref="IEquatable{T}"/>.
    /// </typeparam>
    /// <param name="guardClause">
    /// The guard clause instance used to invoke the extension.
    /// </param>
    /// <param name="actual">
    /// The actual value to validate.
    /// </param>
    /// <param name="expected">
    /// The value to compare against.
    /// </param>
    /// <param name="parameterName">
    /// The name of the parameter being validated. Defaults to <c>actual</c>.
    /// </param>
    /// <param name="message">
    /// An optional custom error message. If not provided, a default message is used.
    /// </param>
    /// <returns>
    /// The validated value, guaranteed not to equal <paramref name="expected"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="guardClause"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="actual"/> equals <paramref name="expected"/>.
    /// </exception>
    public static T Equal<T>(
        this IGuardClause guardClause,
        T actual,
        T expected,
        string? parameterName = null,
        string? message = null)
        where T : IEquatable<T>?
    {
        _ = guardClause ?? throw new ArgumentNullException(nameof(guardClause));
        parameterName ??= nameof(actual);

        if (Equals(actual, expected))
        {
            message ??= $"Parameter '{parameterName}' should not be equal to '{expected}'.";
            throw new ArgumentException(message, parameterName);
        }

        return actual;
    }

    /// <summary>
    /// Ensures that the specified <paramref name="actual"/> value is equal to <paramref name="expected"/>.
    /// </summary>
    /// <typeparam name="T">
    /// The type of the values being compared. Must implement <see cref="IEquatable{T}"/>.
    /// </typeparam>
    /// <param name="guardClause">
    /// The guard clause instance used to invoke the extension.
    /// </param>
    /// <param name="actual">
    /// The actual value to validate.
    /// </param>
    /// <param name="expected">
    /// The value to compare against.
    /// </param>
    /// <param name="parameterName">
    /// The name of the parameter being validated. Defaults to <c>actual</c>.
    /// </param>
    /// <param name="message">
    /// An optional custom error message. If not provided, a default message is used.
    /// </param>
    /// <returns>
    /// The validated value, guaranteed to equal <paramref name="expected"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="guardClause"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="actual"/> does not equal <paramref name="expected"/>.
    /// </exception>
    public static T NotEqual<T>(
        this IGuardClause guardClause,
        T actual,
        T expected,
        string? parameterName = null,
        string? message = null)
        where T : IEquatable<T>?
    {
        _ = guardClause ?? throw new ArgumentNullException(nameof(guardClause));
        parameterName ??= nameof(actual);

        if (!Equals(actual, expected))
        {
            message ??= $"Parameter '{parameterName}' must be equal to '{expected}'.";
            throw new ArgumentException(message, parameterName);
        }

        return actual;
    }

    /// <summary>
    /// Ensures that the specified <paramref name="enumValue"/> is defined in the enum type <typeparamref name="T"/>.
    /// </summary>
    /// <typeparam name="T">
    /// The enum type to validate against.
    /// </typeparam>
    /// <param name="guardClause">
    /// The guard clause instance used to invoke the extension.
    /// </param>
    /// <param name="enumValue">
    /// The enum value to validate.
    /// </param>
    /// <param name="parameterName">
    /// The name of the parameter being validated. Defaults to <c>enumValue</c>.
    /// </param>
    /// <param name="message">
    /// An optional custom error message. If not provided, a default message is used.
    /// </param>
    /// <returns>
    /// The validated enum value, guaranteed to be defined in <typeparamref name="T"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="guardClause"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="enumValue"/> is not defined in <typeparamref name="T"/>.
    /// </exception>
    public static T EnumOutOfRange<T>(
        this IGuardClause guardClause,
        T enumValue,
        string? parameterName = null,
        string? message = null)
        where T : struct, Enum
    {
        _ = guardClause ?? throw new ArgumentNullException(nameof(guardClause));
        parameterName ??= nameof(enumValue);

        if (!Enum.IsDefined(typeof(T), enumValue))
        {
            message ??= $"Parameter '{parameterName}' has an undefined enum value '{enumValue}'.";
            throw new ArgumentOutOfRangeException(parameterName, enumValue, message);
        }

        return enumValue;
    }

    /// <summary>
    /// Ensures that the specified integral <paramref name="enumValue"/> corresponds to a defined value in the enum type <typeparamref name="T"/>.
    /// </summary>
    /// <typeparam name="T">
    /// The enum type to validate against.
    /// </typeparam>
    /// <param name="guardClause">
    /// The guard clause instance used to invoke the extension.
    /// </param>
    /// <param name="enumValue">
    /// The underlying integral value to validate.
    /// </param>
    /// <param name="parameterName">
    /// The name of the parameter being validated. Defaults to <c>enumValue</c>.
    /// </param>
    /// <param name="message">
    /// An optional custom error message. If not provided, a default message is used.
    /// </param>
    /// <returns>
    /// The validated integral value, guaranteed to correspond to a defined value in <typeparamref name="T"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="guardClause"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="enumValue"/> is not defined in <typeparamref name="T"/>.
    /// </exception>
    public static int EnumOutOfRange<T>(
        this IGuardClause guardClause,
        int enumValue,
        string? parameterName = null,
        string? message = null)
        where T : struct, Enum
    {
        _ = guardClause ?? throw new ArgumentNullException(nameof(guardClause));
        parameterName ??= nameof(enumValue);

        if (!Enum.IsDefined(typeof(T), enumValue))
        {
            message ??= $"Parameter '{parameterName}' has an undefined enum value '{enumValue}'.";
            throw new ArgumentOutOfRangeException(parameterName, enumValue, message);
        }

        return enumValue;
    }
}
