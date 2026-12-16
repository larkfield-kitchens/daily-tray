-- Release 1 of 3: add. The old app does not notice these columns.
ALTER TABLE Orders ADD Standard INT NULL;
ALTER TABLE Orders ADD SesameFree INT NULL;
