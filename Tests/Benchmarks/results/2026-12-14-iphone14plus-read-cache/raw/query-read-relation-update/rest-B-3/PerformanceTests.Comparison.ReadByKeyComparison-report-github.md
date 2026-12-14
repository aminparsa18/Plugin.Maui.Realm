```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                       | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0    | Gen1   | Gen2   | Allocated | Alloc Ratio |
|--------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|--------:|-------:|-------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Find&#39;                    | 1000  |  2.491 μs | 0.0461 μs | 0.0305 μs |  2.482 μs |  1.00 |    0.02 |  0.9961 | 0.0098 | 0.0098 |     488 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 1000  | 34.091 μs | 1.6891 μs | 1.1172 μs | 33.516 μs | 13.69 |    0.46 | 14.9219 |      - |      - |    7456 B |       15.28 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 1000  |  6.160 μs | 0.2947 μs | 0.1949 μs |  6.252 μs |  2.47 |    0.08 |  2.0313 |      - |      - |     998 B |        2.05 |
|                                              |       |           |           |           |           |       |         |         |        |        |           |             |
| &#39;Plugin.Maui.Realm: Find&#39;                    | 10000 |  3.042 μs | 0.1951 μs | 0.1291 μs |  3.107 μs |  1.00 |    0.06 |  1.0010 | 0.0098 | 0.0098 |     488 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 10000 | 39.068 μs | 0.3221 μs | 0.2131 μs | 39.061 μs | 12.87 |    0.55 | 14.9219 |      - |      - |    7456 B |       15.28 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 10000 |  7.108 μs | 0.0430 μs | 0.0285 μs |  7.105 μs |  2.34 |    0.10 |  2.0313 |      - |      - |     998 B |        2.05 |
