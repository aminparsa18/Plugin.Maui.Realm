```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                       | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0    | Gen1   | Gen2   | Allocated | Alloc Ratio |
|--------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|--------:|-------:|-------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Find&#39;                    | 1000  |  2.498 μs | 0.0937 μs | 0.0620 μs |  2.514 μs |  1.00 |    0.03 |  1.0010 | 0.0171 | 0.0171 |     488 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 1000  | 33.091 μs | 1.2611 μs | 0.8341 μs | 33.171 μs | 13.25 |    0.45 | 14.9219 |      - |      - |    7456 B |       15.28 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 1000  |  5.760 μs | 0.2530 μs | 0.1674 μs |  5.654 μs |  2.31 |    0.08 |  2.0410 |      - |      - |     998 B |        2.05 |
|                                              |       |           |           |           |           |       |         |         |        |        |           |             |
| &#39;Plugin.Maui.Realm: Find&#39;                    | 10000 |  2.756 μs | 0.0240 μs | 0.0143 μs |  2.753 μs |  1.00 |    0.01 |  0.9961 | 0.0146 | 0.0146 |     488 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 10000 | 35.111 μs | 1.6153 μs | 1.0684 μs | 35.803 μs | 12.74 |    0.38 | 14.8828 |      - |      - |    7456 B |       15.28 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 10000 |  6.399 μs | 0.1607 μs | 0.1063 μs |  6.432 μs |  2.32 |    0.04 |  2.0410 |      - |      - |     998 B |        2.05 |
