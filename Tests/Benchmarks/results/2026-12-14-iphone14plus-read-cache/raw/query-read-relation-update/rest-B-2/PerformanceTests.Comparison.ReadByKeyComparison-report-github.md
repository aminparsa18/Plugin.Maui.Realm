```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                       | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0    | Gen1   | Gen2   | Allocated | Alloc Ratio |
|--------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|--------:|-------:|-------:|----------:|------------:|
| &#39;Plugin.Maui.Realm: Find&#39;                    | 1000  |  2.496 μs | 0.0128 μs | 0.0067 μs |  2.495 μs |  1.00 |    0.00 |  0.9961 | 0.0122 | 0.0122 |     488 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 1000  | 34.725 μs | 1.7531 μs | 1.1596 μs | 34.701 μs | 13.91 |    0.44 | 14.9219 |      - |      - |    7456 B |       15.28 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 1000  |  6.165 μs | 0.2514 μs | 0.1496 μs |  6.191 μs |  2.47 |    0.06 |  2.0313 |      - |      - |     998 B |        2.05 |
|                                              |       |           |           |           |           |       |         |         |        |        |           |             |
| &#39;Plugin.Maui.Realm: Find&#39;                    | 10000 |  3.397 μs | 1.9123 μs | 1.0002 μs |  2.959 μs |  1.06 |    0.39 |  1.0010 | 0.0098 | 0.0098 |     488 B |        1.00 |
| &#39;sqlite-net-pcl: Find&#39;                       | 10000 | 37.144 μs | 3.1909 μs | 2.1106 μs | 37.668 μs | 11.64 |    2.69 | 14.8828 |      - |      - |    7456 B |       15.28 |
| &#39;Microsoft.Data.Sqlite: SELECT ... WHERE Id&#39; | 10000 |  7.042 μs | 0.0226 μs | 0.0150 μs |  7.043 μs |  2.21 |    0.50 |  2.0313 |      - |      - |     998 B |        2.05 |
