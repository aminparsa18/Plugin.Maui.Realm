```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 using MonoVM, Arm64 VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                 | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0      | Gen1     | Gen2     | Allocated  | Alloc Ratio |
|------------------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|----------:|---------:|---------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 1000  |  1.193 ms | 0.0055 ms | 0.0036 ms |  1.192 ms |  1.00 |    0.00 |   48.8281 |   9.7656 |   9.7656 |  173.28 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 1000  |  5.862 ms | 0.0210 ms | 0.0139 ms |  5.863 ms |  4.91 |    0.02 |  117.1875 |  23.4375 |  23.4375 |  421.77 KB |        2.43 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 1000  |  6.154 ms | 0.0737 ms | 0.0438 ms |  6.138 ms |  5.16 |    0.04 |  117.1875 |  23.4375 |  23.4375 |  415.71 KB |        2.40 |
|                                                        |       |           |           |           |           |       |         |           |          |          |            |             |
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 10000 | 11.345 ms | 0.1052 ms | 0.0696 ms | 11.351 ms |  1.00 |    0.01 |  406.2500 |  78.1250 |  78.1250 |  1720.6 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 10000 | 58.044 ms | 0.3014 ms | 0.1794 ms | 58.130 ms |  5.12 |    0.03 | 1111.1111 | 222.2222 | 222.2222 | 4249.41 KB |        2.47 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 10000 | 60.956 ms | 0.2697 ms | 0.1605 ms | 60.995 ms |  5.37 |    0.03 | 1111.1111 | 222.2222 | 222.2222 | 4243.34 KB |        2.47 |
|                                                        |       |           |           |           |           |       |         |           |          |          |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 1000  |  4.343 ms | 0.0109 ms | 0.0065 ms |  4.341 ms |  1.00 |    0.00 |  125.0000 |   7.8125 |   7.8125 |  501.48 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 1000  |  5.834 ms | 0.0189 ms | 0.0125 ms |  5.836 ms |  1.34 |    0.00 |  117.1875 |  23.4375 |  23.4375 |  421.81 KB |        0.84 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 1000  |  6.185 ms | 0.0277 ms | 0.0165 ms |  6.190 ms |  1.42 |    0.00 |  117.1875 |  23.4375 |  23.4375 |  415.75 KB |        0.83 |
|                                                        |       |           |           |           |           |       |         |           |          |          |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 10000 | 43.930 ms | 0.1841 ms | 0.1095 ms | 43.888 ms |  1.00 |    0.00 | 1166.6667 |  83.3333 |  83.3333 | 5002.27 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 10000 | 58.098 ms | 0.2782 ms | 0.1656 ms | 58.071 ms |  1.32 |    0.00 | 1111.1111 | 222.2222 | 222.2222 | 4249.45 KB |        0.85 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 10000 | 61.357 ms | 0.1598 ms | 0.0951 ms | 61.376 ms |  1.40 |    0.00 | 1111.1111 | 222.2222 | 222.2222 | 4243.38 KB |        0.85 |
