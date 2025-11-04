def calculate(a, b, op):
    if op == '+':
        return a + b
    elif op == '-':
        return a - b
    elif op == '*':
        return a * b
    elif op == '/':
        return a / b
    else:
        raise ValueError("Invalid operator")

print(calculate(5, 2.5, '+'))  
print(calculate(10, 3, '/'))   

try:
    print(calculate(5, "2", '+'))
except Exception as e:
    print("Error:", e)
