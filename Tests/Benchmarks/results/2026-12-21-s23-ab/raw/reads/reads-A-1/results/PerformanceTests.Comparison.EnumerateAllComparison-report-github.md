```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.15 using MonoVM, Arm64 VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                 | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0      | Gen1     | Gen2     | Allocated  | Alloc Ratio |
|------------------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|----------:|---------:|---------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 1000  |  2.312 ms | 0.0320 ms | 0.0212 ms |  2.309 ms |  1.00 |    0.01 |   42.9688 |   7.8125 |   7.8125 |  157.74 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 1000  |  4.476 ms | 0.0139 ms | 0.0083 ms |  4.473 ms |  1.94 |    0.02 |  117.1875 |  23.4375 |  23.4375 |  421.77 KB |        2.67 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 1000  |  4.765 ms | 0.0257 ms | 0.0153 ms |  4.771 ms |  2.06 |    0.02 |  117.1875 |  23.4375 |  23.4375 |  415.71 KB |        2.64 |
|                                                        |       |           |           |           |           |       |         |           |          |          |            |             |
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 10000 | 22.497 ms | 2.3534 ms | 1.5566 ms | 22.083 ms |  1.00 |    0.09 |  375.0000 |  62.5000 |  62.5000 | 1564.46 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 10000 | 52.498 ms | 1.4128 ms | 0.7389 ms | 52.478 ms |  2.34 |    0.16 | 1111.1111 | 222.2222 | 222.2222 | 4249.37 KB |        2.72 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 10000 | 58.818 ms | 0.4384 ms | 0.2900 ms | 58.744 ms |  2.63 |    0.17 | 1111.1111 | 222.2222 | 222.2222 | 4243.34 KB |        2.71 |
|                                                        |       |           |           |           |           |       |         |           |          |          |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 1000  |  5.797 ms | 0.0420 ms | 0.0250 ms |  5.793 ms |  1.00 |    0.01 |  125.0000 |   7.8125 |   7.8125 |  485.96 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 1000  |  5.946 ms | 0.0699 ms | 0.0462 ms |  5.947 ms |  1.03 |    0.01 |  117.1875 |  23.4375 |  23.4375 |  421.81 KB |        0.87 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 1000  |  6.183 ms | 0.0154 ms | 0.0102 ms |  6.188 ms |  1.07 |    0.00 |  117.1875 |  23.4375 |  23.4375 |  415.75 KB |        0.86 |
|                                                        |       |           |           |           |           |       |         |           |          |          |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 10000 | 55.219 ms | 0.3600 ms | 0.2143 ms | 55.263 ms |  1.00 |    0.01 | 1100.0000 |        - |        - | 4845.78 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 10000 | 58.511 ms | 0.2969 ms | 0.1964 ms | 58.514 ms |  1.06 |    0.01 | 1111.1111 | 222.2222 | 222.2222 | 4249.45 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 10000 | 62.139 ms | 0.2855 ms | 0.1699 ms | 62.081 ms |  1.13 |    0.01 | 1111.1111 | 222.2222 | 222.2222 | 4243.38 KB |        0.88 |
