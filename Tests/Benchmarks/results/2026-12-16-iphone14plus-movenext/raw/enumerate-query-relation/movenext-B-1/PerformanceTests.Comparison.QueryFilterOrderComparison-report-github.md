```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                     | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | RatioSD | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|----------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|--------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 1000  |   373.6 μs |  5.35 μs |  3.54 μs |   373.4 μs |  1.00 |    0.01 |  148.4375 |   2.4414 |   2.4414 |  72.83 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 1000  |   477.4 μs | 10.99 μs |  7.27 μs |   479.4 μs |  1.28 |    0.02 |  143.5547 |   2.9297 |   2.9297 |  69.42 KB |        0.95 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 1000  |   425.3 μs |  7.92 μs |  5.24 μs |   427.6 μs |  1.14 |    0.02 |  118.6523 |   6.3477 |   6.3477 |  59.38 KB |        0.82 |
|                                                            |       |            |          |          |            |       |         |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 10000 | 3,855.0 μs |  8.29 μs |  5.48 μs | 3,852.5 μs |  1.00 |    0.00 | 1394.5313 |  42.9688 |  42.9688 | 702.34 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 10000 | 5,395.0 μs | 37.67 μs | 24.92 μs | 5,408.3 μs |  1.40 |    0.01 | 1109.3750 | 195.3125 | 195.3125 | 616.45 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 10000 | 5,133.1 μs | 27.41 μs | 18.13 μs | 5,130.7 μs |  1.33 |    0.00 | 1195.3125 | 195.3125 | 195.3125 | 606.38 KB |        0.86 |
