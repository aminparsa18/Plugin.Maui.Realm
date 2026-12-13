////////////////////////////////////////////////////////////////////////////
//
// Copyright 2026 Realm Inc.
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

using Xunit;

namespace Realms.Tests.Database;

/// <summary>
/// The by-name accessors the source generator writes for unmanaged objects.
/// </summary>
[Preserve(AllMembers = true)]
public class GeneratedAccessorTests
{
    [Fact]
    public void UnmanagedGetValue_WithOnlyNumericProperties_KeepsEachType()
    {
        // The generated GetValue is a switch over the properties; with only int and float? arms, C# used to convert the
        // int to float before it became a RealmValue.
        var obj = new Dotnet_3597_Old { IntProp = 3, FloatProp = 1.5f };
        var accessor = ((IRealmObjectBase)obj).Accessor;

        Assert.Equal(RealmValueType.Int, accessor.GetValue("IntProp").Type);
        Assert.Equal(3, accessor.GetValue("IntProp").AsInt32());
        Assert.Equal(RealmValueType.Float, accessor.GetValue("FloatProp").Type);
    }
}
