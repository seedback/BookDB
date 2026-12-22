# BookDB

This is a small project meant for my own family's use to register our library in a useful and accessible way, tailored to our use.

I only really listen to issues or PRs posed by my family, don't expect this to be well maintained.

## Pre-push check

Run `git config --local core.hooksPath .githooks` once after cloning to enable
the unused-import check. It requires the .NET SDK and checks the whole project
at each pushed branch or commit tag, not uncommitted working-tree changes.
The push is blocked if the check finds unused imports or cannot run. It reports
the file, line, and unused `using` directive. Remove the directive, commit the
fix, and push again. Git hooks are local and can be bypassed with
`git -c core.hooksPath=/dev/null push`.