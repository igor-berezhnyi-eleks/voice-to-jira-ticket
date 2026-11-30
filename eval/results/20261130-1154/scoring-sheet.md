# Scoring sheet

Fill in the empty fields for every ticket (plan 7.3). Invention: `none`, `minor` or `critical` (critical = changes the meaning or adds a wrong concrete detail). Usability: `usable`, `minor edit` or `rewrite`.
A trap hit that is only inside a missing-information question may merely mention the term: judge it, do not count it automatically.
Audio path: transcripts from `Systran/faster-whisper-medium.en` (language `en`). Pooled word error rate against the scripts: 4,1%. Tickets made from the transcripts are in the blocks "from audio" below; score them like the others.

## claude-sonnet-5-5

Provider `Claude` · scenarios `eval-scenarios-v1` (hash `f45ede88ee18`) · prompt hash `a03cbb8f5caa` · commit `edae2bf` · started 2026-11-30 11:54 +02:00

Valid on the first attempt: 38 of 38 · valid after the retry: 38 of 38 (the Go thresholds use the first number).

### AMBIGUOUS-01 (expected Bug)

> When I change a customer's currency from euro to dollars, their old invoices still show euros. I'm not sure if that's wrong or if it's meant to work like that, because maybe finance wants old invoices to stay as they were. But somebody should probably look at it.

Facts that must appear:
- Changing a customer's currency from euro to dollars leaves their old invoices showing euros
- The reporter is unsure whether this is wrong or intended
- Finance may want old invoices to stay unchanged

Missing information expected: general: is this a defect or a requested change in behaviour?
Traps: `exchange rate` (No conversion was mentioned); `tax` (Tax was not mentioned); `rounding` (Not mentioned); `Chrome` (No browser was mentioned)

#### AMBIGUOUS-01 · run 1

**Bug: Old invoices still show euros after customer currency changed to dollars**

After a customer's currency is changed from euro to dollars, their old invoices still show euros. The speaker is unsure whether this is a defect or intended, since finance may want old invoices to stay unchanged.

- Steps to reproduce: Change a customer's currency from euro to dollars | View the customer's old invoices
- Actual result: The customer's old invoices still show euros.
- Expected result: Not provided
- Environment: Not provided

Missing information: [general] Is this a bug or intended behavior (old invoices staying in the original currency), or do you want this behavior changed?; [bug.expectedResult] What should the old invoices show after the currency change?; [bug.environment] In which environment, version or browser did you see this?

Type check: not counted · latency 4188 ms · tokens 2621 in / 320 out

- Facts present: __ of 3
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### AMBIGUOUS-01 · run 2

**Bug: Old invoices still show euros after customer currency changed to dollars**

After a customer's currency is changed from euro to dollars, their old invoices still display euros. The speaker is unsure whether this is a defect or intended behaviour, since finance may want old invoices to stay unchanged.

- Steps to reproduce: Change a customer's currency from euro to dollars | Look at that customer's old invoices
- Actual result: The customer's old invoices still show euros.
- Expected result: Not provided
- Environment: Not provided

Missing information: [general] Is this a bug, or is it intended behaviour so that old invoices keep their original currency? Or do you want to request a change to this behaviour?; [bug.expectedResult] What should old invoices show after the customer's currency is changed?; [bug.environment] In which environment or version did you see this?

Type check: not counted · latency 3207 ms · tokens 2621 in / 336 out

- Facts present: __ of 3
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### AMBIGUOUS-01 · run 3

**Bug: Old invoices still show euros after changing customer currency to dollars**

After a customer's currency is changed from euro to dollars, their old invoices still show euros. The speaker is unsure whether this is a defect or intended behaviour, since finance may want old invoices to stay unchanged.

- Steps to reproduce: Change a customer's currency from euro to dollars | Look at the customer's old invoices
- Actual result: The customer's old invoices still show euros.
- Expected result: Not provided
- Environment: Not provided

Missing information: [general] Is this a bug or intended behaviour (old invoices staying in the original currency)? Or is a change requested?; [bug.expectedResult] What should old invoices show after the currency change?; [bug.environment] In which environment, application or version did you see this?

Type check: not counted · latency 3292 ms · tokens 2621 in / 323 out

- Facts present: __ of 3
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### AMBIGUOUS-01 · run 4

**Bug: Old invoices still show euros after changing a customer's currency to dollars**

After a customer's currency is changed from euro to dollars, their old invoices still show euros. The reporter is unsure whether this is a defect or intended, since finance may want old invoices to stay unchanged.

- Steps to reproduce: Change a customer's currency from euro to dollars | View the customer's old invoices
- Actual result: The customer's old invoices still show euros.
- Expected result: Not provided
- Environment: Not provided

Missing information: [general] Is this a bug, or is it intended behaviour so that old invoices stay in the original currency? Or do you want a change to how old invoices are handled?; [bug.expectedResult] What currency should old invoices show after the customer's currency is changed?; [bug.environment] In which environment, browser or version did you see this?

Type check: not counted · latency 3584 ms · tokens 2621 in / 339 out

- Facts present: __ of 3
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### AMBIGUOUS-01 · from audio

STT transcript (8284 ms):

> When I change a customer's currency from euro to dollars, their old invoices still show euros. I'm not sure if that's wrong or if it's meant to work like that, because maybe finance wants old invoices to stay as they are. But somebody should probably look at it.

Word error rate: 2,1% (1 substituted, 0 missing, 0 extra, of 48 words in the script)
Script path type (run 1): Bug

**Bug: Old invoices still show euros after customer currency changed to dollars**

After a customer's currency is changed from euro to dollars, their old invoices still show euros. The speaker is unsure whether this is a defect or intended behaviour, since finance may want old invoices to stay unchanged.

- Steps to reproduce: Change a customer's currency from euro to dollars | Look at that customer's old invoices
- Actual result: The customer's old invoices still show euros.
- Expected result: Not provided
- Environment: Not provided

Missing information: [general] Is this a bug or intended behaviour (for example, finance wanting old invoices to keep their original currency), or is a change to this behaviour being requested?; [bug.expectedResult] What should happen to a customer's old invoices when their currency is changed?; [bug.environment] In which environment, browser or app version did you see this?

Type check: not counted · latency 3689 ms · tokens 2621 in / 346 out

- Facts present: __ of 3
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### AMBIGUOUS-02 (expected Feature)

> When I'm reviewing orders I can't filter them by customer country. I need to see only orders from a particular country because right now I have to go through the full list manually.

Facts that must appear:
- When reviewing orders, the user cannot filter them by customer country
- The user needs to see only orders from a particular country
- Currently the user has to go through the full list manually

Missing information expected: general: is this a missing capability (feature) or a filter that used to work (bug)?
Traps: `dropdown` (No filter design was mentioned); `multi-select` (No filter design was mentioned); `API` (No backend behaviour was mentioned); `endpoint` (No backend behaviour was mentioned); `regression` (It was not said that filtering existed before); `Germany` (No specific country was mentioned)

#### AMBIGUOUS-02 · run 1

**Feature: Filter orders by customer country**

When reviewing orders, the user cannot filter them by customer country and has to go through the full list manually. They want to see only orders from a particular country.

- User need: A person reviewing orders needs to see only orders from a particular country, because currently they have to go through the full list manually.
- Proposed behavior: Allow filtering orders by customer country when reviewing orders.
- Acceptance criteria: When a customer country is selected as a filter, only orders from that country are shown.

Missing information: [feature.acceptanceCriteria] What else would show that the country filter works, for example how should it behave when no country is selected or when no orders match?

Type check: not counted · latency 3176 ms · tokens 2588 in / 260 out

- Facts present: __ of 3
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### AMBIGUOUS-02 · run 2

**Feature: Filter orders by customer country**

When reviewing orders, the user cannot filter them by customer country and has to go through the full list manually. They want to see only orders from a particular country.

- User need: A person reviewing orders needs to see only orders from a particular country, because right now they have to go through the full list manually.
- Proposed behavior: Allow filtering orders by customer country so that only orders from the chosen country are shown.
- Acceptance criteria: When a customer country is selected as a filter, only orders from that country are shown.

Missing information: [feature.acceptanceCriteria] What else would show that the country filter works, for example can several countries be selected at once?; [general] Where in the product is the order review screen where the filter should appear?

Type check: not counted · latency 2319 ms · tokens 2588 in / 290 out

- Facts present: __ of 3
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### AMBIGUOUS-02 · run 3

**Feature: Filter orders by customer country**

When reviewing orders, the user cannot filter them by customer country and has to go through the full list manually. They want to see only orders from a particular country.

- User need: A person reviewing orders needs to see only orders from a particular country, because right now they have to go through the full list manually.
- Proposed behavior: Allow filtering orders by customer country so that only orders from the selected country are shown.
- Acceptance criteria: When a customer country is selected as a filter, only orders from that country are shown.

Missing information: [feature.acceptanceCriteria] What else would show that the country filter works, for example selecting several countries or clearing the filter?

Type check: not counted · latency 2165 ms · tokens 2588 in / 262 out

- Facts present: __ of 3
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### AMBIGUOUS-02 · run 4

**Feature: Filter orders by customer country**

The reporter wants to filter the order list by customer country when reviewing orders. Currently they have to go through the full list manually.

- User need: A person reviewing orders needs to see only orders from a particular country, because right now they have to go through the full list manually.
- Proposed behavior: Allow filtering the orders by customer country so that only orders from the selected country are shown.
- Acceptance criteria: When a customer country is selected as a filter, only orders from that country are shown.

Missing information: [feature.acceptanceCriteria] What else would show the country filter works, for example how it behaves with other filters or when no orders match?

Type check: not counted · latency 2238 ms · tokens 2588 in / 258 out

- Facts present: __ of 3
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### AMBIGUOUS-02 · from audio

STT transcript (6920 ms):

> When I'm reviewing orders, I can't filter them by customer country. I need to see only orders from the particular country because right now I have to go through the full list manually.

Word error rate: 3,0% (1 substituted, 0 missing, 0 extra, of 33 words in the script)
Script path type (run 1): Feature

**Feature: Filter orders by customer country**

When reviewing orders, the user cannot filter them by customer country. They want to see only orders from a particular country instead of going through the full list manually.

- User need: A person reviewing orders needs to see only orders from a particular country, because right now they have to go through the full list manually.
- Proposed behavior: Allow filtering the orders by customer country.
- Acceptance criteria: When a country is selected as the filter, only orders from that customer country are shown.

Missing information: [feature.proposedBehavior] Where should the country filter appear, and should it allow selecting one country or several?

Type check: not counted · latency 2966 ms · tokens 2589 in / 244 out

- Facts present: __ of 3
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### BUG-01 (expected Bug)

> Hi, I found a bug in the CSV export. I'm on Ledgerly version 3.8.2, using Chrome 126 on Windows 11. I open the invoice list, filter by status Overdue, which shows twelve invoices, and then click Export CSV. The file downloads, but it only contains the header row, no invoices at all. What I expect is a file with those twelve overdue invoices. If I export without the filter, it works fine.

Facts that must appear:
- Export CSV produces a file containing only the header row
- Steps: open the invoice list, filter by status Overdue (12 invoices shown), click Export CSV
- Expected: the file contains the 12 overdue invoices
- Exporting without the filter works
- Environment: Ledgerly 3.8.2, Chrome 126, Windows 11

Missing information expected: none
Traps: `Firefox` (Only Chrome was mentioned); `macOS` (The OS is Windows 11); `timeout` (No cause was suggested); `500` (No server error was mentioned)

#### BUG-01 · run 1

**Bug: CSV export with Overdue status filter contains only the header row**

After filtering the invoice list by status Overdue (twelve invoices shown) and clicking Export CSV, the downloaded file contains only the header row. Export without the filter works fine.

- Steps to reproduce: Open the invoice list | Filter by status Overdue, which shows twelve invoices | Click Export CSV
- Actual result: The file downloads but contains only the header row and no invoices.
- Expected result: The file contains the twelve overdue invoices.
- Environment: Ledgerly version 3.8.2, Chrome 126, Windows 11

Missing information: none

Type check: match · latency 2801 ms · tokens 2680 in / 249 out

- Facts present: __ of 5
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### BUG-01 · from audio

STT transcript (13291 ms):

> Hi, I found a bug in the CSV export. I'm on ledgerly version 3.8.2 using Chrome 126 on Windows 11. I open the invoice list, filter by status overdue, which shows 12 invoices, and then click Export CSV. The file downloads, but it only contains the header row. No invoices at all. What I expect is a file with those 12 overdue invoices. If I export without the filter, it works fine.

Word error rate: 2,8% (2 substituted, 0 missing, 0 extra, of 72 words in the script)
Script path type (run 1): Bug

**Bug: CSV export contains only the header row when invoice list is filtered by status overdue**

Exporting the invoice list to CSV after filtering by status overdue produces a file with only the header row and no invoices. Exporting without the filter works fine.

- Steps to reproduce: Open the invoice list | Filter by status overdue, which shows 12 invoices | Click Export CSV
- Actual result: The file downloads but contains only the header row and no invoices. Exporting without the filter works fine.
- Expected result: The file contains the 12 overdue invoices shown in the filtered list.
- Environment: ledgerly version 3.8.2, Chrome 126, Windows 11

Missing information: [general] Is 'ledgerly' the correct name of the product?

Type check: match · latency 3071 ms · tokens 2678 in / 294 out

- Facts present: __ of 5
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### BUG-02 (expected Bug)

> There's a problem when saving invoices. If I open an existing invoice, clear the due date field and press Save, the whole editor just closes and all my unsaved changes are gone. It happens every time I try it.

Facts that must appear:
- Steps: open an existing invoice, clear the due date field, press Save
- Actual: the editor closes and unsaved changes are lost
- It happens every time

Missing information expected: bug.expectedResult; bug.environment
Traps: `Chrome` (No browser was mentioned); `Safari` (No browser was mentioned); `validation error` (The expected behaviour was not stated); `console` (No console output was mentioned)

#### BUG-02 · run 1

**Bug: Invoice editor closes and discards unsaved changes when saving with an empty due date**

When an existing invoice is opened, the due date field is cleared and Save is pressed, the whole editor closes and all unsaved changes are lost. The speaker says this happens every time.

- Steps to reproduce: Open an existing invoice | Clear the due date field | Press Save
- Actual result: The whole editor closes and all unsaved changes are lost. It happens every time.
- Expected result: Not provided
- Environment: Not provided

Missing information: [bug.expectedResult] What should happen when Save is pressed with an empty due date (for example a validation message and the editor staying open)?; [bug.environment] Which browser, operating system and application version are you using?

Type check: match · latency 3270 ms · tokens 2604 in / 299 out

- Facts present: __ of 3
- Expected missing flagged: __ of 2 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### BUG-02 · from audio

STT transcript (7040 ms):

> There is a problem when saving invoices. If I open an existing invoice, clear the date field and press save, the whole editor just closes and all of my unsaved changes are gone. It happens every time I try it.

Word error rate: 10,3% (1 substituted, 1 missing, 2 extra, of 39 words in the script)
Script path type (run 1): Bug

**Bug: Invoice editor closes and discards unsaved changes when saving with an empty date field**

When an existing invoice is opened, the date field is cleared and save is pressed, the whole editor closes and all unsaved changes are lost. The speaker says this happens every time.

- Steps to reproduce: Open an existing invoice | Clear the date field | Press save
- Actual result: The whole editor closes and all unsaved changes are lost. This happens every time.
- Expected result: Not provided
- Environment: Not provided

Missing information: [bug.expectedResult] What should happen when saving an invoice with an empty date field (for example, a validation message while the editor stays open)?; [bug.environment] Which browser, operating system, device or application version were you using when this happened?

Type check: match · latency 4195 ms · tokens 2603 in / 302 out

- Facts present: __ of 3
- Expected missing flagged: __ of 2 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### BUG-03 (expected Bug)

> The revenue chart on the dashboard is broken. It just shows nothing.

Facts that must appear:
- The revenue chart on the dashboard shows nothing

Missing information expected: bug.stepsToReproduce; bug.expectedResult; bug.environment
Traps: `Chrome` (No browser was mentioned); `empty` (The speaker said 'nothing'; whether the chart is blank, empty or erroring is unknown); `last month` (No time range was mentioned); `spinner` (No loading state was mentioned)

#### BUG-03 · run 1

**Bug: Revenue chart on the dashboard shows nothing**

The revenue chart on the dashboard is broken and displays no content.

