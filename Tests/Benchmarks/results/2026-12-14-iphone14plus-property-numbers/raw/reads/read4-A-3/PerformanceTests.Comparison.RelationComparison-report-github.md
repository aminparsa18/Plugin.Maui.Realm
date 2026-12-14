```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                  | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|-------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 1000  |   500.0 μs |  7.49 μs |  4.95 μs |   500.4 μs |  1.00 |  130.8594 |   2.9297 |   2.9297 |  64.78 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 1000  |   447.6 μs |  3.34 μs |  2.21 μs |   447.1 μs |  0.90 |  100.0977 |   0.9766 |   0.9766 |  48.41 KB |        0.75 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 1000  |   396.6 μs |  1.08 μs |  0.64 μs |   396.7 μs |  0.79 |   81.0547 |        - |        - |   38.6 KB |        0.60 |
|                                                         |       |            |          |          |            |       |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 10000 | 5,019.5 μs |  7.67 μs |  5.07 μs | 5,021.1 μs |  1.00 | 1367.1875 |  15.6250 |  15.6250 | 668.94 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 10000 | 5,242.5 μs | 46.25 μs | 30.59 μs | 5,235.3 μs |  1.04 |  859.3750 | 140.6250 | 140.6250 | 470.87 KB |        0.70 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 10000 | 4,630.1 μs | 12.46 μs |  8.24 μs | 4,633.5 μs |  0.92 |  914.0625 |        - |        - | 438.99 KB |        0.66 |
