```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                 | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0      | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|------------------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 1000  |  1.032 ms | 0.0358 ms | 0.0237 ms |  1.036 ms |  1.00 |    0.03 |  297.8516 |   50.7813 |   50.7813 |  157.96 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 1000  |  2.671 ms | 0.1213 ms | 0.0802 ms |  2.637 ms |  2.59 |    0.09 |  800.7813 |  199.2188 |  199.2188 |  422.67 KB |        2.68 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 1000  |  2.535 ms | 0.1236 ms | 0.0818 ms |  2.571 ms |  2.46 |    0.09 |  796.8750 |  199.2188 |  199.2188 |   416.6 KB |        2.64 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 10000 | 11.332 ms | 0.1519 ms | 0.1005 ms | 11.347 ms |  1.00 |    0.01 | 2859.3750 |  312.5000 |  312.5000 | 1565.69 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 10000 | 27.842 ms | 1.3833 ms | 0.9149 ms | 27.197 ms |  2.46 |    0.08 | 7281.2500 | 1093.7500 | 1093.7500 | 4253.53 KB |        2.72 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 10000 | 25.269 ms | 1.2032 ms | 0.7958 ms | 24.809 ms |  2.23 |    0.07 | 7281.2500 | 1093.7500 | 1093.7500 | 4247.46 KB |        2.71 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 1000  |  2.317 ms | 0.0434 ms | 0.0227 ms |  2.324 ms |  1.00 |    0.01 |  937.5000 |   58.5938 |   58.5938 |  486.22 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 1000  |  3.010 ms | 0.1301 ms | 0.0860 ms |  3.049 ms |  1.30 |    0.04 |  800.7813 |  199.2188 |  199.2188 |  422.71 KB |        0.87 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 1000  |  2.850 ms | 0.0085 ms | 0.0045 ms |  2.852 ms |  1.23 |    0.01 |  800.7813 |  199.2188 |  199.2188 |  416.64 KB |        0.86 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 10000 | 25.028 ms | 0.4227 ms | 0.2796 ms | 25.087 ms |  1.00 |    0.02 | 9468.7500 |  343.7500 |  343.7500 | 4847.22 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 10000 | 30.938 ms | 0.2092 ms | 0.1383 ms | 30.905 ms |  1.24 |    0.01 | 7750.0000 | 1031.2500 | 1031.2500 | 4253.24 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 10000 | 28.110 ms | 0.1210 ms | 0.0801 ms | 28.091 ms |  1.12 |    0.01 | 7843.7500 |  906.2500 |  906.2500 | 4246.53 KB |        0.88 |
