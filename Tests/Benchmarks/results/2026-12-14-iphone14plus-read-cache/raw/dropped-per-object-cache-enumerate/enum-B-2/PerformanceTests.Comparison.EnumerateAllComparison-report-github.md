```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                 | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0       | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|------------------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|-----------:|----------:|----------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 1000  |  1.071 ms | 0.0450 ms | 0.0298 ms |  1.079 ms |  1.00 |    0.04 |   354.4922 |   67.3828 |   67.3828 |  181.46 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 1000  |  2.690 ms | 0.1080 ms | 0.0714 ms |  2.688 ms |  2.51 |    0.09 |   800.7813 |  199.2188 |  199.2188 |  422.67 KB |        2.33 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 1000  |  2.453 ms | 0.1068 ms | 0.0707 ms |  2.499 ms |  2.29 |    0.09 |   796.8750 |  199.2188 |  199.2188 |   416.6 KB |        2.30 |
|                                                        |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 10000 | 11.149 ms | 0.1586 ms | 0.1049 ms | 11.160 ms |  1.00 |    0.01 |  3296.8750 |  328.1250 |  328.1250 | 1800.08 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 10000 | 26.803 ms | 0.1288 ms | 0.0673 ms | 26.820 ms |  2.40 |    0.02 |  7281.2500 | 1093.7500 | 1093.7500 | 4253.53 KB |        2.36 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 10000 | 25.260 ms | 1.1795 ms | 0.7802 ms | 25.747 ms |  2.27 |    0.07 |  7281.2500 | 1093.7500 | 1093.7500 | 4247.46 KB |        2.36 |
|                                                        |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 1000  |  2.562 ms | 0.0422 ms | 0.0279 ms |  2.554 ms |  1.00 |    0.01 |  1464.8438 |  101.5625 |  101.5625 |  728.62 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 1000  |  3.001 ms | 0.0466 ms | 0.0309 ms |  3.006 ms |  1.17 |    0.02 |   800.7813 |  199.2188 |  199.2188 |  422.71 KB |        0.58 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 1000  |  2.847 ms | 0.0185 ms | 0.0122 ms |  2.843 ms |  1.11 |    0.01 |   796.8750 |  199.2188 |  199.2188 |  416.64 KB |        0.57 |
|                                                        |       |           |           |           |           |       |         |            |           |           |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 10000 | 29.630 ms | 0.6901 ms | 0.4565 ms | 29.623 ms |  1.00 |    0.02 | 14250.0000 |  968.7500 |  968.7500 | 7272.34 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 10000 | 30.713 ms | 0.2295 ms | 0.1518 ms | 30.702 ms |  1.04 |    0.02 |  7812.5000 | 1000.0000 | 1000.0000 | 4253.08 KB |        0.58 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 10000 | 27.720 ms | 0.1009 ms | 0.0668 ms | 27.709 ms |  0.94 |    0.01 |  7625.0000 |  843.7500 |  843.7500 |  4246.2 KB |        0.58 |