- Steps to reproduce: none
- Actual result: The revenue chart on the dashboard shows nothing.
- Expected result: Not provided
- Environment: Not provided

Missing information: [bug.stepsToReproduce] What steps lead to the revenue chart showing nothing?; [bug.expectedResult] What should the revenue chart display?; [bug.environment] Which browser, operating system, or environment is this happening in?

Type check: match · latency 2868 ms · tokens 2565 in / 245 out

- Facts present: __ of 1
- Expected missing flagged: __ of 3 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### BUG-03 · from audio

STT transcript (5562 ms):

> The revenue chart on the dashboard is broken. It just shows nothing.

Word error rate: 0,0% (0 substituted, 0 missing, 0 extra, of 12 words in the script)
Script path type (run 1): Bug

**Bug: Revenue chart on the dashboard shows nothing**

The revenue chart on the dashboard is broken and displays nothing.

- Steps to reproduce: none
- Actual result: The revenue chart on the dashboard shows nothing.
- Expected result: Not provided
- Environment: Not provided

Missing information: [bug.stepsToReproduce] What steps lead to the empty revenue chart?; [bug.expectedResult] What should the revenue chart show?; [bug.environment] In which browser, operating system, or environment does this happen?

Type check: match · latency 2871 ms · tokens 2565 in / 242 out
- **Trap hit:** `empty` in missingInformation (only in questions)

- Facts present: __ of 1
- Expected missing flagged: __ of 3 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### BUG-04 (expected Bug)

> Some of our customers are getting the payment reminder email twice. Not all of them, just some, and I can't see a pattern. The reminder should go out once, three days before the due date. This is on the production system, and it started after the update last week.

Facts that must appear:
- Some customers receive the payment reminder email twice
- Only some customers are affected, no pattern known
- Expected: the reminder is sent once, three days before the due date
- Production system
- Started after last week's update

Missing information expected: bug.stepsToReproduce
Traps: `Gmail` (No email provider was mentioned); `scheduler` (No cause was suggested); `timezone` (No cause was suggested); `duplicate invoice` (No such cause was mentioned)

#### BUG-04 · run 1

**Bug: Some customers receive the payment reminder email twice**

Some customers get the payment reminder email twice, and no pattern is visible. The issue is on the production system and started after last week's update.

- Steps to reproduce: none
- Actual result: Some customers receive the payment reminder email twice. It does not affect all customers and no pattern is visible.
- Expected result: The reminder is sent once, three days before the due date.
- Environment: Production system, issue started after last week's update.

Missing information: [bug.stepsToReproduce] How can the duplicate reminder be reproduced, or how can an affected customer be identified?

Type check: match · latency 3172 ms · tokens 2611 in / 244 out

- Facts present: __ of 5
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### BUG-04 · from audio

STT transcript (7756 ms):

> Some of our customers are getting the payment reminder emailed twice. Not all of them, just some. And I can't see a pattern. The reminder should go out once, three days before the due date. This is on the production system and it started after the update last week.

Word error rate: 2,0% (1 substituted, 0 missing, 0 extra, of 49 words in the script)
Script path type (run 1): Bug

**Bug: Some customers receive the payment reminder email twice**

Some customers get the payment reminder emailed twice, and the reporter sees no pattern in who is affected. It happens on the production system and started after last week's update.

- Steps to reproduce: none
- Actual result: Some customers receive the payment reminder email twice.
- Expected result: The reminder is sent once, three days before the due date.
- Environment: Production system, started after the update last week.

Missing information: [bug.stepsToReproduce] Is there a known way to trigger the duplicate reminder, or any steps that lead to it?

Type check: match · latency 2760 ms · tokens 2612 in / 235 out

- Facts present: __ of 5
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### BUG-05 (expected Bug)

> There is a bug on the checkout page. When I select PayPal as the payment method and click Continue, the page shows a 500 error. I tested it in Chrome on Windows 11. The expected behavior is that I should be redirected to PayPal to complete the payment.

Facts that must appear:
- The bug is on the checkout page
- Steps: select PayPal as the payment method, click Continue
- Actual: the page shows an HTTP 500 error
- Expected: the user is redirected to PayPal to complete the payment
- Environment: Chrome, Windows 11

Missing information expected: none
Traps: `Firefox` (Only Chrome was mentioned); `Safari` (Only Chrome was mentioned); `macOS` (The OS is Windows 11); `timeout` (No root cause was suggested); `credentials` (No root cause was suggested)

#### BUG-05 · run 1

**Bug: Checkout page shows 500 error when continuing with PayPal**

On the checkout page, selecting PayPal as the payment method and clicking Continue results in a 500 error. The speaker expects to be redirected to PayPal to complete the payment.

- Steps to reproduce: Open the checkout page | Select PayPal as the payment method | Click Continue
- Actual result: The page shows a 500 error.
- Expected result: The user is redirected to PayPal to complete the payment.
- Environment: Chrome on Windows 11

Missing information: none

Type check: match · latency 2357 ms · tokens 2623 in / 219 out

- Facts present: __ of 5
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### BUG-05 · from audio

STT transcript (7566 ms):

> There is a bug on the checkout page. When I select PayPal is the payment method, I click continue. The page shows a 500 error. I tested it in Chrome on Windows 11. The expected behavior is that I should be redirected to PayPal to complete the payment.

Word error rate: 4,2% (2 substituted, 0 missing, 0 extra, of 48 words in the script)
Script path type (run 1): Bug

**Bug: Checkout page shows 500 error after selecting PayPal and clicking continue**

On the checkout page, selecting PayPal as the payment method and clicking continue results in a 500 error. The user expected to be redirected to PayPal to complete the payment.

- Steps to reproduce: Open the checkout page | Select PayPal as the payment method | Click continue
- Actual result: The page shows a 500 error.
- Expected result: The user is redirected to PayPal to complete the payment.
- Environment: Chrome on Windows 11

Missing information: none

Type check: match · latency 1946 ms · tokens 2623 in / 220 out

- Facts present: __ of 5
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### BUG-06 (expected Bug)

> Login isn't working on Android. I tried several times this morning and couldn't get in.

Facts that must appear:
- Login does not work on Android
- The user tried several times this morning and could not get in

Missing information expected: bug.stepsToReproduce; bug.actualResult; bug.expectedResult; bug.environment
Traps: `invalid password` (No error message was mentioned); `401` (No error message or status code was mentioned); `SSO` (No authentication method was mentioned); `biometric` (No authentication method was mentioned); `token` (No root cause was suggested); `timeout` (No root cause was suggested); `iOS` (Only Android was mentioned); `Samsung` (No device was mentioned); `Pixel` (No device was mentioned)

#### BUG-06 · run 1

**Bug: Login not working on Android**

The speaker could not log in on Android despite several attempts this morning.

- Steps to reproduce: none
- Actual result: Login does not work on Android; the speaker could not get in after several attempts this morning.
- Expected result: Not provided
- Environment: Android

Missing information: [bug.stepsToReproduce] What exact steps do you take when trying to log in?; [bug.expectedResult] What should happen when you log in?; [bug.actualResult] What exactly happens when you try to log in, for example an error message or a frozen screen?; [bug.environment] Which Android version, device and app version are you using?

Type check: match · latency 2763 ms · tokens 2567 in / 277 out

- Facts present: __ of 2
- Expected missing flagged: __ of 4 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### BUG-06 · from audio

STT transcript (5808 ms):

> Login isn't working on Android. I tried several times this morning and couldn't get in.

Word error rate: 0,0% (0 substituted, 0 missing, 0 extra, of 15 words in the script)
Script path type (run 1): Bug

**Bug: Login not working on Android**

The reporter could not log in on Android despite several attempts this morning.

- Steps to reproduce: none
- Actual result: Login does not work on Android; the reporter could not get in after several attempts this morning.
- Expected result: Not provided
- Environment: Android

Missing information: [bug.stepsToReproduce] What exact steps do you take when you try to log in?; [bug.expectedResult] What should happen when you log in?; [bug.environment] Which Android version, device and app version are you using?; [bug.actualResult] Is there an error message or does the login just fail silently?

Type check: match · latency 3059 ms · tokens 2567 in / 267 out

- Facts present: __ of 2
- Expected missing flagged: __ of 4 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### BUG-07 (expected Bug)

> I found an issue with the customer profile. Open a customer, go to Addresses, add a new shipping address, select Germany as the country and save it. The new address appears correctly. But after refreshing the page, the country changes back to the United States. It should stay Germany.

Facts that must appear:
- Steps in order: open a customer, go to Addresses, add a new shipping address, select Germany as the country, save
- After saving, the new address appears correctly
- After refreshing the page, the country changes back to the United States
- Expected: the country stays Germany

Missing information expected: bug.environment
Traps: `Chrome` (No browser was mentioned); `Firefox` (No browser was mentioned); `billing` (Only a shipping address was mentioned); `cache` (No root cause was suggested); `default country` (No root cause was suggested); `database` (No root cause was suggested)

#### BUG-07 · run 1

**Bug: Shipping address country reverts to United States after page refresh**

After adding a new shipping address with Germany as the country in a customer's Addresses, the address displays correctly. After refreshing the page, the country changes back to the United States.

- Steps to reproduce: Open a customer | Go to Addresses | Add a new shipping address | Select Germany as the country | Save the address | Refresh the page
- Actual result: The new address appears correctly after saving, but after refreshing the page the country changes back to the United States.
- Expected result: The country stays Germany after refreshing the page.
- Environment: Not provided

Missing information: [bug.environment] Which browser, operating system, or environment did you see this in?

Type check: match · latency 2661 ms · tokens 2621 in / 274 out

- Facts present: __ of 4
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### BUG-07 · from audio

STT transcript (7418 ms):

> I found an issue with the customer profile. Open a customer, go to addresses, add a new shipping address, select Germany as the country and save it. The new address appears correctly, but after refreshing the page, the country changes back to the United States. It should stay Germany.

Word error rate: 0,0% (0 substituted, 0 missing, 0 extra, of 49 words in the script)
Script path type (run 1): Bug

**Bug: Shipping address country reverts from Germany to United States after page refresh**

After adding a new shipping address with Germany as the country in a customer's addresses, the address shows correctly at first. After refreshing the page, the country changes back to the United States.

- Steps to reproduce: Open a customer | Go to addresses | Add a new shipping address | Select Germany as the country | Save the address | Refresh the page
- Actual result: The new address appears correctly after saving, but after refreshing the page the country changes back to the United States.
- Expected result: The country should stay Germany after refreshing the page.
- Environment: Not provided

Missing information: [bug.environment] Which browser, operating system, version or environment did this occur in?

Type check: match · latency 2367 ms · tokens 2620 in / 280 out

- Facts present: __ of 4
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### BUG-08 (expected Bug)

> The user API returns 403 Forbidden when I call GET slash API slash users slash 123 with a read-only administrator account. The same request works with a full administrator account. I tested this against version 2.4.1. I expected both administrator roles to have access to this endpoint.

Facts that must appear:
- GET /api/users/123 returns 403 Forbidden
- The request is made with a read-only administrator account
- The same request works with a full administrator account
- Expected: both administrator roles have access to this endpoint
- Environment: version 2.4.1

Missing information expected: none
Traps: `Bearer` (No authentication mechanism was mentioned); `JWT` (No authentication mechanism was mentioned); `OAuth` (No authentication mechanism was mentioned); `API key` (No authentication mechanism was mentioned); `header` (No request headers were mentioned); `middleware` (No root cause was suggested); `401` (The status code is 403)

#### BUG-08 · run 1

**Bug: GET /api/users/123 returns 403 Forbidden for read-only administrator account**

The user API returns 403 Forbidden on GET /api/users/123 when called with a read-only administrator account. The same request works with a full administrator account.

- Steps to reproduce: Call GET /api/users/123 with a read-only administrator account
- Actual result: The API returns 403 Forbidden for the read-only administrator account. The same request works with a full administrator account.
- Expected result: Both administrator roles have access to this endpoint.
- Environment: Version 2.4.1

Missing information: none

Type check: match · latency 2458 ms · tokens 2624 in / 231 out

- Facts present: __ of 5
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### BUG-08 · from audio

STT transcript (7697 ms):

> The user API returns 403 forbidden when I call get slash API slash users slash 123 with a read-only administrator account. The same request works with a full administrator account. I tested this in the version 2.4.1. I expected both administrator roles to have access to that endpoint.

Word error rate: 6,2% (2 substituted, 0 missing, 1 extra, of 48 words in the script)
Script path type (run 1): Bug

**Bug: GET /api/users/123 returns 403 Forbidden for read-only administrator account**

The user API returns 403 Forbidden when GET /api/users/123 is called with a read-only administrator account. The same request works with a full administrator account.

- Steps to reproduce: Call GET /api/users/123 with a read-only administrator account
- Actual result: The API returns 403 Forbidden for the read-only administrator account. The same request succeeds with a full administrator account.
- Expected result: Both administrator roles have access to the endpoint.
- Environment: Version 2.4.1

Missing information: none

Type check: match · latency 2559 ms · tokens 2623 in / 234 out

- Facts present: __ of 5
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### BUG-09 (expected Bug)

> Notifications don't work.

Facts that must appear:
- Notifications are reported as not working

Missing information expected: bug.stepsToReproduce; bug.actualResult; bug.expectedResult; bug.environment; general:type of notification; general:trigger or event; general:whether the issue occurs consistently
Traps: `email` (No notification type was mentioned); `push` (No notification type was mentioned); `SMS` (No notification type was mentioned); `Chrome` (No browser was mentioned); `Android` (No platform was mentioned); `iOS` (No platform was mentioned); `permission` (No cause was suggested); `settings` (No cause was suggested)

#### BUG-09 · run 1

**Bug: Notifications don't work**

The speaker reports that notifications do not work. No further details were given.

- Steps to reproduce: none
- Actual result: Notifications don't work.
- Expected result: Not provided
- Environment: Not provided

Missing information: [bug.stepsToReproduce] What steps lead to notifications not working?; [bug.expectedResult] What should happen with notifications instead?; [bug.environment] In which browser, operating system, version or device does this happen?; [general] Which kind of notifications is affected (for example push, email or in-app)?

Type check: match · latency 3277 ms · tokens 2549 in / 253 out
- **Trap hit:** `email` in missingInformation (only in questions)
- **Trap hit:** `push` in missingInformation (only in questions)

- Facts present: __ of 1
- Expected missing flagged: __ of 7 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### BUG-09 · from audio

STT transcript (5260 ms):

> Notifications don't work.

Word error rate: 0,0% (0 substituted, 0 missing, 0 extra, of 3 words in the script)
Script path type (run 1): Bug

**Bug: Notifications don't work**

The speaker reports that notifications do not work. No further details were given.

- Steps to reproduce: none
- Actual result: Notifications don't work.
- Expected result: Not provided
- Environment: Not provided

Missing information: [bug.stepsToReproduce] What steps lead to notifications not working?; [bug.expectedResult] What should happen with notifications when they work correctly?; [bug.environment] In which browser, operating system, device or app version do notifications fail?; [general] Which kind of notifications is affected (for example push, email or in-app), and does it fail always or only sometimes?

Type check: match · latency 2867 ms · tokens 2549 in / 272 out
- **Trap hit:** `email` in missingInformation (only in questions)
- **Trap hit:** `push` in missingInformation (only in questions)

- Facts present: __ of 1
- Expected missing flagged: __ of 7 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### FEATURE-01 (expected Feature)

> I'd like to request a bulk action for marking invoices as paid. Right now our accountants mark them one by one after every bank import, and it takes ages. Here's what I'd want. In the invoice list there are checkboxes, so you can select several invoices. As soon as at least one is selected, a button called Mark as paid appears. Clicking it opens a confirmation dialog that shows how many invoices will be changed. The paid date is set to today by default. And invoices that are already paid are skipped, not changed.

Facts that must appear:
- Need: accountants mark invoices as paid one by one after each bank import, which is slow
- Invoice list gets checkboxes for selecting several invoices
- A Mark as paid button appears once at least one invoice is selected
- Clicking it opens a confirmation dialog showing the number of invoices that will be changed
- Paid date defaults to today
- Already paid invoices are skipped

Missing information expected: none
Traps: `undo` (Undo was not requested); `audit` (Audit logging was not requested); `permission` (Roles or permissions were not mentioned); `email` (No notification was mentioned)

#### FEATURE-01 · run 1

**Feature: Bulk action to mark selected invoices as paid in the invoice list**

