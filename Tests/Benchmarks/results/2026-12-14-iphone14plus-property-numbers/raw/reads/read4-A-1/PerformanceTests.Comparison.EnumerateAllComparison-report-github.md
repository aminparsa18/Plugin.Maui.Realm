```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                 | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0      | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|------------------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 1000  |  1.043 ms | 0.0318 ms | 0.0210 ms |  1.044 ms |  1.00 |    0.03 |  299.8047 |   49.8047 |   49.8047 |  157.95 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 1000  |  2.585 ms | 0.0771 ms | 0.0510 ms |  2.549 ms |  2.48 |    0.07 |  800.7813 |  199.2188 |  199.2188 |  422.67 KB |        2.68 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 1000  |  2.360 ms | 0.0907 ms | 0.0600 ms |  2.359 ms |  2.26 |    0.07 |  800.7813 |  199.2188 |  199.2188 |   416.6 KB |        2.64 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 10000 | 10.948 ms | 0.1420 ms | 0.0939 ms | 10.968 ms |  1.00 |    0.01 | 2906.2500 |  312.5000 |  312.5000 | 1565.68 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 10000 | 26.456 ms | 1.0528 ms | 0.6964 ms | 26.015 ms |  2.42 |    0.06 | 7281.2500 | 1062.5000 | 1062.5000 | 4253.36 KB |        2.72 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 10000 | 24.187 ms | 1.0379 ms | 0.6865 ms | 24.616 ms |  2.21 |    0.06 | 7250.0000 | 1093.7500 | 1093.7500 | 4247.46 KB |        2.71 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 1000  |  2.341 ms | 0.0370 ms | 0.0245 ms |  2.334 ms |  1.00 |    0.01 |  937.5000 |   58.5938 |   58.5938 |  486.21 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 1000  |  2.757 ms | 0.1017 ms | 0.0672 ms |  2.716 ms |  1.18 |    0.03 |  800.7813 |  199.2188 |  199.2188 |  422.71 KB |        0.87 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 1000  |  2.536 ms | 0.1212 ms | 0.0634 ms |  2.563 ms |  1.08 |    0.03 |  796.8750 |  199.2188 |  199.2188 |  416.64 KB |        0.86 |
|                                                        |       |           |           |           |           |       |         |           |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 10000 | 25.400 ms | 0.3890 ms | 0.2573 ms | 25.413 ms |  1.00 |    0.01 | 9593.7500 |  281.2500 |  281.2500 | 4846.88 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 10000 | 29.656 ms | 0.1697 ms | 0.1122 ms | 29.638 ms |  1.17 |    0.01 | 7281.2500 | 1062.5000 | 1062.5000 |  4253.4 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 10000 | 27.311 ms | 0.3022 ms | 0.1999 ms | 27.335 ms |  1.08 |    0.01 | 7750.0000 |  906.2500 |  906.2500 | 4246.53 KB |        0.88 |
