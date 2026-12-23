"""Usage snippets that appear in chapter 3 of the book."""

from dsa.chapter03.recursion import (
    factorial,
    factorial_trace,
    fibonacci,
    fibonacci_calls,
    is_palindrome,
    reverse_number,
    russian_multiply,
    sum_digits_in_text,
)

print(factorial(5))
# 120

result, lines = factorial_trace(4)
for line in lines:
    print(line)

print(is_palindrome("Anilina"))
# True
print(sum_digits_in_text("Buenas1Noches4@^&*(7@#$8"))  # 20
print(reverse_number(1234))
# 4321
print(russian_multiply(13, 21))
# 273

for n in [10, 20, 30]:
    print(n, fibonacci(n), fibonacci_calls(n))
# 10 55 177
# 20 6765 21891
# 30 832040 2692537
