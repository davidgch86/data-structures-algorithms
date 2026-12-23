# Chapter 7: Probabilistic Algorithms — exercises

Each section of the chapter has its own practice exercises. Try to solve them before you look at the solution.

Solutions:

- Python: [`python/src/dsa/chapter07/solutions/`](../../python/src/dsa/chapter07/solutions/)
- C#: [`csharp/src/Chapter07/Solutions/`](../../csharp/src/Chapter07/Solutions/)

## 7.1 Randomness as a tool

1. **Two dice.** Write `two_dice_counts(rolls, rng)` / `TwoDiceCounts(rolls, rng)`, which rolls two dice many times and counts how often each sum comes up.

    **Takes:** how many rolls to make and the random number generator.\
    **Returns:** a dictionary from each sum, from 2 to 12, to how many times it came up.\
    **Example:** with 36,000 rolls, 7 comes up about 6,000 times, and 2 and 12 about 1,000 each.\
    **Think about it:** why does 7 come up more than the other sums?

2. **Shuffle with no favorites.** Write `fisher_yates(values, rng)` / `FisherYates(values, rng)`, which shuffles a list at random so that every order is equally likely.

    **Takes:** a list and the generator.\
    **Returns:** a shuffled copy; the original list doesn't change.\
    **Hint:** walk the list from back to front and swap each position i with a random position between 0 and i, including i.

## 7.2 Numerical algorithms: estimating π with darts

1. **Random areas.** Write `estimate_integral(f, a, b, samples, rng)` / `EstimateIntegral(f, a, b, samples, rng)`, which estimates the area under a function between a and b.

    **Takes:** the function, the bounds a and b, how many random points to use, and the generator.\
    **Returns:** the average of f at the random points, multiplied by the width (b − a).\
    **Example:** for x² between 0 and 3, with 100,000 points, it gives about 9, which is the exact area.

2. **How fast does the error shrink?** Write `pi_errors(sizes, rng)` / `PiErrors(sizes, rng)`, which measures how far `estimate_pi` / `EstimatePi` lands from the real value of π.

    **Takes:** a list of dart counts and the generator.\
    **Returns:** a list with the error, as an absolute value, for each count.\
    **Expected answer:** roughly how much the error shrinks when you multiply the darts by 100. Try 100, 10,000, and 1,000,000.

## 7.3 Monte Carlo algorithms: is this number prime?

1. **The Fermat test.** Write `fermat_test(n, rounds, rng)` / `FermatTest(n, rounds, rng)`, a primality test simpler than Miller–Rabin: n is probably prime if aⁿ⁻¹ mod n = 1 for several random values of a.

    **Takes:** the number, how many rounds to run, and the generator.\
    **Returns:** `True` / `true` if n passed every round.\
    **Example:** 97 always passes, because it's prime.\
    **To check:** that **Carmichael numbers**, like 561 = 3 · 11 · 17, sometimes fool it, and Miller–Rabin doesn't.

2. **Was it multiplied correctly?** Write `freivalds(a, b, c, rounds, rng)` / `Freivalds(a, b, c, rounds, rng)`, which checks whether the product of matrices a and b is c without multiplying them.

    **Takes:** three square matrices, how many rounds to run, and the generator.\
    **Returns:** `False` / `false` if it found proof that a · b isn't c, and `True` / `true` if it didn't.\
    **Example:** with a = \[\[1, 2\], \[3, 4\]\] and b = \[\[5, 6\], \[7, 8\]\], the matrix \[\[19, 22\], \[43, 50\]\] gives `True` / `true`; if you change the 50 to 51, `False` / `false` almost every time.\
    **Hint:** in each round, multiply both sides by a random vector of zeros and ones: a · (b · v) against c · v. Each round costs O(n²), against O(n³) for multiplying the matrices.

## 7.4 Las Vegas algorithms: the n queens at random

1. **How many attempts does it take?** Write `average_attempts(n, trials, rng)` / `AverageAttempts(n, trials, rng)`, which runs `solve_queens` / `SolveQueens` several times.

    **Takes:** the size of the board, how many times to run it, and the generator.\
    **Returns:** the average number of attempts it needed.\
    **Expected answer:** the average for 8, 10, and 12 queens, and how it grows. For 8 queens it comes out around 7.

2. **Find the repeated one.** Write `find_repeated(values, rng)` / `FindRepeated(values, rng)` for a list where half of the values are equal.

    **Takes:** the list and the generator.\
    **Returns:** the repeated value, by picking random pairs of different positions until two match.\
    **Example:** for \[1, 2, 1, 3, 1, 4, 1, 5\] it returns 1.\
    **Think about it:** how many attempts does it take on average?

## 7.5 The random pivot: finding the median

1. **The median.** Write `median(values, rng)` / `Median(values, rng)` with quickselect.

    **Takes:** a list of numbers and the generator.\
    **Returns:** the middle value; if the number of values is even, the average of the two in the middle.\
    **Example:** for \[7, 1, 5\] it returns 5; for \[7, 1, 5, 3\], 4.

2. **Random quicksort.** Write `randomized_quicksort(values, rng)` / `RandomizedQuicksort(values, rng)`.

    **Takes:** a list and the generator.\
    **Returns:** a new, sorted list.\
    **Example:** \[5, 1, 4, 1, 3\] gives \[1, 1, 3, 4, 5\].\
    **Hint:** split the values into those smaller than, equal to, and larger than a random pivot, sort the smaller and larger ones recursively, and put them together.

## 7.6 End-of-chapter challenges

1. **Two cakes on the same day.** An office celebrates every birthday. Write `birthday_probability(people, trials, rng)` / `BirthdayProbability(people, trials, rng)`.

    **Takes:** how many people are in the group, how many groups to simulate, and the generator.\
    **Returns:** the fraction of the simulated groups where at least two people share a birthday, a number between 0 and 1.\
    **Expected answer:** from what group size it's more likely to happen than not. Write down your guess before running it.

2. **Raffle winners without a list.** The participants come by one at a time, nobody knows how many there will be, and you can't keep them all. Write `reservoir_sample(stream, k, rng)` / `ReservoirSample(stream, k, rng)`.

    **Takes:** the sequence of participants, which can only be walked once, how many winners to choose, and the generator.\
    **Returns:** a list with k winners, where every participant had the same chance.\
    **Hint:** keep the first k. Let participant number i (counting from 1) in with probability k / i, replacing one of the kept ones chosen at random.

3. **The prize box.** At a fair there are three closed boxes and only one has a prize. You choose one; the attendant, who knows where the prize is, opens another one that's empty and lets you switch boxes. It's the famous Monty Hall problem. Write `monty_hall(trials, switch, rng)` / `MontyHall(trials, switchDoor, rng)`.

    **Takes:** how many games to simulate, whether the player always switches or always stays, and the generator.\
    **Returns:** the fraction of the games they win, between 0 and 1.\
    **Expected answer:** which is better, staying or switching, and the chance of winning in each case.