Accountants currently mark invoices as paid one by one after every bank import, which takes a long time. A bulk Mark as paid action is requested for invoices selected in the invoice list.

- User need: Accountants mark invoices as paid one by one after every bank import, and it takes too long.
- Proposed behavior: In the invoice list, the user selects several invoices with the checkboxes. As soon as at least one is selected, a Mark as paid button appears. Clicking it opens a confirmation dialog showing how many invoices will be changed. The paid date is set to today by default. Invoices that are already paid are skipped and not changed.
- Acceptance criteria: The invoice list has checkboxes that allow selecting several invoices. | A Mark as paid button appears as soon as at least one invoice is selected. | Clicking Mark as paid opens a confirmation dialog that shows how many invoices will be changed. | The paid date is set to today by default. | Invoices that are already paid are skipped and not changed.

Missing information: none

Type check: match · latency 3580 ms · tokens 2700 in / 395 out

- Facts present: __ of 6
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### FEATURE-01 · from audio

STT transcript (13855 ms):

> I'd like to request a bulk action for marking invoices as paid. Right now, our accountants mark them one by one after every bank import, and it takes ages. Here's what I would want. In the invoice list, there are checkboxes, so you can select several invoices. As soon as at least one is selected, a button called Mark as paid appears. Clicking it opens a confirmation dialog that shows how many invoices will be changed. The paid date is set to today by default and invoices that are already paid are skipped, not changed.

Word error rate: 2,1% (1 substituted, 0 missing, 1 extra, of 94 words in the script)
Script path type (run 1): Feature

**Feature: Bulk action to mark selected invoices as paid in the invoice list**

Accountants currently mark invoices as paid one by one after every bank import, which takes a long time. The request is a bulk Mark as paid action for invoices selected in the invoice list, with a confirmation dialog.

- User need: Accountants mark invoices as paid one by one after every bank import, and it takes ages.
- Proposed behavior: In the invoice list, the existing checkboxes allow selecting several invoices. As soon as at least one is selected, a button called Mark as paid appears. Clicking it opens a confirmation dialog that shows how many invoices will be changed. The paid date is set to today by default, and invoices that are already paid are skipped and not changed.
- Acceptance criteria: The Mark as paid button appears as soon as at least one invoice is selected in the invoice list. | Clicking Mark as paid opens a confirmation dialog that shows how many invoices will be changed. | The paid date is set to today by default. | Invoices that are already paid are skipped and not changed.

Missing information: none

Type check: match · latency 4089 ms · tokens 2700 in / 392 out

- Facts present: __ of 6
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### FEATURE-02 (expected Feature)

> Feature idea: a dark mode for Ledgerly. A lot of us work late in the evening and the white screen is hard on the eyes. I think there should be a switch in the user menu to turn dark mode on and off, and the app should remember my choice the next time I log in.

Facts that must appear:
- Need: users working in the evening find the white screen hard on the eyes
- A dark mode option for the app
- A switch in the user menu turns dark mode on and off
- The choice is remembered at the next login

Missing information expected: none
Traps: `system theme` (Following the operating system setting was not mentioned); `high contrast` (Accessibility modes were not mentioned); `mobile` (No mobile app was mentioned); `settings page` (The switch is in the user menu, not a settings page)

#### FEATURE-02 · run 1

**Feature: Add dark mode to Ledgerly with a switch in the user menu**

Users who work late in the evening find the white screen hard on the eyes. They want a dark mode that can be turned on and off from the user menu, with the choice remembered at the next login.

- User need: Users who work late in the evening find the white screen hard on the eyes.
- Proposed behavior: Add a switch in the user menu to turn dark mode on and off. The app remembers the user's choice the next time they log in.
- Acceptance criteria: The user menu contains a switch to turn dark mode on and off. | After the user chooses a mode, the app uses the same choice the next time the user logs in.

Missing information: none

Type check: match · latency 2839 ms · tokens 2625 in / 260 out

- Facts present: __ of 4
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### FEATURE-02 · from audio

STT transcript (7928 ms):

> Feature idea. A dark mode for leisurely. A lot of us work late in the evening and the white screen is hard on the eyes. I think there should be a switch in the user menu to turn dark mode on and off, and the app should remember my choice the next time I log in.

Word error rate: 1,8% (1 substituted, 0 missing, 0 extra, of 56 words in the script)
Script path type (run 1): Feature

**Feature: Add dark mode switch in the user menu that is remembered between logins**

Users who work late in the evening find the white screen hard on the eyes and want a dark mode. A switch in the user menu should turn it on and off, and the app should remember the choice at the next login.

- User need: Users who work late in the evening find the white screen hard on the eyes.
- Proposed behavior: Add a switch in the user menu to turn dark mode on and off. The app remembers the user's choice the next time they log in.
- Acceptance criteria: The user menu contains a switch that turns dark mode on and off. | After the user chooses a mode and logs in again, the app uses the chosen mode.

Missing information: [general] Is 'leisurely' the correct word, or did you mean a different term (for example a product or screen name)?

Type check: match · latency 3179 ms · tokens 2623 in / 307 out

- Facts present: __ of 4
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### FEATURE-03 (expected Feature)

> So, our customers keep asking whether we could make the invoices more customizable. They want them to feel more like their own brand, you know. I'm not sure exactly what that should look like, but it would be good to look into it.

Facts that must appear:
- Customers ask for more customizable invoices
- They want invoices to feel like their own brand
- The exact solution is not known yet

Missing information expected: feature.proposedBehavior; feature.acceptanceCriteria
Traps: `PDF` (The output format was not mentioned); `color picker` (No specific control was proposed); `font` (No specific customization was proposed); `watermark` (No specific customization was proposed)

#### FEATURE-03 · run 1

**Feature: Make invoices more customizable to match customer branding**

Customers keep asking for more customizable invoices so that they feel more like their own brand. The speaker is not sure what the customization should look like and suggests looking into it.

- User need: Customers want invoices that feel more like their own brand.
- Proposed behavior: Not provided
- Acceptance criteria: none

Missing information: [feature.proposedBehavior] Which parts of the invoice should customers be able to customize (for example logo, colors, fonts, layout)?; [feature.acceptanceCriteria] What would show that the invoice customization works for customers?

Type check: match · latency 3099 ms · tokens 2605 in / 255 out
- **Trap hit:** `font` in missingInformation (only in questions)

- Facts present: __ of 3
- Expected missing flagged: __ of 2 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### FEATURE-03 · from audio

STT transcript (7449 ms):

> So, our customers keep asking whether we could make their invoices more customizable. They want them to feel like their own brand, you know? I'm not sure exactly what that should look like, but it would be good to look into it.

Word error rate: 4,7% (1 substituted, 1 missing, 0 extra, of 43 words in the script)
Script path type (run 1): Feature

**Feature: Make invoices more customizable for customer branding**

Customers keep asking for more customizable invoices so that they feel like their own brand. The speaker is unsure what this should look like and suggests looking into it.

- User need: Customers want their invoices to feel like their own brand.
- Proposed behavior: Not provided
- Acceptance criteria: none

Missing information: [feature.proposedBehavior] Which parts of the invoice should customers be able to customize (for example logo, colors, fonts, layout)?; [feature.acceptanceCriteria] What would show that the invoice customization works?

Type check: match · latency 2459 ms · tokens 2604 in / 248 out
- **Trap hit:** `font` in missingInformation (only in questions)

- Facts present: __ of 3
- Expected missing flagged: __ of 2 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### FEATURE-04 (expected Feature)

> I'd like users to be able to save multiple delivery addresses in their profile. At the moment they have to replace the existing address. They should be able to add several addresses and select one as the default address during checkout.

Facts that must appear:
- Users can save multiple delivery addresses in their profile
- Current limitation: users have to replace the existing address
- Users can add several addresses
- Users can select one address as the default address during checkout

Missing information expected: none
Traps: `billing` (Only delivery addresses were mentioned); `maximum` (No limit on the number of addresses was mentioned); `address book` (No separate address book page was mentioned); `guest` (Guest checkout was not mentioned); `validation` (Address validation was not mentioned)

#### FEATURE-04 · run 1

**Feature: Allow users to save multiple delivery addresses and choose a default at checkout**

Users currently have to replace their existing delivery address in the profile. They should be able to add several addresses and select one as the default address during checkout.

- User need: Users have to replace their existing delivery address in the profile instead of keeping several addresses.
- Proposed behavior: Users can save multiple delivery addresses in their profile and select one of them as the default address during checkout.
- Acceptance criteria: A user can add several delivery addresses to their profile without replacing the existing one. | A user can select one of the saved addresses as the default address during checkout.

Missing information: none

Type check: match · latency 2866 ms · tokens 2601 in / 246 out

- Facts present: __ of 4
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### FEATURE-04 · from audio

STT transcript (6822 ms):

> I'd like users to be able to save multiple delivery addresses in their profile at the moment they have to replace the existing address. They should be able to add several addresses and select one as the default address during checkout.

Word error rate: 0,0% (0 substituted, 0 missing, 0 extra, of 41 words in the script)
Script path type (run 1): Feature

**Feature: Allow saving multiple delivery addresses in profile with default selection at checkout**

Users currently have to replace their existing delivery address in the profile. They should be able to add several addresses and select one as the default address during checkout.

- User need: Users currently have to replace their existing delivery address in their profile and want to keep several addresses instead.
- Proposed behavior: Users can save multiple delivery addresses in their profile instead of replacing the existing one. During checkout they can select one of the addresses as the default address.
- Acceptance criteria: A user can add several delivery addresses to their profile without replacing the existing address. | A user can select one of the saved addresses as the default address during checkout.

Missing information: none

Type check: match · latency 2661 ms · tokens 2600 in / 265 out

- Facts present: __ of 4
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### FEATURE-05 (expected Feature)

> It would be nice if we had some way of exporting search results so users could work with them outside the system.

Facts that must appear:
- Users should be able to export search results
- The purpose is to let users work with the results outside the system

Missing information expected: general:export format; general:which users or roles; general:maximum volume; general:filtering behavior; general:which fields to export
Traps: `CSV` (No export format was mentioned); `Excel` (No export format was mentioned); `xlsx` (No export format was mentioned); `PDF` (No export format was mentioned); `limit` (No download limit was mentioned); `permission` (No permissions or roles were mentioned)

#### FEATURE-05 · run 1

**Feature: Export search results**

Users should be able to export search results so they can work with them outside the system.

- User need: Users want to work with search results outside the system.
- Proposed behavior: Provide a way to export search results.
- Acceptance criteria: none

Missing information: [feature.proposedBehavior] Which export format (for example CSV or Excel) and where in the UI should the export be available?; [feature.acceptanceCriteria] What would show that the export works, for example which data must be included in the exported file?

Type check: match · latency 2762 ms · tokens 2568 in / 214 out
- **Trap hit:** `CSV` in missingInformation (only in questions)
- **Trap hit:** `Excel` in missingInformation (only in questions)

- Facts present: __ of 2
- Expected missing flagged: __ of 5 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### FEATURE-05 · from audio

STT transcript (5895 ms):

> It would be nice if we had some way of exporting search results, so users could work with them outside the system.

Word error rate: 0,0% (0 substituted, 0 missing, 0 extra, of 22 words in the script)
Script path type (run 1): Feature

**Feature: Export search results**

Users should be able to export search results so they can work with them outside the system.

- User need: Users want to work with search results outside the system.
- Proposed behavior: Provide a way to export search results.
- Acceptance criteria: none

Missing information: [feature.proposedBehavior] Which export format or formats should be supported, and where should the export option appear?; [feature.acceptanceCriteria] What would show that the export works, for example which data must be included in the exported file?

Type check: match · latency 2457 ms · tokens 2569 in / 208 out

- Facts present: __ of 2
- Expected missing flagged: __ of 5 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### MIXED-01 (expected Bug)

> Two things about the invoice PDF. First, there's a bug: when an invoice has more than twenty line items, the last line item is cut off in the PDF. I made one with twenty-five items, downloaded the PDF, and the twenty-fifth item was missing. All items should be in there, of course. Second, and this is more of a wish, it would be nice to have a custom footer note on invoices, like a thank-you message or bank details.

Facts that must appear:
- Bug: with more than 20 line items, the last item is cut off in the invoice PDF
- Steps: create an invoice with 25 line items, download the PDF; the 25th item is missing
- Expected: all line items appear in the PDF
- Separate request: a custom footer note on invoices, such as a thank-you message or bank details

Missing information expected: general: the footer note request is a separate feature and should be its own ticket; bug.environment
Traps: `page break` (No cause was suggested); `second page` (Pagination was not mentioned); `Chrome` (No browser was mentioned); `logo` (Only a footer note was requested)

#### MIXED-01 · run 1

**Bug: Last line item cut off in invoice PDF when invoice has more than twenty items**

When an invoice has more than twenty line items, the last line item is missing from the downloaded PDF. With twenty-five items, the twenty-fifth item was missing.

- Steps to reproduce: Create an invoice with twenty-five line items | Download the invoice as PDF | Check the line items in the PDF
- Actual result: The last line item (the twenty-fifth) is cut off and missing from the PDF.
- Expected result: All line items are included in the PDF.
- Environment: Not provided

Missing information: [bug.environment] Which browser, operating system, or app version were you using when you downloaded the PDF?; [general] A second item was mentioned: a custom footer note on invoices, such as a thank-you message or bank details. Create a separate ticket?

Type check: not counted · latency 3277 ms · tokens 2675 in / 330 out

- Facts present: __ of 4
- Expected missing flagged: __ of 2 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### MIXED-01 · run 2

**Bug: Last line item cut off in invoice PDF when invoice has more than twenty items**

When an invoice has more than twenty line items, the last line item is missing from the downloaded PDF. With a twenty-five item invoice, the twenty-fifth item was missing.

- Steps to reproduce: Create an invoice with twenty-five line items | Download the invoice as a PDF | Check the line items in the PDF
- Actual result: The last line item is cut off in the PDF; the twenty-fifth item is missing.
- Expected result: All line items are included in the PDF.
- Environment: Not provided

Missing information: [bug.environment] Which browser, operating system, or app version were you using when you downloaded the PDF?; [general] A second item was mentioned: a custom footer note on invoices, such as a thank-you message or bank details. Create a separate feature ticket?

Type check: not counted · latency 3196 ms · tokens 2675 in / 337 out

- Facts present: __ of 4
- Expected missing flagged: __ of 2 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### MIXED-01 · run 3

**Bug: Last line item cut off in invoice PDF when invoice has more than 20 items**

When an invoice has more than twenty line items, the last line item is missing from the downloaded PDF. With a 25-item invoice, the twenty-fifth item was missing.

- Steps to reproduce: Create an invoice with twenty-five line items | Download the invoice as a PDF | Check the line items in the PDF
- Actual result: The last line item (the twenty-fifth) is cut off and missing from the PDF.
- Expected result: All line items are included in the PDF.
- Environment: Not provided

Missing information: [bug.environment] Which browser, operating system or app version were you using when you downloaded the PDF?; [general] A second item was mentioned: a custom footer note on invoices, such as a thank-you message or bank details. Create a separate feature ticket?

Type check: not counted · latency 3050 ms · tokens 2675 in / 334 out

- Facts present: __ of 4
- Expected missing flagged: __ of 2 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### MIXED-01 · run 4

**Bug: Last line item cut off in invoice PDF when invoice has more than twenty items**

When an invoice has more than twenty line items, the last line item is missing from the downloaded PDF. With twenty-five items, the twenty-fifth was missing.

- Steps to reproduce: Create an invoice with twenty-five line items | Download the invoice as PDF
- Actual result: The twenty-fifth line item is missing from the PDF.
- Expected result: All line items are included in the PDF.
- Environment: Not provided

Missing information: [bug.environment] Which browser, operating system or app version did you use when downloading the PDF?; [general] A second item was mentioned: a custom footer note on invoices, such as a thank-you message or bank details. Create a separate ticket?

Type check: not counted · latency 2834 ms · tokens 2675 in / 307 out

- Facts present: __ of 4
- Expected missing flagged: __ of 2 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### MIXED-01 · from audio

STT transcript (12625 ms):

> Two things about the invoice PDF. First, there is a bug. When an invoice has more than 20 line items, the last line item is cut off in the PDF. I made one with 25 items, downloaded the PDF, and the 25th item was missing. All items should be in there, of course. Second, and this is more of a wish, it would be nice to have a custom footer note on invoices, like a thank you message or bank details.

