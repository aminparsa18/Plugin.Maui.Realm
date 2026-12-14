```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                       | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0    | Gen1   | Gen2   | Allocated | Alloc Ratio |
|--------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|--------:|-------:|-------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Find&#39;                    | 1000  |  2.822 μs | 0.0102 μs | 0.0068 μs |  2.821 μs |  1.00 |    0.00 |  0.9961 | 0.0098 | 0.0098 |     488 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 1000  | 37.071 μs | 0.7939 μs | 0.4725 μs | 37.288 μs | 13.14 |    0.16 | 14.9219 |      - |      - |    7456 B |       15.28 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 1000  |  6.807 μs | 0.0590 μs | 0.0390 μs |  6.790 μs |  2.41 |    0.01 |  2.0313 |      - |      - |     998 B |        2.05 |
|                                              |       |           |           |           |           |       |         |         |        |        |           |             |
| &#39;Plugin.Maui.Realm: Find&#39;                    | 10000 |  3.019 μs | 0.0078 μs | 0.0047 μs |  3.022 μs |  1.00 |    0.00 |  1.0010 | 0.0098 | 0.0098 |     488 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 10000 | 38.916 μs | 1.5782 μs | 1.0439 μs | 39.497 μs | 12.89 |    0.33 | 14.9219 |      - |      - |    7456 B |       15.28 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 10000 |  7.188 μs | 0.0134 μs | 0.0088 μs |  7.187 μs |  2.38 |    0.00 |  2.0313 |      - |      - |     998 B |        2.05 |
