```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                 | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0      | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|------------------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 1000  |  1.060 ms | 0.0347 ms | 0.0230 ms |  1.059 ms |  1.00 |    0.03 |  297.8516 |   50.7813 |   50.7813 |  157.95 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 1000  |  2.681 ms | 0.1289 ms | 0.0853 ms |  2.673 ms |  2.53 |    0.09 |  800.7813 |  199.2188 |  199.2188 |  422.67 KB |        2.68 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 1000  |  2.439 ms | 0.1044 ms | 0.0691 ms |  2.435 ms |  2.30 |    0.08 |  800.7813 |  199.2188 |  199.2188 |   416.6 KB |        2.64 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 10000 | 11.087 ms | 0.1077 ms | 0.0641 ms | 11.077 ms |  1.00 |    0.01 | 2859.3750 |  312.5000 |  312.5000 | 1565.68 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 10000 | 27.583 ms | 1.4317 ms | 0.9470 ms | 27.595 ms |  2.49 |    0.08 | 7250.0000 | 1093.7500 | 1093.7500 | 4253.53 KB |        2.72 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 10000 | 25.221 ms | 1.2433 ms | 0.8224 ms | 25.232 ms |  2.27 |    0.07 | 7281.2500 | 1093.7500 | 1093.7500 | 4247.46 KB |        2.71 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 1000  |  2.421 ms | 0.0366 ms | 0.0242 ms |  2.429 ms |  1.00 |    0.01 |  937.5000 |   58.5938 |   58.5938 |  486.21 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 1000  |  2.861 ms | 0.1275 ms | 0.0844 ms |  2.909 ms |  1.18 |    0.04 |  800.7813 |  199.2188 |  199.2188 |  422.71 KB |        0.87 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 1000  |  2.770 ms | 0.2296 ms | 0.1518 ms |  2.796 ms |  1.14 |    0.06 |  796.8750 |  199.2188 |  199.2188 |  416.64 KB |        0.86 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 10000 | 27.334 ms | 0.2795 ms | 0.1849 ms | 27.287 ms |  1.00 |    0.01 | 9500.0000 |  343.7500 |  343.7500 | 4847.21 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 10000 | 31.052 ms | 0.1437 ms | 0.0950 ms | 31.057 ms |  1.14 |    0.01 | 7437.5000 | 1031.2500 | 1031.2500 | 4253.24 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 10000 | 28.046 ms | 0.1541 ms | 0.1019 ms | 28.021 ms |  1.03 |    0.01 | 7812.5000 |  906.2500 |  906.2500 | 4246.53 KB |        0.88 |
