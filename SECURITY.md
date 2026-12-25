# Security

## Report a problem

Found a way to misuse the Clawds, or something in here that does more than the README says? Please report it privately on GitHub: open the **Security** tab of this repository and choose **Report a vulnerability**. Only the maintainer can read it there. Please don't put it into a public issue first.

Useful to have: the version of Windows, what you did, what happened, and the lines of the source you mean. Leave out private things, for example other lines of your log.

This is a hobby project. Answers can take some days, and only the newest state of the branch `main` gets repairs.

## What counts

- anything that goes online
- anything that is read, kept or written down and is not in the table "Is this safe?" of the README
- anything that still happens after its switch is off
- a way for another program or user to do something through the Clawds that it could not do by itself
- something `uninstall.ps1` leaves behind

`tests/check-source.ps1` looks for most of these in the source. A hole in that test counts too.

## Programs from somebody else

This repository has no finished program in it: you build it yourself. A `Clawds.exe` that comes from anywhere else can be anything. For the ones that GitHub builds from this source, the README says how to check where they come from.
