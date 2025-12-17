// <copyright file="GuardAgainstInvalidFormatExtensions.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Geaux.GuardClauses;

using System;
using System.Globalization;

/// <summary>
/// Provides guard clause extension methods for validating string formats.
/// These methods ensure that string inputs can be parsed into specific types such as <see cref="Guid"/> or <see cref="int"/>.
/// </summary>
public static partial class GuardClauseExtensions
{
    /// <summary>
    /// Ensures that the specified <paramref name="input"/> string can be parsed into a valid <see cref="Guid"/>.
    /// </summary>
    /// <param name="guardClause">
    /// The guard clause instance used to invoke the extension.
    /// </param>
    /// <param name="input">
    /// The string to validate. Must represent a valid GUID.
    /// </param>
    /// <param name="parameterName">
    /// The name of the parameter being validated. Defaults to <c>input</c>.
    /// </param>
    /// <param name="message">
    /// An optional custom error message. If not provided, a default message is used.
    /// </param>
    /// <returns>
    /// The parsed <see cref="Guid"/> value.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="guardClause"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="FormatException">
    /// Thrown when <paramref name="input"/> is not a valid GUID string.
    /// </exception>
    public static Guid InvalidGuidFormat(
        this IGuardClause guardClause,
        string input,
        string? parameterName = null,
        string? message = null)
    {
        _ = guardClause ?? throw new ArgumentNullException(nameof(guardClause));
        parameterName ??= nameof(input);

        if (!Guid.TryParse(input, out Guid guid))
        {
            message ??= $"Parameter '{parameterName}' must be a valid GUID.";
            throw new FormatException(message);
        }

        return guid;
    }

    /// <summary>
    /// Ensures that the specified <paramref name="input"/> string can be parsed into a valid <see cref="int"/>.
    /// </summary>
    /// <param name="guardClause">
    /// The guard clause instance used to invoke the extension.
    /// </param>
    /// <param name="input">
    /// The string to validate. Must represent a valid integer.
    /// </param>
    /// <param name="parameterName">
    /// The name of the parameter being validated. Defaults to <c>input</c>.
    /// </param>
    /// <param name="numberStyles">
    /// A <see cref="NumberStyles"/> value that defines the permitted format of the number.
    /// Defaults to <see cref="NumberStyles.Integer"/>.
    /// </param>
    /// <param name="formatProvider">
    /// An optional <see cref="IFormatProvider"/> used to interpret the string. Defaults to <see cref="CultureInfo.InvariantCulture"/>.
    /// </param>
    /// <param name="message">
    /// An optional custom error message. If not provided, a default message is used.
    /// </param>
    /// <returns>
    /// The parsed integer value.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="guardClause"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="FormatException">
    /// Thrown when <paramref name="input"/> is not a valid integer string.
    /// </exception>
    public static int InvalidIntFormat(
        this IGuardClause guardClause,
        string input,
        string? parameterName = null,
        NumberStyles numberStyles = NumberStyles.Integer,
        IFormatProvider? formatProvider = null,
        string? message = null)
    {
        _ = guardClause ?? throw new ArgumentNullException(nameof(guardClause));
        parameterName ??= nameof(input);
        formatProvider ??= CultureInfo.InvariantCulture;

        if (!int.TryParse(input, numberStyles, formatProvider, out var value))
        {
            message ??= $"Parameter '{parameterName}' must be a valid integer.";
            throw new FormatException(message);
        }

        return value;
    }
}
