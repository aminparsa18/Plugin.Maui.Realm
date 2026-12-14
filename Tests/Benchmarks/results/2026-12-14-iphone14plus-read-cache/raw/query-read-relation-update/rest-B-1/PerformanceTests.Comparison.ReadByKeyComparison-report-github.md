```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                       | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0    | Gen1   | Gen2   | Allocated | Alloc Ratio |
|--------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|--------:|-------:|-------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Find&#39;                    | 1000  |  2.598 μs | 0.0482 μs | 0.0319 μs |  2.596 μs |  1.00 |    0.02 |  1.0010 | 0.0098 | 0.0098 |     488 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 1000  | 35.636 μs | 1.2728 μs | 0.8419 μs | 35.979 μs | 13.72 |    0.35 | 14.9219 |      - |      - |    7456 B |       15.28 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 1000  |  6.552 μs | 0.1580 μs | 0.1045 μs |  6.523 μs |  2.52 |    0.05 |  2.0410 |      - |      - |     998 B |        2.05 |
|                                              |       |           |           |           |           |       |         |         |        |        |           |             |
| &#39;Plugin.Maui.Realm: Find&#39;                    | 10000 |  3.024 μs | 0.0220 μs | 0.0146 μs |  3.019 μs |  1.00 |    0.01 |  1.0010 | 0.0098 | 0.0098 |     488 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 10000 | 37.692 μs | 0.3878 μs | 0.2308 μs | 37.797 μs | 12.47 |    0.09 | 14.9219 |      - |      - |    7456 B |       15.28 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 10000 |  7.043 μs | 0.0627 μs | 0.0415 μs |  7.045 μs |  2.33 |    0.02 |  2.0410 |      - |      - |     998 B |        2.05 |
