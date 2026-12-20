////////////////////////////////////////////////////////////////////////////
//
// Copyright 2017 Realm Inc.
//
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
// http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.
//
////////////////////////////////////////////////////////////////////////////

using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Realms.Logging;

namespace Realms.Helpers;

internal static class Argument
{
    private const string OpenIssueText = "Please create a new issue at http://github.com/realm/realm-dotnet/issues/new.";

    public static void NotNullOrEmpty(string value, string paramName)
    {
        if (value == null)
        {
            throw new ArgumentNullException(paramName);
        }

        if (string.IsNullOrEmpty(value))
        {
            throw new ArgumentException($"{paramName} must not be empty", paramName);
        }
    }

    public static void EnsureRange(double value, double min, double max, string paramName)
    {
        if (value < min || value > max)
        {
            throw new ArgumentException($"{paramName} must be a value in the range of [{min}, {max}]", paramName);
        }
    }

    public static T EnsureType<T>(object obj, string message, string paramName)
    {
        if (obj is not T tObj)
        {
            throw new ArgumentException(message, paramName);
        }

        return tObj;
    }

    public static void Ensure([DoesNotReturnIf(false)] bool condition, string message, string paramName)
    {
        if (!condition)
        {
            throw new ArgumentException(message, paramName);
        }
    }

    // An interpolated message is only formatted when the condition fails: most of these checks run on every call, and
    // building the message up front costs string formatting (and, the first time, enum name reflection) for nothing.
    public static void Ensure([DoesNotReturnIf(false)] bool condition, [InterpolatedStringHandlerArgument(nameof(condition))] ref FailureMessageHandler message, string paramName)
    {
        if (!condition)
        {
            throw new ArgumentException(message.ToStringAndClear(), paramName);
        }
    }

    [InterpolatedStringHandler]
    public ref struct FailureMessageHandler
    {
        private DefaultInterpolatedStringHandler _inner;

        public FailureMessageHandler(int literalLength, int formattedCount, bool condition, out bool shouldAppend)
        {
            shouldAppend = !condition;
            _inner = shouldAppend ? new DefaultInterpolatedStringHandler(literalLength, formattedCount) : default;
        }

        public void AppendLiteral(string value) => _inner.AppendLiteral(value);

        public void AppendFormatted<T>(T value) => _inner.AppendFormatted(value);

        public void AppendFormatted<T>(T value, string? format) => _inner.AppendFormatted(value, format);

        public void AppendFormatted(string? value) => _inner.AppendFormatted(value);

        public string ToStringAndClear() => _inner.ToStringAndClear();
    }

    public static void NotNull(object? value, string paramName)
    {
        if (value == null)
        {
            throw new ArgumentNullException(paramName);
        }
    }

    [return: NotNullIfNotNull("value")]
    public static T ValidateNotNull<T>(T value, string paramName)
    {
        if (value is null)
        {
            throw new ArgumentNullException(paramName);
        }

        return value;
    }

    public static void AssertDebug(string message)
    {
        RealmLogger.Default.Log(LogLevel.Error, $"{message} {OpenIssueText}");

#if DEBUG
        throw new Exception(message);
#endif
    }
}