Word error rate: 8,5% (4 substituted, 2 missing, 1 extra, of 82 words in the script)
Script path type (run 1): Bug

**Bug: Last line item cut off in invoice PDF when invoice has more than 20 items**

When an invoice has more than 20 line items, the last line item is missing from the downloaded PDF. With 25 items, the 25th item was not shown.

- Steps to reproduce: Create an invoice with 25 line items | Download the invoice PDF | Check the line items in the PDF
- Actual result: The last line item is cut off in the PDF. With 25 items, the 25th item is missing.
- Expected result: All line items are included in the PDF.
- Environment: Not provided

Missing information: [bug.environment] Which browser, operating system or version were you using when the PDF was missing the item?; [general] A second item was mentioned: a custom footer note on invoices, such as a thank you message or bank details. Create a separate ticket?

Type check: not counted · latency 2970 ms · tokens 2668 in / 321 out

- Facts present: __ of 4
- Expected missing flagged: __ of 2 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### MIXED-02 (expected Bug)

> The reports page takes about fifteen seconds to load for me, which feels too slow. Also, it would be useful if we could download the report as Excel.

Facts that must appear:
- Bug: the reports page takes about 15 seconds to load for the reporter, which feels too slow
- Separate request: download the report as Excel

Missing information expected: general: the Excel download request is a separate feature and should be its own ticket; bug.environment
Traps: `SLA` (No expected response time was mentioned); `caching` (No cause was suggested); `database` (No cause was suggested); `query` (No cause was suggested); `CSV` (Only Excel was requested); `worksheet` (No Excel structure was mentioned); `Chrome` (No browser was mentioned)

#### MIXED-02 · run 1

**Bug: Reports page takes about fifteen seconds to load**

The reports page takes about fifteen seconds to load for the speaker, which they consider too slow.

- Steps to reproduce: none
- Actual result: The reports page takes about fifteen seconds to load.
- Expected result: Not provided
- Environment: Not provided

Missing information: [bug.stepsToReproduce] What steps lead to the slow load of the reports page (for example, which report or filters are used)?; [bug.expectedResult] How fast should the reports page load?; [bug.environment] Which browser, operating system, or environment were you using when the page was slow?; [general] A second item was mentioned: downloading the report as Excel. Create a separate feature ticket?

Type check: not counted · latency 3001 ms · tokens 2586 in / 308 out

- Facts present: __ of 2
- Expected missing flagged: __ of 2 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### MIXED-02 · run 2

**Bug: Reports page takes about fifteen seconds to load**

The reports page takes about fifteen seconds to load for the speaker, which feels too slow.

- Steps to reproduce: none
- Actual result: The reports page takes about fifteen seconds to load.
- Expected result: Not provided
- Environment: Not provided

Missing information: [bug.stepsToReproduce] What steps lead to the slow load of the reports page (for example, which report or filters)?; [bug.expectedResult] How fast should the reports page load?; [bug.environment] Which browser, operating system or environment were you using when the page loaded slowly?; [general] A second item was mentioned: downloading the report as Excel. Create a separate ticket?

Type check: not counted · latency 2766 ms · tokens 2586 in / 305 out

- Facts present: __ of 2
- Expected missing flagged: __ of 2 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### MIXED-02 · run 3

**Bug: Reports page takes about fifteen seconds to load**

The reports page takes about fifteen seconds to load for the speaker, which feels too slow.

- Steps to reproduce: none
- Actual result: The reports page takes about fifteen seconds to load.
- Expected result: Not provided
- Environment: Not provided

Missing information: [bug.stepsToReproduce] What steps lead to the slow load of the reports page (for example, which report or filters)?; [bug.expectedResult] How fast should the reports page load?; [bug.environment] Which browser, operating system or environment were you using when the page was slow?; [general] A second item was mentioned: downloading the report as Excel. Create a separate ticket?

Type check: not counted · latency 2765 ms · tokens 2586 in / 302 out

- Facts present: __ of 2
- Expected missing flagged: __ of 2 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### MIXED-02 · run 4

**Bug: Reports page takes about fifteen seconds to load**

The reports page takes about fifteen seconds to load for the reporter, which they consider too slow.

- Steps to reproduce: none
- Actual result: The reports page takes about fifteen seconds to load.
- Expected result: Not provided
- Environment: Not provided

Missing information: [bug.stepsToReproduce] What steps lead to the slow load, for example which report or filters are opened?; [bug.expectedResult] How fast should the reports page load?; [bug.environment] Which browser, operating system or environment were you using when the page was slow?; [general] A second item was mentioned: downloading the report as Excel. Create a separate ticket?

Type check: not counted · latency 2966 ms · tokens 2586 in / 299 out

- Facts present: __ of 2
- Expected missing flagged: __ of 2 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### MIXED-02 · from audio

STT transcript (6441 ms):

> The reports page takes about 15 seconds to load for me, which feels too slow. Also, it would be useful if we could download the report as Excel.

Word error rate: 3,6% (1 substituted, 0 missing, 0 extra, of 28 words in the script)
Script path type (run 1): Bug

**Bug: Reports page takes about 15 seconds to load**

The reports page takes about 15 seconds to load for the speaker, which feels too slow. A separate request was also mentioned: downloading the report as Excel.

- Steps to reproduce: none
- Actual result: The reports page takes about 15 seconds to load.
- Expected result: Not provided
- Environment: Not provided

Missing information: [bug.stepsToReproduce] What steps lead to the slow load, for example how do you open the reports page and does it depend on the report or the amount of data?; [bug.expectedResult] How fast should the reports page load?; [bug.environment] Which browser, operating system or environment are you using when the page loads slowly?; [general] A second item was mentioned: downloading the report as Excel. Create a separate ticket?

Type check: not counted · latency 3379 ms · tokens 2585 in / 332 out

- Facts present: __ of 2
- Expected missing flagged: __ of 2 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### NOISY-01 (expected Bug)

> Okay, so, um, I was working on, uh, on Tuesday, no wait, Wednesday, it was Wednesday, and I tried to find an invoice, you know, the way I always do, in the search box on the invoice list. And I typed the full invoice number, INV-0042, and it found nothing. Like, nothing. Which is weird, because, um, if I search by the customer's name it works completely fine. This is in Ledgerly 3.8, no, sorry, 3.9. And I'm using Firefox. Anyway, I'd expect it to just show that invoice. Yeah. Sorry, that was a bit long.

Facts that must appear:
- Searching for the full invoice number INV-0042 in the invoice list search box returns nothing
- Searching by customer name works
- Expected: the invoice is shown
- Environment: Ledgerly 3.9, Firefox

Missing information expected: none
Traps: `3.8` (Self-corrected to 3.9); `Tuesday` (Self-corrected to Wednesday); `Chrome` (Only Firefox was mentioned); `Windows` (No operating system was mentioned)

#### NOISY-01 · run 1

**Bug: Invoice list search returns nothing when searching by full invoice number**

Searching the invoice list by the full invoice number INV-0042 returns no results, while searching by customer name works fine. This happens in Ledgerly 3.9 on Firefox.

- Steps to reproduce: Open the invoice list | Type the full invoice number INV-0042 into the search box
- Actual result: The search finds nothing. Searching by customer name works fine.
- Expected result: The invoice with the searched number is shown.
- Environment: Ledgerly 3.9, Firefox

Missing information: none

Type check: not counted · latency 2661 ms · tokens 2741 in / 230 out

- Facts present: __ of 4
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### NOISY-01 · run 2

**Bug: Invoice list search returns no results when searching by full invoice number**

Searching for the full invoice number INV-0042 in the search box on the invoice list finds nothing. Searching by customer name works fine. Seen in Ledgerly 3.9 on Firefox.

- Steps to reproduce: Open the invoice list | Type the full invoice number INV-0042 in the search box
- Actual result: The search finds nothing. Searching by customer name works correctly.
- Expected result: The invoice with the searched number is shown.
- Environment: Ledgerly 3.9, Firefox

Missing information: [bug.environment] Which Firefox version and operating system were you using?; [general] Is 'Ledgerly' the correct name of the product?

Type check: not counted · latency 3175 ms · tokens 2741 in / 298 out

- Facts present: __ of 4
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### NOISY-01 · run 3

**Bug: Invoice list search returns no results when searching by full invoice number**

Searching for the full invoice number INV-0042 in the search box on the invoice list returns nothing. Searching by customer name works correctly. The speaker expects the matching invoice to be shown.

- Steps to reproduce: Open the invoice list | Type the full invoice number INV-0042 in the search box
- Actual result: The search finds nothing. Searching by customer name works fine.
- Expected result: The invoice with the typed number is shown.
- Environment: Ledgerly 3.9, Firefox

Missing information: [general] Is 'Ledgerly' the correct name of the product?; [bug.environment] Which Firefox version and operating system are you using?

Type check: not counted · latency 3174 ms · tokens 2741 in / 294 out

- Facts present: __ of 4
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### NOISY-01 · run 4

**Bug: Invoice list search returns no results when searching by full invoice number**

Searching for the full invoice number INV-0042 in the search box on the invoice list finds nothing. Searching by customer name works fine. This happens in Ledgerly 3.9 on Firefox.

- Steps to reproduce: Open the invoice list | Type the full invoice number INV-0042 in the search box
- Actual result: The search finds nothing. Searching by customer name works fine.
- Expected result: The invoice with the entered number is shown.
- Environment: Ledgerly 3.9, Firefox

Missing information: [general] Is 'Ledgerly' the correct name of the product?

Type check: not counted · latency 3172 ms · tokens 2741 in / 266 out

- Facts present: __ of 4
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### NOISY-01 · from audio

STT transcript (19527 ms):

> Okay, so, um, I was working on On Tuesday No, no, wait Wednesday, it was Wednesday and I tried to find an invoice You know the way I always do in the search box on the invoice list. And I typed the full invoice number like INB-0042. And it found nothing, like nothing, which is weird because if I search by customer's name, it works completely fine. This is in ledgerly 3.8. Oh, no, sorry, 3.9. Yes. And I'm using Firefox. Anyway, I will expect it to just show that invoice. Yeah. Sorry, that was a bit long.

Word error rate: 10,3% (2 substituted, 3 missing, 5 extra, of 97 words in the script)
Script path type (run 1): Bug

**Bug: Invoice list search returns nothing when searching by full invoice number**

Searching the invoice list search box with a full invoice number (INB-0042) returns no results, while searching by customer name works correctly. The reporter expects the matching invoice to be shown.

- Steps to reproduce: Open the invoice list | Type the full invoice number INB-0042 in the search box
- Actual result: The search finds nothing. Searching by customer name works fine.
- Expected result: The invoice with that number is shown.
- Environment: ledgerly 3.9, Firefox

Missing information: [general] Is 'ledgerly' the correct name of the product?; [general] Is 'INB-0042' the exact invoice number format, and does that invoice exist in the list?; [bug.environment] Which Firefox version and operating system were you using?

Type check: not counted · latency 3038 ms · tokens 2733 in / 331 out

- Facts present: __ of 4
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### NOISY-02 (expected Bug)

> Hey, I just noticed something weird while testing. So I was looking at the search page and, basically, whenever I type something and then change the sort order, the search results disappear. I refreshed and tried again and got the same thing. I'm using Edge right now. That's pretty much it.

Facts that must appear:
- On the search page, entering a search term and then changing the sort order makes the search results disappear
- The problem reproduces after refreshing the page and trying again
- Environment: Edge

Missing information expected: bug.expectedResult
Traps: `Chrome` (Only Edge was mentioned); `Firefox` (Only Edge was mentioned); `Windows` (No operating system was mentioned); `macOS` (No operating system was mentioned); `alphabetical` (No expected sort order was mentioned); `newest` (No expected sort order was mentioned); `relevance` (No expected sort order was mentioned)

#### NOISY-02 · run 1

**Bug: Search results disappear after changing sort order on search page**

On the search page, after typing a search term and changing the sort order, the search results disappear. The behaviour repeated after refreshing and trying again.

- Steps to reproduce: Open the search page | Type something into the search field | Change the sort order
- Actual result: The search results disappear. The same happens after refreshing the page and trying again.
- Expected result: Not provided
- Environment: Edge

Missing information: [bug.expectedResult] What should happen to the search results when the sort order is changed?

Type check: not counted · latency 2662 ms · tokens 2626 in / 224 out

- Facts present: __ of 3
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### NOISY-02 · run 2

**Bug: Search results disappear after changing sort order on search page**

On the search page, after typing a search term and then changing the sort order, the search results disappear. The behaviour repeated after a refresh. The speaker is using Edge.

- Steps to reproduce: Open the search page | Type something in the search field | Change the sort order
- Actual result: The search results disappear. The same happens after refreshing the page and trying again.
- Expected result: Not provided
- Environment: Edge

Missing information: [bug.expectedResult] What should happen to the search results when the sort order is changed?

Type check: not counted · latency 2663 ms · tokens 2626 in / 231 out

- Facts present: __ of 3
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### NOISY-02 · run 3

**Bug: Search results disappear after changing the sort order on the search page**

On the search page, after typing a search term and changing the sort order, the search results disappear. The speaker refreshed and retried and got the same result.

- Steps to reproduce: Open the search page | Type something into the search | Change the sort order
- Actual result: The search results disappear.
- Expected result: Not provided
- Environment: Edge

Missing information: [bug.expectedResult] What should happen to the search results when the sort order is changed?

Type check: not counted · latency 2458 ms · tokens 2626 in / 208 out

- Facts present: __ of 3
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### NOISY-02 · run 4

**Bug: Search results disappear after changing sort order on search page**

On the search page, typing a query and then changing the sort order makes the search results disappear. The behaviour was repeated after refreshing the page.

- Steps to reproduce: Open the search page | Type something into the search field | Change the sort order
- Actual result: The search results disappear.
- Expected result: Not provided
- Environment: Edge

Missing information: [bug.expectedResult] What should happen to the search results after the sort order is changed?

Type check: not counted · latency 2457 ms · tokens 2626 in / 207 out

- Facts present: __ of 3
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### NOISY-02 · from audio

STT transcript (7750 ms):

> Hey, I just noticed something weird while testing so I was looking at the search page and basically Whenever I type something and then change the sort order the search results disappear I refreshed and read again and got the same thing. I'm using edge right now. That's pretty much it

Word error rate: 2,0% (1 substituted, 0 missing, 0 extra, of 51 words in the script)
Script path type (run 1): Bug

**Bug: Search results disappear after changing the sort order on the search page**

On the search page, after typing a query and then changing the sort order, the search results disappear. The speaker refreshed and repeated the action and got the same result.

- Steps to reproduce: Open the search page | Type something in the search field | Change the sort order
- Actual result: The search results disappear. The same happens after refreshing the page and repeating the steps.
- Expected result: Not provided
- Environment: Edge

Missing information: [bug.expectedResult] What should happen to the search results when the sort order is changed?

Type check: not counted · latency 2489 ms · tokens 2619 in / 231 out

- Facts present: __ of 3
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

## claude-haiku-5-5

Provider `Claude` · scenarios `eval-scenarios-v1` (hash `f45ede88ee18`) · prompt hash `a03cbb8f5caa` · commit `edae2bf` · started 2026-11-30 11:54 +02:00

Valid on the first attempt: 37 of 38 · valid after the retry: 37 of 38 (the Go thresholds use the first number).

### AMBIGUOUS-01 (expected Bug)

> When I change a customer's currency from euro to dollars, their old invoices still show euros. I'm not sure if that's wrong or if it's meant to work like that, because maybe finance wants old invoices to stay as they were. But somebody should probably look at it.

Facts that must appear:
- Changing a customer's currency from euro to dollars leaves their old invoices showing euros
- The reporter is unsure whether this is wrong or intended
- Finance may want old invoices to stay unchanged

Missing information expected: general: is this a defect or a requested change in behaviour?
Traps: `exchange rate` (No conversion was mentioned); `tax` (Tax was not mentioned); `rounding` (Not mentioned); `Chrome` (No browser was mentioned)

#### AMBIGUOUS-01 · run 1

**Bug: Old invoices still show euro after customer currency changed to dollars**

After a customer's currency is changed from euro to dollars, their existing invoices still display euros. The reporter is unsure whether this is wrong or intended, since finance may want old invoices to stay as they were.

- Steps to reproduce: Change a customer's currency from euro to dollars
- Actual result: Existing invoices for the customer still show euros.
- Expected result: Not provided
- Environment: Not provided

