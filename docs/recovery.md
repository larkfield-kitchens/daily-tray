# When a release fails

| What we see | What we do | Who | Tried on |
|---|---|---|---|
| The new version fails in staging | Nothing. The schools never saw it | Nobody | |
| It fails after the swap | Run the workflow "Swap the two copies" again | On call | 2026-12-16 (80s, 0 failed) |
| It fails for one new feature | Switch the feature off | On call | |
| The canary fails more often | The script goes back by itself | Nobody | |
| The database change fails | Repair forward. Do not swap | Developer | |

**Asking again helps** when the network had a short problem. **Asking again
hurts** when the order was already saved, or when the other side is overloaded.
That is why the site repeats a menu and never repeats an order.

A way back that was never tried is only a hope. Try each line once a month, with
the practice switches of the app:

```
Practice__FailOneIn=10                 one menu in ten fails
Practice__SlowRecipeMilliseconds=400   every dish takes 0.4 seconds longer
```
