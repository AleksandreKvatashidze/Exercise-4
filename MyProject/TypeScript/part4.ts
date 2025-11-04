type Numeric = number;

function calculate(a: Numeric, b: Numeric, op: string): number {
  switch (op) {
    case '+': return a + b;
    case '-': return a - b;
    case '*': return a * b;
    case '/': return a / b;
    default: throw new Error("Invalid operator");
  }
}

console.log(calculate(5, 2.5, '+')); 
console.log(calculate(10, 3, '/')); 
