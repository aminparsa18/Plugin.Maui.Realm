```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                       | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0    | Gen1   | Gen2   | Allocated | Alloc Ratio |
|--------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|--------:|-------:|-------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Find&#39;                    | 1000  |  2.711 μs | 0.0195 μs | 0.0129 μs |  2.709 μs |  1.00 |    0.01 |  0.9961 | 0.0098 | 0.0098 |     488 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 1000  | 36.986 μs | 0.7746 μs | 0.5124 μs | 37.120 μs | 13.64 |    0.19 | 14.9219 |      - |      - |    7456 B |       15.28 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 1000  |  6.816 μs | 0.0665 μs | 0.0440 μs |  6.814 μs |  2.51 |    0.02 |  2.0313 |      - |      - |     998 B |        2.05 |
|                                              |       |           |           |           |           |       |         |         |        |        |           |             |
| &#39;Plugin.Maui.Realm: Find&#39;                    | 10000 |  2.869 μs | 0.0144 μs | 0.0095 μs |  2.871 μs |  1.00 |    0.00 |  1.0010 | 0.0098 | 0.0098 |     488 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 10000 | 38.677 μs | 1.7086 μs | 1.1302 μs | 38.754 μs | 13.48 |    0.38 | 14.9219 |      - |      - |    7456 B |       15.28 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 10000 |  7.207 μs | 0.0322 μs | 0.0192 μs |  7.202 μs |  2.51 |    0.01 |  2.0410 |      - |      - |     998 B |        2.05 |