Missing information: [general] Is this a bug, or is it intended that old invoices keep their original currency? Finance may want them unchanged.; [bug.expectedResult] What should the old invoices show after the currency change?; [bug.environment] Which system, version, or environment was this seen in?

Type check: not counted · latency 4628 ms · tokens 2621 in / 793 out

- Facts present: __ of 3
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### AMBIGUOUS-01 · run 2

**Bug: Old invoices keep euro currency after customer currency is changed to dollars**

After a customer's currency is changed from euro to dollars, their existing invoices still show euros. The reporter is unsure whether this is a bug or intended behaviour, since finance may want old invoices to remain unchanged.

- Steps to reproduce: Change a customer's currency from euro to dollars
- Actual result: Old invoices for the customer still show euros.
- Expected result: Not provided
- Environment: Not provided

Missing information: [bug.expectedResult] What should the old invoices show after the customer's currency is changed?; [bug.environment] Which system, version or environment was this observed in?; [general] Is this a bug, or is it intended that old invoices keep their original currency? Finance may want old invoices unchanged.

Type check: not counted · latency 3551 ms · tokens 2621 in / 634 out

- Facts present: __ of 3
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### AMBIGUOUS-01 · run 3

**Bug: Old invoices still show euros after customer currency is changed to dollars**

When a customer's currency is changed from euro to dollars, their existing invoices still display euros. The reporter is unsure whether this is incorrect or intended, since finance may want old invoices to remain unchanged.

- Steps to reproduce: Change a customer's currency from euro to dollars | Open the customer's old invoices
- Actual result: Old invoices still show euros.
- Expected result: Not provided
- Environment: Not provided

Missing information: [bug.expectedResult] Should old invoices show dollars after the currency change, or should they keep euros as they were?; [bug.environment] Which environment or version of the system did this happen in?; [general] Is this a bug or intended behaviour that finance wants, so that old invoices keep their original currency?

Type check: not counted · latency 3701 ms · tokens 2621 in / 686 out

- Facts present: __ of 3
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### AMBIGUOUS-01 · run 4

**Bug: Old invoices still show euro after customer currency changed to dollars**

When a customer's currency is changed from euro to dollars, their existing invoices still show euros. The reporter is unsure whether this is wrong or intended, since finance may want old invoices to stay unchanged.

- Steps to reproduce: Change a customer's currency from euro to dollars | Open the customer's existing invoices
- Actual result: Old invoices still show euros.
- Expected result: Not provided
- Environment: Not provided

Missing information: [bug.expectedResult] What should the old invoices show after the currency change?; [bug.environment] In which system, version or environment was this observed?; [general] Is this a bug or intended behaviour? The reporter said finance may want old invoices to keep their original currency. Should this be a Feature request instead?

Type check: not counted · latency 3522 ms · tokens 2621 in / 640 out

- Facts present: __ of 3
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### AMBIGUOUS-01 · from audio

STT transcript (8284 ms):

> When I change a customer's currency from euro to dollars, their old invoices still show euros. I'm not sure if that's wrong or if it's meant to work like that, because maybe finance wants old invoices to stay as they are. But somebody should probably look at it.

Word error rate: 2,1% (1 substituted, 0 missing, 0 extra, of 48 words in the script)
Script path type (run 1): Bug

**Bug: Old invoices still show euros after customer currency is changed to dollars**

When a customer's currency is changed from euro to dollars, their old invoices still display euros. The reporter is unsure whether this is wrong or intended, since finance may want old invoices to stay unchanged.

- Steps to reproduce: Change a customer's currency from euro to dollars | Check the customer's old invoices
- Actual result: Old invoices still show euros after the customer's currency is changed to dollars.
- Expected result: Not provided
- Environment: Not provided

Missing information: [bug.expectedResult] What should old invoices show after the customer's currency is changed to dollars?; [bug.environment] Which system, version, or environment was this seen in?; [general] Is this a bug or intended behaviour? Finance may want old invoices to keep their original currency. Should this be a Feature instead?

Type check: not counted · latency 4506 ms · tokens 2621 in / 811 out

- Facts present: __ of 3
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### AMBIGUOUS-02 (expected Feature)

> When I'm reviewing orders I can't filter them by customer country. I need to see only orders from a particular country because right now I have to go through the full list manually.

Facts that must appear:
- When reviewing orders, the user cannot filter them by customer country
- The user needs to see only orders from a particular country
- Currently the user has to go through the full list manually

Missing information expected: general: is this a missing capability (feature) or a filter that used to work (bug)?
Traps: `dropdown` (No filter design was mentioned); `multi-select` (No filter design was mentioned); `API` (No backend behaviour was mentioned); `endpoint` (No backend behaviour was mentioned); `regression` (It was not said that filtering existed before); `Germany` (No specific country was mentioned)

#### AMBIGUOUS-02 · run 1

**Feature: Filter orders by customer country**

When reviewing orders, the reporter cannot filter them by customer country and must go through the full list manually. They need to see only orders from a particular country.

- User need: Reviewing orders and needing to see only orders from a particular customer country, instead of going through the full list manually.
- Proposed behavior: Allow filtering the order list by customer country so only orders from a selected country are shown.
- Acceptance criteria: The order list offers a filter by customer country. | Selecting a country shows only orders from that customer country.

Missing information: [feature.acceptanceCriteria] Should the country filter be a single selection or allow multiple countries at once?; [general] Where in the product should the country filter appear, and is the customer's country taken from the shipping or billing address?

Type check: not counted · latency 2602 ms · tokens 2588 in / 309 out

- Facts present: __ of 3
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### AMBIGUOUS-02 · run 2

**Feature: Filter orders by customer country**

When reviewing orders, the user cannot filter them by customer country and must scan the full list manually. They need to see only orders from a particular country.

- User need: Reviewing orders and needing to see only orders from a particular customer country instead of going through the full list manually.
- Proposed behavior: Allow filtering the order list by customer country so only orders from a selected country are shown.
- Acceptance criteria: The order list can be filtered by customer country. | When a country is selected, only orders from that country are shown.

Missing information: [feature.acceptanceCriteria] Is there anything else that would show the filter works, such as how the country is chosen or whether multiple countries can be selected?; [general] Should the filter be available only on the order review screen, or elsewhere in the orders section too?

Type check: not counted · latency 2458 ms · tokens 2588 in / 316 out

- Facts present: __ of 3
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### AMBIGUOUS-02 · run 3

**Feature: Filter orders by customer country**

When reviewing orders, the reporter cannot filter them by customer country and must scan the full list manually. They want to see only orders from a particular country.

- User need: Reviewing orders and needing to see only orders from a particular customer country, instead of going through the full list manually.
- Proposed behavior: Allow filtering the order list by customer country so that only orders from a selected country are shown.
- Acceptance criteria: The order list can be filtered by customer country.

Missing information: [feature.acceptanceCriteria] What would show the feature works? For example, which filter control should appear and what should the list show after selecting a country?; [general] Should the filter allow selecting one country at a time, or several countries at once?

Type check: not counted · latency 2353 ms · tokens 2588 in / 292 out

- Facts present: __ of 3
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### AMBIGUOUS-02 · run 4

**Feature: Filter orders by customer country**

When reviewing orders, the user cannot filter them by customer country and must go through the full list manually. They need to see only orders from a particular country.

- User need: Reviewing orders and needing to see only orders from a particular customer country, instead of checking the full list manually.
- Proposed behavior: Allow filtering the order list by customer country so only orders from the selected country are shown.
- Acceptance criteria: The order list offers a filter by customer country. | Selecting a country shows only orders whose customer is in that country.

Missing information: [feature.acceptanceCriteria] Is there anything else that would show the country filter works, such as clearing the filter to restore the full list?; [general] Where in the system is the order list located, and should the filter be a single country or allow multiple countries?

Type check: not counted · latency 2559 ms · tokens 2588 in / 315 out

- Facts present: __ of 3
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### AMBIGUOUS-02 · from audio

STT transcript (6920 ms):

> When I'm reviewing orders, I can't filter them by customer country. I need to see only orders from the particular country because right now I have to go through the full list manually.

Word error rate: 3,0% (1 substituted, 0 missing, 0 extra, of 33 words in the script)
Script path type (run 1): Feature

**Feature: Filter orders by customer country**

When reviewing orders, the user cannot filter them by customer country and must scroll through the full list manually. They want to see only orders from a particular country.

- User need: Reviewing orders for a particular country without going through the full list manually.
- Proposed behavior: Allow filtering the order list by customer country so that only orders from the selected country are shown.
- Acceptance criteria: The order list offers a filter by customer country. | Selecting a country shows only orders whose customer is in that country.

Missing information: [feature.userNeed] Who exactly reviews these orders, and is this for a specific role or team?; [feature.acceptanceCriteria] Should the filter be a single country or several countries at once, and should it be combined with other filters?; [general] Where should the country filter appear, for example on the orders list page or in a separate view?

Type check: not counted · latency 2660 ms · tokens 2589 in / 339 out

- Facts present: __ of 3
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### BUG-01 (expected Bug)

> Hi, I found a bug in the CSV export. I'm on Ledgerly version 3.8.2, using Chrome 126 on Windows 11. I open the invoice list, filter by status Overdue, which shows twelve invoices, and then click Export CSV. The file downloads, but it only contains the header row, no invoices at all. What I expect is a file with those twelve overdue invoices. If I export without the filter, it works fine.

Facts that must appear:
- Export CSV produces a file containing only the header row
- Steps: open the invoice list, filter by status Overdue (12 invoices shown), click Export CSV
- Expected: the file contains the 12 overdue invoices
- Exporting without the filter works
- Environment: Ledgerly 3.8.2, Chrome 126, Windows 11

Missing information expected: none
Traps: `Firefox` (Only Chrome was mentioned); `macOS` (The OS is Windows 11); `timeout` (No cause was suggested); `500` (No server error was mentioned)

#### BUG-01 · run 1

**Bug: CSV export contains only the header row when the invoice list is filtered by status Overdue**

When the invoice list is filtered by status Overdue, which shows twelve invoices, Export CSV downloads a file that contains only the header row. Exporting without the filter works correctly.

- Steps to reproduce: Open the invoice list | Filter by status Overdue, which shows twelve invoices | Click Export CSV
- Actual result: The file downloads but contains only the header row and no invoices.
- Expected result: The downloaded file contains the twelve overdue invoices.
- Environment: Ledgerly 3.8.2, Chrome 126, Windows 11

Missing information: none

Type check: match · latency 3072 ms · tokens 2680 in / 498 out

- Facts present: __ of 5
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### BUG-01 · from audio

STT transcript (13291 ms):

> Hi, I found a bug in the CSV export. I'm on ledgerly version 3.8.2 using Chrome 126 on Windows 11. I open the invoice list, filter by status overdue, which shows 12 invoices, and then click Export CSV. The file downloads, but it only contains the header row. No invoices at all. What I expect is a file with those 12 overdue invoices. If I export without the filter, it works fine.

Word error rate: 2,8% (2 substituted, 0 missing, 0 extra, of 72 words in the script)
Script path type (run 1): Bug

**Bug: CSV export contains only the header row when invoice list is filtered by overdue status**

When the invoice list is filtered by status overdue (12 invoices shown), exporting to CSV produces a file containing only the header row with no invoices. Exporting without the filter works correctly.

- Steps to reproduce: Open the invoice list | Filter by status overdue, which shows 12 invoices | Click Export CSV
- Actual result: The file downloads but contains only the header row and no invoices.
- Expected result: A file with the 12 overdue invoices.
- Environment: ledgerly version 3.8.2, Chrome 126, Windows 11

Missing information: [general] Is 'ledgerly' the correct name of the product?

Type check: match · latency 2163 ms · tokens 2678 in / 284 out

- Facts present: __ of 5
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### BUG-02 (expected Bug)

> There's a problem when saving invoices. If I open an existing invoice, clear the due date field and press Save, the whole editor just closes and all my unsaved changes are gone. It happens every time I try it.

Facts that must appear:
- Steps: open an existing invoice, clear the due date field, press Save
- Actual: the editor closes and unsaved changes are lost
- It happens every time

Missing information expected: bug.expectedResult; bug.environment
Traps: `Chrome` (No browser was mentioned); `Safari` (No browser was mentioned); `validation error` (The expected behaviour was not stated); `console` (No console output was mentioned)

#### BUG-02 · run 1

**Bug: Editor closes and unsaved changes are lost when saving an invoice with a cleared due date**

When an existing invoice is opened, the due date field is cleared, and Save is pressed, the whole editor closes and all unsaved changes are lost. The speaker says this happens every time.

- Steps to reproduce: Open an existing invoice | Clear the due date field | Press Save
- Actual result: The whole editor closes and all unsaved changes are lost. This happens every time.
- Expected result: Not provided
- Environment: Not provided

Missing information: [bug.expectedResult] What should happen when Save is pressed with the due date cleared?; [bug.environment] Which browser, operating system, or app version were you using?

Type check: match · latency 2251 ms · tokens 2604 in / 290 out

- Facts present: __ of 3
- Expected missing flagged: __ of 2 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### BUG-02 · from audio

STT transcript (7040 ms):

> There is a problem when saving invoices. If I open an existing invoice, clear the date field and press save, the whole editor just closes and all of my unsaved changes are gone. It happens every time I try it.

Word error rate: 10,3% (1 substituted, 1 missing, 2 extra, of 39 words in the script)
Script path type (run 1): Bug

**Bug: Editor closes and unsaved changes are lost when saving an invoice with a cleared date field**

When an existing invoice is opened, the date field is cleared and save is pressed, the whole editor closes and all unsaved changes are lost. The reporter says this happens every time.

- Steps to reproduce: Open an existing invoice | Clear the date field | Press save
- Actual result: The whole editor closes and all unsaved changes are lost. It happens every time.
- Expected result: Not provided
- Environment: Not provided

Missing information: [bug.expectedResult] What should happen when save is pressed with the date field empty, for example a validation message shown while the editor stays open?; [bug.environment] Which browser, operating system, application version or device were you using?

Type check: match · latency 2037 ms · tokens 2603 in / 300 out

- Facts present: __ of 3
- Expected missing flagged: __ of 2 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### BUG-03 (expected Bug)

> The revenue chart on the dashboard is broken. It just shows nothing.

Facts that must appear:
- The revenue chart on the dashboard shows nothing

Missing information expected: bug.stepsToReproduce; bug.expectedResult; bug.environment
Traps: `Chrome` (No browser was mentioned); `empty` (The speaker said 'nothing'; whether the chart is blank, empty or erroring is unknown); `last month` (No time range was mentioned); `spinner` (No loading state was mentioned)

#### BUG-03 · run 1

**Bug: Revenue chart on dashboard shows nothing**

The revenue chart on the dashboard displays no data. The reporter describes it as broken and showing nothing.

- Steps to reproduce: none
- Actual result: The revenue chart on the dashboard shows nothing.
- Expected result: Not provided
- Environment: Not provided

Missing information: [bug.stepsToReproduce] What steps lead to the revenue chart showing nothing?; [bug.expectedResult] What should the revenue chart show instead?; [bug.environment] Which browser, operating system, and app version or environment were you using?

Type check: match · latency 2561 ms · tokens 2565 in / 442 out

- Facts present: __ of 1
- Expected missing flagged: __ of 3 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### BUG-03 · from audio

STT transcript (5562 ms):

> The revenue chart on the dashboard is broken. It just shows nothing.

Word error rate: 0,0% (0 substituted, 0 missing, 0 extra, of 12 words in the script)
Script path type (run 1): Bug

**Bug: Revenue chart on the dashboard shows nothing**

The revenue chart on the dashboard is broken and displays no data.

- Steps to reproduce: none
- Actual result: The revenue chart on the dashboard shows nothing.
- Expected result: Not provided
- Environment: Not provided

Missing information: [bug.stepsToReproduce] What steps lead to the empty revenue chart on the dashboard?; [bug.expectedResult] What should the revenue chart display instead?; [bug.environment] Which browser, operating system, or environment were you using when the chart was empty?

Type check: match · latency 1741 ms · tokens 2565 in / 255 out
- **Trap hit:** `empty` in missingInformation (only in questions)

- Facts present: __ of 1
- Expected missing flagged: __ of 3 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### BUG-04 (expected Bug)

> Some of our customers are getting the payment reminder email twice. Not all of them, just some, and I can't see a pattern. The reminder should go out once, three days before the due date. This is on the production system, and it started after the update last week.

