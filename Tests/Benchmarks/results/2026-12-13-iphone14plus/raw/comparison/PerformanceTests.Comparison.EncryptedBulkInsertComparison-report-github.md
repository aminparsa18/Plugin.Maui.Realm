```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 (10.0.14, 10.0.1426.52326) using MonoVM, Arm64 AOT VectorSize=128

Toolchain=InProcessEmitToolchain  InvocationCount=1  IterationCount=10  
UnrollFactor=1  WarmupCount=3  

```
| Method                                  | Encrypted | Mean     | Error    | StdDev   | Median   | Gen0      | Allocated |
|---------------------------------------- |---------- |---------:|---------:|---------:|---------:|----------:|----------:|
| &#39;Insert 10,000 rows in one transaction&#39; | False     | 42.32 ms | 0.170 ms | 0.112 ms | 42.31 ms | 9000.0000 |   4.28 MB |
|                                         |           |          |          |          |          |           |           |
| &#39;Insert 10,000 rows in one transaction&#39; | True      | 49.44 ms | 0.324 ms | 0.214 ms | 49.45 ms | 9000.0000 |   4.28 MB |
