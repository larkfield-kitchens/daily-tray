# Who is told what

An alert means: somebody must do something now. The rest belongs on a dashboard.

| What happens | Must somebody act now? | Where it goes |
|---|---|---|
| A build on main fails | Yes, nobody can release | Mail to the person on call |
| Pages take more than 800 ms | Yes, schools feel it | Mail to the person on call |
| The processor is at 80 percent | No, nobody feels it yet | Dashboard |
| One page gave one error | No | Dashboard, read once a week |
| A package has a medium weakness | This month | Work item |

Test every alert once: cause the trouble, and wait until the mail is there.
