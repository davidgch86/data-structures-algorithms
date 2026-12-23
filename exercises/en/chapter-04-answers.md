# Chapter 4: answers to the questions without code

## 4.1, question 2

With coins of 1, 7, and 10, the smallest amount for which the greedy rule fails is **14**. The greedy rule gives 10 + 1 + 1 + 1 + 1, five coins, but 7 + 7 is only two. You can check it with `first_greedy_failure([1, 7, 10], 100)` from section 4.4, which returns 14.

## 4.8, challenge 3

Costa Rica's system of coins and bills (₡5, ₡10, ₡25, ₡50, ₡100, ₡500, ₡1,000, ₡2,000, ₡5,000, ₡10,000, ₡20,000, and ₡50,000) is **canonical**: for every multiple of 5 up to ₡100,000, the greedy rule gives the fewest pieces. With `min_coins` the search is slow for large amounts; in chapter 6 you'll see how dynamic programming does this check in an instant.
