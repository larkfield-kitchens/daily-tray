-- Release 2 of 3: move. Fill the new columns of the orders from before.
UPDATE Orders SET Standard = Lunches, SesameFree = 0 WHERE Standard IS NULL;
