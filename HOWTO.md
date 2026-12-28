# SR-56 how-to guide

This guide explains every key on the calculator and how to write, run, save and load programs. Point at a key in the simulator to see a short description and its PC keyboard shortcut.

## Getting started

- Click the keys, or use the PC keyboard (see the table near the end).
- The **function printed above a key** is reached by pressing `2nd` first. `2nd` `√x` means: press `2nd`, then the `x²` key.
- The **blue functions** above the digits need two prefixes: `2nd` `f(n)`, then the digit. For the mean, press `2nd` `LRN` and then `1`.
- `INV` gives the opposite of the next function. `INV` `sin` is arc sine.
- Pressed `2nd` or `INV` by mistake? Press it again to cancel it.
- A **flashing display** means an error. Press `CE` to stop the flashing and keep the number, or `CLR` to start over.

### Three things to try

| Press | Display | What it shows |
|---|---|---|
| `5` `×` `4` `+` `3` `×` `2` `=` | 26. | Multiplication goes before addition |
| `10` `2nd` `√x` | 3.16227766 | Functions act on the display at once |
| `2` `yˣ` `10` `=` | 1024. | Powers need two numbers and `=` |

## The switches

| Switch | What it does |
|---|---|
| G / D | Angles in grads (G, a right angle is 100) or degrees (D, a right angle is 90). Radians are set with `2nd` `RAD`. |
| ON | Power. Switching off erases the program and all registers, as on the real calculator. The simulator offers to save the program first. |

## Entering numbers and clearing

| Key | What it does |
|---|---|
| `0` to `9`, `•` | Key in a number of up to ten digits. |
| `+/−` | Changes the sign. After `EE` it changes the sign of the exponent. |
| `EE` | Enter exponent. 6.025 × 10²³ is `6.025` `EE` `23`. The display stays in scientific notation until you press `INV` `EE` or `CLR`. |
| `2nd` `π` | Enters 3.14159265359. |
| `CE` | Clears the number you are keying in, or stops a flashing display. Results are not cleared. |
| `CLR` | Clears the display and the calculation in progress. Registers, program, T, RAD and fix are kept. |
| `2nd` `fix` n | Shows n decimals, 0 to 8. The full value is still used in calculations. `INV` `2nd` `fix` or `2nd` `fix` `9` goes back to normal. |

`EE` also has a side effect: pressed after a result, it rounds the number to what the display shows.

## Arithmetic

| Key | What it does |
|---|---|
| `+` `−` `×` `÷` | The four operations. |
| `yˣ` | y to the power x: key in y, press `yˣ`, key in x. |
| `2nd` `ˣ√y` | The x-th root of y: key in y, press `2nd` `ˣ√y`, key in x. |
| `(` `)` | Parentheses, up to nine open at a time. |
| `=` | Completes everything that is pending, including open parentheses. |

The order is: functions of one number first, then powers and roots, then `×` and `÷`, then `+` and `−`. Equal priority goes from left to right. Up to seven operations can wait at the same time.

## Functions of one number

These replace the number in the display at once and do not disturb a calculation in progress.

| Key | What it does | With INV |
|---|---|---|
| `x²` | Square | |
| `2nd` `√x` | Square root | |
| `2nd` `1/x` | Reciprocal | |
| `ln x` | Natural logarithm | |
| `eˣ` | e to the power x | |
| `2nd` `log` | Logarithm base 10 | |
| `2nd` `10ˣ` | 10 to the power x | |
| `sin` `cos` `tan` | Trigonometric functions | Arc sine, arc cosine, arc tangent |
| `2nd` `Int` | Removes the decimals | Removes the integer part |
| `2nd` `\|x\|` | Absolute value | |
| `2nd` `RAD` | Radian mode on | Radian mode off |

## Registers

There are ten registers, R0 to R9. In the table, n is a digit from 0 to 9.

| Key | What it does | With INV |
|---|---|---|
| `STO` n | Stores the display in register n | |
| `RCL` n | Recalls register n to the display | |
| `SUM` n | Adds the display to register n | Subtracts it |
| `2nd` `PROD` n | Multiplies register n by the display | Divides by it |
| `2nd` `EXC` n | Exchanges the display and register n | |
| `2nd` `CMs` | Clears all ten registers | |
| `x⇄t` | Exchanges the display and the separate T register | |

