```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                  | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|-------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 1000  |   482.9 μs |  6.21 μs |  4.11 μs |   482.1 μs |  1.00 |  130.8594 |   2.4414 |   2.4414 |  64.77 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 1000  |   447.8 μs |  4.37 μs |  2.89 μs |   447.6 μs |  0.93 |  100.0977 |   0.9766 |   0.9766 |  48.41 KB |        0.75 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 1000  |   392.0 μs |  2.06 μs |  1.37 μs |   391.9 μs |  0.81 |   81.0547 |        - |        - |   38.6 KB |        0.60 |
|                                                         |       |            |          |          |            |       |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 10000 | 4,896.7 μs | 47.55 μs | 31.45 μs | 4,907.3 μs |  1.00 | 1359.3750 |  15.6250 |  15.6250 |  668.9 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 10000 | 5,187.3 μs | 42.36 μs | 28.02 μs | 5,181.1 μs |  1.06 |  859.3750 | 140.6250 | 140.6250 | 470.72 KB |        0.70 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 10000 | 4,577.1 μs | 18.42 μs | 10.96 μs | 4,575.9 μs |  0.93 |  914.0625 |        - |        - | 438.98 KB |        0.66 |