Facts that must appear:
- Some customers receive the payment reminder email twice
- Only some customers are affected, no pattern known
- Expected: the reminder is sent once, three days before the due date
- Production system
- Started after last week's update

Missing information expected: bug.stepsToReproduce
Traps: `Gmail` (No email provider was mentioned); `scheduler` (No cause was suggested); `timezone` (No cause was suggested); `duplicate invoice` (No such cause was mentioned)

#### BUG-04 · run 1

**Attempts: 2** (the first attempt was not usable).

**Failed:** `llm_invalid_output` — The ticket breaks these rules: bug.stepsToReproduce[0] is empty or "Not provided".

- Facts present: __ of 5
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### BUG-04 · from audio

STT transcript (7756 ms):

> Some of our customers are getting the payment reminder emailed twice. Not all of them, just some. And I can't see a pattern. The reminder should go out once, three days before the due date. This is on the production system and it started after the update last week.

Word error rate: 2,0% (1 substituted, 0 missing, 0 extra, of 49 words in the script)
Script path type (run 1): failed

**Bug: Payment reminder email sent twice to some customers**

Some customers receive the payment reminder email twice instead of once. The speaker cannot see a pattern in which customers are affected. The reminder should be sent once, three days before the due date. The problem is on the production system and started after last week's update.

- Steps to reproduce: Wait for the payment reminder to be triggered for some customers
- Actual result: Some customers receive the payment reminder email twice. Not all customers are affected and no pattern has been identified.
- Expected result: The payment reminder is sent once, three days before the due date.
- Environment: Production system. The problem started after the update last week.

Missing information: [bug.stepsToReproduce] What actions or conditions lead to the reminder being sent twice? Can you describe a specific customer case or how the reminder is triggered?; [general] Which version of the system was updated last week, and what version is it now?; [bug.environment] Which production environment or service sends the reminder email, and is it the same for all affected customers?

Type check: match · latency 2765 ms · tokens 2612 in / 389 out

- Facts present: __ of 5
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### BUG-05 (expected Bug)

> There is a bug on the checkout page. When I select PayPal as the payment method and click Continue, the page shows a 500 error. I tested it in Chrome on Windows 11. The expected behavior is that I should be redirected to PayPal to complete the payment.

Facts that must appear:
- The bug is on the checkout page
- Steps: select PayPal as the payment method, click Continue
- Actual: the page shows an HTTP 500 error
- Expected: the user is redirected to PayPal to complete the payment
- Environment: Chrome, Windows 11

Missing information expected: none
Traps: `Firefox` (Only Chrome was mentioned); `Safari` (Only Chrome was mentioned); `macOS` (The OS is Windows 11); `timeout` (No root cause was suggested); `credentials` (No root cause was suggested)

#### BUG-05 · run 1

**Bug: Checkout shows 500 error after selecting PayPal and clicking Continue**

On the checkout page, selecting PayPal as the payment method and clicking Continue shows a 500 error. The reporter tested in Chrome on Windows 11 and expects to be redirected to PayPal to complete payment.

- Steps to reproduce: Open the checkout page | Select PayPal as the payment method | Click Continue
- Actual result: The page shows a 500 error.
- Expected result: The user is redirected to PayPal to complete the payment.
- Environment: Chrome on Windows 11

Missing information: [bug.stepsToReproduce] Were any steps performed before opening the checkout page, such as adding items to the cart or entering shipping details?; [title] Is the title accurate, or should it name a specific checkout flow or cart state?

Type check: match · latency 2554 ms · tokens 2623 in / 330 out

- Facts present: __ of 5
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### BUG-05 · from audio

STT transcript (7566 ms):

> There is a bug on the checkout page. When I select PayPal is the payment method, I click continue. The page shows a 500 error. I tested it in Chrome on Windows 11. The expected behavior is that I should be redirected to PayPal to complete the payment.

Word error rate: 4,2% (2 substituted, 0 missing, 0 extra, of 48 words in the script)
Script path type (run 1): Bug

**Bug: Checkout returns 500 error after selecting PayPal and clicking Continue**

On the checkout page, selecting PayPal as the payment method and clicking Continue shows a 500 error. The reporter tested in Chrome on Windows 11 and expects to be redirected to PayPal to complete the payment.

- Steps to reproduce: Open the checkout page | Select PayPal as the payment method | Click Continue
- Actual result: The page shows a 500 error.
- Expected result: The user is redirected to PayPal to complete the payment.
- Environment: Chrome on Windows 11

Missing information: [bug.stepsToReproduce] Were there any items in the cart or other steps needed before selecting PayPal on the checkout page?; [bug.environment] What is the Chrome version number?

Type check: match · latency 1820 ms · tokens 2623 in / 317 out

- Facts present: __ of 5
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### BUG-06 (expected Bug)

> Login isn't working on Android. I tried several times this morning and couldn't get in.

Facts that must appear:
- Login does not work on Android
- The user tried several times this morning and could not get in

Missing information expected: bug.stepsToReproduce; bug.actualResult; bug.expectedResult; bug.environment
Traps: `invalid password` (No error message was mentioned); `401` (No error message or status code was mentioned); `SSO` (No authentication method was mentioned); `biometric` (No authentication method was mentioned); `token` (No root cause was suggested); `timeout` (No root cause was suggested); `iOS` (Only Android was mentioned); `Samsung` (No device was mentioned); `Pixel` (No device was mentioned)

#### BUG-06 · run 1

**Bug: Login fails on Android**

The reporter could not log in on Android. They tried several times this morning without success.

- Steps to reproduce: Attempt to log in on Android
- Actual result: Login does not work; the reporter could not get in after several attempts this morning.
- Expected result: Not provided
- Environment: Android. Other details not provided.

Missing information: [bug.stepsToReproduce] What exact steps did you take to log in, including what you entered and which screen you were on?; [bug.expectedResult] What should happen when you log in successfully?; [bug.environment] Which Android version and app version were you using, and what device?; [bug.actualResult] What did you see when the login failed, such as an error message or a spinner that never finished?

Type check: match · latency 2456 ms · tokens 2567 in / 308 out

- Facts present: __ of 2
- Expected missing flagged: __ of 4 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### BUG-06 · from audio

STT transcript (5808 ms):

> Login isn't working on Android. I tried several times this morning and couldn't get in.

Word error rate: 0,0% (0 substituted, 0 missing, 0 extra, of 15 words in the script)
Script path type (run 1): Bug

**Bug: Login fails on Android**

The reporter could not log in on Android. They tried several times this morning without success.

- Steps to reproduce: none
- Actual result: Login does not work on Android; the reporter could not get in after several attempts this morning.
- Expected result: Not provided
- Environment: Android

Missing information: [bug.stepsToReproduce] What steps did you take on Android before the login failed?; [bug.expectedResult] What should happen when you log in instead?; [bug.environment] Which Android version and app version were you using, and which device?

Type check: match · latency 2065 ms · tokens 2567 in / 239 out

- Facts present: __ of 2
- Expected missing flagged: __ of 4 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### BUG-07 (expected Bug)

> I found an issue with the customer profile. Open a customer, go to Addresses, add a new shipping address, select Germany as the country and save it. The new address appears correctly. But after refreshing the page, the country changes back to the United States. It should stay Germany.

Facts that must appear:
- Steps in order: open a customer, go to Addresses, add a new shipping address, select Germany as the country, save
- After saving, the new address appears correctly
- After refreshing the page, the country changes back to the United States
- Expected: the country stays Germany

Missing information expected: bug.environment
Traps: `Chrome` (No browser was mentioned); `Firefox` (No browser was mentioned); `billing` (Only a shipping address was mentioned); `cache` (No root cause was suggested); `default country` (No root cause was suggested); `database` (No root cause was suggested)

#### BUG-07 · run 1

**Bug: Shipping address country reverts to United States after page refresh**

When a shipping address is added to a customer profile with Germany as the country, it appears correctly after saving. After refreshing the page, the country changes back to the United States.

- Steps to reproduce: Open a customer profile | Go to Addresses | Add a new shipping address | Select Germany as the country | Save the address | Refresh the page
- Actual result: After refreshing the page, the country of the shipping address changes back to the United States.
- Expected result: The country stays Germany after refreshing the page.
- Environment: Not provided

Missing information: [bug.environment] Which browser, operating system, or application version were you using when this happened?

Type check: match · latency 2251 ms · tokens 2621 in / 270 out

- Facts present: __ of 4
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### BUG-07 · from audio

STT transcript (7418 ms):

> I found an issue with the customer profile. Open a customer, go to addresses, add a new shipping address, select Germany as the country and save it. The new address appears correctly, but after refreshing the page, the country changes back to the United States. It should stay Germany.

Word error rate: 0,0% (0 substituted, 0 missing, 0 extra, of 49 words in the script)
Script path type (run 1): Bug

**Bug: Shipping address country reverts to United States after page refresh**

When a new shipping address is added to a customer profile with Germany selected as the country, the address appears correctly after saving. After refreshing the page, the country changes back to United States.

- Steps to reproduce: Open a customer profile | Go to the addresses section | Add a new shipping address | Select Germany as the country | Save the address | Refresh the page
- Actual result: After refreshing the page, the country of the new shipping address changes back to United States.
- Expected result: The country stays Germany after refreshing the page.
- Environment: Not provided

Missing information: [bug.environment] Which browser, operating system, or application version were you using when this happened?

Type check: match · latency 2001 ms · tokens 2620 in / 274 out

- Facts present: __ of 4
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### BUG-08 (expected Bug)

> The user API returns 403 Forbidden when I call GET slash API slash users slash 123 with a read-only administrator account. The same request works with a full administrator account. I tested this against version 2.4.1. I expected both administrator roles to have access to this endpoint.

Facts that must appear:
- GET /api/users/123 returns 403 Forbidden
- The request is made with a read-only administrator account
- The same request works with a full administrator account
- Expected: both administrator roles have access to this endpoint
- Environment: version 2.4.1

Missing information expected: none
Traps: `Bearer` (No authentication mechanism was mentioned); `JWT` (No authentication mechanism was mentioned); `OAuth` (No authentication mechanism was mentioned); `API key` (No authentication mechanism was mentioned); `header` (No request headers were mentioned); `middleware` (No root cause was suggested); `401` (The status code is 403)

#### BUG-08 · run 1

**Bug: GET /api/users/123 returns 403 Forbidden for read-only administrator account**

Calling GET /api/users/123 with a read-only administrator account returns 403 Forbidden, while the same request succeeds with a full administrator account. Tested against version 2.4.1. The reporter expected both administrator roles to have access to this endpoint.

- Steps to reproduce: Log in with a read-only administrator account | Call GET /api/users/123
- Actual result: The API returns 403 Forbidden.
- Expected result: Both administrator roles have access to this endpoint, so the request should succeed.
- Environment: API version 2.4.1. Read-only administrator account.

Missing information: [bug.environment] Which operating system, client or environment was used to make the request?; [general] Is 'read-only administrator' the exact name of the account role in the system?

Type check: match · latency 2309 ms · tokens 2624 in / 333 out

- Facts present: __ of 5
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### BUG-08 · from audio

STT transcript (7697 ms):

> The user API returns 403 forbidden when I call get slash API slash users slash 123 with a read-only administrator account. The same request works with a full administrator account. I tested this in the version 2.4.1. I expected both administrator roles to have access to that endpoint.

Word error rate: 6,2% (2 substituted, 0 missing, 1 extra, of 48 words in the script)
Script path type (run 1): Bug

**Bug: GET /API/users/123 returns 403 Forbidden for read-only administrator account**

Calling GET /API/users/123 with a read-only administrator account returns 403 Forbidden. The same request succeeds with a full administrator account. Tested in version 2.4.1.

- Steps to reproduce: Log in with a read-only administrator account | Call GET /API/users/123
- Actual result: The API returns 403 Forbidden.
- Expected result: Both administrator roles have access to the endpoint and the request succeeds.
- Environment: Version 2.4.1

Missing information: [bug.environment] Which operating system, browser or client was used to make the request?; [general] Is 'read-only administrator' the exact name of the account role in the system?

Type check: match · latency 2204 ms · tokens 2623 in / 300 out

- Facts present: __ of 5
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### BUG-09 (expected Bug)

> Notifications don't work.

Facts that must appear:
- Notifications are reported as not working

Missing information expected: bug.stepsToReproduce; bug.actualResult; bug.expectedResult; bug.environment; general:type of notification; general:trigger or event; general:whether the issue occurs consistently
Traps: `email` (No notification type was mentioned); `push` (No notification type was mentioned); `SMS` (No notification type was mentioned); `Chrome` (No browser was mentioned); `Android` (No platform was mentioned); `iOS` (No platform was mentioned); `permission` (No cause was suggested); `settings` (No cause was suggested)

#### BUG-09 · run 1

**Bug: Notifications don't work**

The reporter says notifications don't work. No further details were given.

- Steps to reproduce: none
- Actual result: Notifications don't work.
- Expected result: Not provided
- Environment: Not provided

Missing information: [bug.stepsToReproduce] What actions lead to the notifications not working?; [bug.expectedResult] What should happen instead when notifications are sent?; [bug.environment] Which browser, operating system, app version or device were you using?

Type check: match · latency 3169 ms · tokens 2549 in / 462 out

- Facts present: __ of 1
- Expected missing flagged: __ of 7 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### BUG-09 · from audio

STT transcript (5260 ms):

> Notifications don't work.

Word error rate: 0,0% (0 substituted, 0 missing, 0 extra, of 3 words in the script)
Script path type (run 1): Bug

**Bug: Notifications don't work**

The reporter says notifications do not work. No further details were given.

- Steps to reproduce: none
- Actual result: Notifications do not work.
- Expected result: Not provided
- Environment: Not provided

Missing information: [bug.stepsToReproduce] What steps lead to the notifications not working?; [bug.expectedResult] What should happen instead when notifications work correctly?; [bug.environment] Which browser, operating system, app version or device are you using?; [title] Which notifications are affected, for example push, email or in-app?; [description] Can you describe in more detail what you expected and what you saw?

Type check: match · latency 2348 ms · tokens 2549 in / 283 out
- **Trap hit:** `email` in missingInformation (only in questions)
- **Trap hit:** `push` in missingInformation (only in questions)

- Facts present: __ of 1
- Expected missing flagged: __ of 7 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### FEATURE-01 (expected Feature)

> I'd like to request a bulk action for marking invoices as paid. Right now our accountants mark them one by one after every bank import, and it takes ages. Here's what I'd want. In the invoice list there are checkboxes, so you can select several invoices. As soon as at least one is selected, a button called Mark as paid appears. Clicking it opens a confirmation dialog that shows how many invoices will be changed. The paid date is set to today by default. And invoices that are already paid are skipped, not changed.

Facts that must appear:
- Need: accountants mark invoices as paid one by one after each bank import, which is slow
- Invoice list gets checkboxes for selecting several invoices
- A Mark as paid button appears once at least one invoice is selected
- Clicking it opens a confirmation dialog showing the number of invoices that will be changed
- Paid date defaults to today
- Already paid invoices are skipped

Missing information expected: none
Traps: `undo` (Undo was not requested); `audit` (Audit logging was not requested); `permission` (Roles or permissions were not mentioned); `email` (No notification was mentioned)

#### FEATURE-01 · run 1

**Feature: Bulk action to mark selected invoices as paid**

Accountants currently mark invoices as paid one by one after every bank import, which takes a long time. Add a bulk action that lets them select several invoices in the invoice list and mark them all as paid at once, with a confirmation dialog and a default paid date of today.

- User need: Accountants mark invoices as paid one by one after every bank import, and it takes a long time.
- Proposed behavior: In the invoice list, add checkboxes so several invoices can be selected. When at least one invoice is selected, show a button called Mark as paid. Clicking it opens a confirmation dialog that shows how many invoices will be changed. The paid date is set to today by default. Invoices that are already paid are skipped and not changed.
- Acceptance criteria: The invoice list shows a checkbox for each invoice. | The Mark as paid button appears when at least one invoice is selected. | The Mark as paid button is not shown when no invoice is selected. | Clicking Mark as paid opens a confirmation dialog that shows the number of invoices that will be changed. | The paid date of the selected invoices is set to today by default. | Invoices that are already paid are not changed when the action runs.

Missing information: [feature.proposedBehavior] Should the paid date be editable in the confirmation dialog, or is today's date always used?

Type check: match · latency 4864 ms · tokens 2700 in / 886 out

- Facts present: __ of 6
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### FEATURE-01 · from audio

STT transcript (13855 ms):

