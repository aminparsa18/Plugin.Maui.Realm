```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                     | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|----------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 1000  |   417.3 μs |  3.02 μs |  2.00 μs |   417.2 μs |  1.00 |  148.4375 |   2.4414 |   2.4414 |  72.71 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 1000  |   496.8 μs |  7.62 μs |  5.04 μs |   496.3 μs |  1.19 |  144.5313 |   2.9297 |   2.9297 |  69.57 KB |        0.96 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 1000  |   438.1 μs |  2.36 μs |  1.56 μs |   438.0 μs |  1.05 |  118.6523 |   6.3477 |   6.3477 |  59.38 KB |        0.82 |
|                                                            |       |            |          |          |            |       |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 10000 | 4,342.7 μs | 25.69 μs | 16.99 μs | 4,343.8 μs |  1.00 | 1390.6250 |  46.8750 |  46.8750 | 702.26 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 10000 | 5,542.5 μs | 18.29 μs | 12.10 μs | 5,536.7 μs |  1.28 | 1195.3125 | 195.3125 | 195.3125 | 616.59 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 10000 | 5,159.5 μs | 16.10 μs |  9.58 μs | 5,157.0 μs |  1.19 | 1187.5000 | 195.3125 | 195.3125 | 606.38 KB |        0.86 |
