```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                       | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0    | Gen1   | Gen2   | Allocated | Alloc Ratio |
|--------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|--------:|-------:|-------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Find&#39;                    | 1000  |  2.257 μs | 0.0588 μs | 0.0389 μs |  2.270 μs |  1.00 |    0.02 |  1.0059 | 0.0122 | 0.0122 |     488 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 1000  | 32.011 μs | 1.1078 μs | 0.7327 μs | 31.637 μs | 14.19 |    0.39 | 14.9219 |      - |      - |    7456 B |       15.28 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 1000  |  5.795 μs | 0.2715 μs | 0.1796 μs |  5.793 μs |  2.57 |    0.09 |  2.0313 |      - |      - |     998 B |        2.05 |
|                                              |       |           |           |           |           |       |         |         |        |        |           |             |
| &#39;Plugin.Maui.Realm: Find&#39;                    | 10000 |  2.508 μs | 0.0183 μs | 0.0121 μs |  2.511 μs |  1.00 |    0.01 |  1.0059 | 0.0073 | 0.0073 |     488 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 10000 | 34.344 μs | 1.6107 μs | 1.0654 μs | 35.089 μs | 13.69 |    0.41 | 14.9219 |      - |      - |    7456 B |       15.28 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 10000 |  6.251 μs | 0.3482 μs | 0.2303 μs |  6.257 μs |  2.49 |    0.09 |  2.0410 |      - |      - |     998 B |        2.05 |
