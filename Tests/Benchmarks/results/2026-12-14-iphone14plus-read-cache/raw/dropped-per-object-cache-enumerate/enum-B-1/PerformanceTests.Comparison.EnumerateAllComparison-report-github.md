```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                 | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0       | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|------------------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|-----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 1000  |  1.088 ms | 0.0421 ms | 0.0278 ms |  1.085 ms |  1.00 |    0.03 |   350.5859 |   56.6406 |   56.6406 |  181.42 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 1000  |  2.718 ms | 0.1191 ms | 0.0788 ms |  2.766 ms |  2.50 |    0.09 |   800.7813 |  199.2188 |  199.2188 |  422.67 KB |        2.33 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 1000  |  2.468 ms | 0.0887 ms | 0.0587 ms |  2.507 ms |  2.27 |    0.08 |   796.8750 |  199.2188 |  199.2188 |   416.6 KB |        2.30 |
|                                                        |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 10000 | 11.276 ms | 0.1871 ms | 0.1238 ms | 11.302 ms |  1.00 |    0.01 |  3328.1250 |  328.1250 |  328.1250 | 1800.09 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 10000 | 28.081 ms | 1.3322 ms | 0.8812 ms | 28.336 ms |  2.49 |    0.08 |  7218.7500 | 1125.0000 | 1125.0000 | 4253.69 KB |        2.36 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 10000 | 25.580 ms | 1.3084 ms | 0.8654 ms | 26.084 ms |  2.27 |    0.08 |  7281.2500 | 1093.7500 | 1093.7500 | 4247.46 KB |        2.36 |
|                                                        |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 1000  |  2.897 ms | 0.3046 ms | 0.2015 ms |  2.890 ms |  1.00 |    0.10 |  1464.8438 |  105.4688 |  105.4688 |  728.64 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 1000  |  3.019 ms | 0.1379 ms | 0.0721 ms |  3.024 ms |  1.05 |    0.07 |   796.8750 |  199.2188 |  199.2188 |  422.71 KB |        0.58 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 1000  |  2.824 ms | 0.0447 ms | 0.0296 ms |  2.832 ms |  0.98 |    0.07 |   796.8750 |  199.2188 |  199.2188 |  416.64 KB |        0.57 |
|                                                        |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 10000 | 29.640 ms | 0.4084 ms | 0.2701 ms | 29.545 ms |  1.00 |    0.01 | 14156.2500 | 1093.7500 | 1093.7500 | 7272.99 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 10000 | 30.812 ms | 0.1478 ms | 0.0978 ms | 30.811 ms |  1.04 |    0.01 |  7250.0000 | 1093.7500 | 1093.7500 | 4253.56 KB |        0.58 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 10000 | 28.217 ms | 0.1008 ms | 0.0667 ms | 28.223 ms |  0.95 |    0.01 |  7750.0000 |  875.0000 |  875.0000 | 4246.36 KB |        0.58 |
