```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                 | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0      | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|------------------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 1000  |  1.047 ms | 0.0286 ms | 0.0189 ms |  1.052 ms |  1.00 |    0.02 |  297.8516 |   50.7813 |   50.7813 |  157.95 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 1000  |  2.549 ms | 0.0099 ms | 0.0052 ms |  2.550 ms |  2.43 |    0.04 |  800.7813 |  199.2188 |  199.2188 |  422.67 KB |        2.68 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 1000  |  2.359 ms | 0.0912 ms | 0.0603 ms |  2.320 ms |  2.25 |    0.07 |  800.7813 |  199.2188 |  199.2188 |   416.6 KB |        2.64 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 10000 | 10.704 ms | 0.1147 ms | 0.0759 ms | 10.723 ms |  1.00 |    0.01 | 2875.0000 |  312.5000 |  312.5000 | 1565.68 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 10000 | 26.495 ms | 1.1812 ms | 0.7813 ms | 25.960 ms |  2.48 |    0.07 | 7218.7500 | 1125.0000 | 1125.0000 | 4253.69 KB |        2.72 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 10000 | 23.871 ms | 1.0329 ms | 0.6832 ms | 23.485 ms |  2.23 |    0.06 | 7281.2500 | 1093.7500 | 1093.7500 | 4247.46 KB |        2.71 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 1000  |  2.470 ms | 0.0329 ms | 0.0218 ms |  2.460 ms |  1.00 |    0.01 |  937.5000 |   58.5938 |   58.5938 |  486.21 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 1000  |  2.727 ms | 0.1100 ms | 0.0728 ms |  2.697 ms |  1.10 |    0.03 |  800.7813 |  199.2188 |  199.2188 |  422.71 KB |        0.87 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 1000  |  2.641 ms | 0.0462 ms | 0.0306 ms |  2.651 ms |  1.07 |    0.01 |  800.7813 |  199.2188 |  199.2188 |  416.64 KB |        0.86 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 10000 | 26.999 ms | 0.4251 ms | 0.2812 ms | 26.936 ms |  1.00 |    0.01 | 9500.0000 |  343.7500 |  343.7500 | 4847.21 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 10000 | 29.690 ms | 0.1740 ms | 0.1151 ms | 29.667 ms |  1.10 |    0.01 | 7312.5000 | 1093.7500 | 1093.7500 | 4253.56 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 10000 | 27.439 ms | 0.3278 ms | 0.2168 ms | 27.412 ms |  1.02 |    0.01 | 7781.2500 |  906.2500 |  906.2500 | 4246.53 KB |        0.88 |
