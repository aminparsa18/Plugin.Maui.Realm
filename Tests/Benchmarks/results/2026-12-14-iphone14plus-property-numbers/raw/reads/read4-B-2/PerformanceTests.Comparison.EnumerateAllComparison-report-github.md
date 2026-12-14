```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                 | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0      | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|------------------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 1000  |  1.060 ms | 0.0407 ms | 0.0269 ms |  1.063 ms |  1.00 |    0.03 |  297.8516 |   50.7813 |   50.7813 |  157.95 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 1000  |  2.728 ms | 0.0962 ms | 0.0636 ms |  2.761 ms |  2.57 |    0.09 |  800.7813 |  199.2188 |  199.2188 |  422.67 KB |        2.68 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 1000  |  2.445 ms | 0.1117 ms | 0.0738 ms |  2.401 ms |  2.31 |    0.09 |  800.7813 |  199.2188 |  199.2188 |   416.6 KB |        2.64 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 10000 | 11.065 ms | 0.1020 ms | 0.0675 ms | 11.068 ms |  1.00 |    0.01 | 2765.6250 |  312.5000 |  312.5000 | 1565.64 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 10000 | 28.085 ms | 1.2452 ms | 0.8236 ms | 28.109 ms |  2.54 |    0.07 | 7281.2500 | 1093.7500 | 1093.7500 | 4253.53 KB |        2.72 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 10000 | 25.486 ms | 1.2831 ms | 0.8487 ms | 26.029 ms |  2.30 |    0.07 | 7312.5000 | 1062.5000 | 1062.5000 |  4247.3 KB |        2.71 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 1000  |  2.316 ms | 0.0560 ms | 0.0371 ms |  2.301 ms |  1.00 |    0.02 |  941.4063 |   54.6875 |   54.6875 |  486.19 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 1000  |  2.904 ms | 0.1193 ms | 0.0789 ms |  2.941 ms |  1.25 |    0.04 |  796.8750 |  199.2188 |  199.2188 |  422.71 KB |        0.87 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 1000  |  2.889 ms | 0.0204 ms | 0.0135 ms |  2.888 ms |  1.25 |    0.02 |  796.8750 |  199.2188 |  199.2188 |  416.64 KB |        0.86 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 10000 | 25.327 ms | 0.2883 ms | 0.1907 ms | 25.239 ms |  1.00 |    0.01 | 9531.2500 |  312.5000 |  312.5000 | 4847.05 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 10000 | 31.319 ms | 0.2218 ms | 0.1320 ms | 31.314 ms |  1.24 |    0.01 | 7250.0000 | 1093.7500 | 1093.7500 | 4253.56 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 10000 | 28.528 ms | 0.1323 ms | 0.0875 ms | 28.522 ms |  1.13 |    0.01 | 7812.5000 |  906.2500 |  906.2500 | 4246.53 KB |        0.88 |
