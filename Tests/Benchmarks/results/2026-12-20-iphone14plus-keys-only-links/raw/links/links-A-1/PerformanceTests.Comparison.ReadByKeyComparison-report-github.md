```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                       | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0    | Gen1   | Gen2   | Allocated | Alloc Ratio |
|--------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|--------:|-------:|-------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Find&#39;                    | 1000  |  2.754 μs | 0.0160 μs | 0.0106 μs |  2.755 μs |  1.00 |    0.01 |  0.9961 | 0.0195 | 0.0195 |     504 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 1000  | 37.374 μs | 0.7686 μs | 0.5084 μs | 37.583 μs | 13.57 |    0.18 | 14.9609 |      - |      - |    7456 B |       14.79 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 1000  |  6.919 μs | 0.0182 μs | 0.0108 μs |  6.920 μs |  2.51 |    0.01 |  2.0410 |      - |      - |     998 B |        1.98 |
|                                              |       |           |           |           |           |       |         |         |        |        |           |             |
| &#39;Plugin.Maui.Realm: Find&#39;                    | 10000 |  2.943 μs | 0.0631 μs | 0.0417 μs |  2.939 μs |  1.00 |    0.02 |  1.0059 | 0.0098 | 0.0098 |     504 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 10000 | 37.830 μs | 0.4741 μs | 0.3136 μs | 38.009 μs | 12.86 |    0.20 | 14.9609 |      - |      - |    7456 B |       14.79 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 10000 |  7.079 μs | 0.0217 μs | 0.0113 μs |  7.081 μs |  2.41 |    0.03 |  2.0410 |      - |      - |     998 B |        1.98 |
