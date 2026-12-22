# BookDB

This is a small project meant for my own family's use to register our library in a useful and accessible way, tailored to our use.

I only really listen to issues or PRs posed by my family, don't expect this to be well maintained.

## Git hooks

Run `git config --local core.hooksPath .githooks` once after cloning to enable
the hooks. They require the .NET SDK.

Before a commit, the namespace check builds the entire staged project and
blocks the commit if a C# namespace doesn't match its folder or the build fails.
Fix any reported issues and stage the fixes before committing.

Before a push, the unused-import check examines the whole project at each
pushed branch or commit tag, not uncommitted working-tree changes. It reports
the file, line, and unused `using` directive. Remove the directive, commit the
fix, and push again.

Git hooks are local and can be bypassed with `git -c core.hooksPath=/dev/null`
before the `commit` or `push` command.