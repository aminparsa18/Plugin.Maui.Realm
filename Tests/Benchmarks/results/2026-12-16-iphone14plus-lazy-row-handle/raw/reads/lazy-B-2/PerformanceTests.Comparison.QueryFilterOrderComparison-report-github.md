```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                     | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|----------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 1000  |   379.2 μs |  0.93 μs |  0.62 μs |   378.9 μs |  1.00 |  156.2500 |   1.4648 |   1.4648 |  75.86 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 1000  |   529.5 μs |  1.85 μs |  1.22 μs |   529.1 μs |  1.40 |  143.5547 |   2.9297 |   2.9297 |  69.42 KB |        0.92 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 1000  |   448.7 μs |  1.56 μs |  0.93 μs |   449.2 μs |  1.18 |  118.6523 |   6.3477 |   6.3477 |  59.38 KB |        0.78 |
|                                                            |       |            |          |          |            |       |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 10000 | 3,792.6 μs | 32.99 μs | 21.82 μs | 3,786.7 μs |  1.00 | 1445.3125 |  70.3125 |  70.3125 |    736 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 10000 | 5,658.7 μs | 33.88 μs | 22.41 μs | 5,655.5 μs |  1.49 | 1195.3125 | 195.3125 | 195.3125 | 616.45 KB |        0.84 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 10000 | 5,300.9 μs | 12.05 μs |  7.17 μs | 5,299.4 μs |  1.40 | 1195.3125 | 195.3125 | 195.3125 | 606.38 KB |        0.82 |
