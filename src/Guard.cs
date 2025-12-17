// <copyright file="Guard.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Geaux.GuardClauses;

/// <summary>
/// Provides the entry point for guard clause extensions via <c>Guard.Against</c>.
/// </summary>
public sealed class Guard : IGuardClause
{
    // Prevent external instantiation.
    private Guard()
    {
    }

    /// <summary>
    /// Gets a singleton instance used as the entry point for guard clause extensions.
    /// </summary>
    public static IGuardClause Against { get; } = new Guard();
}
