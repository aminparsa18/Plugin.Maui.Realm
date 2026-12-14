```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                       | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0    | Gen1   | Gen2   | Allocated | Alloc Ratio |
|--------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|--------:|-------:|-------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Find&#39;                    | 1000  |  2.479 μs | 0.0710 μs | 0.0470 μs |  2.472 μs |  1.00 |    0.03 |  1.0034 | 0.0171 | 0.0171 |     488 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 1000  | 32.141 μs | 0.9939 μs | 0.6574 μs | 31.873 μs | 12.97 |    0.34 | 14.9219 |      - |      - |    7456 B |       15.28 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 1000  |  5.844 μs | 0.2600 μs | 0.1720 μs |  5.916 μs |  2.36 |    0.08 |  2.0313 |      - |      - |     998 B |        2.05 |
|                                              |       |           |           |           |           |       |         |         |        |        |           |             |
| &#39;Plugin.Maui.Realm: Find&#39;                    | 10000 |  2.697 μs | 0.0221 μs | 0.0146 μs |  2.700 μs |  1.00 |    0.01 |  0.9961 | 0.0146 | 0.0146 |     488 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 10000 | 34.642 μs | 1.2440 μs | 0.8228 μs | 34.996 μs | 12.85 |    0.30 | 14.9219 |      - |      - |    7456 B |       15.28 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 10000 |  6.316 μs | 0.0184 μs | 0.0122 μs |  6.312 μs |  2.34 |    0.01 |  2.0313 |      - |      - |     998 B |        2.05 |
