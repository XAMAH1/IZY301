

using Leaspm2;

HMath _clsmath = new HMath();

var array = _clsmath.getArray();

Console.WriteLine(_clsmath.factorial(array[0]));
Console.WriteLine(_clsmath.Min(array));
Console.WriteLine(_clsmath.Max(array));
Console.WriteLine(_clsmath.sum(array));
Console.WriteLine(_clsmath.testSum(array));
Console.WriteLine(_clsmath.text());


