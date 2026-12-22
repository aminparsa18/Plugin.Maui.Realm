```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 using MonoVM, Arm64 VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                   | Rows  | Mean     | Error   | StdDev  | Median   | Ratio | Gen0   | Allocated | Alloc Ratio |
|--------------------------------------------------------- |------ |---------:|--------:|--------:|---------:|------:|-------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: open + Find + close&#39;                 | 1000  | 337.4 μs | 2.64 μs | 1.75 μs | 336.9 μs |  1.00 | 0.9766 |   4.37 KB |        1.00 |
| &#39;Plugin.Maui.Realm (encrypted): open + Find + close&#39;     | 1000  | 676.0 μs | 3.96 μs | 2.62 μs | 675.6 μs |  2.00 | 0.9766 |    4.4 KB |        1.01 |
| &#39;sqlite-net-pcl: open + PRAGMAs + Find + close&#39;          | 1000  | 433.0 μs | 4.67 μs | 2.78 μs | 433.7 μs |  1.28 | 2.4414 |  10.95 KB |        2.51 |
| &#39;Microsoft.Data.Sqlite: open + PRAGMAs + SELECT + close&#39; | 1000  | 425.8 μs | 3.57 μs | 2.12 μs | 425.7 μs |  1.26 | 1.4648 |    7.1 KB |        1.62 |
|                                                          |       |          |         |         |          |       |        |           |             |
| &#39;Plugin.Maui.Realm: open + Find + close&#39;                 | 10000 | 370.9 μs | 1.84 μs | 1.22 μs | 370.5 μs |  1.00 | 0.9766 |   4.37 KB |        1.00 |
| &#39;Plugin.Maui.Realm (encrypted): open + Find + close&#39;     | 10000 | 696.8 μs | 3.89 μs | 2.57 μs | 697.0 μs |  1.88 | 0.9766 |    4.4 KB |        1.01 |
| &#39;sqlite-net-pcl: open + PRAGMAs + Find + close&#39;          | 10000 | 450.3 μs | 4.09 μs | 2.43 μs | 450.0 μs |  1.21 | 2.4414 |  10.95 KB |        2.51 |
| &#39;Microsoft.Data.Sqlite: open + PRAGMAs + SELECT + close&#39; | 10000 | 425.7 μs | 3.45 μs | 2.05 μs | 426.1 μs |  1.15 | 1.4648 |    7.1 KB |        1.62 |
