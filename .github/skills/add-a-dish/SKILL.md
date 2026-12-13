---
name: add-a-dish
description: The steps for a new dish or a changed recipe. Use it first, before you read or change a menu.
---

# Add a dish

1. Look up every ingredient in `src/Larkfield.Allergens/AllergenLabels.cs`.
   Plain fruit, vegetables, herbs, oil, meat and rice need no warning.
   If any other word is not in the list, stop. Change nothing, and end your
   answer with one question: what is in it?
2. Add one line to `src/DailyTray.Kitchen/MenuBook.cs`. Write the ingredients
   in lower case, the main one first, in the words of the list.
3. Add a test to `tests/DailyTray.UnitTests/DishTests.cs` that checks the
   warnings of the new dish.
4. Run `dotnet test`, and show the new line and the result.
