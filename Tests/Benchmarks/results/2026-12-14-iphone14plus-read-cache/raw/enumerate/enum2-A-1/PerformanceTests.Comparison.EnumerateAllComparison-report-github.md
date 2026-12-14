```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                 | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0      | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|------------------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 1000  |  1.022 ms | 0.0312 ms | 0.0206 ms |  1.026 ms |  1.00 |    0.03 |  298.8281 |   50.7813 |   50.7813 |  157.95 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 1000  |  2.573 ms | 0.0879 ms | 0.0582 ms |  2.613 ms |  2.52 |    0.07 |  800.7813 |  199.2188 |  199.2188 |  422.67 KB |        2.68 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 1000  |  2.346 ms | 0.0860 ms | 0.0569 ms |  2.371 ms |  2.29 |    0.07 |  796.8750 |  199.2188 |  199.2188 |   416.6 KB |        2.64 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 10000 | 10.487 ms | 0.0644 ms | 0.0426 ms | 10.479 ms |  1.00 |    0.01 | 2828.1250 |  296.8750 |  296.8750 | 1565.59 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 10000 | 26.135 ms | 0.9900 ms | 0.6548 ms | 25.665 ms |  2.49 |    0.06 | 7250.0000 | 1093.7500 | 1093.7500 | 4253.53 KB |        2.72 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 10000 | 24.061 ms | 1.0471 ms | 0.6926 ms | 24.487 ms |  2.29 |    0.06 | 7218.7500 | 1125.0000 | 1125.0000 | 4247.63 KB |        2.71 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 1000  |  2.405 ms | 0.0093 ms | 0.0055 ms |  2.404 ms |  1.00 |    0.00 |  937.5000 |   58.5938 |   58.5938 |  486.21 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 1000  |  2.712 ms | 0.1175 ms | 0.0777 ms |  2.710 ms |  1.13 |    0.03 |  800.7813 |  199.2188 |  199.2188 |  422.71 KB |        0.87 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 1000  |  2.487 ms | 0.0979 ms | 0.0648 ms |  2.524 ms |  1.03 |    0.03 |  796.8750 |  199.2188 |  199.2188 |  416.64 KB |        0.86 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 10000 | 26.316 ms | 0.2424 ms | 0.1443 ms | 26.290 ms |  1.00 |    0.01 | 9500.0000 |  343.7500 |  343.7500 | 4847.21 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 10000 | 29.064 ms | 0.1741 ms | 0.1036 ms | 29.036 ms |  1.10 |    0.01 | 7281.2500 | 1093.7500 | 1093.7500 | 4253.56 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 10000 | 26.923 ms | 0.1465 ms | 0.0872 ms | 26.887 ms |  1.02 |    0.01 | 7843.7500 |  906.2500 |  906.2500 | 4246.53 KB |        0.88 |
