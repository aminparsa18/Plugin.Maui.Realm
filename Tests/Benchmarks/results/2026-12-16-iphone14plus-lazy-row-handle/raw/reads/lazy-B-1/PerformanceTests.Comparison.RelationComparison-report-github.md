```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                  | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | RatioSD | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|-------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|--------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 1000  |   391.2 μs |  1.89 μs |  1.25 μs |   391.4 μs |  1.00 |    0.00 |  139.1602 |   2.4414 |   2.4414 |  68.79 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 1000  |   447.0 μs | 10.77 μs |  7.13 μs |   449.3 μs |  1.14 |    0.02 |  100.0977 |   0.9766 |   0.9766 |  48.41 KB |        0.70 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 1000  |   394.0 μs |  1.63 μs |  1.08 μs |   393.8 μs |  1.01 |    0.00 |   81.0547 |        - |        - |   38.6 KB |        0.56 |
|                                                         |       |            |          |          |            |       |         |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 10000 | 4,038.1 μs | 25.71 μs | 17.00 μs | 4,036.7 μs |  1.00 |    0.01 | 1453.1250 |  15.6250 |  15.6250 |  715.1 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 10000 | 5,215.1 μs | 61.55 μs | 40.71 μs | 5,221.1 μs |  1.29 |    0.01 |  867.1875 | 132.8125 | 132.8125 | 470.81 KB |        0.66 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 10000 | 4,603.1 μs | 11.47 μs |  6.00 μs | 4,604.5 μs |  1.14 |    0.00 |  914.0625 |        - |        - | 438.99 KB |        0.61 |
