```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                  | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|-------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 1000  |   489.5 μs |  1.78 μs |  1.18 μs |   489.7 μs |  1.00 |  130.8594 |   2.9297 |   2.9297 |  64.78 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 1000  |   445.6 μs |  2.87 μs |  1.90 μs |   446.2 μs |  0.91 |  100.0977 |   0.9766 |   0.9766 |  48.41 KB |        0.75 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 1000  |   390.7 μs |  1.24 μs |  0.74 μs |   390.6 μs |  0.80 |   81.0547 |        - |        - |   38.6 KB |        0.60 |
|                                                         |       |            |          |          |            |       |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 10000 | 4,936.0 μs | 40.54 μs | 26.81 μs | 4,938.5 μs |  1.00 | 1367.1875 |  15.6250 |  15.6250 | 668.92 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 10000 | 5,167.1 μs | 30.38 μs | 20.10 μs | 5,164.2 μs |  1.05 |  859.3750 | 140.6250 | 140.6250 | 470.72 KB |        0.70 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 10000 | 4,551.4 μs | 32.61 μs | 21.57 μs | 4,554.8 μs |  0.92 |  914.0625 |        - |        - | 438.98 KB |        0.66 |
