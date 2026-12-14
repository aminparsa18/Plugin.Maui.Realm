```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                       | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0    | Gen1   | Gen2   | Allocated | Alloc Ratio |
|--------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|--------:|-------:|-------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Find&#39;                    | 1000  |  2.325 μs | 0.0611 μs | 0.0404 μs |  2.336 μs |  1.00 |    0.02 |  1.0083 | 0.0122 | 0.0122 |     488 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 1000  | 32.693 μs | 1.3171 μs | 0.8712 μs | 33.070 μs | 14.07 |    0.43 | 14.9219 |      - |      - |    7456 B |       15.28 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 1000  |  5.787 μs | 0.2198 μs | 0.1454 μs |  5.706 μs |  2.49 |    0.07 |  2.0313 |      - |      - |     998 B |        2.05 |
|                                              |       |           |           |           |           |       |         |         |        |        |           |             |
| &#39;Plugin.Maui.Realm: Find&#39;                    | 10000 |  2.535 μs | 0.0208 μs | 0.0137 μs |  2.536 μs |  1.00 |    0.01 |  1.0010 | 0.0098 | 0.0098 |     488 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 10000 | 34.180 μs | 1.7198 μs | 1.1376 μs | 34.919 μs | 13.48 |    0.43 | 14.9219 |      - |      - |    7456 B |       15.28 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 10000 |  6.187 μs | 0.3044 μs | 0.2014 μs |  6.047 μs |  2.44 |    0.08 |  2.0313 |      - |      - |     998 B |        2.05 |
