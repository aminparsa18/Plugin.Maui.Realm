```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                       | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0    | Gen1   | Gen2   | Allocated | Alloc Ratio |
|--------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|--------:|-------:|-------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Find&#39;                    | 1000  |  2.691 μs | 0.0244 μs | 0.0161 μs |  2.698 μs |  1.00 |    0.01 |  0.9961 | 0.0146 | 0.0146 |     488 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 1000  | 34.761 μs | 1.6603 μs | 1.0982 μs | 34.673 μs | 12.92 |    0.40 | 14.9219 |      - |      - |    7456 B |       15.28 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 1000  |  6.150 μs | 0.3005 μs | 0.1988 μs |  6.254 μs |  2.29 |    0.07 |  2.0313 |      - |      - |     998 B |        2.05 |
|                                              |       |           |           |           |           |       |         |         |        |        |           |             |
| &#39;Plugin.Maui.Realm: Find&#39;                    | 10000 |  2.815 μs | 0.0474 μs | 0.0313 μs |  2.819 μs |  1.00 |    0.02 |  1.0010 | 0.0098 | 0.0098 |     488 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 10000 | 40.297 μs | 2.7007 μs | 1.6072 μs | 40.998 μs | 14.31 |    0.56 | 14.9219 |      - |      - |    7456 B |       15.28 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 10000 |  7.193 μs | 0.0223 μs | 0.0148 μs |  7.191 μs |  2.56 |    0.03 |  2.0313 |      - |      - |     998 B |        2.05 |