Some functions use registers of their own, so avoid keeping your data there at the same time:

| Function | Registers |
|---|---|
| `dsz` | R0 |
| Mean and standard deviation | R5 (sum), R6 (sum of squares), R7 (count) |
| `P→R` and `R→P` | R8, R9 and T |

## Statistics

- Press `2nd` `CMs` first, to clear R5, R6 and R7.
- For each value: key it in and press `2nd` `f(n)` `Σ+` (the `4` key). The display shows how many values there are.
- To remove a wrong value, key it in again and press `2nd` `f(n)` `Σ−` (the `5` key).
- `2nd` `f(n)` `Mean` (the `1` key) shows the mean.
- `2nd` `f(n)` `S. Dev.` (the `0` key) shows the standard deviation, divided by N−1.

Do not use these in the middle of a calculation; they complete it, as `=` does.

## Polar and rectangular coordinates

| Conversion | Press | Result |
|---|---|---|
| Polar to rectangular | r `x⇄t` angle `2nd` `f(n)` `P→R` (the `2` key) | y in the display, x with `x⇄t` |
| Rectangular to polar | x `x⇄t` y `2nd` `f(n)` `R→P` (the `3` key) | Angle in the display, r with `x⇄t` |

Example in degrees: `5` `x⇄t` `30` `2nd` `f(n)` `P→R` shows 2.5, and `x⇄t` then shows 4.330127019.

## Writing a program

A program is a list of key presses in 100 locations, numbered 00 to 99. This one calculates the volume of a cylinder, π × r² × h.

- Press `2nd` `CP` to clear the program memory.
- Press `LRN`. The display shows `00 00`: the location, and the code stored there.
- Press `x²` `×` `2nd` `π` `×` `R/S` `=` `R/S` `RST`.
- Press `LRN` again to leave learn mode.

To run it: press `RST`, key in the radius `3` and press `R/S`. The display shows 28.27433388. Key in the height `9` and press `R/S` for the volume, 254.4690049.

While a program runs, the display is dark except for two minus signs.

### Program control keys

| Key | What it does |
|---|---|
| `LRN` | Learn mode on or off. |
| `R/S` | Starts the program, or stops it. In a program: stop and wait for the user. |
| `RST` | Goes to location 00 and forgets subroutine returns. |
| `SST` | Learn mode: next location. Otherwise: runs one location of the program. |
| `2nd` `bst` | Learn mode: previous location. |
| `2nd` `CP` | Clears the program and T, and goes to 00. In a program it only clears T. |
| `2nd` `NOP` | Does nothing. Use it to blank out a step. |
| `2nd` `pause` | In a program: shows the display for half a second. Hold the `÷` key down during a run to see every step. |
| `GTO` nn | Goes to location nn. |
| `2nd` `subr` nn | Calls the subroutine at nn. Up to four levels deep. |
| `2nd` `rtn` | Returns from a subroutine. |

### Tests

A test goes to location nn when the answer is yes, and otherwise continues after nn. T is the value set with `x⇄t`.

| Key | Goes to nn when | With INV |
|---|---|---|
| `2nd` `x=t` nn | The display equals T | The display differs from T |
| `2nd` `x≥t` nn | The display is T or more | The display is less than T |
| `2nd` `dsz` nn | R0, made one smaller, is not zero | R0, made one smaller, is zero |

`dsz` makes a loop: store the number of rounds in R0 and put `2nd` `dsz` nn at the end of the loop.

### Correcting a program

In learn mode, step to the location with `SST` and `2nd` `bst` and press the right key; it replaces the old one. To jump there, press `GTO` nn before `LRN`. The panel to the right shows the whole program, with the current location highlighted.

A code is the key's row and column: `STO` is 33, row 3, column 3. Second functions add 5 to the column, so `2nd` `CMs` is 38 and `2nd` `PROD` is 30. Digits are 00 to 09.

### Stepping through a program

You can run a program one location at a time to see what it does:

