```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                 | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0      | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|------------------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 1000  |  1.093 ms | 0.0398 ms | 0.0263 ms |  1.095 ms |  1.00 |    0.03 |  297.8516 |   50.7813 |   50.7813 |  157.95 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 1000  |  2.645 ms | 0.0977 ms | 0.0646 ms |  2.604 ms |  2.42 |    0.08 |  800.7813 |  199.2188 |  199.2188 |  422.67 KB |        2.68 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 1000  |  2.434 ms | 0.1051 ms | 0.0695 ms |  2.478 ms |  2.23 |    0.08 |  800.7813 |  199.2188 |  199.2188 |   416.6 KB |        2.64 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 10000 | 11.215 ms | 0.1550 ms | 0.1025 ms | 11.226 ms |  1.00 |    0.01 | 2796.8750 |  343.7500 |  343.7500 | 1565.75 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 10000 | 27.420 ms | 1.1729 ms | 0.7758 ms | 27.929 ms |  2.45 |    0.07 | 7218.7500 | 1093.7500 | 1093.7500 | 4253.53 KB |        2.72 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 10000 | 24.652 ms | 1.0145 ms | 0.6711 ms | 24.229 ms |  2.20 |    0.06 | 7218.7500 | 1093.7500 | 1093.7500 | 4247.46 KB |        2.71 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 1000  |  2.569 ms | 0.0861 ms | 0.0512 ms |  2.561 ms |  1.00 |    0.03 |  941.4063 |   54.6875 |   54.6875 |  486.19 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 1000  |  2.965 ms | 0.0665 ms | 0.0440 ms |  2.971 ms |  1.15 |    0.03 |  800.7813 |  199.2188 |  199.2188 |  422.71 KB |        0.87 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 1000  |  2.802 ms | 0.0154 ms | 0.0102 ms |  2.802 ms |  1.09 |    0.02 |  800.7813 |  199.2188 |  199.2188 |  416.64 KB |        0.86 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 10000 | 28.327 ms | 0.4597 ms | 0.3041 ms | 28.208 ms |  1.00 |    0.01 | 9531.2500 |  312.5000 |  312.5000 | 4847.05 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 10000 | 30.795 ms | 0.1134 ms | 0.0750 ms | 30.799 ms |  1.09 |    0.01 | 7281.2500 | 1093.7500 | 1093.7500 | 4253.56 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 10000 | 28.087 ms | 0.2440 ms | 0.1614 ms | 28.089 ms |  0.99 |    0.01 | 7843.7500 |  906.2500 |  906.2500 | 4246.53 KB |        0.88 |
