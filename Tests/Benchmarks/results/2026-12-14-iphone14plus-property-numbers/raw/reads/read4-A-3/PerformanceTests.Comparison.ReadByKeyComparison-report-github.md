```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                       | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0    | Gen1   | Gen2   | Allocated | Alloc Ratio |
|--------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|--------:|-------:|-------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Find&#39;                    | 1000  |  2.873 μs | 0.0139 μs | 0.0092 μs |  2.875 μs |  1.00 |    0.00 |  1.0010 | 0.0098 | 0.0098 |     488 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 1000  | 37.533 μs | 0.7147 μs | 0.4727 μs | 37.744 μs | 13.07 |    0.16 | 14.9219 |      - |      - |    7456 B |       15.28 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 1000  |  6.767 μs | 0.0407 μs | 0.0269 μs |  6.765 μs |  2.36 |    0.01 |  2.0313 |      - |      - |     998 B |        2.05 |
|                                              |       |           |           |           |           |       |         |         |        |        |           |             |
| &#39;Plugin.Maui.Realm: Find&#39;                    | 10000 |  3.103 μs | 0.0277 μs | 0.0183 μs |  3.109 μs |  1.00 |    0.01 |  1.0010 | 0.0098 | 0.0098 |     488 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 10000 | 39.419 μs | 0.7427 μs | 0.4912 μs | 39.566 μs | 12.70 |    0.17 | 14.9219 |      - |      - |    7456 B |       15.28 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 10000 |  7.114 μs | 0.0337 μs | 0.0223 μs |  7.113 μs |  2.29 |    0.01 |  2.0410 |      - |      - |     998 B |        2.05 |