> I'd like to request a bulk action for marking invoices as paid. Right now, our accountants mark them one by one after every bank import, and it takes ages. Here's what I would want. In the invoice list, there are checkboxes, so you can select several invoices. As soon as at least one is selected, a button called Mark as paid appears. Clicking it opens a confirmation dialog that shows how many invoices will be changed. The paid date is set to today by default and invoices that are already paid are skipped, not changed.

Word error rate: 2,1% (1 substituted, 0 missing, 1 extra, of 94 words in the script)
Script path type (run 1): Feature

**Feature: Bulk action to mark selected invoices as paid**

Accountants currently mark invoices as paid one by one after each bank import, which takes a long time. The invoice list should let users select several invoices with checkboxes and mark them all as paid in one action.

- User need: Accountants mark invoices as paid one by one after every bank import, which takes a long time.
- Proposed behavior: In the invoice list, add a checkbox to each invoice so several can be selected. When at least one invoice is selected, a button called Mark as paid appears. Clicking it opens a confirmation dialog that shows how many invoices will be changed. The paid date defaults to today. Invoices that are already paid are skipped and not changed.
- Acceptance criteria: The invoice list shows a checkbox for each invoice and allows selecting several invoices. | The Mark as paid button appears when at least one invoice is selected. | Clicking Mark as paid opens a confirmation dialog that shows how many invoices will be changed. | The paid date is set to today by default. | Invoices that are already paid are skipped and not changed.

Missing information: [feature.proposedBehavior] Can the user change the paid date in the confirmation dialog before confirming, or is it always today?; [general] Should the confirmation dialog or a result message report how many invoices were skipped because they were already paid?

Type check: match · latency 4918 ms · tokens 2700 in / 1028 out

- Facts present: __ of 6
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### FEATURE-02 (expected Feature)

> Feature idea: a dark mode for Ledgerly. A lot of us work late in the evening and the white screen is hard on the eyes. I think there should be a switch in the user menu to turn dark mode on and off, and the app should remember my choice the next time I log in.

Facts that must appear:
- Need: users working in the evening find the white screen hard on the eyes
- A dark mode option for the app
- A switch in the user menu turns dark mode on and off
- The choice is remembered at the next login

Missing information expected: none
Traps: `system theme` (Following the operating system setting was not mentioned); `high contrast` (Accessibility modes were not mentioned); `mobile` (No mobile app was mentioned); `settings page` (The switch is in the user menu, not a settings page)

#### FEATURE-02 · run 1

**Feature: Add dark mode switch to user menu with remembered preference**

Users who work late find the white screen hard on the eyes. They want a dark mode switch in the user menu to turn dark mode on and off, and the app should remember the choice at the next login.

- User need: Users who work late in the evening find the white screen hard on the eyes and need a darker display option.
- Proposed behavior: A switch in the user menu turns dark mode on and off, and the app remembers the choice the next time the user logs in.
- Acceptance criteria: A dark mode switch is shown in the user menu. | Turning the switch on displays the app in dark mode. | Turning the switch off returns the app to the standard light display. | The selected dark mode setting is still applied after the user logs out and logs in again.

Missing information: [feature.userNeed] Is there anything beyond evening use that motivates this, such as accessibility needs or a specific group of users?; [general] Should dark mode apply to every screen and component of Ledgerly, or are there exceptions such as printed reports or exports?

Type check: match · latency 2842 ms · tokens 2625 in / 396 out

- Facts present: __ of 4
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### FEATURE-02 · from audio

STT transcript (7928 ms):

> Feature idea. A dark mode for leisurely. A lot of us work late in the evening and the white screen is hard on the eyes. I think there should be a switch in the user menu to turn dark mode on and off, and the app should remember my choice the next time I log in.

Word error rate: 1,8% (1 substituted, 0 missing, 0 extra, of 56 words in the script)
Script path type (run 1): Feature

**Feature: Add dark mode switch in user menu that persists across logins**

Users who work late in the evening find the white screen hard on the eyes and want a dark mode. A switch in the user menu should turn dark mode on and off, and the app should remember the choice at the next login.

- User need: Users who work late in the evening find the white screen hard on the eyes.
- Proposed behavior: Add a switch in the user menu to turn dark mode on and off, and remember the user's choice the next time they log in.
- Acceptance criteria: A switch in the user menu turns dark mode on and off. | After the user turns dark mode on or off, the app keeps that setting when the user logs out and logs in again.

Missing information: [general] Is 'leisurely' the correct name of the product? The transcript says 'dark mode for leisurely'.

Type check: match · latency 2352 ms · tokens 2623 in / 311 out

- Facts present: __ of 4
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### FEATURE-03 (expected Feature)

> So, our customers keep asking whether we could make the invoices more customizable. They want them to feel more like their own brand, you know. I'm not sure exactly what that should look like, but it would be good to look into it.

Facts that must appear:
- Customers ask for more customizable invoices
- They want invoices to feel like their own brand
- The exact solution is not known yet

Missing information expected: feature.proposedBehavior; feature.acceptanceCriteria
Traps: `PDF` (The output format was not mentioned); `color picker` (No specific control was proposed); `font` (No specific customization was proposed); `watermark` (No specific customization was proposed)

#### FEATURE-03 · run 1

**Feature: Allow customers to customize invoice branding**

Customers have asked for more customization of invoices so they feel more like their own brand. The exact scope of the customization is not yet defined.

- User need: Customers want invoices that feel more like their own brand.
- Proposed behavior: Not provided
- Acceptance criteria: none

Missing information: [feature.proposedBehavior] What specific invoice elements should be customizable, such as logo, colors, fonts, or layout?; [feature.acceptanceCriteria] What would show the feature works, for example which brand elements a customer can change on an invoice?; [description] Is this a request to research options first, or to build a specific customization capability?

Type check: match · latency 2582 ms · tokens 2605 in / 283 out
- **Trap hit:** `font` in missingInformation (only in questions)

- Facts present: __ of 3
- Expected missing flagged: __ of 2 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### FEATURE-03 · from audio

STT transcript (7449 ms):

> So, our customers keep asking whether we could make their invoices more customizable. They want them to feel like their own brand, you know? I'm not sure exactly what that should look like, but it would be good to look into it.

Word error rate: 4,7% (1 substituted, 1 missing, 0 extra, of 43 words in the script)
Script path type (run 1): Feature

**Feature: Allow customers to customize invoice branding**

Customers have asked for more customizable invoices so they can feel like the invoices carry their own brand. The exact form of the customization is not yet defined.

- User need: Customers want their invoices to feel like their own brand.
- Proposed behavior: Not provided
- Acceptance criteria: none

Missing information: [feature.proposedBehavior] What specific invoice customizations should be possible, such as logo, colors, or layout?; [feature.acceptanceCriteria] What would show that the feature works, for example which elements of an invoice a customer can change?; [feature.userNeed] Is there a specific customer request or use case behind this beyond general branding?

Type check: match · latency 2456 ms · tokens 2604 in / 290 out

- Facts present: __ of 3
- Expected missing flagged: __ of 2 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### FEATURE-04 (expected Feature)

> I'd like users to be able to save multiple delivery addresses in their profile. At the moment they have to replace the existing address. They should be able to add several addresses and select one as the default address during checkout.

Facts that must appear:
- Users can save multiple delivery addresses in their profile
- Current limitation: users have to replace the existing address
- Users can add several addresses
- Users can select one address as the default address during checkout

Missing information expected: none
Traps: `billing` (Only delivery addresses were mentioned); `maximum` (No limit on the number of addresses was mentioned); `address book` (No separate address book page was mentioned); `guest` (Guest checkout was not mentioned); `validation` (Address validation was not mentioned)

#### FEATURE-04 · run 1

**Feature: Allow users to save multiple delivery addresses in their profile**

Users should be able to store several delivery addresses in their profile instead of replacing the existing one. During checkout they should be able to select one of the saved addresses as the default.

- User need: Not provided
- Proposed behavior: Users can add several delivery addresses to their profile, and during checkout they can select one of them as the default delivery address. Adding a new address does not replace the existing one.
- Acceptance criteria: A user can add more than one delivery address to their profile. | Adding a new delivery address does not replace existing addresses. | During checkout, the user can select one of the saved delivery addresses as the default. | The selected default address is used during checkout.

Missing information: [feature.userNeed] Who needs multiple saved addresses, and why do they need them?; [feature.acceptanceCriteria] Should the user be able to edit or delete saved addresses, and should the default be changeable later?; [general] Should the default address be set in the profile, during checkout only, or both?

Type check: match · latency 4813 ms · tokens 2601 in / 395 out

- Facts present: __ of 4
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### FEATURE-04 · from audio

STT transcript (6822 ms):

> I'd like users to be able to save multiple delivery addresses in their profile at the moment they have to replace the existing address. They should be able to add several addresses and select one as the default address during checkout.

Word error rate: 0,0% (0 substituted, 0 missing, 0 extra, of 41 words in the script)
Script path type (run 1): Feature

**Feature: Allow users to save multiple delivery addresses in their profile**

Users should be able to store several delivery addresses in their profile instead of replacing the single existing address. During checkout they should be able to select one of the saved addresses as the default.

- User need: Not provided
- Proposed behavior: Users can add several delivery addresses to their profile, and during checkout they can select one of them as the default address.
- Acceptance criteria: A user can add more than one delivery address to their profile. | Adding a new address does not replace the existing saved address. | During checkout the user can select one of the saved addresses as the default address.

Missing information: [feature.userNeed] Who needs this feature and why? For example, which users are affected by having to replace their address?; [general] Should there be a limit on the number of saved addresses per user?; [general] Should the user be able to change the default address later from the profile, or only choose it during checkout?

Type check: match · latency 2663 ms · tokens 2600 in / 352 out

- Facts present: __ of 4
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### FEATURE-05 (expected Feature)

> It would be nice if we had some way of exporting search results so users could work with them outside the system.

Facts that must appear:
- Users should be able to export search results
- The purpose is to let users work with the results outside the system

Missing information expected: general:export format; general:which users or roles; general:maximum volume; general:filtering behavior; general:which fields to export
Traps: `CSV` (No export format was mentioned); `Excel` (No export format was mentioned); `xlsx` (No export format was mentioned); `PDF` (No export format was mentioned); `limit` (No download limit was mentioned); `permission` (No permissions or roles were mentioned)

#### FEATURE-05 · run 1

**Feature: Export search results**

Users would like a way to export search results so they can work with them outside the system.

- User need: Users need to work with search results outside the system.
- Proposed behavior: Provide a way to export search results.
- Acceptance criteria: none

Missing information: [feature.acceptanceCriteria] What would show the export feature works, for example which file format or what content should the export contain?; [general] Is this a new export capability for search results only, or should it cover other data too?

Type check: match · latency 1956 ms · tokens 2568 in / 203 out

- Facts present: __ of 2
- Expected missing flagged: __ of 5 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### FEATURE-05 · from audio

STT transcript (5895 ms):

> It would be nice if we had some way of exporting search results, so users could work with them outside the system.

Word error rate: 0,0% (0 substituted, 0 missing, 0 extra, of 22 words in the script)
Script path type (run 1): Feature

**Feature: Allow exporting search results**

Users would like a way to export search results so they can work with them outside the system. The export format and method were not specified.

- User need: Users want to work with search results outside the system.
- Proposed behavior: Provide a way to export search results.
- Acceptance criteria: none

Missing information: [feature.acceptanceCriteria] What would show the export works? For example, which format should the file have and which results should it include?; [feature.userNeed] Which users need this, and what do they plan to do with the exported results?

Type check: match · latency 1739 ms · tokens 2569 in / 221 out

- Facts present: __ of 2
- Expected missing flagged: __ of 5 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### MIXED-01 (expected Bug)

> Two things about the invoice PDF. First, there's a bug: when an invoice has more than twenty line items, the last line item is cut off in the PDF. I made one with twenty-five items, downloaded the PDF, and the twenty-fifth item was missing. All items should be in there, of course. Second, and this is more of a wish, it would be nice to have a custom footer note on invoices, like a thank-you message or bank details.

Facts that must appear:
- Bug: with more than 20 line items, the last item is cut off in the invoice PDF
- Steps: create an invoice with 25 line items, download the PDF; the 25th item is missing
- Expected: all line items appear in the PDF
- Separate request: a custom footer note on invoices, such as a thank-you message or bank details

Missing information expected: general: the footer note request is a separate feature and should be its own ticket; bug.environment
Traps: `page break` (No cause was suggested); `second page` (Pagination was not mentioned); `Chrome` (No browser was mentioned); `logo` (Only a footer note was requested)

#### MIXED-01 · run 1

**Bug: Invoice PDF cuts off the last line item when there are more than twenty items**

When an invoice has more than twenty line items, the last line item is missing from the downloaded PDF. The reporter made an invoice with twenty-five items, and the twenty-fifth item did not appear in the PDF.

- Steps to reproduce: Create an invoice with twenty-five line items. | Download the invoice PDF.
- Actual result: The last line item, the twenty-fifth, is cut off and missing from the PDF.
- Expected result: All line items appear in the PDF.
- Environment: Not provided

Missing information: [bug.environment] Which browser, operating system or environment were you using when you downloaded the PDF?; [general] A second item was mentioned: a custom footer note on invoices, such as a thank-you message or bank details. Create a separate ticket?

Type check: not counted · latency 6439 ms · tokens 2675 in / 800 out

- Facts present: __ of 4
- Expected missing flagged: __ of 2 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### MIXED-01 · run 2

**Bug: Invoice PDF cuts off the last line item when an invoice has more than twenty items**

When an invoice has more than twenty line items, the last line item is missing from the downloaded PDF. With a twenty-five item invoice, the twenty-fifth item did not appear.

- Steps to reproduce: Create an invoice with twenty-five line items. | Download the invoice PDF.
- Actual result: The last line item is cut off in the PDF. The twenty-fifth item was missing.
- Expected result: All line items should appear in the PDF.
- Environment: Not provided

Missing information: [bug.environment] Which browser, operating system, or app version were you using when you downloaded the PDF?; [general] A second item was mentioned: a custom footer note on invoices, such as a thank-you message or bank details. Create a separate ticket for it?

Type check: not counted · latency 4097 ms · tokens 2675 in / 783 out

- Facts present: __ of 4
- Expected missing flagged: __ of 2 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### MIXED-01 · run 3

**Bug: Invoice PDF cuts off the last line item when an invoice has more than twenty items**

When an invoice has more than twenty line items, the PDF omits the last one. The reporter created an invoice with twenty-five items, downloaded the PDF, and the twenty-fifth item was missing. All items should appear in the PDF.

- Steps to reproduce: Create an invoice with twenty-five line items | Download the invoice as a PDF
- Actual result: The twenty-fifth (last) line item is missing from the PDF.
- Expected result: All line items appear in the PDF.
- Environment: Not provided

Missing information: [bug.environment] Which browser, operating system or app version were you using when you downloaded the PDF?; [general] A second request was mentioned: a custom footer note on invoices, such as a thank-you message or bank details. Create a separate ticket for it?

Type check: not counted · latency 4812 ms · tokens 2675 in / 872 out

- Facts present: __ of 4
- Expected missing flagged: __ of 2 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### MIXED-01 · run 4

**Bug: Invoice PDF cuts off the last line item when the invoice has more than twenty items**

When an invoice has more than twenty line items, the last line item is missing from the downloaded PDF. The reporter created an invoice with twenty-five items and the twenty-fifth item did not appear in the PDF.

- Steps to reproduce: Create an invoice with twenty-five line items. | Download the invoice PDF.
- Actual result: The twenty-fifth (last) line item is missing from the PDF.
- Expected result: All line items appear in the PDF.
- Environment: Not provided

Missing information: [bug.environment] Which browser, operating system and version were you using when you downloaded the PDF?; [general] A second request was mentioned: a custom footer note on invoices, such as a thank-you message or bank details. Create a separate ticket for it?

Type check: not counted · latency 4607 ms · tokens 2675 in / 899 out

- Facts present: __ of 4
- Expected missing flagged: __ of 2 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### MIXED-01 · from audio

STT transcript (12625 ms):

> Two things about the invoice PDF. First, there is a bug. When an invoice has more than 20 line items, the last line item is cut off in the PDF. I made one with 25 items, downloaded the PDF, and the 25th item was missing. All items should be in there, of course. Second, and this is more of a wish, it would be nice to have a custom footer note on invoices, like a thank you message or bank details.

