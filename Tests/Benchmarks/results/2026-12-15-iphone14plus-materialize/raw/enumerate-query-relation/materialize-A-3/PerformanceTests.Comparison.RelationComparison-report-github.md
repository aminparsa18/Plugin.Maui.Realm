```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                  | Rows  | Mean       | Error     | StdDev    | Median     | Ratio | RatioSD | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|-------------------------------------------------------- |------ |-----------:|----------:|----------:|-----------:|------:|--------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 1000  |   444.7 μs |   0.98 μs |   0.65 μs |   444.7 μs |  1.00 |    0.00 |  131.8359 |   2.4414 |   2.4414 |  64.93 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 1000  |   432.0 μs |   4.70 μs |   3.11 μs |   433.7 μs |  0.97 |    0.01 |  100.0977 |   0.9766 |   0.9766 |  48.41 KB |        0.75 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 1000  |   388.7 μs |   2.53 μs |   1.67 μs |   388.2 μs |  0.87 |    0.00 |   81.0547 |        - |        - |  38.61 KB |        0.59 |
|                                                         |       |            |           |           |            |       |         |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 10000 | 4,709.3 μs |  15.82 μs |  10.46 μs | 4,709.3 μs |  1.00 |    0.00 | 1367.1875 |  15.6250 |  15.6250 |  669.1 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 10000 | 5,129.6 μs | 365.76 μs | 191.30 μs | 5,039.3 μs |  1.09 |    0.04 |  859.3750 | 140.6250 | 140.6250 | 470.87 KB |        0.70 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 10000 | 4,553.4 μs |   9.87 μs |   6.53 μs | 4,553.3 μs |  0.97 |    0.00 |  914.0625 |        - |        - | 438.99 KB |        0.66 |
