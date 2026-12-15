```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                 | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0      | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|------------------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 1000  |  1.049 ms | 0.0380 ms | 0.0251 ms |  1.054 ms |  1.00 |    0.03 |  297.8516 |   50.7813 |   50.7813 |  157.97 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 1000  |  2.681 ms | 0.1462 ms | 0.0967 ms |  2.629 ms |  2.56 |    0.11 |  800.7813 |  199.2188 |  199.2188 |  422.67 KB |        2.68 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 1000  |  2.490 ms | 0.1260 ms | 0.0833 ms |  2.531 ms |  2.38 |    0.09 |  800.7813 |  199.2188 |  199.2188 |   416.6 KB |        2.64 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 10000 | 11.257 ms | 0.1595 ms | 0.1055 ms | 11.273 ms |  1.00 |    0.01 | 2859.3750 |  312.5000 |  312.5000 | 1565.69 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 10000 | 27.168 ms | 0.1195 ms | 0.0625 ms | 27.168 ms |  2.41 |    0.02 | 7218.7500 | 1093.7500 | 1093.7500 | 4253.53 KB |        2.72 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 10000 | 25.479 ms | 1.2889 ms | 0.8525 ms | 25.472 ms |  2.26 |    0.08 | 7218.7500 | 1093.7500 | 1093.7500 | 4247.46 KB |        2.71 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 1000  |  2.311 ms | 0.0235 ms | 0.0156 ms |  2.310 ms |  1.00 |    0.01 |  937.5000 |   58.5938 |   58.5938 |  486.21 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 1000  |  2.868 ms | 0.1512 ms | 0.1000 ms |  2.805 ms |  1.24 |    0.04 |  800.7813 |  199.2188 |  199.2188 |  422.71 KB |        0.87 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 1000  |  2.839 ms | 0.0138 ms | 0.0092 ms |  2.838 ms |  1.23 |    0.01 |  800.7813 |  199.2188 |  199.2188 |  416.64 KB |        0.86 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 10000 | 25.050 ms | 0.2466 ms | 0.1631 ms | 25.050 ms |  1.00 |    0.01 | 9500.0000 |  312.5000 |  312.5000 | 4847.06 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 10000 | 31.270 ms | 0.1552 ms | 0.1027 ms | 31.274 ms |  1.25 |    0.01 | 7281.2500 | 1093.7500 | 1093.7500 | 4253.56 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 10000 | 28.044 ms | 0.1068 ms | 0.0635 ms | 28.044 ms |  1.12 |    0.01 | 7781.2500 |  906.2500 |  906.2500 | 4246.53 KB |        0.88 |
