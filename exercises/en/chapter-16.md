# Chapter 16: Strings, Compression, and Cryptography — exercises

Each section of the chapter has its own practice exercises. Try to solve them before you look at the solution.

Solutions:

- Python: [`python/src/dsa/chapter16/solutions/`](../../python/src/dsa/chapter16/solutions/)
- C#: [`csharp/src/Chapter16/Solutions/`](../../csharp/src/Chapter16/Solutions/)

## 16.1 Strings and the naive search

1. **Overlapping occurrences.** Write `count_overlapping(text, pattern)` / `CountOverlapping(text, pattern)`.

    **Takes:** a string and a pattern that isn't empty.\
    **Returns:** how many times the pattern appears, even if the occurrences overlap.\
    **Example:** `"aaa"` contains `"aa"` twice, and `"banana"` contains `"ana"` twice.

2. **Palindrome phrases.** Write `is_palindrome(phrase)` / `IsPalindrome(phrase)`.

    **Takes:** a phrase.\
    **Returns:** `True` / `true` if it reads the same in both directions, ignoring case, spaces, punctuation, and accents.\
    **Example:** "Was it a car or a cat I saw?" is a palindrome; "hello" isn't.\
    **Hint:** first keep only the letters, lowercase and without accents; then compare.

## 16.2 Knuth-Morris-Pratt: searching without going back

1. **The wallpaper pattern.** A wallpaper repeats the same pattern over and over. Write `shortest_period(text)` / `ShortestPeriod(text)`.

    **Takes:** a string that isn't empty.\
    **Returns:** the length of the shortest piece that, repeated a whole number of times, forms the entire string. If there's no shorter one, the length of the string.\
    **Example:** `"sunsunsun"` returns 3; `"sunsunsu"` returns 8.\
    **Hint:** use the last value of KMP's prefix table.

2. **The longest border.** Write `longest_border(text)` / `LongestBorder(text)`.

    **Takes:** a string.\
    **Returns:** the longest border: the longest prefix, other than the whole string, that is also a suffix. If there's none, an empty string.\
    **Example:** `"abacaba"` returns `"aba"`; `"abc"`, `""`.

## 16.3 Run-length encoding

1. **Black-and-white images.** A row of a black-and-white image is a string of 0s and 1s. Write `rle_bits(row)` / `RleBits(row)`.

    **Takes:** a string of 0s and 1s.\
    **Returns:** only the lengths of the runs, alternating, and always starting with a run of 0s, which may have length 0.\
    **Example:** `"0011100"` returns \[2, 3, 2\]; `"110"` returns \[0, 2, 1\].\
    **Think about it:** why is there no need to store whether each run is of 0s or 1s?

2. **Did it help or hurt?** Write `rle_ratio(text, encoded)` / `RleRatio(text, encoded)`.

    **Takes:** a string and its version compressed with `rle_encode` / `RleEncode`.\
    **Returns:** the compressed size divided by the original. Less than 1 means it got smaller.\
    **Example:** `"aaaaaaaabbbb"` compresses to `"8a4b"`, a ratio of 1/3; `"abcd"` becomes `"1a1b1c1d"`, a ratio of 2.\
    **To try:** find your own strings where RLE helps and where it hurts.

## 16.4 Huffman codes

1. **Bits per letter.** Write `average_bits(text, codes)` / `AverageBits(text, codes)`.

    **Takes:** a string and a code for each of its letters.\
    **Returns:** how many bits are used, on average, for each letter of the string.\
    **Example:** with `"abracadabra"` and this section's Huffman codes it returns 23/11, about 2.09 bits per letter instead of 8.

2. **No code is the start of another.** Write `is_prefix_free(codes)` / `IsPrefixFree(codes)`.

    **Takes:** a dictionary from each letter to its code (Python) / a collection with the codes (C#).\
    **Returns:** `True` / `true` if no code is the start of another.\
    **Example:** `0`, `10`, and `11` qualify; `0` and `01` don't.\
    **Hint:** if you sort the codes, comparing neighbors is enough.

## 16.5 Classical cryptography: Caesar and Vigenère

1. **ROT13.** Write `rot13(text)` / `Rot13(text)`: Caesar with a shift of 13.

    **Takes:** a string.\
    **Returns:** the encrypted string. Characters that aren't letters from A to Z stay the same.\
    **Example:** `"Hello"` returns `"Uryyb"`.\
    **Think about it:** why does applying it twice give back the original?

2. **Letter frequency.** Write `letter_frequencies(text)` / `LetterFrequencies(text)`.

    **Takes:** a string.\
    **Returns:** a dictionary with the 26 letters from A to Z, in uppercase, and the proportion of each among the letters of the string.\
    **Example:** in `"Mama"`, M is 0.5, A is 0.5, and the rest are 0.\
    **To try:** compare a long text in English with another one in Spanish. Which letters change the most?

## 16.7 End-of-chapter challenges

1. **Breaking Caesar.** Write `break_caesar(secret)` / `BreakCaesar(secret)`.

    **Takes:** a message encrypted with Caesar.\
    **Returns:** the shift that was used, from 0 to 25.\
    **Example:** `"tlla tl ha aol jluayhs zahapvu ha lpnoa"` returns 7.\
    **Hint:** try all 26 shifts and keep the one that produces the most common letters. The repository solution counts E, A, O, S, R, and N, which are very common in both English and Spanish. With short messages it can guess wrong; try it with a whole paragraph.

2. **Rotations.** Write `is_rotation(a, b)` / `IsRotation(a, b)`.

    **Takes:** two strings.\
    **Returns:** `True` / `true` if b is obtained by rotating a: moving letters from the start to the end.\
    **Example:** `"bottle"` and `"tlebot"` are; `"bottle"` and `"bottel"` aren't.\
    **Hint:** look for b inside a + a with KMP. What happens if the lengths are different?

3. **Rabin-Karp.** Write `rabin_karp(text, pattern)` / `RabinKarp(text, pattern)`.

    **Takes:** a string and a pattern.\
    **Returns:** the positions where the pattern starts, like `kmp_search` / `KmpSearch`.\
    **Rule:** compare the pattern's hash with the hash of each window of the string, and only if they match, compare letter by letter.\
    **Example:** `"ana"` in `"banana"` returns \[1, 3\].\
    **Hint:** the trick is to update the window's hash in O(1) as it slides, with the same idea as chapter 13's polynomial hash.
