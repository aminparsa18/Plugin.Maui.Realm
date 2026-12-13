```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                  | Rows  | Mean       | Error     | StdDev    | Median     | Ratio | RatioSD | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|-------------------------------------------------------- |------ |-----------:|----------:|----------:|-----------:|------:|--------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 1000  |   385.3 μs |  11.20 μs |   7.41 μs |   385.8 μs |  1.00 |    0.03 |  132.3242 |   2.4414 |   2.4414 |  64.74 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 1000  |   378.1 μs |  15.79 μs |  10.44 μs |   378.3 μs |  0.98 |    0.03 |  100.0977 |   0.9766 |   0.9766 |   48.4 KB |        0.75 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 1000  |   337.3 μs |  12.97 μs |   8.58 μs |   341.9 μs |  0.88 |    0.03 |   81.0547 |        - |        - |   38.6 KB |        0.60 |
|                                                         |       |            |           |           |            |       |         |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where(Category.Name) + link access&#39; | 10000 | 4,384.8 μs | 106.19 μs |  70.24 μs | 4,363.4 μs |  1.00 |    0.02 | 1367.1875 |  15.6250 |  15.6250 | 668.86 KB |        1.00 |
| &#39;sqlite-net-pcl: Query with JOIN&#39;                       | 10000 | 4,587.0 μs | 240.08 μs | 158.80 μs | 4,574.8 μs |  1.05 |    0.04 |  859.3750 | 140.6250 | 140.6250 | 470.48 KB |        0.70 |
| &#39;Microsoft.Data.Sqlite: SELECT with JOIN&#39;               | 10000 | 4,101.9 μs | 194.37 μs | 128.57 μs | 4,173.2 μs |  0.94 |    0.03 |  914.0625 |        - |        - | 438.97 KB |        0.66 |
