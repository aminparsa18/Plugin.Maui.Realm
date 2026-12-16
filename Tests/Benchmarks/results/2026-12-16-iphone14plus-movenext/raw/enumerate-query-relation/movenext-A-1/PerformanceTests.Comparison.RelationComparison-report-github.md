```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                  | Rows  | Mean       | Error     | StdDev   | Median     | Ratio | RatioSD | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|-------------------------------------------------------- |------ |-----------:|----------:|---------:|-----------:|------:|--------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 1000  |   401.5 μs |   1.62 μs |  1.07 μs |   401.2 μs |  1.00 |    0.00 |  131.3477 |   2.4414 |   2.4414 |  64.88 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 1000  |   400.5 μs |   2.13 μs |  1.27 μs |   401.2 μs |  1.00 |    0.00 |  100.0977 |   0.9766 |   0.9766 |  48.41 KB |        0.75 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 1000  |   366.1 μs |   2.95 μs |  1.95 μs |   366.2 μs |  0.91 |    0.01 |   81.0547 |        - |        - |   38.6 KB |        0.60 |
|                                                         |       |            |           |          |            |       |         |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 10000 | 4,324.9 μs |  48.82 μs | 32.29 μs | 4,320.7 μs |  1.00 |    0.01 | 1367.1875 |  15.6250 |  15.6250 | 669.05 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 10000 | 4,829.3 μs | 106.89 μs | 70.70 μs | 4,835.4 μs |  1.12 |    0.02 |  859.3750 | 140.6250 | 140.6250 | 470.87 KB |        0.70 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 10000 | 4,310.2 μs |  34.01 μs | 22.50 μs | 4,314.0 μs |  1.00 |    0.01 |  914.0625 |        - |        - | 438.99 KB |        0.66 |
