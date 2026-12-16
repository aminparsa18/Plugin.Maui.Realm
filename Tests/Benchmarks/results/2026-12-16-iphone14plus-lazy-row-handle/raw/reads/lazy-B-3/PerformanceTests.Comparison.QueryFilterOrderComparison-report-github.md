```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                     | Rows  | Mean       | Error    | StdDev   | Median     | Ratio | Gen0      | Gen1     | Gen2     | Allocated | Alloc Ratio |
|----------------------------------------------------------- |------ |-----------:|---------:|---------:|-----------:|------:|----------:|---------:|---------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 1000  |   381.4 μs |  4.52 μs |  2.99 μs |   381.7 μs |  1.00 |  156.2500 |   1.4648 |   1.4648 |  75.86 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 1000  |   528.0 μs |  1.97 μs |  1.17 μs |   527.9 μs |  1.38 |  143.5547 |   2.9297 |   2.9297 |  69.56 KB |        0.92 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 1000  |   445.8 μs |  0.86 μs |  0.57 μs |   445.8 μs |  1.17 |  118.6523 |   6.3477 |   6.3477 |  59.38 KB |        0.78 |
|                                                            |       |            |          |          |            |       |           |          |          |           |             |
| &#39;Plugin.Maui.Realm: Where + OrderByDescending + ToList&#39;    | 10000 | 3,806.1 μs | 34.97 μs | 23.13 μs | 3,800.8 μs |  1.00 | 1468.7500 |  70.3125 |  70.3125 |    736 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.Where + OrderByDescending + ToList&#39; | 10000 | 5,638.1 μs | 50.56 μs | 33.44 μs | 5,636.8 μs |  1.48 | 1195.3125 | 195.3125 | 195.3125 | 616.59 KB |        0.84 |
| &#39;Microsoft.Data.Sqlite: SELECT ... ORDER BY&#39;               | 10000 | 5,289.8 μs | 34.53 μs | 22.84 μs | 5,284.3 μs |  1.39 | 1195.3125 | 195.3125 | 195.3125 | 606.38 KB |        0.82 |
