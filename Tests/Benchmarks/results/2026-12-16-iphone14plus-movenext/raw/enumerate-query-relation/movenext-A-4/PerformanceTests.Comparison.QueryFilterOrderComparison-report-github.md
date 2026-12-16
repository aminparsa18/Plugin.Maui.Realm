```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                     | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | RatioSD | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|----------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|--------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 1000  |   378.5 μs |  3.07 μs |  2.03 μs |   378.2 μs |  1.00 |    0.01 |  148.4375 |   2.4414 |   2.4414 |  72.66 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 1000  |   471.2 μs | 16.84 μs | 11.14 μs |   463.6 μs |  1.25 |    0.03 |  143.5547 |   3.4180 |   3.4180 |  69.42 KB |        0.96 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 1000  |   413.7 μs |  5.99 μs |  3.96 μs |   412.0 μs |  1.09 |    0.01 |  118.6523 |   6.3477 |   6.3477 |  59.38 KB |        0.82 |
|                                                            |       |            |          |          |            |       |         |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 10000 | 3,935.8 μs | 53.48 μs | 35.37 μs | 3,946.2 μs |  1.00 |    0.01 | 1410.1563 |  42.9688 |  42.9688 | 702.16 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 10000 | 5,018.8 μs | 13.29 μs |  8.79 μs | 5,023.1 μs |  1.28 |    0.01 | 1195.3125 | 195.3125 | 195.3125 | 616.45 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 10000 | 4,858.7 μs | 29.64 μs | 19.61 μs | 4,863.8 μs |  1.23 |    0.01 | 1195.3125 | 195.3125 | 195.3125 | 606.38 KB |        0.86 |
