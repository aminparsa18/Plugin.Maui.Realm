```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                  | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|-------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 1000  |   532.6 μs |  6.74 μs |  4.46 μs |   533.3 μs |  1.00 |  130.8594 |   2.9297 |   2.9297 |  64.78 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 1000  |   464.8 μs |  4.74 μs |  3.14 μs |   465.6 μs |  0.87 |  100.0977 |   0.9766 |   0.9766 |  48.41 KB |        0.75 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 1000  |   407.0 μs |  3.92 μs |  2.60 μs |   405.6 μs |  0.76 |   81.0547 |        - |        - |   38.6 KB |        0.60 |
|                                                         |       |            |          |          |            |       |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 10000 | 5,114.6 μs |  9.79 μs |  5.83 μs | 5,114.9 μs |  1.00 | 1367.1875 |  15.6250 |  15.6250 | 668.92 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 10000 | 5,209.9 μs | 49.63 μs | 32.82 μs | 5,207.8 μs |  1.02 |  859.3750 | 140.6250 | 140.6250 | 470.72 KB |        0.70 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 10000 | 4,590.7 μs | 16.45 μs |  9.79 μs | 4,588.2 μs |  0.90 |  914.0625 |        - |        - | 438.98 KB |        0.66 |
