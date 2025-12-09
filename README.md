# CS333 - Project 2 - README
### Christian Okyere
### 10/02/2024

***Google Sites Report: https://sites.google.com/colby.edu/christiancs333/home ***

## Directory Layout:
```
Project2_cokyer26/
├── clite_parser_test.txt
├── clite_parser.yy
├── count_vowels.yy
├── encode_extension_test.txt
├── encode_extension.yy
├── encode.txt
├── encode.yy
├── encryption_extension.yy
├── encryption_test.txt
├── html_stripper.yy
├── odd_even_test.txt
├── odd_even.yy
├── test_stripper.txt
├── README.md
```

## OS and C compiler
OS: OSX Ventura 13.6.7 
C compiler: Apple clang version 15.0.0 (clang-1500.0.40.1)

## Part I 
### task 1
**Compile:** $ gcc -o encode lex.yy.c -ll

**Run:** $ ./encode encode.txt

**Output:**
Uryyb, Jbeyq!
Zl anzr vf Puevfgvna!


### task 2
**Compile:** $ gcc -o count_vowels lex.yy.c -ll

**Run:** $ ./count_vowels encode.txt

**Output:**
Number of Rows: 1
Number of Characters: 34
Occurrences of each vowel:
a: 2
e: 2
i: 3
o: 2
u: 0

 
### task 3
**Compile:** $ gcc -o html_stripper lex.yy.c -ll

**Run:** $ ./html_stripper test_stripper.txt

**Output:**
This is a page title
Here is a header
Here is some body text in a paragraph
Here is a link to cs.colby.edu
inside a paragraph.

This is the final paragraph.

### task 4
**Compile:** $ gcc -o clite_parser lex.yy.c -ll

**Run:** $ ./clite_parser clite_parser_test.txt

**Output:**
Keyword-int
Identifier-main
Open-paren
Close-paren
Open-bracket
Keyword-int
Identifier-a
Assignment
Integer-6
Keyword-int
Identifier-b
Assignment
Float-5.0
Keyword-if
Open-paren
Identifier-a
Comparison-<
Identifier-b
Close-paren
Open-bracket
Identifier-a
Assignment
Identifier-a
Operator-+
Identifier-b
Close-bracket
Close-bracket


*Please note that you don't need Part II for Project 1 as it doesn't require you to write any programs. However, you are expected to include Part II for future projects to illustrate how to compile and run your selected language programs and the outputs you get from them.*

## Part II - C#
### task 1 
- Organized the google page
- Created a subpage where I added code for a game as an extension


*Please have a description of each extension you undertook*

## Extensions
### extension 1
**Description** Make the encoder more complex

**Compile:** gcc -o encode_extension lex.yy.c -ll

**Run:** ./encode_extension encode_extension_test.txt 13

**Output:**
NOPQRSTU
nopqrstu
Uryyb, Jbeyq!

### extension 2
**Description** Encryption

**Compile:** gcc -o encryption_extension lex.yy.c -ll

**Run:** ./encryption_extension encryption_test.txt

**Output:** ZYXWVUTS

### extension 3
**Description** Count even and odd numbers

**Compile:** gcc lex.yy.c -o odd_even -ll

**Run:** ./odd_even < odd_even_test.txt

**Output:** 
Number of even numbers: 13
Number of odd numbers: 7


### extension 4
**Description** Check site for extension