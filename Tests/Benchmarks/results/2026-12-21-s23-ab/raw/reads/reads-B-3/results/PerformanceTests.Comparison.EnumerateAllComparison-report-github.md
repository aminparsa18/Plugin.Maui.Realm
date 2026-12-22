```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 using MonoVM, Arm64 VectorSize=128

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method                                                 | Rows  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Gen0      | Gen1     | Gen2     | Allocated  | Alloc Ratio |
|------------------------------------------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|----------:|---------:|---------:|-----------:|------------:|
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 1000  |  1.316 ms | 0.0058 ms | 0.0035 ms |  1.316 ms |  1.00 |    0.00 |   48.8281 |   9.7656 |   9.7656 |  173.28 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 1000  |  6.636 ms | 0.0175 ms | 0.0104 ms |  6.637 ms |  5.04 |    0.01 |  117.1875 |  23.4375 |  23.4375 |  421.77 KB |        2.43 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 1000  |  6.977 ms | 0.0396 ms | 0.0262 ms |  6.981 ms |  5.30 |    0.02 |  117.1875 |  23.4375 |  23.4375 |  415.71 KB |        2.40 |
|                                                        |       |           |           |           |           |       |         |           |          |          |            |             |
| &#39;Plugin.Maui.Realm: All().ToList()&#39;                    | 10000 | 11.803 ms | 0.0982 ms | 0.0514 ms | 11.803 ms |  1.00 |    0.01 |  406.2500 |  78.1250 |  78.1250 |  1720.6 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList()&#39;                       | 10000 | 63.525 ms | 0.3029 ms | 0.2003 ms | 63.576 ms |  5.38 |    0.03 | 1000.0000 | 125.0000 | 125.0000 | 4248.97 KB |        2.47 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all rows&#39;        | 10000 | 67.328 ms | 0.3564 ms | 0.2357 ms | 67.402 ms |  5.70 |    0.03 | 1000.0000 | 125.0000 | 125.0000 | 4242.91 KB |        2.47 |
|                                                        |       |           |           |           |           |       |         |           |          |          |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 1000  |  4.896 ms | 0.0179 ms | 0.0118 ms |  4.896 ms |  1.00 |    0.00 |  125.0000 |   7.8125 |   7.8125 |  501.48 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 1000  |  6.227 ms | 0.0324 ms | 0.0193 ms |  6.229 ms |  1.27 |    0.00 |  117.1875 |  23.4375 |  23.4375 |  421.81 KB |        0.84 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 1000  |  6.555 ms | 0.0397 ms | 0.0262 ms |  6.559 ms |  1.34 |    0.01 |  117.1875 |  23.4375 |  23.4375 |  415.75 KB |        0.83 |
|                                                        |       |           |           |           |           |       |         |           |          |          |            |             |
| &#39;Plugin.Maui.Realm: All().ToList() + read all columns&#39; | 10000 | 46.947 ms | 0.2490 ms | 0.1647 ms | 46.908 ms |  1.00 |    0.00 | 1181.8182 |  90.9091 |  90.9091 | 5002.34 KB |        1.00 |
| &#39;sqlite-net-pcl: Table.ToList() + read all columns&#39;    | 10000 | 65.761 ms | 0.3968 ms | 0.2075 ms | 65.830 ms |  1.40 |    0.01 | 1111.1111 | 222.2222 | 222.2222 | 4249.45 KB |        0.85 |
| &#39;Microsoft.Data.Sqlite: SELECT + read all columns&#39;     | 10000 | 63.869 ms | 0.4922 ms | 0.3256 ms | 63.963 ms |  1.36 |    0.01 | 1000.0000 | 125.0000 | 125.0000 | 4242.95 KB |        0.85 |