- Press `RST` to start at 00, or `GTO` nn to start elsewhere. Stay out of learn mode.
- Key in the first number, if the program needs one.
- Press `SST` (F10 on the PC keyboard) again and again. Each press runs the highlighted location in the **Program** panel and moves to the next. The display shows the result, and the **Registers** tab shows what is stored.
- When you have stepped past an `R/S`, key in the next number, if the program asks for one, and go on with `SST`.
- Press `R/S` at any time to run the rest at normal speed.

An instruction with digits takes several presses: `RCL` `9` takes two, and `GTO` nn takes three. In learn mode `SST` only moves to the next location, without running anything.

To watch a program run by itself, choose **View > Slow programs**, or hold down the `÷` key during a run.

## Example programs

| Example | Key in, with R/S after each number | Result |
|---|---|---|
| Geometry triangle | The three sides | Area |
| Geometry sphere | Radius | Volume, then `R/S` for the surface area |
| Finance loan payment | Amount, yearly interest in percent, years | Monthly payment, then `R/S` for the total interest |
| Finance compound interest | Deposit, yearly interest in percent, years | Final value, then `R/S` for the interest earned |
| Quadratic | a, b and c in ax² + bx + c = 0 | First root, then `R/S` for the second |
| Factorial | n, from 0 to 69 | n! |
| Fibonacci | Nothing, just `R/S` | One number after the other; `R/S` stops |
| Countdown | n | Counts down to 0 |

Press `RST` before you start each one.

## Saving and loading programs

- **File > Save program** writes the program as a text file. The notes above the listing are saved with it.
- **File > Open program** reads it back. Registers are not changed, but T is cleared and the program starts at 00.
- **File > Open example** has programs to try. The notes in the panel say how to use each one.

The file can also be written in any text editor. Each line has a location, a code and a key name:

```
# SR-56 program
# Doubles a number.
# Use: RST, key in a number, R/S.

# Loc Code Key
00  64   x
01  02   2
02  94   =
03  41   R/S
04  42   RST
```

- Either the code or the key name may be left out: `00 64` and `00 x` are both fine. If both are there, they must agree.
- `#` starts a comment. Comments before the first step become the notes.
- Locations that are not in the file are filled with 00.
- Second functions have a star: `*sqrt`, `*x=t`, `*x>=t`, `*dsz`, `*f(n)`, `*pi`, `*xrooty`. Other names in plain letters are `x<>t`, `x^2`, `y^x`, `e^x`, `/`, `x` and `+/-`.

If something is wrong in the file, the simulator says which line, and the program in memory is kept.

## The printer

The real calculator could sit on a PC-100 printer. Here the paper is on the **Printer** tab.

| Key | What it does |
|---|---|
| `2nd` `prt` | Prints the display. |
| `2nd` `pap` | Advances the paper one line. |
| `2nd` `list` | Lists the program from the current location to 99. Press `RST` first to get all of it. |

## PC keyboard

| PC key | Calculator key | PC key | Calculator key |
|---|---|---|---|
| Digits, `+` `-` `*` `/` `(` `)` | The same | Enter | `=` |
| `.` or `,` | `•` | F9 | `+/−` |
| Esc | `CLR` | Backspace | `CE` |
| Q | `2nd` | I | `INV` |
| S | `STO` | R | `RCL` |
| M | `SUM` | T | `x⇄t` |
| E | `EE` | ^ | `yˣ` |
| W | `x²` | N | `ln x` |
| X | `eˣ` | U, O, P | `sin`, `cos`, `tan` |
| L | `LRN` | G | `GTO` |
| Space | `R/S` | F10 | `SST` |
| Home | `RST` | F1 | This guide |

## When the display flashes

| Cause | What flashes |
|---|---|
| Result too large, or division by zero | 9.999999999 99 |
| Result too small, but not zero | 1. −99 |
| Square root, logarithm, power or root of a negative number | The result for the positive number |
| Arc sine or arc cosine of a number above 1 | The number itself |
| Two operations in a row, or an operation just before `=` or `)` | The number in the display |
| More than nine parentheses, seven waiting operations or four subroutine levels | The number in the display |
| `STO`, `GTO` and similar without their digits | The number in the display |
| The program runs past location 99 | The number in the display |

An error stops a running program. Press `LRN` to see where it stopped.
