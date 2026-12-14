```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                 | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0      | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|------------------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 1000  |  1.063 ms | 0.0370 ms | 0.0245 ms |  1.067 ms |  1.00 |    0.03 |  298.8281 |   50.7813 |   50.7813 |  157.95 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 1000  |  2.663 ms | 0.1011 ms | 0.0668 ms |  2.621 ms |  2.51 |    0.08 |  800.7813 |  199.2188 |  199.2188 |  422.67 KB |        2.68 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 1000  |  2.421 ms | 0.0983 ms | 0.0650 ms |  2.387 ms |  2.28 |    0.08 |  800.7813 |  199.2188 |  199.2188 |   416.6 KB |        2.64 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 10000 | 11.254 ms | 0.1367 ms | 0.0904 ms | 11.248 ms |  1.00 |    0.01 | 2765.6250 |  328.1250 |  328.1250 | 1565.76 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 10000 | 28.215 ms | 1.1969 ms | 0.7917 ms | 28.599 ms |  2.51 |    0.07 | 7281.2500 | 1125.0000 | 1125.0000 | 4253.69 KB |        2.72 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 10000 | 25.157 ms | 1.1484 ms | 0.7596 ms | 25.087 ms |  2.24 |    0.07 | 7343.7500 | 1125.0000 | 1125.0000 | 4247.63 KB |        2.71 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 1000  |  2.356 ms | 0.0337 ms | 0.0223 ms |  2.351 ms |  1.00 |    0.01 |  941.4063 |   54.6875 |   54.6875 |  486.19 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 1000  |  2.953 ms | 0.1342 ms | 0.0887 ms |  2.944 ms |  1.25 |    0.04 |  800.7813 |  199.2188 |  199.2188 |  422.71 KB |        0.87 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 1000  |  2.861 ms | 0.0172 ms | 0.0114 ms |  2.863 ms |  1.21 |    0.01 |  800.7813 |  199.2188 |  199.2188 |  416.64 KB |        0.86 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 10000 | 26.316 ms | 0.2408 ms | 0.1593 ms | 26.334 ms |  1.00 |    0.01 | 9500.0000 |  312.5000 |  312.5000 | 4847.05 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 10000 | 30.918 ms | 0.1481 ms | 0.0979 ms | 30.909 ms |  1.17 |    0.01 | 7343.7500 | 1125.0000 | 1125.0000 | 4253.73 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 10000 | 28.085 ms | 0.1157 ms | 0.0765 ms | 28.087 ms |  1.07 |    0.01 | 7843.7500 |  906.2500 |  906.2500 | 4246.53 KB |        0.88 |
