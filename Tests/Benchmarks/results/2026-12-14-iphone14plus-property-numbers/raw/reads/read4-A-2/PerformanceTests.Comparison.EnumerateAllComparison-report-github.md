```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                 | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0      | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|------------------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 1000  |  1.101 ms | 0.0369 ms | 0.0244 ms |  1.100 ms |  1.00 |    0.03 |  298.8281 |   50.7813 |   50.7813 |  157.95 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 1000  |  2.676 ms | 0.0939 ms | 0.0621 ms |  2.672 ms |  2.43 |    0.07 |  800.7813 |  199.2188 |  199.2188 |  422.67 KB |        2.68 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 1000  |  2.422 ms | 0.0994 ms | 0.0658 ms |  2.375 ms |  2.20 |    0.07 |  800.7813 |  199.2188 |  199.2188 |   416.6 KB |        2.64 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 10000 | 11.050 ms | 0.0937 ms | 0.0490 ms | 11.067 ms |  1.00 |    0.01 | 2921.8750 |  312.5000 |  312.5000 | 1565.62 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 10000 | 26.803 ms | 0.0593 ms | 0.0392 ms | 26.797 ms |  2.43 |    0.01 | 7312.5000 | 1062.5000 | 1062.5000 | 4253.36 KB |        2.72 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 10000 | 25.428 ms | 1.0361 ms | 0.6853 ms | 25.807 ms |  2.30 |    0.06 | 7218.7500 | 1093.7500 | 1093.7500 | 4247.46 KB |        2.71 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 1000  |  2.385 ms | 0.0159 ms | 0.0095 ms |  2.381 ms |  1.00 |    0.01 |  937.5000 |   58.5938 |   58.5938 |  486.21 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 1000  |  2.896 ms | 0.1765 ms | 0.1050 ms |  2.943 ms |  1.21 |    0.04 |  800.7813 |  199.2188 |  199.2188 |  422.71 KB |        0.87 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 1000  |  2.854 ms | 0.0067 ms | 0.0040 ms |  2.854 ms |  1.20 |    0.00 |  800.7813 |  199.2188 |  199.2188 |  416.64 KB |        0.86 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 10000 | 26.190 ms | 0.2585 ms | 0.1710 ms | 26.228 ms |  1.00 |    0.01 | 9531.2500 |  312.5000 |  312.5000 | 4847.05 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 10000 | 30.787 ms | 0.1325 ms | 0.0876 ms | 30.773 ms |  1.18 |    0.01 | 7250.0000 | 1093.7500 | 1093.7500 | 4253.56 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 10000 | 28.184 ms | 0.1211 ms | 0.0720 ms | 28.192 ms |  1.08 |    0.01 | 7625.0000 |  843.7500 |  843.7500 |  4246.2 KB |        0.88 |
