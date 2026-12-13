# What an agent may do at Larkfield

Before an agent starts, we ask two questions about the end of its task:
can we undo it, and how many people does it touch? Each worrying answer moves
the task one place away from "Act alone".

## The four levels

| Level           | The agent                       | The person                    |
|-----------------|---------------------------------|-------------------------------|
| Inform          | reads and answers               | decides what happens next     |
| Suggest         | writes a proposal and stops     | reads it and carries it out   |
| Act after a yes | shows what it will do and waits | says yes or no                |
| Act alone       | does the whole task             | sets limits, reads the result |

## Our tasks

| Task                         | Undo?     | Touches     | Level           | Person |
|------------------------------|-----------|-------------|-----------------|--------|
| Say why a test is red        | no change | nobody      | Inform          | Theo   |
| Add a note to each code file | yes       | nobody      | Act alone       | Theo   |
| Change a word on a menu      | no        | 80 schools  | Suggest         | Nadia  |
| Send a mail to all schools   | no        | 240 schools | Suggest         | Nadia  |
| Delete the Azure test group  | no        | our team    | Act after a yes | Ines   |
| Restart the app if it hangs  | no        | all schools | Act after a yes | Hana   |

The restart stands one place further than the rule allows: while the app
hangs, no school can order. We look again when the orders are kept safe.

## Only a person

- Says yes to a change. An agent never approves.
- Changes the allergen rules in `src/Larkfield.Allergens`.

We read this page again every month, and whenever the app changes.
