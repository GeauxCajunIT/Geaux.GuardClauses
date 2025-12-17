# Geaux.GuardClauses

**Geaux.GuardClauses** is a lightweight, extensible guard clause library designed for clean domain model validation across the entire GeauxPlatform ecosystem.  
It provides a fluent API for validating inputs, ensuring invariants, and throwing meaningful exceptions before invalid data can propagate into your systems.

This package is a foundational building block used by:
- Geaux.SharedKernal  
- Geaux.Result / Geaux.Result.AspNetCore  
- Domain, Application, and Infrastructure layers  
- Module templates via Geaux.DefaultModule.Template  

---

## 🚀 Features

- Clean, fluent guard API (`Guard.Against.*`)
- Rich set of built-in guard clauses:
  - Null / NullOrWhiteSpace
  - Empty or Invalid Collections
  - Out-of-Range values
  - Equality / Inequality
  - Date validation (PastDate / FutureDate)
  - Negative / Zero / Comparison guards
  - Enum validation
  - String length / format validation
  - NotFound guard with `NotFoundException`
- Supports reference types and nullable value types through separated extension groups:
  - `Null.ReferenceExtensions`
  - `Null.NullableStructExtensions`
- Fully compatible with:
  - `Geaux.SharedKernal`  
  - C# 12 / .NET 8+  
  - Domain-driven design patterns  

---

## 📦 Installation

Once published to NuGet:

```shell
dotnet add package Geaux.GuardClauses

  🧱 Basic Usage
using Geaux.GuardClauses;

public void RegisterUser(string email, DateTime dob)
{
    Guard.Against.NullOrWhiteSpace(email);
    Guard.Against.PastDate(dob); // must be in the past
}

🛡 Available Guards
🔹 Null
Guard.Against.Null(obj);
Guard.Against.Null(valueTypeNullable);

🔹 Strings
Guard.Against.NullOrWhiteSpace(name);
Guard.Against.StringTooShort(name, minLength: 2);
Guard.Against.StringTooLong(name, maxLength: 50);
Guard.Against.InvalidFormat(email, pattern: "^[^@]+@[^@]+$");

🔹 Numbers
Guard.Against.Negative(age);
Guard.Against.Zero(quantity);
Guard.Against.OutOfRange(score, 0, 100);
Guard.Against.Equal(expected, actual);
Guard.Against.NotEqual(expected, actual);

🔹 Collections
Guard.Against.EmptyCollection(items);
Guard.Against.EmptyCollection(list); // ICollection<T> optimized

🔹 Dates
Guard.Against.FutureDate(startDate);
Guard.Against.PastDate(expiration);

🔹 Enums
Guard.Against.EnumOutOfRange<MyEnum>(value);
Guard.Against.EnumOutOfRange(typeof(MyEnum), valueInt);

🔹 Not Found
Guard.Against.NotFound(id, entity);

🧩 Extending Guard Clauses

You can implement your own clauses by extending:

public static class MyGuardExtensions
{
    public static T CustomRule<T>(this IGuardClause guard, T input)
    {
        // custom validation
        return input;
    }
}

📁 Project Structure
Geaux.GuardClauses
│
├── Collections/
├── Dates/
├── Expressions/
├── Null/
│   ├── GuardAgainstNull.ReferenceExtensions.cs
│   └── GuardAgainstNull.NullableStructExtensions.cs
├── Numbers/
├── Strings/
│
├── Guard.cs
├── IGuardClause.cs
├── NotFoundException.cs
├── ValidatedNotNullAttribute.cs
└── GlobalUsings.cs

🧪 Testing
dotnet test tests/Geaux.GuardClauses.Tests

📘 Used In

Geaux.Result

Geaux.Result.AspNetCore

Domain model value object validation

Clean architecture modules

Geaux.DefaultModule.Template

📄 License

MIT License © GeauxCajunIT


---

# ✅ **2. DOCFX DOCUMENTATION**

Generate inside:  
`/docs/guardclauses/`

### 2.1 `docfx.json`

```json
{
  "metadata": [
    {
      "src": [
        { "files": ["../src/Libraries/Geaux.GuardClauses/**/*.csproj"] }
      ],
      "dest": "api",
      "filter": "filterConfig.yml"
    }
  ],
  "build": {
    "content": [
      { "files": ["api/**.yml"] },
      { "files": ["articles/**.md"] },
      { "files": ["toc.yml"] }
    ],
    "output": "site"
  }
}

2.2 filterConfig.yml
apiRules:
  - exclude:
      uidRegex: "System\\..*"
  - exclude:
      type: "Namespace"
      uidRegex: "JetBrains\\..*"

2.3 /articles/overview.md
# Geaux.GuardClauses – Overview

Geaux.GuardClauses provides guard clause validations used throughout GeauxPlatform.

This documentation covers:

- Purpose of guard clauses
- API usage
- Extension mechanism
- Integration with Geaux.Result
- Exception model

2.4 /articles/usage.md
# Usage Guide

## Basic Validation

```csharp
Guard.Against.Null(model);
Guard.Against.StringTooShort(name, 3);
Guard.Against.FutureDate(startDate);

Collections
Guard.Against.EmptyCollection(users);

Extensibility

See: Extending Guard Clauses


---

### 2.5 `/toc.yml`

```yaml
- name: Overview
  href: articles/overview.md
- name: Usage
  href: articles/usage.md
- name: API Reference
  href: api/index.md


