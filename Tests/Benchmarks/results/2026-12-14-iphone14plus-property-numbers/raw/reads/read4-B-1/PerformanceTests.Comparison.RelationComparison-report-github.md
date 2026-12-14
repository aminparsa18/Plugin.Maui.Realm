```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                  | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | RatioSD | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|-------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|--------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 1000  |   462.9 μs | 11.63 μs |  7.69 μs |   465.6 μs |  1.00 |    0.02 |  131.8359 |   2.4414 |   2.4414 |     65 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 1000  |   434.5 μs |  7.20 μs |  4.76 μs |   431.7 μs |  0.94 |    0.02 |  100.0977 |   0.9766 |   0.9766 |  48.41 KB |        0.74 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 1000  |   385.1 μs |  1.27 μs |  0.75 μs |   385.1 μs |  0.83 |    0.01 |   81.0547 |        - |        - |   38.6 KB |        0.59 |
|                                                         |       |            |          |          |            |       |         |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 10000 | 4,629.1 μs | 33.97 μs | 22.47 μs | 4,630.4 μs |  1.00 |    0.01 | 1367.1875 |  15.6250 |  15.6250 | 669.17 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 10000 | 5,021.9 μs | 35.89 μs | 23.74 μs | 5,027.6 μs |  1.08 |    0.01 |  859.3750 | 140.6250 | 140.6250 | 470.87 KB |        0.70 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 10000 | 4,503.6 μs | 16.60 μs | 10.98 μs | 4,505.1 μs |  0.97 |    0.01 |  914.0625 |        - |        - | 438.99 KB |        0.66 |
