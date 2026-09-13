# B - Survey Tabulation 
## AtCoder Beginner Contest 471
## Language : C# 13.0 (.NET 9.0.8) 

### Problem Statement
Takahashi is tallying the results of a survey.

**N** people answered the survey, and the **i**-th person's answer is a string $S_i$ consisting of English letters.

Find the maximum number of people who gave the same answer in this survey.  
Here, the case of the letters in the answers is not distinguished.  
For example, `AtCoder`, `ATCODER`, and `atcoder` are all considered the same answer.

### Constraints
- 1 ≤ N ≤ 100
- $S_i$ is a string of length between **1** and **10** (inclusive) consisting of uppercase and lowercase English letters.
- **N** is an integer.

### Input
The input is given from Standard Input in the following format:

N  
$S_1$  
.  
.  
.  
$S_N$

### Output
Output the answer.

### Sample Input 1
```csharp
7
ARC
abc
ahc
ABC
beginner
AbC
ahc
```

### Sample Output 1
```csharp
3
```
There are three answers that are the same as `ABC`, and this number is the maximum.

### Sample Input 2
```csharp
10
x
x
x
x
x
x
x
x
x
x
```

### Sample Output 2
```csharp
10
```


