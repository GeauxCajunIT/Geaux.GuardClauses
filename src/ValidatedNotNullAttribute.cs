// <copyright file="ValidatedNotNullAttribute.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Geaux.GuardClauses;

using System;

/// <summary>
/// Indicates a parameter is validated for non-null values by the method.
/// Helps static analysis tools understand nullability guarantees.
/// </summary>
[AttributeUsage(AttributeTargets.Parameter)]
public sealed class ValidatedNotNullAttribute : Attribute
{
}
