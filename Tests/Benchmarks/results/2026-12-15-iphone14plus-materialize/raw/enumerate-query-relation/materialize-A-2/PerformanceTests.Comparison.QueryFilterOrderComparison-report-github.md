```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                     | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|----------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 1000  |   413.6 μs |  2.59 μs |  1.54 μs |   413.7 μs |  1.00 |  147.9492 |   2.4414 |   2.4414 |  72.55 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 1000  |   500.9 μs |  1.67 μs |  1.10 μs |   501.1 μs |  1.21 |  143.5547 |   2.9297 |   2.9297 |  69.56 KB |        0.96 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 1000  |   438.8 μs |  1.37 μs |  0.91 μs |   439.2 μs |  1.06 |  118.6523 |   6.3477 |   6.3477 |  59.38 KB |        0.82 |
|                                                            |       |            |          |          |            |       |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 10000 | 4,258.0 μs | 22.11 μs | 14.63 μs | 4,256.9 μs |  1.00 | 1390.6250 |  46.8750 |  46.8750 | 702.11 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 10000 | 5,573.6 μs |  9.87 μs |  5.16 μs | 5,573.6 μs |  1.31 | 1195.3125 | 195.3125 | 195.3125 | 616.59 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 10000 | 5,214.0 μs | 20.95 μs | 13.86 μs | 5,216.7 μs |  1.22 | 1195.3125 | 195.3125 | 195.3125 | 606.38 KB |        0.86 |
