```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                 | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0      | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|------------------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 1000  |  1.068 ms | 0.0358 ms | 0.0237 ms |  1.069 ms |  1.00 |    0.03 |  297.8516 |   50.7813 |   50.7813 |  157.95 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 1000  |  2.660 ms | 0.1054 ms | 0.0697 ms |  2.614 ms |  2.49 |    0.08 |  800.7813 |  199.2188 |  199.2188 |  422.67 KB |        2.68 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 1000  |  2.403 ms | 0.1108 ms | 0.0733 ms |  2.354 ms |  2.25 |    0.08 |  800.7813 |  199.2188 |  199.2188 |   416.6 KB |        2.64 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 10000 | 10.916 ms | 0.1228 ms | 0.0813 ms | 10.915 ms |  1.00 |    0.01 | 2859.3750 |  312.5000 |  312.5000 | 1565.68 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 10000 | 27.402 ms | 1.2446 ms | 0.8232 ms | 26.816 ms |  2.51 |    0.07 | 7343.7500 | 1125.0000 | 1125.0000 | 4253.69 KB |        2.72 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 10000 | 24.472 ms | 1.0554 ms | 0.6981 ms | 24.059 ms |  2.24 |    0.06 | 7343.7500 | 1125.0000 | 1125.0000 | 4247.63 KB |        2.71 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 1000  |  2.546 ms | 0.0470 ms | 0.0280 ms |  2.550 ms |  1.00 |    0.01 |  937.5000 |   58.5938 |   58.5938 |  486.21 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 1000  |  2.985 ms | 0.0395 ms | 0.0261 ms |  2.990 ms |  1.17 |    0.02 |  800.7813 |  199.2188 |  199.2188 |  422.71 KB |        0.87 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 1000  |  2.829 ms | 0.0156 ms | 0.0103 ms |  2.828 ms |  1.11 |    0.01 |  800.7813 |  199.2188 |  199.2188 |  416.64 KB |        0.86 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 10000 | 28.078 ms | 0.4362 ms | 0.2885 ms | 28.003 ms |  1.00 |    0.01 | 9500.0000 |  343.7500 |  343.7500 | 4847.21 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 10000 | 30.797 ms | 0.0910 ms | 0.0602 ms | 30.788 ms |  1.10 |    0.01 | 7218.7500 | 1093.7500 | 1093.7500 | 4253.56 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 10000 | 27.892 ms | 0.1746 ms | 0.1155 ms | 27.887 ms |  0.99 |    0.01 | 7843.7500 |  906.2500 |  906.2500 | 4246.53 KB |        0.88 |
