```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                  | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | RatioSD | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|-------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|--------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 1000  |   428.7 μs |  1.78 μs |  1.06 μs |   428.9 μs |  1.00 |    0.00 |  131.3477 |   2.4414 |   2.4414 |  64.88 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 1000  |   437.2 μs | 11.28 μs |  7.46 μs |   431.7 μs |  1.02 |    0.02 |  100.0977 |   0.9766 |   0.9766 |  48.41 KB |        0.75 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 1000  |   394.5 μs |  0.68 μs |  0.45 μs |   394.4 μs |  0.92 |    0.00 |   80.5664 |        - |        - |   38.6 KB |        0.60 |
|                                                         |       |            |          |          |            |       |         |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 10000 | 4,602.0 μs | 68.00 μs | 44.98 μs | 4,598.6 μs |  1.00 |    0.01 | 1367.1875 |  15.6250 |  15.6250 | 669.05 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 10000 | 5,175.9 μs | 59.52 μs | 39.37 μs | 5,171.9 μs |  1.12 |    0.01 |  859.3750 | 140.6250 | 140.6250 | 470.87 KB |        0.70 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 10000 | 4,577.9 μs | 25.87 μs | 17.11 μs | 4,574.9 μs |  0.99 |    0.01 |  914.0625 |        - |        - | 438.99 KB |        0.66 |
