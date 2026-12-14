```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                  | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|-------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 1000  |   503.6 μs |  1.05 μs |  0.69 μs |   503.7 μs |  1.00 |  130.8594 |   2.9297 |   2.9297 |  64.92 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 1000  |   443.4 μs |  2.59 μs |  1.54 μs |   444.0 μs |  0.88 |  100.0977 |   0.9766 |   0.9766 |  48.41 KB |        0.75 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 1000  |   389.1 μs |  2.57 μs |  1.70 μs |   389.1 μs |  0.77 |   81.0547 |        - |        - |   38.6 KB |        0.59 |
|                                                         |       |            |          |          |            |       |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 10000 | 5,007.2 μs | 23.44 μs | 15.50 μs | 5,006.0 μs |  1.00 | 1367.1875 |  15.6250 |  15.6250 | 669.06 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 10000 | 5,112.5 μs | 72.39 μs | 43.08 μs | 5,120.3 μs |  1.02 |  859.3750 | 140.6250 | 140.6250 | 470.72 KB |        0.70 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 10000 | 4,485.9 μs | 13.93 μs |  9.21 μs | 4,486.7 μs |  0.90 |  914.0625 |        - |        - | 438.98 KB |        0.66 |
