```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                  | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | RatioSD | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|-------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|--------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 1000  |   411.1 μs |  1.58 μs |  1.05 μs |   411.1 μs |  1.00 |    0.00 |  131.3477 |   2.4414 |   2.4414 |   64.9 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 1000  |   440.1 μs | 15.40 μs | 10.19 μs |   432.8 μs |  1.07 |    0.02 |  100.0977 |   0.9766 |   0.9766 |  48.41 KB |        0.75 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 1000  |   391.4 μs |  3.28 μs |  2.17 μs |   390.9 μs |  0.95 |    0.01 |   81.0547 |        - |        - |   38.6 KB |        0.59 |
|                                                         |       |            |          |          |            |       |         |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 10000 | 4,320.3 μs | 15.76 μs | 10.42 μs | 4,319.7 μs |  1.00 |    0.00 | 1367.1875 |  15.6250 |  15.6250 | 669.07 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 10000 | 5,065.2 μs | 60.42 μs | 39.96 μs | 5,073.5 μs |  1.17 |    0.01 |  859.3750 | 140.6250 | 140.6250 | 470.87 KB |        0.70 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 10000 | 4,437.6 μs | 29.89 μs | 17.79 μs | 4,438.6 μs |  1.03 |    0.00 |  914.0625 |        - |        - | 438.99 KB |        0.66 |