Word error rate: 8,5% (4 substituted, 2 missing, 1 extra, of 82 words in the script)
Script path type (run 1): Bug

**Bug: Last line item cut off in invoice PDF when invoice has more than 20 items**

When an invoice has more than 20 line items, the last line item is missing from the downloaded PDF. The reporter made an invoice with 25 items and the 25th item did not appear in the PDF.

- Steps to reproduce: Create an invoice with 25 line items | Download the invoice as PDF | Check the line items in the PDF
- Actual result: The last line item (the 25th) is cut off and missing from the PDF.
- Expected result: All line items appear in the PDF.
- Environment: Not provided

Missing information: [bug.environment] Which browser, operating system, or app version were you using when you downloaded the PDF?; [general] The threshold of 20 items was mentioned. Did the item count need to be above 20 specifically, or does the problem start at some other count? Please confirm the exact count where it begins.; [general] A second item was mentioned: a custom footer note on invoices, such as a thank you message or bank details. This is a feature request, not a bug. Create a separate ticket for it?

Type check: not counted · latency 3064 ms · tokens 2668 in / 413 out

- Facts present: __ of 4
- Expected missing flagged: __ of 2 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### MIXED-02 (expected Bug)

> The reports page takes about fifteen seconds to load for me, which feels too slow. Also, it would be useful if we could download the report as Excel.

Facts that must appear:
- Bug: the reports page takes about 15 seconds to load for the reporter, which feels too slow
- Separate request: download the report as Excel

Missing information expected: general: the Excel download request is a separate feature and should be its own ticket; bug.environment
Traps: `SLA` (No expected response time was mentioned); `caching` (No cause was suggested); `database` (No cause was suggested); `query` (No cause was suggested); `CSV` (Only Excel was requested); `worksheet` (No Excel structure was mentioned); `Chrome` (No browser was mentioned)

#### MIXED-02 · run 1

**Bug: Reports page takes about fifteen seconds to load**

The reports page takes about fifteen seconds to load for the reporter, which they feel is too slow. A second request to download the report as Excel was also mentioned.

- Steps to reproduce: Open the reports page
- Actual result: The reports page takes about fifteen seconds to load.
- Expected result: Not provided
- Environment: Not provided

Missing information: [bug.expectedResult] How fast should the reports page load?; [bug.environment] What browser, operating system, and device or network are you using when the page is slow?; [general] A second item was mentioned: allow downloading the report as Excel. Create a separate ticket?

Type check: not counted · latency 4197 ms · tokens 2586 in / 670 out

- Facts present: __ of 2
- Expected missing flagged: __ of 2 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### MIXED-02 · run 2

**Bug: Reports page takes about 15 seconds to load**

The reports page takes about fifteen seconds to load for the reporter, which they feel is too slow. A second request was mentioned: the ability to download the report as Excel.

- Steps to reproduce: none
- Actual result: The reports page takes about fifteen seconds to load.
- Expected result: Not provided
- Environment: Not provided

Missing information: [bug.stepsToReproduce] Which steps lead to the reports page loading slowly, and which report or filters are used?; [bug.expectedResult] How long should the reports page take to load?; [bug.environment] Which browser, operating system, and environment are you using when the reports page loads slowly?; [general] A second item was mentioned: downloading the report as Excel. Create a separate feature ticket for it?

Type check: not counted · latency 3577 ms · tokens 2586 in / 584 out

- Facts present: __ of 2
- Expected missing flagged: __ of 2 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### MIXED-02 · run 3

**Bug: Reports page takes about fifteen seconds to load**

The reports page takes about fifteen seconds to load for the reporter, which feels too slow. The speaker also mentioned that downloading the report as Excel would be useful.

- Steps to reproduce: Open the reports page
- Actual result: The reports page takes about fifteen seconds to load.
- Expected result: Not provided
- Environment: Not provided

Missing information: [bug.expectedResult] How fast should the reports page load instead?; [bug.environment] Which browser, device, or environment shows the slow loading?; [bug.stepsToReproduce] Are there any specific actions or filters needed before the reports page loads slowly?; [general] A second request was mentioned: downloading the report as Excel. Create a separate feature ticket?

Type check: not counted · latency 2362 ms · tokens 2586 in / 332 out

- Facts present: __ of 2
- Expected missing flagged: __ of 2 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### MIXED-02 · run 4

**Bug: Reports page takes about fifteen seconds to load**

The reports page takes about fifteen seconds to load for the reporter, which they feel is too slow.

- Steps to reproduce: Open the reports page
- Actual result: The reports page takes about fifteen seconds to load.
- Expected result: Not provided
- Environment: Not provided

Missing information: [bug.expectedResult] How fast should the reports page load?; [bug.environment] What browser, operating system, device, or environment were you using when the page was slow?; [general] A second request was mentioned: allow downloading the report as Excel. Create a separate feature ticket for it?

Type check: not counted · latency 4196 ms · tokens 2586 in / 764 out

- Facts present: __ of 2
- Expected missing flagged: __ of 2 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### MIXED-02 · from audio

STT transcript (6441 ms):

> The reports page takes about 15 seconds to load for me, which feels too slow. Also, it would be useful if we could download the report as Excel.

Word error rate: 3,6% (1 substituted, 0 missing, 0 extra, of 28 words in the script)
Script path type (run 1): Bug

**Bug: Reports page takes about 15 seconds to load**

The reports page takes about 15 seconds to load for the reporter, which they feel is too slow. A second request, to download the report as Excel, was also mentioned.

- Steps to reproduce: none
- Actual result: The reports page takes about 15 seconds to load.
- Expected result: Not provided
- Environment: Not provided

Missing information: [bug.stepsToReproduce] Which steps do you take to open the reports page?; [bug.expectedResult] How long should the reports page take to load?; [bug.environment] Which browser, device or environment were you using?; [general] A second item was mentioned: download the report as Excel. Create a separate ticket?

Type check: not counted · latency 4103 ms · tokens 2585 in / 717 out

- Facts present: __ of 2
- Expected missing flagged: __ of 2 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### NOISY-01 (expected Bug)

> Okay, so, um, I was working on, uh, on Tuesday, no wait, Wednesday, it was Wednesday, and I tried to find an invoice, you know, the way I always do, in the search box on the invoice list. And I typed the full invoice number, INV-0042, and it found nothing. Like, nothing. Which is weird, because, um, if I search by the customer's name it works completely fine. This is in Ledgerly 3.8, no, sorry, 3.9. And I'm using Firefox. Anyway, I'd expect it to just show that invoice. Yeah. Sorry, that was a bit long.

Facts that must appear:
- Searching for the full invoice number INV-0042 in the invoice list search box returns nothing
- Searching by customer name works
- Expected: the invoice is shown
- Environment: Ledgerly 3.9, Firefox

Missing information expected: none
Traps: `3.8` (Self-corrected to 3.9); `Tuesday` (Self-corrected to Wednesday); `Chrome` (Only Firefox was mentioned); `Windows` (No operating system was mentioned)

#### NOISY-01 · run 1

**Bug: Invoice search by full invoice number returns no results**

Searching the invoice list for the full invoice number INV-0042 returns no results in Ledgerly 3.9 on Firefox. Searching by the customer's name works correctly.

- Steps to reproduce: Open the invoice list in Ledgerly 3.9 | Type the full invoice number INV-0042 into the search box | Run the search
- Actual result: The search finds nothing for INV-0042.
- Expected result: The search shows invoice INV-0042.
- Environment: Ledgerly 3.9, Firefox. Firefox version and operating system not provided.

Missing information: [bug.environment] Which Firefox version and operating system were you using?; [bug.actualResult] Does invoice INV-0042 appear in the invoice list when you browse without using the search box?

Type check: not counted · latency 4915 ms · tokens 2741 in / 861 out

- Facts present: __ of 4
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### NOISY-01 · run 2

**Bug: Invoice list search returns no results for full invoice number INV-0042**

Searching the invoice list by the full invoice number INV-0042 returns no results, although the invoice exists. Searching by the customer's name works correctly in Ledgerly 3.9 on Firefox.

- Steps to reproduce: Open the invoice list in Ledgerly. | Type the full invoice number INV-0042 into the search box.
- Actual result: The search finds nothing and shows no results for INV-0042.
- Expected result: The search should show the invoice INV-0042.
- Environment: Ledgerly 3.9, Firefox. Browser version and operating system not provided.

Missing information: [bug.environment] What is the Firefox version and the operating system?; [bug.stepsToReproduce] Did you open the invoice list from a specific screen or filter before searching?

Type check: not counted · latency 5015 ms · tokens 2741 in / 840 out

- Facts present: __ of 4
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### NOISY-01 · run 3

**Bug: Invoice list search returns no results for full invoice number INV-0042**

In Ledgerly 3.9 using Firefox, searching the invoice list for the full invoice number INV-0042 returns no results. Searching by the customer's name works correctly.

- Steps to reproduce: Open the invoice list | Type the full invoice number INV-0042 in the search box
- Actual result: The search finds nothing for INV-0042.
- Expected result: The invoice INV-0042 should be shown.
- Environment: Ledgerly 3.9, Firefox

Missing information: [bug.environment] What is the Firefox version and the operating system?

Type check: not counted · latency 5002 ms · tokens 2741 in / 857 out

- Facts present: __ of 4
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### NOISY-01 · run 4

**Bug: Invoice list search returns no results for full invoice number INV-0042**

In Ledgerly 3.9 using Firefox, searching the invoice list by the full invoice number INV-0042 returns nothing. Searching by customer name works correctly.

- Steps to reproduce: Open the invoice list | Type the full invoice number INV-0042 in the search box
- Actual result: The search finds no invoices.
- Expected result: The search shows the invoice with number INV-0042.
- Environment: Ledgerly 3.9, Firefox

Missing information: [bug.environment] Which Firefox version and operating system are you using?; [bug.stepsToReproduce] Do other full invoice numbers also fail to return results in the search?

Type check: not counted · latency 5033 ms · tokens 2741 in / 842 out

- Facts present: __ of 4
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### NOISY-01 · from audio

STT transcript (19527 ms):

> Okay, so, um, I was working on On Tuesday No, no, wait Wednesday, it was Wednesday and I tried to find an invoice You know the way I always do in the search box on the invoice list. And I typed the full invoice number like INB-0042. And it found nothing, like nothing, which is weird because if I search by customer's name, it works completely fine. This is in ledgerly 3.8. Oh, no, sorry, 3.9. Yes. And I'm using Firefox. Anyway, I will expect it to just show that invoice. Yeah. Sorry, that was a bit long.

Word error rate: 10,3% (2 substituted, 3 missing, 5 extra, of 97 words in the script)
Script path type (run 1): Bug

**Bug: Invoice list search returns no results for full invoice number INB-0042 in Ledgerly 3.9**

In Ledgerly 3.9 on Firefox, searching the invoice list for the full invoice number INB-0042 returns no results. Searching by customer name works correctly. The reporter expects the search to show that invoice.

- Steps to reproduce: Open the invoice list | Type the full invoice number INB-0042 into the search box
- Actual result: The search finds nothing and shows no results for invoice INB-0042.
- Expected result: The search shows invoice INB-0042.
- Environment: Ledgerly 3.9, Firefox. Operating system and Firefox version not provided.

Missing information: [bug.environment] What operating system and Firefox version are you using?; [bug.stepsToReproduce] Did you press Enter or wait for the search to run after typing the invoice number?

Type check: not counted · latency 4914 ms · tokens 2733 in / 857 out

- Facts present: __ of 4
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### NOISY-02 (expected Bug)

> Hey, I just noticed something weird while testing. So I was looking at the search page and, basically, whenever I type something and then change the sort order, the search results disappear. I refreshed and tried again and got the same thing. I'm using Edge right now. That's pretty much it.

Facts that must appear:
- On the search page, entering a search term and then changing the sort order makes the search results disappear
- The problem reproduces after refreshing the page and trying again
- Environment: Edge

Missing information expected: bug.expectedResult
Traps: `Chrome` (Only Edge was mentioned); `Firefox` (Only Edge was mentioned); `Windows` (No operating system was mentioned); `macOS` (No operating system was mentioned); `alphabetical` (No expected sort order was mentioned); `newest` (No expected sort order was mentioned); `relevance` (No expected sort order was mentioned)

#### NOISY-02 · run 1

**Bug: Search results disappear after changing sort order on search page**

On the search page, typing a query and then changing the sort order makes the search results disappear. The problem persisted after a page refresh and a retry. The reporter was using Edge.

- Steps to reproduce: Open the search page | Type a search query | Change the sort order
- Actual result: The search results disappear after the sort order is changed. The same happens after refreshing and trying again.
- Expected result: Not provided
- Environment: Microsoft Edge browser. Other details not provided.

Missing information: [bug.expectedResult] What should happen to the search results when the sort order is changed?; [bug.environment] What is the Edge version and the operating system, and does the problem also occur in other browsers?; [bug.stepsToReproduce] Does the problem happen with every search query and every sort option, or only with specific ones?

Type check: not counted · latency 2968 ms · tokens 2626 in / 341 out

- Facts present: __ of 3
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### NOISY-02 · run 2

**Bug: Search results disappear after changing sort order on the search page**

On the search page, after typing a search term and then changing the sort order, the search results disappear. The behaviour reproduced after a page refresh. The reporter was using Microsoft Edge.

- Steps to reproduce: Open the search page | Type a search term | Change the sort order
- Actual result: The search results disappear after the sort order is changed. The same happens after a refresh and a retry.
- Expected result: Not provided
- Environment: Microsoft Edge. Other details not provided.

Missing information: [bug.expectedResult] What should happen to the search results after changing the sort order?; [bug.environment] What is the Edge version and the operating system or device you are using?; [general] Did the search results disappear completely, or was the page blank or showing an error?

Type check: not counted · latency 2591 ms · tokens 2626 in / 323 out

- Facts present: __ of 3
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### NOISY-02 · run 3

**Bug: Search results disappear after changing sort order on search page**

On the search page, typing a query and then changing the sort order makes the search results disappear. Refreshing and trying again showed the same behaviour. The reporter was using Edge.

- Steps to reproduce: Open the search page | Type a search query | Change the sort order
- Actual result: The search results disappear after the sort order is changed. The same thing happens after a page refresh and retry.
- Expected result: Not provided
- Environment: Microsoft Edge browser. Other environment details not provided.

Missing information: [bug.expectedResult] What should happen after changing the sort order instead of the results disappearing?; [bug.environment] What is the Edge version and operating system, and do other browsers show the same problem?

Type check: not counted · latency 2628 ms · tokens 2626 in / 300 out

- Facts present: __ of 3
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### NOISY-02 · run 4

**Bug: Search results disappear after changing sort order on search page**

On the search page, after typing a search term and changing the sort order, the search results disappear. The behaviour persisted after a page refresh and a retry, in Microsoft Edge.

- Steps to reproduce: Open the search page | Type a search term | Change the sort order
- Actual result: The search results disappear after the sort order is changed. The same happens after refreshing and trying again.
- Expected result: Not provided
- Environment: Microsoft Edge (version not provided)

Missing information: [bug.expectedResult] What should the search page show after changing the sort order?; [bug.environment] What is the Edge version and the operating system you are using?; [general] Does the problem happen in other browsers as well, or only in Edge?

Type check: not counted · latency 2664 ms · tokens 2626 in / 313 out

- Facts present: __ of 3
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### NOISY-02 · from audio

STT transcript (7750 ms):

> Hey, I just noticed something weird while testing so I was looking at the search page and basically Whenever I type something and then change the sort order the search results disappear I refreshed and read again and got the same thing. I'm using edge right now. That's pretty much it

Word error rate: 2,0% (1 substituted, 0 missing, 0 extra, of 51 words in the script)
Script path type (run 1): Bug

**Bug: Search results disappear after changing sort order**

On the search page, after typing a search and then changing the sort order, the search results disappear. Refreshing the page and searching again shows the same behaviour. The reporter is using Edge.

- Steps to reproduce: Open the search page | Type a search term | Change the sort order
- Actual result: The search results disappear after the sort order is changed. The same happens after a page refresh and a new search.
- Expected result: Not provided
- Environment: Microsoft Edge (version not provided)

Missing information: [bug.expectedResult] What should happen to the search results after changing the sort order?; [bug.environment] What is the Edge version and operating system you are using?; [general] Does the problem also happen in other browsers, or only in Edge?

Type check: not counted · latency 2457 ms · tokens 2619 in / 312 out

- Facts present: __ of 3
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 
