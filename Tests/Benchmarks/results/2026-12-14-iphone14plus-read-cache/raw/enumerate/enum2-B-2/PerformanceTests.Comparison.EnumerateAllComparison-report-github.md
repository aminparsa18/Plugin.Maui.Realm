```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                 | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0      | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|------------------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 1000  |  1.127 ms | 0.0488 ms | 0.0323 ms |  1.141 ms |  1.00 |    0.04 |  297.8516 |   50.7813 |   50.7813 |  157.95 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 1000  |  2.683 ms | 0.1079 ms | 0.0714 ms |  2.720 ms |  2.38 |    0.09 |  800.7813 |  199.2188 |  199.2188 |  422.67 KB |        2.68 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 1000  |  2.423 ms | 0.1073 ms | 0.0710 ms |  2.373 ms |  2.15 |    0.08 |  800.7813 |  199.2188 |  199.2188 |   416.6 KB |        2.64 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 10000 | 11.666 ms | 0.2450 ms | 0.1620 ms | 11.653 ms |  1.00 |    0.02 | 2781.2500 |  328.1250 |  328.1250 | 1565.74 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 10000 | 27.851 ms | 1.2252 ms | 0.8104 ms | 28.073 ms |  2.39 |    0.07 | 7218.7500 | 1093.7500 | 1093.7500 | 4253.53 KB |        2.72 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 10000 | 25.049 ms | 1.0615 ms | 0.7021 ms | 24.662 ms |  2.15 |    0.06 | 7281.2500 | 1093.7500 | 1093.7500 | 4247.46 KB |        2.71 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 1000  |  2.443 ms | 0.0193 ms | 0.0115 ms |  2.447 ms |  1.00 |    0.01 |  941.4063 |   54.6875 |   54.6875 |  486.19 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 1000  |  3.031 ms | 0.1318 ms | 0.0872 ms |  3.041 ms |  1.24 |    0.03 |  800.7813 |  199.2188 |  199.2188 |  422.71 KB |        0.87 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 1000  |  2.842 ms | 0.0166 ms | 0.0099 ms |  2.844 ms |  1.16 |    0.01 |  800.7813 |  199.2188 |  199.2188 |  416.64 KB |        0.86 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 10000 | 26.941 ms | 0.2680 ms | 0.1773 ms | 26.848 ms |  1.00 |    0.01 | 9500.0000 |  343.7500 |  343.7500 | 4847.21 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 10000 | 30.975 ms | 0.1864 ms | 0.1233 ms | 30.966 ms |  1.15 |    0.01 | 7218.7500 | 1093.7500 | 1093.7500 | 4253.56 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 10000 | 28.185 ms | 0.0972 ms | 0.0643 ms | 28.185 ms |  1.05 |    0.01 | 7812.5000 |  906.2500 |  906.2500 | 4246.53 KB |        0.88 |
