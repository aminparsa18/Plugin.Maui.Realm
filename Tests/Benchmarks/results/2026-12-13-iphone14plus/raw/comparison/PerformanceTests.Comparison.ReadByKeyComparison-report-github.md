```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                       | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0    | Gen1   | Gen2   | Allocated | Alloc Ratio |
|--------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|--------:|-------:|-------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Find&#39;                    | 1000  |  2.487 μs | 0.0644 μs | 0.0426 μs |  2.494 μs |  1.00 |    0.02 |  1.0010 | 0.0171 | 0.0171 |     488 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 1000  | 32.194 μs | 1.2074 μs | 0.7986 μs | 31.774 μs | 12.95 |    0.37 | 14.9219 |      - |      - |    7456 B |       15.28 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 1000  |  5.870 μs | 0.1464 μs | 0.0968 μs |  5.903 μs |  2.36 |    0.05 |  2.0410 |      - |      - |     998 B |        2.05 |
|                                              |       |           |           |           |           |       |         |         |        |        |           |             |
| &#39;Plugin.Maui.Realm: Find&#39;                    | 10000 |  2.665 μs | 0.0118 μs | 0.0078 μs |  2.664 μs |  1.00 |    0.00 |  0.9961 | 0.0146 | 0.0146 |     488 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 10000 | 34.630 μs | 1.4857 μs | 0.9827 μs | 35.204 μs | 12.99 |    0.35 | 14.9219 |      - |      - |    7456 B |       15.28 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 10000 |  6.256 μs | 0.2477 μs | 0.1639 μs |  6.344 μs |  2.35 |    0.06 |  2.0410 |      - |      - |     998 B |        2.05 |
