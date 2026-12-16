```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                  | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|-------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 1000  |   414.8 μs |  3.19 μs |  2.11 μs |   415.0 μs |  1.00 |  131.3477 |   2.4414 |   2.4414 |   64.9 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 1000  |   428.3 μs |  7.41 μs |  4.90 μs |   430.9 μs |  1.03 |  100.0977 |   0.9766 |   0.9766 |  48.41 KB |        0.75 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 1000  |   392.3 μs |  2.14 μs |  1.42 μs |   392.5 μs |  0.95 |   81.0547 |        - |        - |   38.6 KB |        0.59 |
|                                                         |       |            |          |          |            |       |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 10000 | 4,386.2 μs |  7.58 μs |  4.51 μs | 4,384.4 μs |  1.00 | 1367.1875 |  15.6250 |  15.6250 | 669.07 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 10000 | 5,092.8 μs | 95.69 μs | 63.29 μs | 5,060.1 μs |  1.16 |  875.0000 | 125.0000 | 125.0000 | 470.76 KB |        0.70 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 10000 | 4,505.5 μs | 24.51 μs | 14.59 μs | 4,505.5 μs |  1.03 |  914.0625 |        - |        - | 438.99 KB |        0.66 |
