```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.15 using MonoVM, Arm64 VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                 | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0      | Gen1     | Gen2     | Allocated  | Alloc Ratio |
|------------------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|----------:|---------:|---------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 1000  |  3.479 ms | 0.1305 ms | 0.0863 ms |  3.505 ms |  1.00 |    0.03 |   42.9688 |   7.8125 |   7.8125 |  157.74 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 1000  |  5.930 ms | 0.0164 ms | 0.0109 ms |  5.932 ms |  1.71 |    0.04 |  117.1875 |  23.4375 |  23.4375 |  421.77 KB |        2.67 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 1000  |  6.138 ms | 0.0280 ms | 0.0147 ms |  6.143 ms |  1.77 |    0.04 |  117.1875 |  23.4375 |  23.4375 |  415.71 KB |        2.64 |
|                                                        |       |           |           |           |           |       |         |           |          |          |            |             |
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 10000 | 27.422 ms | 1.2991 ms | 0.7731 ms | 27.346 ms |  1.00 |    0.04 |  375.0000 |  62.5000 |  62.5000 | 1564.46 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 10000 | 57.827 ms | 0.2934 ms | 0.1535 ms | 57.830 ms |  2.11 |    0.06 | 1111.1111 | 222.2222 | 222.2222 | 4249.41 KB |        2.72 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 10000 | 61.688 ms | 0.1700 ms | 0.1124 ms | 61.680 ms |  2.25 |    0.06 | 1111.1111 | 222.2222 | 222.2222 | 4243.34 KB |        2.71 |
|                                                        |       |           |           |           |           |       |         |           |          |          |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 1000  |  6.022 ms | 0.0481 ms | 0.0318 ms |  6.014 ms |  1.00 |    0.01 |  125.0000 |   7.8125 |   7.8125 |  485.95 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 1000  |  5.895 ms | 0.0280 ms | 0.0185 ms |  5.898 ms |  0.98 |    0.01 |  117.1875 |  23.4375 |  23.4375 |  421.81 KB |        0.87 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 1000  |  6.195 ms | 0.0294 ms | 0.0194 ms |  6.189 ms |  1.03 |    0.01 |  117.1875 |  23.4375 |  23.4375 |  415.75 KB |        0.86 |
|                                                        |       |           |           |           |           |       |         |           |          |          |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 10000 | 55.351 ms | 0.3789 ms | 0.1982 ms | 55.321 ms |  1.00 |    0.00 | 1100.0000 |        - |        - | 4845.78 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 10000 | 61.232 ms | 6.0414 ms | 3.9960 ms | 59.221 ms |  1.11 |    0.07 | 1111.1111 | 222.2222 | 222.2222 | 4249.45 KB |        0.88 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 10000 | 61.252 ms | 2.5123 ms | 1.6618 ms | 61.769 ms |  1.11 |    0.03 | 1111.1111 | 222.2222 | 222.2222 | 4243.38 KB |        0.88 |
