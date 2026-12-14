```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                       | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0    | Gen1   | Gen2   | Allocated | Alloc Ratio |
|--------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|--------:|-------:|-------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Find&#39;                    | 1000  |  2.267 μs | 0.0685 μs | 0.0453 μs |  2.266 μs |  1.00 |    0.03 |  1.0059 | 0.0122 | 0.0122 |     488 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 1000  | 33.117 μs | 1.1372 μs | 0.7522 μs | 33.293 μs | 14.61 |    0.42 | 14.9219 |      - |      - |    7456 B |       15.28 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 1000  |  5.794 μs | 0.2465 μs | 0.1630 μs |  5.874 μs |  2.56 |    0.08 |  2.0410 |      - |      - |     998 B |        2.05 |
|                                              |       |           |           |           |           |       |         |         |        |        |           |             |
| &#39;Plugin.Maui.Realm: Find&#39;                    | 10000 |  2.515 μs | 0.0362 μs | 0.0239 μs |  2.520 μs |  1.00 |    0.01 |  1.0083 | 0.0073 | 0.0073 |     488 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 10000 | 35.135 μs | 1.4379 μs | 0.9511 μs | 35.459 μs | 13.97 |    0.38 | 14.9219 |      - |      - |    7456 B |       15.28 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 10000 |  6.239 μs | 0.3009 μs | 0.1990 μs |  6.342 μs |  2.48 |    0.08 |  2.0410 |      - |      - |     998 B |        2.05 |
