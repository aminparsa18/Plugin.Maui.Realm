```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                     | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|----------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 1000  |   372.2 μs |  1.56 μs |  1.03 μs |   372.1 μs |  1.00 |  156.2500 |   1.4648 |   1.4648 |  75.86 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 1000  |   521.5 μs |  1.79 μs |  1.06 μs |   521.4 μs |  1.40 |  141.6016 |   2.9297 |   2.9297 |  69.42 KB |        0.92 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 1000  |   447.3 μs |  1.11 μs |  0.66 μs |   447.5 μs |  1.20 |  118.6523 |   6.3477 |   6.3477 |  59.38 KB |        0.78 |
|                                                            |       |            |          |          |            |       |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 10000 | 3,769.9 μs | 32.21 μs | 21.31 μs | 3,772.2 μs |  1.00 | 1445.3125 |  70.3125 |  70.3125 |    736 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 10000 | 5,600.7 μs | 70.65 μs | 46.73 μs | 5,617.5 μs |  1.49 | 1195.3125 | 195.3125 | 195.3125 | 616.45 KB |        0.84 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 10000 | 5,210.6 μs | 13.56 μs |  8.97 μs | 5,207.1 μs |  1.38 | 1195.3125 | 195.3125 | 195.3125 | 606.38 KB |        0.82 |
