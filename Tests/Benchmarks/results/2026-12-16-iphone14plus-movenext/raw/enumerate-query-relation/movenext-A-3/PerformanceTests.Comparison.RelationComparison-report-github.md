```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                  | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|-------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 1000  |   436.4 μs |  0.87 μs |  0.58 μs |   436.6 μs |  1.00 |  131.3477 |   2.4414 |   2.4414 |  64.88 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 1000  |   450.3 μs |  4.00 μs |  2.65 μs |   450.8 μs |  1.03 |  100.0977 |   0.9766 |   0.9766 |  48.41 KB |        0.75 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 1000  |   402.2 μs |  1.88 μs |  1.12 μs |   402.4 μs |  0.92 |   81.0547 |        - |        - |   38.6 KB |        0.59 |
|                                                         |       |            |          |          |            |       |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 10000 | 4,685.4 μs | 55.34 μs | 36.61 μs | 4,682.3 μs |  1.00 | 1367.1875 |  15.6250 |  15.6250 | 669.05 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 10000 | 5,302.0 μs | 66.26 μs | 43.83 μs | 5,302.0 μs |  1.13 |  859.3750 | 140.6250 | 140.6250 | 470.87 KB |        0.70 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 10000 | 4,652.9 μs |  9.41 μs |  5.60 μs | 4,651.3 μs |  0.99 |  914.0625 |        - |        - | 438.99 KB |        0.66 |
