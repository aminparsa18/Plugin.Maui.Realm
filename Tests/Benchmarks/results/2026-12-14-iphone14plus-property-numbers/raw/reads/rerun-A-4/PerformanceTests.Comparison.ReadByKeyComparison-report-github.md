```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                       | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0    | Gen1   | Gen2   | Allocated | Alloc Ratio |
|--------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|--------:|-------:|-------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Find&#39;                    | 1000  |  2.334 μs | 0.0710 μs | 0.0469 μs |  2.331 μs |  1.00 |    0.03 |  1.0059 | 0.0122 | 0.0122 |     488 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 1000  | 32.714 μs | 1.4356 μs | 0.9496 μs | 33.114 μs | 14.02 |    0.47 | 14.9219 |      - |      - |    7456 B |       15.28 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 1000  |  5.824 μs | 0.2811 μs | 0.1860 μs |  5.935 μs |  2.50 |    0.09 |  2.0313 |      - |      - |     998 B |        2.05 |
|                                              |       |           |           |           |           |       |         |         |        |        |           |             |
| &#39;Plugin.Maui.Realm: Find&#39;                    | 10000 |  2.536 μs | 0.0182 μs | 0.0095 μs |  2.540 μs |  1.00 |    0.01 |  1.0010 | 0.0098 | 0.0098 |     488 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 10000 | 34.814 μs | 1.3326 μs | 0.8814 μs | 35.212 μs | 13.73 |    0.34 | 14.9219 |      - |      - |    7456 B |       15.28 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 10000 |  6.248 μs | 0.2983 μs | 0.1973 μs |  6.353 μs |  2.46 |    0.07 |  2.0313 |      - |      - |     998 B |        2.05 |
