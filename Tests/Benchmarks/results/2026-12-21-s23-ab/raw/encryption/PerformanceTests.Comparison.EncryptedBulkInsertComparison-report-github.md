```

BenchmarkDotNet v0.15.8, Unknown 
Unknown processor
  [Host] : .NET 10.0.14 using MonoVM, Arm64 VectorSize=128

Toolchain=InProcessEmitToolchain  InvocationCount=1  IterationCount=10  
UnrollFactor=1  WarmupCount=3  

```
| Method                                  | Encrypted | Mean     | Error    | StdDev   | Median   | Allocated |
|---------------------------------------- |---------- |---------:|---------:|---------:|---------:|----------:|
| &#39;Insert 10,000 rows in one transaction&#39; | False     | 73.59 ms | 4.576 ms | 2.723 ms | 72.34 ms |   2.44 MB |
|                                         |           |          |          |          |          |           |
| &#39;Insert 10,000 rows in one transaction&#39; | True      | 95.62 ms | 2.286 ms | 1.512 ms | 95.69 ms |   2.45 MB |
