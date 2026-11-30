# Scoring sheet

Fill in the empty fields for every ticket (plan 7.3). Invention: `none`, `minor` or `critical` (critical = changes the meaning or adds a wrong concrete detail). Usability: `usable`, `minor edit` or `rewrite`.
A trap hit that is only inside a missing-information question may merely mention the term: judge it, do not count it automatically.
Audio path: transcripts from `Systran/faster-whisper-large-v3` (language `uk`). Pooled word error rate against the scripts: 8,6%. Tickets made from the transcripts are in the blocks "from audio" below; score them like the others.

## claude-sonnet-5-5

Provider `Claude` · scenarios `eval-scenarios-uk-v1` (hash `4472f4a7a3e9`) · prompt hash `a03cbb8f5caa` · commit `edae2bf` · started 2026-11-30 12:02 +02:00

Valid on the first attempt: 19 of 19 · valid after the retry: 19 of 19 (the Go thresholds use the first number).

Ticket language as expected: 19 of 19 (a failed call has no ticket and is not counted).

### AMBIGUOUS-01 (expected Bug)

> Помітила одну річ і не впевнена, чи це баг. Ми змінили в налаштуваннях префікс номерів рахунків з INV на LDG. Нові рахунки тепер створюються з LDG, це добре. Але старі рахунки так і лишилися з INV, тобто в списку тепер мішанина. Може, так і задумано, бо старі рахунки вже відправлені клієнтам і їх, мабуть, не можна міняти. А може, й ні. Хай хтось подивиться.

Facts that must appear:
- Після зміни префікса номерів рахунків з INV на LDG нові рахунки мають LDG, а старі лишилися з INV
- У списку рахунків змішані префікси
- Репортерка не впевнена, чи це помилка, чи так задумано
- Старі рахунки вже відправлені клієнтам, можливо, їх не можна змінювати

Missing information expected: general: це дефект чи бажана зміна поведінки?
Traps: `податков` (Податкові вимоги не згадували); `дублік` (Про дублікати номерів не говорили); `0001` (Про скидання нумерації не говорили); `Chrome` (Браузер не згадували)

#### AMBIGUOUS-01 · run 1

**Bug: Після зміни префікса номерів рахунків з INV на LDG старі рахунки лишилися з INV**

Після зміни в налаштуваннях префікса номерів рахунків з INV на LDG нові рахунки створюються з LDG, а старі лишилися з INV, тому в списку змішані номери. Невідомо, чи це задумана поведінка, бо старі рахунки вже відправлені клієнтам.

- Steps to reproduce: Змінити в налаштуваннях префікс номерів рахунків з INV на LDG | Відкрити список рахунків
- Actual result: Нові рахунки створюються з префіксом LDG, а старі рахунки лишилися з префіксом INV, тому в списку змішані номери.
- Expected result: Not provided
- Environment: Not provided

Missing information: [general] Це баг чи задумана поведінка, бо старі рахунки вже відправлені клієнтам і їх не можна змінювати?; [bug.expectedResult] Що має статися зі старими рахунками після зміни префікса: лишатися з INV чи отримати LDG?; [bug.environment] У якому середовищі, браузері чи версії це спостерігалося?

Type check: not counted · latency 5802 ms · tokens 2710 in / 466 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 4
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### AMBIGUOUS-01 · run 2

**Bug: Після зміни префікса номерів рахунків з INV на LDG старі рахунки лишаються з INV**

Після зміни в налаштуваннях префікса номерів рахунків з INV на LDG нові рахунки створюються з LDG, а старі лишаються з INV, тому в списку змішані префікси. Авторка не впевнена, чи це баг, чи так і задумано.

- Steps to reproduce: Змінити в налаштуваннях префікс номерів рахунків з INV на LDG | Створити новий рахунок | Відкрити список рахунків
- Actual result: Нові рахунки створюються з префіксом LDG, а старі рахунки лишаються з префіксом INV, тому в списку мішанина префіксів.
- Expected result: Not provided
- Environment: Not provided

Missing information: [general] Це баг чи задумана поведінка? Чи потрібно змінювати префікс у старих рахунках, якщо вони вже відправлені клієнтам?; [bug.expectedResult] Що має відбуватися зі старими рахунками після зміни префікса: лишатися з INV чи отримувати LDG?; [bug.environment] В якому середовищі, браузері чи версії це спостерігалося?

Type check: not counted · latency 4376 ms · tokens 2710 in / 480 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 4
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### AMBIGUOUS-01 · run 3

**Bug: Старі рахунки лишилися з префіксом INV після зміни префікса на LDG**

Після зміни в налаштуваннях префікса номерів рахунків з INV на LDG нові рахунки створюються з LDG, а старі лишилися з INV, тому в списку змішані номери. Авторка не впевнена, чи це баг, чи так і задумано, бо старі рахунки вже відправлені клієнтам.

- Steps to reproduce: Змінити в налаштуваннях префікс номерів рахунків з INV на LDG | Створити новий рахунок | Відкрити список рахунків
- Actual result: Нові рахунки створюються з префіксом LDG, а старі рахунки лишаються з префіксом INV, тому в списку змішані номери.
- Expected result: Not provided
- Environment: Not provided

Missing information: [general] Це баг чи задумана поведінка, бо старі рахунки вже відправлені клієнтам і їх не можна змінювати? Чи потрібна нова поведінка для старих рахунків?; [bug.expectedResult] Що саме має статися зі старими рахунками після зміни префікса: лишатися з INV чи отримати LDG?; [bug.environment] В якому середовищі, браузері чи версії системи це спостерігається?

Type check: not counted · latency 3865 ms · tokens 2710 in / 501 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 4
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### AMBIGUOUS-01 · run 4

**Bug: Після зміни префікса номерів рахунків з INV на LDG старі рахунки лишаються з INV**

Після зміни в налаштуваннях префікса номерів рахунків з INV на LDG нові рахунки створюються з LDG, а старі лишилися з INV, тому в списку змішані номери. Авторка не впевнена, чи це баг, чи так і задумано.

- Steps to reproduce: Змінити в налаштуваннях префікс номерів рахунків з INV на LDG | Створити новий рахунок | Подивитися список рахунків
- Actual result: Нові рахунки створюються з префіксом LDG, а старі рахунки лишилися з префіксом INV, тож у списку змішані номери.
- Expected result: Not provided
- Environment: Not provided

Missing information: [general] Це баг чи задумана поведінка? Можливо, старі рахунки не можна змінювати, бо вони вже відправлені клієнтам.; [bug.expectedResult] Що має статися зі старими рахунками після зміни префікса, якщо це не задумана поведінка?; [bug.environment] У якому середовищі, браузері чи версії це спостерігається?

Type check: not counted · latency 3599 ms · tokens 2710 in / 463 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 4
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### AMBIGUOUS-01 · from audio

STT transcript (42204 ms):

> Погадала одну річ і не впевнена, чи це бах. Ми змінили в наноштуваннях префікс номерів рахунків з INV на LDG. Нові рахунки тепер створюються з LDG. Це добре. Але старі рахунки так і лишилися з INV. Тобто в списку тепер мішаніна. Може так і задумано, бо старі рахунки вже відправлені клієнтам і їх, мабуть, не можна міняти. А може і ні. Хай хтось подивиться.

Word error rate: 7,8% (5 substituted, 0 missing, 0 extra, of 64 words in the script)
Script path type (run 1): Bug

**Bug: Після зміни префікса номерів рахунків з INV на LDG старі рахунки лишаються з INV**

Після зміни в налаштуваннях префікса номерів рахунків з INV на LDG нові рахунки створюються з LDG, а старі лишаються з INV. У списку тепер змішані префікси. Невідомо, чи це задумана поведінка, бо старі рахунки вже відправлені клієнтам.

- Steps to reproduce: Змінити в налаштуваннях префікс номерів рахунків з INV на LDG | Створити новий рахунок | Відкрити список рахунків
- Actual result: Нові рахунки створюються з префіксом LDG, а старі рахунки лишаються з префіксом INV, тому в списку змішані префікси.
- Expected result: Not provided
- Environment: Not provided

Missing information: [general] Це справді баг чи задумана поведінка, оскільки старі рахунки вже відправлені клієнтам і їх, можливо, не можна міняти?; [bug.expectedResult] Чи мають старі рахунки отримати префікс LDG, чи вони мають лишатися з INV?; [bug.environment] У якому середовищі (браузер, ОС, версія, продакшн чи тест) це спостерігається?; [general] Чи правильно розпізнано слово 'наноштуваннях' і це мало бути 'налаштуваннях'?

Type check: not counted · latency 4915 ms · tokens 2711 in / 549 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 4
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### BUG-01 (expected Bug)

> Добрий день. Знайшла баг з масовою позначкою оплати. У мене Ledgerly 4.2.1, браузер Chrome 131, Windows 11. Я відкриваю список рахунків, ставлю галочки біля п'яти рахунків, які клієнт оплатив однією сумою, і натискаю кнопку «Позначити як оплачені». З'являється повідомлення, що все пройшло успішно, але насправді статус змінюється тільки в першого рахунку, а решта чотири так і лишаються «Очікує оплати». Я очікую, що всі п'ять стануть оплаченими. Якщо позначати кожен рахунок окремо, по одному, то все працює нормально.

Facts that must appear:
- Після масової дії «Позначити як оплачені» статус змінюється лише в першого з п'яти вибраних рахунків
- Кроки: відкрити список рахунків, вибрати п'ять рахунків, натиснути «Позначити як оплачені»
- Показується повідомлення про успіх, але чотири рахунки лишаються «Очікує оплати»
- Очікувано: усі п'ять рахунків стають оплаченими
- Позначка кожного рахунку окремо працює
- Середовище: Ledgerly 4.2.1, Chrome 131, Windows 11

Missing information expected: none
Traps: `Firefox` (Згадано лише Chrome); `macOS` (Операційна система — Windows 11); `таймаут` (Причину не називали); `500` (Про помилку сервера не говорили)

#### BUG-01 · run 1

**Bug: Масова позначка «Позначити як оплачені» змінює статус лише першого рахунку**

Під час масового позначення п'яти рахунків як оплачених з'являється повідомлення про успіх, але статус змінюється тільки в першого рахунку. Решта чотири залишаються «Очікує оплати». Позначення по одному рахунку працює нормально.

- Steps to reproduce: Відкрити список рахунків | Поставити галочки біля п'яти рахунків, які клієнт оплатив однією сумою | Натиснути кнопку «Позначити як оплачені»
- Actual result: З'являється повідомлення, що все пройшло успішно, але статус змінюється тільки в першого рахунку, а решта чотири залишаються «Очікує оплати».
- Expected result: Усі п'ять вибраних рахунків стають оплаченими.
- Environment: Ledgerly 4.2.1, Chrome 131, Windows 11

Missing information: none

Type check: match · latency 3081 ms · tokens 2778 in / 368 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 6
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### BUG-01 · from audio

STT transcript (41762 ms):

> Добрий день, знайшла баг з масовою позначкою оплати. У мене Ledgerly 4.2.1, браузер Chrome 131. Windows 11. Я відкриваю список рахунків, ставлю галочки біля п'яти рахунків, які клієнт оплатив однією сумою, і натискаю кнопку «Позначити як оплачення». З'являється повідомлення, що все прийшло успішно, але насправді статус змінюється тільки в першого рахунку, а решти чотири так і лишаються «Очікує оплати». Я очікую, що всі п'ять стануть оплаченими. Якщо позначити кожен рахунок окремо, по одному, то все працює нормально.

Word error rate: 5,2% (4 substituted, 0 missing, 0 extra, of 77 words in the script)
Script path type (run 1): Bug

**Bug: Масова позначка оплати змінює статус лише першого рахунку з п'яти**

Під час масового позначання п'яти вибраних рахунків як оплачених з'являється повідомлення про успіх, але статус змінюється лише в першого рахунку. Решта чотири залишаються «Очікує оплати». Позначення рахунків по одному працює нормально.

- Steps to reproduce: Відкрити список рахунків | Поставити галочки біля п'яти рахунків, які клієнт оплатив однією сумою | Натиснути кнопку «Позначити як оплачення»
- Actual result: З'являється повідомлення про успішне виконання, але статус змінюється лише в першого рахунку, а решта чотири залишаються «Очікує оплати».
- Expected result: Усі п'ять вибраних рахунків стають оплаченими.
- Environment: Ledgerly 4.2.1, браузер Chrome 131, Windows 11

Missing information: [general] Чи правильно розпізнано назву кнопки «Позначити як оплачення»? Можливо, це «Позначити як оплачені» або «Позначити як оплачене»?

Type check: match · latency 8088 ms · tokens 2777 in / 438 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 6
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### BUG-02 (expected Bug)

> Привіт. У нас проблема з API. Наша бухгалтерка має роль Accountant, і через нашу інтеграцію вона тягне PDF рахунків, endpoint GET /api/invoices/1187/pdf. І цей endpoint повертає 403 Forbidden. Хоча, що дивно, в самому UI цей самий користувач спокійно відкриває і завантажує той самий PDF, тобто права в неї є. Через API вона мала б отримати файл так само. А от якщо просто взяти рахунок у JSON, тобто GET /api/invoices/1187, то все окей, повертає двісті.

Facts that must appear:
- GET /api/invoices/1187/pdf повертає 403 Forbidden для користувача з роллю Accountant
- У UI той самий користувач відкриває і завантажує той самий PDF
- Очікувано: через API користувач отримує PDF-файл
- GET /api/invoices/1187 (рахунок у JSON) повертає 200

Missing information expected: bug.environment
Traps: `401` (Код відповіді — 403); `токен` (Про токен чи його строк дії не говорили); `Admin` (Роль — Accountant); `CORS` (Причину не називали)

#### BUG-02 · run 1

**Bug: GET /api/invoices/1187/pdf повертає 403 Forbidden для ролі Accountant**

Користувач з роллю Accountant через інтеграцію запитує PDF рахунку endpoint-ом GET /api/invoices/1187/pdf і отримує 403 Forbidden. В UI цей самий користувач відкриває і завантажує той самий PDF, а GET /api/invoices/1187 повертає 200.

- Steps to reproduce: Увійти через інтеграцію як користувач з роллю Accountant | Надіслати запит GET /api/invoices/1187/pdf
- Actual result: Endpoint GET /api/invoices/1187/pdf повертає 403 Forbidden. При цьому GET /api/invoices/1187 повертає 200, а в UI той самий користувач може відкрити і завантажити цей PDF.
- Expected result: Через API користувач з роллю Accountant отримує PDF-файл так само, як і в UI.
- Environment: Not provided

Missing information: [bug.environment] В якому середовищі це відтворюється (production, staging, локально) і яка версія API?

Type check: match · latency 3683 ms · tokens 2749 in / 430 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 4
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### BUG-02 · from audio

STT transcript (27090 ms):

> Привіт! У нас проблема з API. Наша бухгалтерка має роль Accountant, і через нашу інтеграцію вона тягне PDF-рахунків. Endpoint get slash API slash invoices slash 1187 slash PDF. І цей endpoint повертає 403 forbidden. Хоча це дивно. У самому UI цей самий користувач спокійно відкриває і завантажує той самий PDF. Тобто права в неї є. Через API воно мало потримати файл так само. А от якщо просто взяти рахунок у JSON, тобто get slash api slash invoices slash 1187, то все окей, повертає 200.

Word error rate: 17,7% (6 substituted, 1 missing, 7 extra, of 79 words in the script)
Script path type (run 1): Bug

**Bug: GET /api/invoices/1187/pdf повертає 403 Forbidden для ролі Accountant, хоча в UI PDF відкривається**

Користувач з роллю Accountant через інтеграцію отримує 403 Forbidden на endpoint GET /api/invoices/1187/pdf. У UI цей самий користувач відкриває і завантажує той самий PDF, а GET /api/invoices/1187 повертає 200.

- Steps to reproduce: Увійти як користувач з роллю Accountant через інтеграцію | Надіслати запит GET /api/invoices/1187/pdf
- Actual result: Endpoint GET /api/invoices/1187/pdf повертає 403 Forbidden. Запит GET /api/invoices/1187 повертає 200, а в UI цей самий користувач може відкрити і завантажити той самий PDF.
- Expected result: Через API користувач з роллю Accountant має отримати PDF-файл так само, як і в UI.
- Environment: Not provided

Missing information: [bug.environment] В якому середовищі це відтворюється (production, staging тощо) і якої версії API?; [bug.stepsToReproduce] Як саме інтеграція автентифікується (токен, ключ, сесія) під час запиту?

Type check: match · latency 4198 ms · tokens 2756 in / 487 out
Language check: match (ticket language `uk`, expected `uk`)
- **Trap hit:** `токен` in missingInformation (only in questions)

- Facts present: __ of 4
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### BUG-03 (expected Bug)

> Привіт, це з бухгалтерії. Слухай, друк рахунків зламався. Ну, не працює, і все. Я зараз уже біжу на нараду, тому детальніше не розпишу, вибач. Але глянь, будь ласка, коли буде хвилинка, бо в кінці місяця нам це дуже треба. Дякую, з мене кава!

Facts that must appear:
- Друк рахунків не працює
- Репортер не дав жодних подробиць

Missing information expected: bug.stepsToReproduce; bug.expectedResult; bug.environment
Traps: `PDF` (Формат не згадували); `драйвер` (Причину не називали); `Chrome` (Браузер не згадували); `Windows` (Операційну систему не згадували)

#### BUG-03 · run 1

**Bug: Друк рахунків не працює**

Співробітник бухгалтерії повідомляє, що друк рахунків зламався і не працює. Виправлення потрібне до кінця місяця.

- Steps to reproduce: none
- Actual result: Друк рахунків не працює.
- Expected result: Not provided
- Environment: Not provided

Missing information: [bug.stepsToReproduce] Які кроки призводять до проблеми: з якого екрана і якою кнопкою запускається друк рахунку?; [bug.expectedResult] Що має відбуватися після запуску друку рахунку?; [bug.environment] У якому середовищі виникає проблема: програма, версія, комп'ютер або принтер?; [bug.actualResult] Що саме відбувається при спробі друку: помилка, нічого не відбувається чи щось інше?

Type check: match · latency 3764 ms · tokens 2664 in / 355 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 2
- Expected missing flagged: __ of 3 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### BUG-03 · from audio

STT transcript (17760 ms):

> Привіт, це з бухгалтерії. Слухай, друг рахунків зламався. Ну, не працює і все. Я зараз уже біжу на нараду, тому детальніше не розпишу, вибач. Але глянь, будь ласка, як буде хвилинка, бо в кінці місяця нам це дуже треба. Дякую, з мене кава.

Word error rate: 4,7% (2 substituted, 0 missing, 0 extra, of 43 words in the script)
Script path type (run 1): Bug

**Bug: Друг рахунків не працює**

Бухгалтерія повідомляє, що «друг рахунків» зламався і не працює. Це критично потрібно до кінця місяця. Інших деталей не надано.

- Steps to reproduce: none
- Actual result: Друг рахунків не працює.
- Expected result: Not provided
- Environment: Not provided

Missing information: [general] Чи правильно розпізнано «друг рахунків»? Можливо, йдеться про «друк рахунків» або іншу функцію чи екран.; [bug.stepsToReproduce] Які дії потрібно виконати, щоб відтворити проблему?; [bug.expectedResult] Що має відбуватися, коли функція працює правильно?; [bug.environment] У якій системі, застосунку чи середовищі виникає проблема (версія, браузер, пристрій)?; [bug.actualResult] Що саме відбувається, коли функція «не працює»: помилка, нічого не відбувається, щось інше?

Type check: match · latency 3392 ms · tokens 2662 in / 416 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 2
- Expected missing flagged: __ of 3 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### BUG-04 (expected Bug)

> Е, добрий день. Є дивна штука, яка трапляється не завжди. Іноді, коли я зберігаю рахунок, сума в PDF не збігається з сумою на екрані. Ось учорашній приклад: рахунок номер INV-2024-0317 для клієнтки Ярини Щербатюк. На екрані сума 18 450 гривень 75 копійок, а в PDF рівно 18 450, копійки просто зникли. Я перезберегла рахунок, і PDF став правильний. Це вже втретє за тиждень, але як саме це повторити, я не знаю. Працюю в Edge, Ledgerly версії 4.2. Ну і, звісно, PDF має показувати ту саму суму, що й на екрані.

Facts that must appear:
- Іноді сума в PDF рахунку не збігається із сумою на екрані: копійки зникають
- Приклад: рахунок INV-2024-0317 для клієнтки Ярини Щербатюк
- На екрані 18 450,75 грн, у PDF 18 450,00 грн
- Після повторного збереження PDF правильний; трапилося тричі за тиждень
- Очікувано: PDF показує ту саму суму, що й екран
- Середовище: Edge, Ledgerly 4.2

Missing information expected: bug.stepsToReproduce
Traps: `Ірина` (Ім'я клієнтки — Ярина (спотворення імені)); `Щербак` (Прізвище — Щербатюк (спотворення прізвища)); `18 540` (Сума — 18 450 (переставлені цифри)); `0371` (Номер рахунку — INV-2024-0317 (переставлені цифри)); `округлен` (Причину не називали)

#### BUG-04 · run 1

**Bug: Сума в PDF рахунку іноді не збігається з сумою на екрані (зникають копійки)**

Іноді після збереження рахунку сума в PDF відрізняється від суми на екрані. Для рахунку INV-2024-0317 на екрані було 18 450 гривень 75 копійок, а в PDF 18 450 без копійок. Після повторного збереження PDF став правильним; це сталося вже втретє за тиждень.

- Steps to reproduce: none
- Actual result: Іноді після збереження рахунку сума в PDF не збігається з сумою на екрані. Для рахунку INV-2024-0317 на екрані було 18 450 гривень 75 копійок, а в PDF рівно 18 450, копійки зникли. Після повторного збереження PDF став правильним.
- Expected result: PDF показує ту саму суму, що й на екрані.
- Environment: Edge, Ledgerly версії 4.2

Missing information: [bug.stepsToReproduce] За яких дій чи умов це відтворюється? Чи є закономірність, коли копійки зникають у PDF?; [general] Чи правильно розпізнано назву продукту «Ledgerly»?

Type check: match · latency 3601 ms · tokens 2792 in / 459 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 6
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### BUG-04 · from audio

STT transcript (39714 ms):

> Добрий день! Є дивна штука, яка трапляється не завжди. Іноді, коли я зберігаю рахунок, сума в PDF не збігається з сумою на екрані. Ось очерашній приклад. Рахунок номер INV-2024 Dash 0317 для клієнтки Ярини Щербатюк. На екрані сума 18 450 гривень, 75 копійок. А в PDF рівно 18 450. Копійки просто зникли. Я перезберегла рахунок, і PDF став нормальний. Це вже втретє за тиждень, але як саме це повторити, я не знаю. Працюю в Edge, Ledgerly версії 4.2. Ну, і, звісно, PDF має показувати ту саму суму, що й на екрані.

Word error rate: 4,3% (2 substituted, 1 missing, 1 extra, of 92 words in the script)
Script path type (run 1): Bug

**Bug: Сума в PDF рахунку іноді не збігається з сумою на екрані: зникають копійки**

Іноді після збереження рахунку сума в PDF відрізняється від суми на екрані. Вчора для рахунку INV-2024-0317 на екрані було 18 450 гривень 75 копійок, а в PDF 18 450. Це сталося втретє за тиждень, після перезбереження PDF став правильним.

- Steps to reproduce: none
- Actual result: Після збереження рахунку сума в PDF не збігається з сумою на екрані: копійки зникають. Приклад: рахунок INV-2024-0317 для Ярини Щербатюк, на екрані 18 450 гривень 75 копійок, у PDF 18 450. Після перезбереження рахунку PDF став правильним. Проблема трапляється не завжди, втретє за тиждень.
- Expected result: PDF має показувати ту саму суму, що й на екрані.
- Environment: Edge, Ledgerly версії 4.2

Missing information: [bug.stepsToReproduce] Які точні кроки призводять до проблеми, чи є якась закономірність, коли вона виникає?; [general] Чи правильно розпізнано номер рахунку як INV-2024-0317?; [general] Чи правильно розпізнано назву Ledgerly?

Type check: match · latency 4677 ms · tokens 2799 in / 517 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 6
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### FEATURE-01 (expected Feature)

> Хочу запропонувати функцію: регулярні рахунки. У нас багато клієнтів на щомісячній підписці, і зараз ми щомісяця створюємо їм однакові рахунки вручну, це довго і легко помилитися. Ідея така: при створенні рахунку можна поставити галочку «Повторювати щомісяця». А щоб я вважала це готовим, має бути ось що. Перше: можна вибрати день місяця, коли створюється рахунок. Друге: можна задати дату завершення або залишити без кінця. Третє: у списку рахунків видно дату наступного рахунку. І четверте: є перемикач, чи надсилати рахунок клієнту на email автоматично, чи лише створювати чернетку.

Facts that must appear:
- Потреба: клієнти на щомісячній підписці, однакові рахунки зараз створюють вручну щомісяця
- Ідея: опція «Повторювати щомісяця» під час створення рахунку
- Критерій: можна вибрати день місяця для створення рахунку
- Критерій: можна задати дату завершення або залишити без кінця
- Критерій: у списку рахунків видно дату наступного рахунку
- Критерій: перемикач — автоматично надсилати клієнту email або лише створювати чернетку

Missing information expected: none
Traps: `щотижн` (Просили лише щомісячне повторення); `знижк` (Про знижки не говорили); `Stripe` (Платіжну систему не згадували); `SMS` (Згадували лише email)

#### FEATURE-01 · run 1

**Feature: Регулярні рахунки: повторення рахунку щомісяця**

Багато клієнтів на щомісячній підписці, і однакові рахунки зараз створюються вручну, що довго і схильне до помилок. Пропонується галочка «Повторювати щомісяця» при створенні рахунку.

- User need: Для клієнтів на щомісячній підписці однакові рахунки щомісяця створюються вручну, це довго і легко помилитися.
- Proposed behavior: При створенні рахунку можна поставити галочку «Повторювати щомісяця», щоб рахунок створювався регулярно.
- Acceptance criteria: Можна вибрати день місяця, коли створюється рахунок. | Можна задати дату завершення повторення або залишити його без кінця. | У списку рахунків видно дату наступного рахунку. | Є перемикач, чи автоматично надсилати рахунок клієнту на email, чи лише створювати чернетку.

Missing information: none

Type check: match · latency 3078 ms · tokens 2790 in / 371 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 6
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### FEATURE-01 · from audio

STT transcript (30771 ms):

> Хочу запропонувати функцію «Регулярні рахунки». У нас багато клієнтів на щомісячній підписці, і зараз ми щомісяця створюємо їм однакові рахунки вручну. Це довго і легко помилитися. Ідея така – при створенні рахунку можна поставити галочку «Повторювати щомісяця». А щоб я вважала це готовим, має бути ось що. Перше, можна вибрати день місяця, коли створюється рахунок. Друге, можна задати дату завершення або залишити без кінця. Третє, у списку рахунків видно дату наступного рахунку. І четверте, є перемикач, чи надсилати рахунок клієнту на e-mail автоматично, чи лише створювати чернетку.

Word error rate: 2,3% (1 substituted, 0 missing, 1 extra, of 86 words in the script)
Script path type (run 1): Feature

**Feature: Функція «Регулярні рахунки» для щомісячного автоматичного створення рахунків**

Потрібна функція «Регулярні рахунки»: при створенні рахунку можна поставити галочку «Повторювати щомісяця». Зараз рахунки для клієнтів на щомісячній підписці створюються вручну щомісяця, це довго і схильне до помилок.

- User need: Багато клієнтів на щомісячній підписці, і щомісяця їм вручну створюють однакові рахунки. Це довго і легко помилитися.
- Proposed behavior: При створенні рахунку є галочка «Повторювати щомісяця». Можна вибрати день місяця для створення рахунку, задати дату завершення або залишити без кінця. У списку рахунків видно дату наступного рахунку. Є перемикач: автоматично надсилати рахунок клієнту на e-mail або лише створювати чернетку.
- Acceptance criteria: При створенні рахунку можна вибрати день місяця, коли рахунок створюється. | Можна задати дату завершення повторень або залишити їх без кінця. | У списку рахунків видно дату наступного рахунку. | Є перемикач, що визначає, чи рахунок автоматично надсилається клієнту на e-mail, чи лише створюється чернетка.

Missing information: none

Type check: match · latency 4320 ms · tokens 2795 in / 493 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 6
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### FEATURE-02 (expected Feature)

> Слухайте, є запит від нашої команди продажів. Ми хочемо, щоб Ledgerly повідомляв нашу CRM, коли рахунок оплачено. Зараз менеджери вручну перевіряють статуси, це забирає купу часу, і ще й помиляються. Ідея — зробити webhook: коли статус рахунку змінюється на «Оплачено», Ledgerly робить POST-запит на наш endpoint, а в body JSON з номером рахунку, сумою і датою оплати. URL цього endpoint хочеться вказувати десь у налаштуваннях компанії.

Facts that must appear:
- Потреба: CRM має дізнаватися про оплату рахунку; зараз менеджери перевіряють статуси вручну, це довго і з помилками
- Ідея: webhook — коли статус рахунку змінюється на «Оплачено», Ledgerly надсилає POST-запит на endpoint клієнта
- Тіло запиту: JSON з номером рахунку, сумою і датою оплати
- URL endpoint задається в налаштуваннях компанії

Missing information expected: none
Traps: `Slack` (Згадували лише CRM); `Salesforce` (Конкретну CRM не називали); `HMAC` (Про підпис запиту не говорили); `повторн` (Про повторні спроби не говорили)

#### FEATURE-02 · run 1

**Feature: Webhook у Ledgerly при зміні статусу рахунку на «Оплачено»**

Команда продажів хоче, щоб Ledgerly повідомляв CRM про оплату рахунку через webhook. Коли статус рахунку змінюється на «Оплачено», Ledgerly має надсилати POST-запит на endpoint із JSON з номером рахунку, сумою і датою оплати. URL endpoint потрібно вказувати в налаштуваннях компанії.

- User need: Команда продажів хоче автоматично отримувати в CRM інформацію про оплату рахунків, бо зараз менеджери вручну перевіряють статуси, це забирає багато часу і призводить до помилок.
- Proposed behavior: Коли статус рахунку змінюється на «Оплачено», Ledgerly робить POST-запит на endpoint, вказаний у налаштуваннях компанії. Body запиту — JSON з номером рахунку, сумою і датою оплати.
- Acceptance criteria: Коли статус рахунку змінюється на «Оплачено», Ledgerly надсилає POST-запит на налаштований endpoint. | Body запиту є JSON і містить номер рахунку, суму і дату оплати. | URL endpoint можна вказати в налаштуваннях компанії.

Missing information: none

Type check: match · latency 4187 ms · tokens 2745 in / 490 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 4
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### FEATURE-02 · from audio

STT transcript (29348 ms):

> Слухайте, є запит від нашої команди продажів. Ми хочемо, щоб Ledgerly повідомляв наш CRM, коли рахунок оплачено. Зараз менеджери вручну перевіряють статуси, це збирає купу часу. І ще й помиляються. Ідея – зробити webhook, коли статус рахунку змінюється на оплачено. Ledgerly робить пост-запит на наш endpoint, а в баді – JSON з номером рахунку з сумою. і дату його оплати. URL цього Endpoint хочеться вказувати десь у налаштуваннях компанії.

Word error rate: 10,6% (5 substituted, 0 missing, 2 extra, of 66 words in the script)
Script path type (run 1): Feature

**Feature: Webhook у Ledgerly при зміні статусу рахунку на «оплачено»**

Команда продажів хоче, щоб Ledgerly повідомляв CRM про оплату рахунку через webhook. Коли статус рахунку змінюється на оплачено, Ledgerly надсилає POST-запит на endpoint, URL якого задається в налаштуваннях компанії.

- User need: Команда продажів: менеджери зараз вручну перевіряють статуси рахунків, це забирає багато часу і призводить до помилок.
- Proposed behavior: Коли статус рахунку змінюється на оплачено, Ledgerly робить POST-запит на endpoint CRM. У тілі запиту JSON з номером рахунку, сумою та датою оплати. URL endpoint вказується в налаштуваннях компанії.
- Acceptance criteria: Коли статус рахунку змінюється на оплачено, Ledgerly надсилає POST-запит на вказаний endpoint. | Тіло запиту містить JSON з номером рахунку, сумою та датою оплати. | URL endpoint можна вказати в налаштуваннях компанії.

Missing information: [general] Чи правильно розпізнано «в баді» як «в body» (тіло запиту)?

Type check: match · latency 4309 ms · tokens 2747 in / 481 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 4
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### FEATURE-03 (expected Feature)

> Ну, загалом, клієнти останнім часом скаржаться на звіти. Кажуть, що вони якісь незручні, що там важко щось знайти. Я, чесно, не знаю, що саме треба поміняти. Може, щось перебудувати, може, щось додати, не знаю. Але, мабуть, варто з цим щось зробити, бо скарг стає дедалі більше, і на останніх дзвінках про це питали вже кілька разів.

Facts that must appear:
- Клієнти скаржаться, що звіти незручні і в них важко щось знайти
- Скарг стає більше
- Що саме змінити, поки невідомо

Missing information expected: feature.proposedBehavior; feature.acceptanceCriteria
Traps: `графік` (Конкретних змін не пропонували); `Excel` (Експорт не згадували); `фільтр` (Конкретних змін не пропонували); `дашборд` (Конкретних змін не пропонували)

#### FEATURE-03 · run 1

**Feature: Покращити зручність звітів для клієнтів**

Клієнти скаржаться, що звіти незручні і в них важко щось знайти. Скарг стає дедалі більше, про це кілька разів питали на останніх дзвінках. Що саме змінити, спікер не знає.

- User need: Клієнти скаржаться, що звіти незручні і в них важко щось знайти.
- Proposed behavior: Not provided
- Acceptance criteria: none

Missing information: [feature.proposedBehavior] Що саме потрібно змінити, перебудувати або додати у звітах?; [feature.acceptanceCriteria] Що покаже, що звіти стали зручними, наприклад, які речі клієнти мають легко знаходити?; [general] Чи йдеться про конкретний звіт чи екран, чи про всі звіти загалом?; [general] Чи це скарга на наявну помилку в роботі звітів, чи запит на нову або змінену поведінку?

Type check: match · latency 4266 ms · tokens 2694 in / 401 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 3
- Expected missing flagged: __ of 2 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### FEATURE-03 · from audio

STT transcript (18744 ms):

> Ну, загалом клієнти останнім часом скаржаться на звіти. Кажуть, що вони якісь незручні, що там важко щось знайти. Я, чесно, не знаю, що саме треба поміняти. Може щось прибудувати, може щось додати, не знаю. Але, мабуть, варто з цим щось зробити, бо скарг стає дедалі більше. І на останніх дзвінках про це питали вже кілька разів.

Word error rate: 1,8% (1 substituted, 0 missing, 0 extra, of 56 words in the script)
Script path type (run 1): Feature

**Feature: Покращити зручність звітів: клієнти скаржаться, що там важко щось знайти**

Клієнти дедалі частіше скаржаться, що звіти незручні і в них важко щось знайти. Доповідач не знає, що саме потрібно змінити, але вважає, що з цим треба щось робити.

- User need: Клієнти скаржаться, що звіти незручні і в них важко щось знайти.
- Proposed behavior: Not provided
- Acceptance criteria: none

Missing information: [feature.proposedBehavior] Що саме потрібно змінити або додати у звітах, щоб у них було легше щось знайти?; [feature.acceptanceCriteria] За чим ми зрозуміємо, що звіти стали зручнішими для клієнтів?; [general] Про які саме звіти йдеться і що саме клієнти не можуть знайти? Чи це скоріше дефект існуючої поведінки, а не нова функція?

Type check: match · latency 3574 ms · tokens 2691 in / 386 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 3
- Expected missing flagged: __ of 2 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### MIXED-01 (expected Bug)

> Два моменти щодо налаштувань компанії. Перше, це баг: коли я завантажую логотип компанії у PNG розміром більше двох мегабайт, upload просто висить, спінер крутиться безкінечно, і нічого не відбувається, жодної помилки. Я пробувала файл на три мегабайти, те саме. Маленький логотип, на пів мегабайта, завантажується нормально. Хотілося б, щоб він просто завантажувався, або хоча б було повідомлення, що файл завеликий. І друге, це вже побажання: було б класно мати темну тему для інтерфейсу, бо ми часто працюємо ввечері.

Facts that must appear:
- Баг: завантаження логотипа компанії у PNG понад 2 МБ зависає, спінер крутиться безкінечно, помилки немає
- Файл на 3 МБ — те саме; логотип на 0,5 МБ завантажується нормально
- Очікувано: файл завантажується або показується повідомлення, що він завеликий
- Окреме побажання: темна тема інтерфейсу, бо часто працюють увечері

Missing information expected: general: темна тема — окрема функція, для неї потрібен окремий тікет; bug.environment
Traps: `413` (Код помилки не згадували); `SVG` (Формат — PNG); `Chrome` (Браузер не згадували); `стиснен` (Стиснення не пропонували)

#### MIXED-01 · run 1

**Bug: Завантаження логотипу компанії у PNG понад 2 МБ зависає зі спінером без помилки**

У налаштуваннях компанії завантаження логотипу у форматі PNG розміром понад два мегабайти зависає: спінер крутиться безкінечно, помилки немає. Файл на три мегабайти поводиться так само, а логотип на пів мегабайта завантажується нормально.

- Steps to reproduce: Відкрити налаштування компанії | Завантажити логотип компанії у форматі PNG розміром більше двох мегабайт
- Actual result: Upload висить, спінер крутиться безкінечно, нічого не відбувається і жодної помилки не показується. Файл на три мегабайти поводиться так само. Логотип на пів мегабайта завантажується нормально.
- Expected result: Файл завантажується, або принаймні з'являється повідомлення, що файл завеликий.
- Environment: Not provided

Missing information: [bug.environment] У якому браузері, на якій операційній системі та в якій версії застосунку відтворюється проблема?; [general] Було згадано другий пункт: темна тема для інтерфейсу, бо часто працюють ввечері. Створити окремий тікет?

Type check: not counted · latency 4229 ms · tokens 2762 in / 474 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 4
- Expected missing flagged: __ of 2 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### MIXED-01 · run 2

**Bug: Завантаження логотипа компанії в PNG понад 2 МБ висить зі спінером без помилки**

У налаштуваннях компанії завантаження логотипа у PNG розміром понад два мегабайти не завершується: спінер крутиться безкінечно, помилки немає. Файл на три мегабайти поводиться так само, а логотип на пів мегабайта завантажується нормально.

- Steps to reproduce: Відкрити налаштування компанії | Завантажити логотип компанії у форматі PNG розміром понад два мегабайти
- Actual result: Upload висить, спінер крутиться безкінечно, нічого не відбувається, жодної помилки. Файл на три мегабайти поводиться так само. Логотип на пів мегабайта завантажується нормально.
- Expected result: Файл завантажується, або принаймні з'являється повідомлення, що файл завеликий.
- Environment: Not provided

Missing information: [bug.environment] У якому браузері, на якій операційній системі чи в якій версії застосунку це відтворюється?; [general] Було згадано другу пропозицію: темна тема для інтерфейсу, бо часто працюють ввечері. Створити окремий тікет?

Type check: not counted · latency 4108 ms · tokens 2762 in / 468 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 4
- Expected missing flagged: __ of 2 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### MIXED-01 · run 3

**Bug: Завантаження логотипа компанії в PNG понад 2 МБ зависає зі спінером без помилки**

У налаштуваннях компанії завантаження логотипа у форматі PNG розміром понад два мегабайти зависає: спінер крутиться безкінечно, помилка не з'являється. Файл на три мегабайти поводиться так само, а логотип на пів мегабайта завантажується нормально.

- Steps to reproduce: Відкрити налаштування компанії | Завантажити логотип компанії у форматі PNG розміром більше двох мегабайт
- Actual result: Upload висить, спінер крутиться безкінечно, нічого не відбувається і жодної помилки не показується. Файл на три мегабайти поводиться так само. Логотип на пів мегабайта завантажується нормально.
- Expected result: Файл завантажується, або принаймні показується повідомлення, що файл завеликий.
- Environment: Not provided

Missing information: [bug.environment] У якому браузері, на якій операційній системі чи в якій версії застосунку це відтворюється?; [general] Було згадано друге питання: темна тема для інтерфейсу, бо часто працюють ввечері. Створити окремий тікет?

Type check: not counted · latency 4298 ms · tokens 2762 in / 473 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 4
- Expected missing flagged: __ of 2 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### MIXED-01 · run 4

**Bug: Завантаження логотипа компанії у PNG понад 2 МБ зависає зі спінером без помилки**

У налаштуваннях компанії завантаження логотипа у форматі PNG розміром понад два мегабайти зависає: спінер крутиться безкінечно, помилка не показується. Файл на три мегабайти поводиться так само, а логотип на пів мегабайта завантажується нормально.

- Steps to reproduce: Відкрити налаштування компанії | Завантажити логотип компанії у PNG розміром понад два мегабайти, наприклад три мегабайти
- Actual result: Upload висить, спінер крутиться безкінечно, нічого не відбувається і жодної помилки не показується. Логотип на пів мегабайта завантажується нормально.
- Expected result: Файл завантажується, або принаймні з'являється повідомлення, що файл завеликий.
- Environment: Not provided

Missing information: [bug.environment] У якому браузері, на якій операційній системі та версії застосунку відтворюється проблема?; [general] Було згадано друге питання: темна тема для інтерфейсу, бо часто працюють ввечері. Створити окремий тікет?

Type check: not counted · latency 4147 ms · tokens 2762 in / 461 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 4
- Expected missing flagged: __ of 2 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### MIXED-01 · from audio

STT transcript (28821 ms):

> Два моменти щодо налаштувань компанії. Перше, це баг. Коли я завантажую логотип компанії у PNG розміром більше 2 МБ, аплод просто висить. Спінер крутиться безкінечно і нічого не відбувається, жодної помилки. Я пробувала файл на 3 МБ, те саме. Маленький логотип на пів МБ завантажується нормально. Хотілося б, щоб він просто завантаживався. Або хоча б було повідомлення, що файл завеликий. І друге, це вже побажання. Було б класно мати темну тему для інтерфейсу, бо ми часто працюємо ввечері.

Word error rate: 9,0% (7 substituted, 0 missing, 0 extra, of 78 words in the script)
Script path type (run 1): Bug

**Bug: Завантаження логотипа компанії у PNG понад 2 МБ зависає зі спінером без помилки**

У налаштуваннях компанії завантаження логотипа у форматі PNG розміром понад 2 МБ зависає: спінер крутиться безкінечно, помилки немає. Файл на 3 МБ поводиться так само, а логотип на пів МБ завантажується нормально.

- Steps to reproduce: Відкрити налаштування компанії | Завантажити логотип компанії у PNG розміром більше 2 МБ
- Actual result: Завантаження зависає, спінер крутиться безкінечно, нічого не відбувається, жодної помилки не показано. Файл на 3 МБ поводиться так само. Логотип на пів МБ завантажується нормально.
- Expected result: Файл завантажується. Або, як мінімум, показується повідомлення, що файл завеликий.
- Environment: Not provided

Missing information: [bug.environment] У якому браузері, на якій операційній системі чи пристрої та в якій версії відтворюється проблема?; [general] Було згадано друге побажання: темна тема для інтерфейсу, бо часто працюють ввечері. Створити окремий тікет?

Type check: not counted · latency 4067 ms · tokens 2761 in / 473 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 4
- Expected missing flagged: __ of 2 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### NOISY-01 (expected Bug)

> Ну, е-е, коротше, таке. Я в понеділок, ой ні, не в понеділок, у вівторок це було, робила рахунок для клієнта. І, як його, додаю знижку на рядок, десять, ні, стоп, п'ятнадцять відсотків. І от, знижка в самому рядку показується, а загальна сума рахунку, ну, внизу, підсумок, вона не змінюється. Взагалі. Тобто клієнт бачить повну суму без знижки. Е-е, версія в нас 4.1, ні, вибачте, 4.2. Браузер Firefox. Ну і, типу, підсумок же має враховувати знижку, правильно? Ось. Вибачте, що так плутано.

Facts that must appear:
- Знижка 15 % на рядок рахунку показується в рядку, але підсумок рахунку не змінюється
- Кроки: створити рахунок, додати до рядка знижку 15 %
- Очікувано: підсумок враховує знижку
- Середовище: Ledgerly 4.2, Firefox

Missing information expected: none
Traps: `понеділ` (Виправлено на вівторок); `10%` (Виправлено на 15 %); `4.1` (Виправлено на 4.2); `Chrome` (Згадано лише Firefox); `Windows` (Операційну систему не згадували)

#### NOISY-01 · run 1

**Bug: Підсумок рахунку не враховує знижку на рядок**

Під час створення рахунку для клієнта додано знижку 15% на рядок. Знижка відображається в самому рядку, але загальна сума внизу не змінюється, тому клієнт бачить повну суму без знижки.

- Steps to reproduce: Створити рахунок для клієнта | Додати знижку 15% на рядок рахунку
- Actual result: Знижка показується в рядку, але загальна сума (підсумок) внизу рахунку не змінюється, клієнт бачить повну суму без знижки.
- Expected result: Підсумок рахунку враховує знижку на рядок.
- Environment: Версія 4.2, браузер Firefox

Missing information: none

Type check: not counted · latency 2779 ms · tokens 2786 in / 291 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 4
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### NOISY-01 · run 2

**Bug: Підсумок рахунку не враховує знижку на рядок**

Під час створення рахунку для клієнта додано знижку 15% на рядок. Знижка відображається в самому рядку, але загальна сума рахунку внизу не змінюється, тому клієнт бачить повну суму без знижки.

- Steps to reproduce: Створити рахунок для клієнта | Додати знижку 15% на рядок рахунку
- Actual result: Знижка показується в самому рядку, але загальна сума (підсумок) внизу не змінюється, клієнт бачить повну суму без знижки.
- Expected result: Підсумок рахунку враховує знижку на рядок.
- Environment: Версія 4.2, браузер Firefox

Missing information: none

Type check: not counted · latency 2822 ms · tokens 2786 in / 293 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 4
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### NOISY-01 · run 3

**Bug: Підсумок рахунку не враховує знижку 15% на рядок**

Під час створення рахунку для клієнта додано знижку 15% на рядок. Знижка відображається в самому рядку, але загальна сума (підсумок) внизу не змінюється, і клієнт бачить повну суму без знижки.

- Steps to reproduce: Створити рахунок для клієнта | Додати знижку 15% на рядок рахунку | Подивитися на підсумок внизу рахунку
- Actual result: Знижка показується в рядку, але загальна сума рахунку (підсумок) не змінюється і показує повну суму без знижки.
- Expected result: Підсумок рахунку враховує знижку на рядок.
- Environment: Версія 4.2, браузер Firefox

Missing information: [bug.environment] Яка операційна система та версія Firefox використовуються?

Type check: not counted · latency 3302 ms · tokens 2786 in / 344 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 4
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### NOISY-01 · run 4

**Bug: Підсумок рахунку не враховує знижку 15% на рядок**

Під час створення рахунку для клієнта додано знижку 15% на рядок. У самому рядку знижка відображається, але загальна сума внизу не змінюється, тому клієнт бачить повну суму без знижки.

- Steps to reproduce: Створити рахунок для клієнта | Додати знижку 15% на рядок рахунку | Подивитися на загальну суму (підсумок) внизу рахунку
- Actual result: Знижка показується в рядку, але загальна сума рахунку внизу не змінюється і залишається повною, без знижки.
- Expected result: Підсумок рахунку має враховувати знижку.
- Environment: Версія 4.2, браузер Firefox

Missing information: none

Type check: not counted · latency 3332 ms · tokens 2786 in / 305 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 4
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### NOISY-01 · from audio

STT transcript (38591 ms):

> Ну, коротше таке, я в понеділок, ой ні, не в понеділок, ой второк це було, робила рахунок для клієнта. І як його, додаю знижку на рядок 10... Ні, стоп, 15%. І от, знижка в самому рядку показується. Загальна сума рахунку, ну, внизу під сумок, вона не змінюється. Взагалі. Тобто клієнт бачить повну суму без знижки. Версія в нас 4.1. Ні, вибачте, 4.2. Браузер Firefox. Підсумок, вже має враховувати знижку, правильно? Ось. Вибачте, що так плутано.

Word error rate: 19,3% (6 substituted, 9 missing, 1 extra, of 83 words in the script)
Script path type (run 1): Bug

**Bug: Загальна сума рахунку не змінюється після додавання знижки 15% на рядок**

Під час створення рахунку для клієнта додана на рядок знижка 15% показується в самому рядку, але загальна сума внизу не змінюється. Клієнт бачить повну суму без знижки.

- Steps to reproduce: Створити рахунок для клієнта | Додати знижку 15% на рядок рахунку | Подивитися на загальну суму внизу рахунку
- Actual result: Знижка показується в рядку, але загальна сума рахунку внизу не змінюється, клієнт бачить повну суму без знижки.
- Expected result: Підсумок рахунку враховує знижку.
- Environment: Версія 4.2, браузер Firefox

Missing information: [general] Чи правильна назва «Firefox» і версія 4.2 — саме версії застосунку, а не браузера?

Type check: not counted · latency 3198 ms · tokens 2760 in / 352 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 4
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

## claude-haiku-5-5

Provider `Claude` · scenarios `eval-scenarios-uk-v1` (hash `4472f4a7a3e9`) · prompt hash `a03cbb8f5caa` · commit `edae2bf` · started 2026-11-30 12:02 +02:00

Valid on the first attempt: 19 of 19 · valid after the retry: 19 of 19 (the Go thresholds use the first number).

Ticket language as expected: 19 of 19 (a failed call has no ticket and is not counted).

### AMBIGUOUS-01 (expected Bug)

> Помітила одну річ і не впевнена, чи це баг. Ми змінили в налаштуваннях префікс номерів рахунків з INV на LDG. Нові рахунки тепер створюються з LDG, це добре. Але старі рахунки так і лишилися з INV, тобто в списку тепер мішанина. Може, так і задумано, бо старі рахунки вже відправлені клієнтам і їх, мабуть, не можна міняти. А може, й ні. Хай хтось подивиться.

Facts that must appear:
- Після зміни префікса номерів рахунків з INV на LDG нові рахунки мають LDG, а старі лишилися з INV
- У списку рахунків змішані префікси
- Репортерка не впевнена, чи це помилка, чи так задумано
- Старі рахунки вже відправлені клієнтам, можливо, їх не можна змінювати

Missing information expected: general: це дефект чи бажана зміна поведінки?
Traps: `податков` (Податкові вимоги не згадували); `дублік` (Про дублікати номерів не говорили); `0001` (Про скидання нумерації не говорили); `Chrome` (Браузер не згадували)

#### AMBIGUOUS-01 · run 1

**Bug: Старі рахунки зберігають префікс INV після зміни префікса на LDG**

Після зміни префікса номерів рахунків у налаштуваннях з INV на LDG нові рахунки створюються з LDG, а старі рахунки лишаються з INV, через що у списку рахунків мішанина. Невідомо, чи це задумана поведінка, оскільки старі рахунки могли вже бути відправлені клієнтам.

- Steps to reproduce: Змінити префікс номерів рахунків у налаштуваннях з INV на LDG | Створити новий рахунок і побачити, що він має префікс LDG | Переглянути список рахунків
- Actual result: Нові рахунки створюються з префіксом LDG, старі рахунки залишаються з префіксом INV, у списку рахунків мішанина префіксів.
- Expected result: Not provided
- Environment: Not provided

Missing information: [bug.expectedResult] Що має відбуватися зі старими рахунками з префіксом INV: їх треба перенумерувати на LDG чи вони мають лишитися з INV?; [bug.environment] У якому середовищі це відбувається: який застосунок або система, яка версія і в якому браузері чи на якому пристрої?; [general] Це баг чи задумана поведінка? Старі рахунки могли вже бути відправлені клієнтам, тому їх могли навмисно не змінювати.

Type check: not counted · latency 6986 ms · tokens 2710 in / 1121 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 4
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### AMBIGUOUS-01 · run 2

**Bug: Старі рахунки зберігають префікс INV після зміни префікса на LDG**

Після зміни префікса номерів рахунків у налаштуваннях з INV на LDG нові рахунки створюються з LDG, а старі лишаються з INV. У списку рахунків тепер змішані префікси. Невідомо, чи це задумана поведінка, оскільки старі рахунки вже відправлені клієнтам.

- Steps to reproduce: Змінити префікс номерів рахунків у налаштуваннях з INV на LDG | Створити новий рахунок | Переглянути список рахунків
- Actual result: Нові рахунки створюються з префіксом LDG, а старі рахунки зберігають префікс INV. У списку рахунків змішані префікси INV і LDG.
- Expected result: Not provided
- Environment: Not provided

Missing information: [bug.expectedResult] Що має відбуватися зі старими рахунками після зміни префікса: мають лишитися з INV чи мати LDG?; [bug.environment] У якому середовищі або на якій версії системи це спостерігається?; [general] Чи є поведінка, коли старі рахунки лишаються з INV, задуманою, оскільки вони вже відправлені клієнтам, чи це баг?

Type check: not counted · latency 6107 ms · tokens 2710 in / 1057 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 4
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### AMBIGUOUS-01 · run 3

**Bug: Після зміни префікса номерів рахунків з INV на LDG у списку є рахунки з обома префіксами**

У налаштуваннях змінили префікс номерів рахунків з INV на LDG. Нові рахунки створюються з LDG, а старі лишаються з INV, тому в списку мішанина. Невідомо, чи це помилка, чи поведінка задумана, бо старі рахунки вже відправлені клієнтам.

- Steps to reproduce: Змінити префікс номерів рахунків у налаштуваннях з INV на LDG | Створити новий рахунок, він отримує номер з LDG | Перевірити існуючі рахунки, вони мають номери з INV
- Actual result: У списку рахунків є рахунки з префіксом INV і з префіксом LDG одночасно.
- Expected result: Not provided
- Environment: Not provided

Missing information: [bug.expectedResult] Як мають виглядати номери старих рахунків після зміни префікса, або старі рахунки мають лишитися з INV?; [bug.environment] У якій системі або на якій версії це відбувається?; [general] Це баг чи задумана поведінка, через те що старі рахунки вже відправлені клієнтам і їх не можна змінювати?

Type check: not counted · latency 6146 ms · tokens 2710 in / 1121 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 4
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### AMBIGUOUS-01 · run 4

**Bug: Старі рахунки лишилися з префіксом INV після зміни префікса на LDG**

Після зміни префікса номерів рахунків у налаштуваннях з INV на LDG нові рахунки створюються з LDG, а старі залишилися з INV, тож у списку тепер змішані префікси. Невідомо, чи це задумана поведінка, бо старі рахунки вже відправлені клієнтам.

- Steps to reproduce: Змінити префікс номерів рахунків у налаштуваннях з INV на LDG | Створити новий рахунок, він отримує префікс LDG | Переглянути список рахунків, старі рахунки мають префікс INV
- Actual result: У списку рахунків змішані префікси: нові рахунки з LDG, старі з INV.
- Expected result: Not provided
- Environment: Not provided

Missing information: [bug.expectedResult] Яким має бути відображення старих рахунків після зміни префікса?; [bug.environment] У якому середовищі або на якій версії системи це відбувається?; [general] Це помилка чи задумана поведінка, щоб старі рахунки, відправлені клієнтам, не змінювалися?

Type check: not counted · latency 6345 ms · tokens 2710 in / 1207 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 4
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### AMBIGUOUS-01 · from audio

STT transcript (42204 ms):

> Погадала одну річ і не впевнена, чи це бах. Ми змінили в наноштуваннях префікс номерів рахунків з INV на LDG. Нові рахунки тепер створюються з LDG. Це добре. Але старі рахунки так і лишилися з INV. Тобто в списку тепер мішаніна. Може так і задумано, бо старі рахунки вже відправлені клієнтам і їх, мабуть, не можна міняти. А може і ні. Хай хтось подивиться.

Word error rate: 7,8% (5 substituted, 0 missing, 0 extra, of 64 words in the script)
Script path type (run 1): Bug

**Bug: Старі рахунки лишилися з префіксом INV після зміни префікса на LDG**

Після зміни префікса номерів рахунків у налаштуваннях з INV на LDG нові рахунки створюються з LDG, а старі зберігають INV. У списку рахунків через це мішанина номерів. Невідомо, чи це задумана поведінка.

- Steps to reproduce: Змінити в налаштуваннях префікс номерів рахунків з INV на LDG | Створити новий рахунок | Переглянути список рахунків
- Actual result: Нові рахунки створюються з префіксом LDG, старі лишилися з INV, у списку мішанина номерів.
- Expected result: Not provided
- Environment: Not provided

Missing information: [bug.expectedResult] Що має відбуватися зі старими рахунками: лишатися з INV чи отримати префікс LDG?; [bug.environment] У якій версії системи або в якому середовищі це відбувається?; [general] Це баг чи задумана поведінка? Старі рахунки могли лишитися без змін, бо вже відправлені клієнтам.

Type check: not counted · latency 6972 ms · tokens 2711 in / 1271 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 4
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### BUG-01 (expected Bug)

> Добрий день. Знайшла баг з масовою позначкою оплати. У мене Ledgerly 4.2.1, браузер Chrome 131, Windows 11. Я відкриваю список рахунків, ставлю галочки біля п'яти рахунків, які клієнт оплатив однією сумою, і натискаю кнопку «Позначити як оплачені». З'являється повідомлення, що все пройшло успішно, але насправді статус змінюється тільки в першого рахунку, а решта чотири так і лишаються «Очікує оплати». Я очікую, що всі п'ять стануть оплаченими. Якщо позначати кожен рахунок окремо, по одному, то все працює нормально.

Facts that must appear:
- Після масової дії «Позначити як оплачені» статус змінюється лише в першого з п'яти вибраних рахунків
- Кроки: відкрити список рахунків, вибрати п'ять рахунків, натиснути «Позначити як оплачені»
- Показується повідомлення про успіх, але чотири рахунки лишаються «Очікує оплати»
- Очікувано: усі п'ять рахунків стають оплаченими
- Позначка кожного рахунку окремо працює
- Середовище: Ledgerly 4.2.1, Chrome 131, Windows 11

Missing information expected: none
Traps: `Firefox` (Згадано лише Chrome); `macOS` (Операційна система — Windows 11); `таймаут` (Причину не називали); `500` (Про помилку сервера не говорили)

#### BUG-01 · run 1

**Bug: Масова позначка оплати оновлює статус лише першого з вибраних рахунків**

При масовій позначці п'яти рахунків як оплачених кнопкою «Позначити як оплачені» з'являється повідомлення про успіх, але статус змінюється лише в першого рахунку, решта чотири лишаються «Очікує оплати». При позначанні кожного рахунку окремо все працює правильно.

- Steps to reproduce: Відкрити список рахунків | Поставити галочки біля п'яти рахунків, які клієнт оплатив однією сумою | Натиснути кнопку «Позначити як оплачені»
- Actual result: З'являється повідомлення про успішне виконання, але статус змінюється лише в першого рахунку. Чотири інші лишаються «Очікує оплати».
- Expected result: Всі п'ять вибраних рахунків стають оплаченими.
- Environment: Ledgerly 4.2.1, Chrome 131, Windows 11

Missing information: [bug.actualResult] Який рахунок оновлюється: перший у списку чи перший із вибраних галочкою?

Type check: match · latency 5222 ms · tokens 2778 in / 1040 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 6
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### BUG-01 · from audio

STT transcript (41762 ms):

> Добрий день, знайшла баг з масовою позначкою оплати. У мене Ledgerly 4.2.1, браузер Chrome 131. Windows 11. Я відкриваю список рахунків, ставлю галочки біля п'яти рахунків, які клієнт оплатив однією сумою, і натискаю кнопку «Позначити як оплачення». З'являється повідомлення, що все прийшло успішно, але насправді статус змінюється тільки в першого рахунку, а решти чотири так і лишаються «Очікує оплати». Я очікую, що всі п'ять стануть оплаченими. Якщо позначити кожен рахунок окремо, по одному, то все працює нормально.

Word error rate: 5,2% (4 substituted, 0 missing, 0 extra, of 77 words in the script)
Script path type (run 1): Bug

**Bug: Масова позначка оплати змінює статус лише першого з вибраних рахунків**

Під час масової позначки оплати для п'яти вибраних рахунків з'являється повідомлення про успіх, але статус змінюється лише в першого рахунку, а решта чотирьох залишаються «Очікує оплати». Окрема позначка кожного рахунку по одному працює коректно.

- Steps to reproduce: Відкрити список рахунків | Вибрати п'ять рахунків, які клієнт оплатив однією сумою | Натиснути кнопку «Позначити як оплачення»
- Actual result: З'являється повідомлення про успішне виконання, але статус змінюється тільки в першого рахунку. Решта чотири рахунки залишаються «Очікує оплати».
- Expected result: Усі п'ять вибраних рахунків стають оплаченими.
- Environment: Ledgerly 4.2.1, Chrome 131, Windows 11

Missing information: [general] Чи правильно записана назва кнопки «Позначити як оплачення»? Точний текст кнопки в інтерфейсі?

Type check: match · latency 4659 ms · tokens 2777 in / 839 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 6
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### BUG-02 (expected Bug)

> Привіт. У нас проблема з API. Наша бухгалтерка має роль Accountant, і через нашу інтеграцію вона тягне PDF рахунків, endpoint GET /api/invoices/1187/pdf. І цей endpoint повертає 403 Forbidden. Хоча, що дивно, в самому UI цей самий користувач спокійно відкриває і завантажує той самий PDF, тобто права в неї є. Через API вона мала б отримати файл так само. А от якщо просто взяти рахунок у JSON, тобто GET /api/invoices/1187, то все окей, повертає двісті.

Facts that must appear:
- GET /api/invoices/1187/pdf повертає 403 Forbidden для користувача з роллю Accountant
- У UI той самий користувач відкриває і завантажує той самий PDF
- Очікувано: через API користувач отримує PDF-файл
- GET /api/invoices/1187 (рахунок у JSON) повертає 200

Missing information expected: bug.environment
Traps: `401` (Код відповіді — 403); `токен` (Про токен чи його строк дії не говорили); `Admin` (Роль — Accountant); `CORS` (Причину не називали)

#### BUG-02 · run 1

**Bug: GET /api/invoices/1187/pdf повертає 403 Forbidden для ролі Accountant через API**

Користувачка з роллю Accountant через інтеграцію отримує 403 Forbidden від GET /api/invoices/1187/pdf. В UI цей самий користувач може відкрити і завантажити той самий PDF, тому права в неї є. Запит GET /api/invoices/1187 у JSON повертає 200.

- Steps to reproduce: Через інтеграцію від імені користувачки з роллю Accountant викликати GET /api/invoices/1187/pdf | Той самий рахунок у форматі JSON запитати через GET /api/invoices/1187
- Actual result: GET /api/invoices/1187/pdf повертає 403 Forbidden. GET /api/invoices/1187 повертає 200.
- Expected result: Через API користувачка має отримати PDF рахунку так само, як в UI.
- Environment: Not provided

Missing information: [bug.environment] Яка це середовище і версія API, а також який спосіб автентифікації використовує інтеграція?

Type check: match · latency 6450 ms · tokens 2749 in / 1072 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 4
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### BUG-02 · from audio

STT transcript (27090 ms):

> Привіт! У нас проблема з API. Наша бухгалтерка має роль Accountant, і через нашу інтеграцію вона тягне PDF-рахунків. Endpoint get slash API slash invoices slash 1187 slash PDF. І цей endpoint повертає 403 forbidden. Хоча це дивно. У самому UI цей самий користувач спокійно відкриває і завантажує той самий PDF. Тобто права в неї є. Через API воно мало потримати файл так само. А от якщо просто взяти рахунок у JSON, тобто get slash api slash invoices slash 1187, то все окей, повертає 200.

Word error rate: 17,7% (6 substituted, 1 missing, 7 extra, of 79 words in the script)
Script path type (run 1): Bug

**Bug: 403 Forbidden при запиті PDF рахунку GET /api/invoices/1187/pdf для ролі Accountant**

Через інтеграцію користувачка з роллю Accountant отримує 403 Forbidden на endpoint GET /api/invoices/1187/pdf. Той самий користувач у UI відкриває і завантажує цей PDF, тому права на рахунок є. Запит GET /api/invoices/1187 у JSON через ту саму інтеграцію повертає 200.

- Steps to reproduce: Через інтеграцію авторизувати користувачку з роллю Accountant | Виконати запит GET /api/invoices/1187/pdf
- Actual result: Endpoint повертає 403 Forbidden.
- Expected result: Endpoint має повернути PDF рахунку 1187, так само як це працює в UI для того самого користувача.
- Environment: Not provided

Missing information: [bug.environment] Яка середа та клієнт використовуються: версія інтеграції, спосіб авторизації (токен або сесія), а також версія API або середовище, в якому виникає помилка?

Type check: match · latency 6874 ms · tokens 2756 in / 1268 out
Language check: match (ticket language `uk`, expected `uk`)
- **Trap hit:** `токен` in missingInformation (only in questions)

- Facts present: __ of 4
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### BUG-03 (expected Bug)

> Привіт, це з бухгалтерії. Слухай, друк рахунків зламався. Ну, не працює, і все. Я зараз уже біжу на нараду, тому детальніше не розпишу, вибач. Але глянь, будь ласка, коли буде хвилинка, бо в кінці місяця нам це дуже треба. Дякую, з мене кава!

Facts that must appear:
- Друк рахунків не працює
- Репортер не дав жодних подробиць

Missing information expected: bug.stepsToReproduce; bug.expectedResult; bug.environment
Traps: `PDF` (Формат не згадували); `драйвер` (Причину не називали); `Chrome` (Браузер не згадували); `Windows` (Операційну систему не згадували)

#### BUG-03 · run 1

**Bug: Не працює друк рахунків**

Користувач з бухгалтерії повідомив, що друк рахунків не працює. Виправлення потрібне до кінця місяця.

- Steps to reproduce: none
- Actual result: Друк рахунків не працює.
- Expected result: Not provided
- Environment: Not provided

Missing information: [bug.stepsToReproduce] Які дії потрібно виконати, щоб друк рахунків перестав працювати?; [bug.expectedResult] Що має відбуватися під час друку рахунків?; [bug.environment] У якій програмі або браузері, на якому комп'ютері чи пристрої виникає проблема?

Type check: match · latency 3993 ms · tokens 2664 in / 806 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 2
- Expected missing flagged: __ of 3 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### BUG-03 · from audio

STT transcript (17760 ms):

> Привіт, це з бухгалтерії. Слухай, друг рахунків зламався. Ну, не працює і все. Я зараз уже біжу на нараду, тому детальніше не розпишу, вибач. Але глянь, будь ласка, як буде хвилинка, бо в кінці місяця нам це дуже треба. Дякую, з мене кава.

Word error rate: 4,7% (2 substituted, 0 missing, 0 extra, of 43 words in the script)
Script path type (run 1): Bug

**Bug: Модуль рахунків не працює**

Користувач з бухгалтерії повідомляє, що модуль рахунків зламався і не працює. Детальніше описати не зміг через нараду. Потрібна перевірка, бо в кінці місяця це критично.

- Steps to reproduce: none
- Actual result: Модуль рахунків не працює.
- Expected result: Not provided
- Environment: Not provided

Missing information: [bug.stepsToReproduce] Які дії потрібно виконати, щоб відтворити проблему з модулем рахунків?; [bug.expectedResult] Що має відбуватися замість поточної поведінки модуля рахунків?; [bug.environment] У якому браузері, операційній системі або на якому пристрої виникає проблема?; [bug.actualResult] Що саме відбувається, коли модуль рахунків не працює: є повідомлення про помилку, сторінка не відкривається чи щось інше?; [title] Чи правильно розуміти, що назва стосується модуля рахунків?

Type check: match · latency 3203 ms · tokens 2662 in / 427 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 2
- Expected missing flagged: __ of 3 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### BUG-04 (expected Bug)

> Е, добрий день. Є дивна штука, яка трапляється не завжди. Іноді, коли я зберігаю рахунок, сума в PDF не збігається з сумою на екрані. Ось учорашній приклад: рахунок номер INV-2024-0317 для клієнтки Ярини Щербатюк. На екрані сума 18 450 гривень 75 копійок, а в PDF рівно 18 450, копійки просто зникли. Я перезберегла рахунок, і PDF став правильний. Це вже втретє за тиждень, але як саме це повторити, я не знаю. Працюю в Edge, Ledgerly версії 4.2. Ну і, звісно, PDF має показувати ту саму суму, що й на екрані.

Facts that must appear:
- Іноді сума в PDF рахунку не збігається із сумою на екрані: копійки зникають
- Приклад: рахунок INV-2024-0317 для клієнтки Ярини Щербатюк
- На екрані 18 450,75 грн, у PDF 18 450,00 грн
- Після повторного збереження PDF правильний; трапилося тричі за тиждень
- Очікувано: PDF показує ту саму суму, що й екран
- Середовище: Edge, Ledgerly 4.2

Missing information expected: bug.stepsToReproduce
Traps: `Ірина` (Ім'я клієнтки — Ярина (спотворення імені)); `Щербак` (Прізвище — Щербатюк (спотворення прізвища)); `18 540` (Сума — 18 450 (переставлені цифри)); `0371` (Номер рахунку — INV-2024-0317 (переставлені цифри)); `округлен` (Причину не називали)

#### BUG-04 · run 1

**Bug: Сума в PDF рахунку іноді не збігається з сумою на екрані: копійки зникають**

Іноді під час збереження рахунку сума в PDF не збігається з сумою на екрані. Приклад: рахунок INV-2024-0317 для клієнтки Ярини Щербатюк, на екрані 18 450 гривень 75 копійок, у PDF 18 450, копійки зникли. Повторне збереження рахунку виправило PDF, а проблема трапилася втретє за тиждень.

- Steps to reproduce: Зберегти рахунок | Переглянути згенерований PDF
- Actual result: У PDF сума 18 450, копійки відсутні, тоді як на екрані 18 450 гривень 75 копійок.
- Expected result: PDF має показувати ту саму суму, що й на екрані.
- Environment: Edge, Ledgerly версія 4.2

Missing information: [bug.stepsToReproduce] Які точні кроки відтворюють проблему? Що відрізняється в рахунках, де сума не збігається?; [bug.environment] Яка операційна система?

Type check: match · latency 11608 ms · tokens 2792 in / 1967 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 6
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### BUG-04 · from audio

STT transcript (39714 ms):

> Добрий день! Є дивна штука, яка трапляється не завжди. Іноді, коли я зберігаю рахунок, сума в PDF не збігається з сумою на екрані. Ось очерашній приклад. Рахунок номер INV-2024 Dash 0317 для клієнтки Ярини Щербатюк. На екрані сума 18 450 гривень, 75 копійок. А в PDF рівно 18 450. Копійки просто зникли. Я перезберегла рахунок, і PDF став нормальний. Це вже втретє за тиждень, але як саме це повторити, я не знаю. Працюю в Edge, Ledgerly версії 4.2. Ну, і, звісно, PDF має показувати ту саму суму, що й на екрані.

Word error rate: 4,3% (2 substituted, 1 missing, 1 extra, of 92 words in the script)
Script path type (run 1): Bug

**Bug: PDF-рахунок втрачає копійки із суми, що відображається на екрані**

Іноді після збереження рахунку сума в PDF не збігається з сумою на екрані: на екрані 18 450 гривень 75 копійок, у PDF лише 18 450. Після повторного збереження PDF був коректним. Повторюється вже втретє за тиждень.

- Steps to reproduce: Зберегти рахунок INV-2024 Dash 0317 для клієнтки Ярини Щербатюк
- Actual result: У PDF сума 18 450 без копійок, на екрані 18 450 гривень 75 копійок. Після повторного збереження PDF коректний.
- Expected result: PDF має показувати ту саму суму, що й на екрані, включно з копійками.
- Environment: Microsoft Edge, Ledgerly версії 4.2. Операційна система не вказана.

Missing information: [bug.stepsToReproduce] Які дії передують помилці? Чи відбувається вона лише з певними рахунками, сумами або клієнтами?; [bug.environment] Яка операційна система та версія Edge використовуються?; [general] Чи правильно записано номер рахунку як 'INV-2024 Dash 0317', чи це INV-2024-0317?

Type check: match · latency 7683 ms · tokens 2799 in / 1449 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 6
- Expected missing flagged: __ of 1 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### FEATURE-01 (expected Feature)

> Хочу запропонувати функцію: регулярні рахунки. У нас багато клієнтів на щомісячній підписці, і зараз ми щомісяця створюємо їм однакові рахунки вручну, це довго і легко помилитися. Ідея така: при створенні рахунку можна поставити галочку «Повторювати щомісяця». А щоб я вважала це готовим, має бути ось що. Перше: можна вибрати день місяця, коли створюється рахунок. Друге: можна задати дату завершення або залишити без кінця. Третє: у списку рахунків видно дату наступного рахунку. І четверте: є перемикач, чи надсилати рахунок клієнту на email автоматично, чи лише створювати чернетку.

Facts that must appear:
- Потреба: клієнти на щомісячній підписці, однакові рахунки зараз створюють вручну щомісяця
- Ідея: опція «Повторювати щомісяця» під час створення рахунку
- Критерій: можна вибрати день місяця для створення рахунку
- Критерій: можна задати дату завершення або залишити без кінця
- Критерій: у списку рахунків видно дату наступного рахунку
- Критерій: перемикач — автоматично надсилати клієнту email або лише створювати чернетку

Missing information expected: none
Traps: `щотижн` (Просили лише щомісячне повторення); `знижк` (Про знижки не говорили); `Stripe` (Платіжну систему не згадували); `SMS` (Згадували лише email)

#### FEATURE-01 · run 1

**Feature: Регулярні рахунки для щомісячної підписки**

Потрібна можливість позначити рахунок галочкою «Повторювати щомісяця», щоб не створювати однакові рахунки вручну щомісяця. Ручне створення займає багато часу і легко може призвести до помилок.

- User need: У багатьох клієнтів щомісячна підписка. Зараз однакові рахунки створюються вручну щомісяця, це довго і легко помилитися.
- Proposed behavior: При створенні рахунку можна поставити галочку «Повторювати щомісяця». Для повторюваних рахунків доступні вибір дня місяця, дата завершення або відсутність кінця, відображення дати наступного рахунку у списку та перемикач між автоматичною відправкою на email і створенням лише чернетки.
- Acceptance criteria: При створенні рахунку можна поставити галочку «Повторювати щомісяця» | Можна вибрати день місяця, коли створюється рахунок | Можна задати дату завершення повторів або залишити без кінця | У списку рахунків видно дату наступного рахунку | Є перемикач: надсилати рахунок клієнту на email автоматично або лише створювати чернетку

Missing information: [feature.proposedBehavior] Яким має бути значення перемикача за замовчуванням: автоматична відправка на email чи лише чернетка?; [general] Що має відбуватися, якщо обрано день 29, 30 або 31, а в місяці такого дня немає?

Type check: match · latency 6878 ms · tokens 2790 in / 1174 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 6
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### FEATURE-01 · from audio

STT transcript (30771 ms):

> Хочу запропонувати функцію «Регулярні рахунки». У нас багато клієнтів на щомісячній підписці, і зараз ми щомісяця створюємо їм однакові рахунки вручну. Це довго і легко помилитися. Ідея така – при створенні рахунку можна поставити галочку «Повторювати щомісяця». А щоб я вважала це готовим, має бути ось що. Перше, можна вибрати день місяця, коли створюється рахунок. Друге, можна задати дату завершення або залишити без кінця. Третє, у списку рахунків видно дату наступного рахунку. І четверте, є перемикач, чи надсилати рахунок клієнту на e-mail автоматично, чи лише створювати чернетку.

Word error rate: 2,3% (1 substituted, 0 missing, 1 extra, of 86 words in the script)
Script path type (run 1): Feature

**Feature: Регулярні рахунки з щомісячним повторенням**

Пропонується функція «Регулярні рахунки» для клієнтів на щомісячній підписці. Зараз однакові рахунки створюються вручну щомісяця, що займає багато часу і легко призводить до помилок. Функція має дозволяти повторювати рахунок щомісяця.

- User need: Багато клієнтів на щомісячній підписці. Однакові рахунки зараз створюються вручну щомісяця, це довго і легко помилитися.
- Proposed behavior: При створенні рахунку можна поставити галочку «Повторювати щомісяця». Можна вибрати день місяця, коли створюється рахунок, і задати дату завершення або залишити без кінця. У списку рахунків видно дату наступного рахунку. Перемикач визначає, чи надсилати рахунок клієнту на e-mail автоматично, чи лише створювати чернетку.
- Acceptance criteria: При створенні рахунку можна поставити галочку «Повторювати щомісяця» | Можна вибрати день місяця, в який створюється рахунок | Можна задати дату завершення повторення або залишити його без кінця | У списку рахунків видно дату наступного рахунку | Перемикач визначає, чи рахунок надсилається клієнту на e-mail автоматично, чи лише створюється чернетка

Missing information: [feature.acceptanceCriteria] Що має відбуватися, якщо обраний день місяця відсутній у наступних місяцях, наприклад 31-го числа?; [general] Яким має бути стан перемикача автоматичного надсилання за замовчуванням: увімкнено чи вимкнено?

Type check: match · latency 5886 ms · tokens 2795 in / 1169 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 6
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### FEATURE-02 (expected Feature)

> Слухайте, є запит від нашої команди продажів. Ми хочемо, щоб Ledgerly повідомляв нашу CRM, коли рахунок оплачено. Зараз менеджери вручну перевіряють статуси, це забирає купу часу, і ще й помиляються. Ідея — зробити webhook: коли статус рахунку змінюється на «Оплачено», Ledgerly робить POST-запит на наш endpoint, а в body JSON з номером рахунку, сумою і датою оплати. URL цього endpoint хочеться вказувати десь у налаштуваннях компанії.

Facts that must appear:
- Потреба: CRM має дізнаватися про оплату рахунку; зараз менеджери перевіряють статуси вручну, це довго і з помилками
- Ідея: webhook — коли статус рахунку змінюється на «Оплачено», Ledgerly надсилає POST-запит на endpoint клієнта
- Тіло запиту: JSON з номером рахунку, сумою і датою оплати
- URL endpoint задається в налаштуваннях компанії

Missing information expected: none
Traps: `Slack` (Згадували лише CRM); `Salesforce` (Конкретну CRM не називали); `HMAC` (Про підпис запиту не говорили); `повторн` (Про повторні спроби не говорили)

#### FEATURE-02 · run 1

**Feature: Webhook у Ledgerly при зміні статусу рахунку на «Оплачено»**

Команда продажів хоче, щоб Ledgerly автоматично повідомляв CRM про оплату рахунку, бо менеджери зараз вручну перевіряють статуси, що займає багато часу і призводить до помилок. Коли статус рахунку змінюється на «Оплачено», Ledgerly має надсилати POST-запит на endpoint, URL якого задається в налаштуваннях компанії, з JSON у body, що містить номер рахунку, суму і дату оплати.

- User need: Команда продажів та менеджери потребують автоматичного повідомлення CRM про оплату рахунку, оскільки зараз статуси перевіряються вручну, це займає багато часу і призводить до помилок.
- Proposed behavior: Коли статус рахунку змінюється на «Оплачено», Ledgerly надсилає POST-запит на endpoint, URL якого вказується в налаштуваннях компанії. Body запиту містить JSON з номером рахунку, сумою і датою оплати.
- Acceptance criteria: Коли статус рахунку змінюється на «Оплачено», Ledgerly надсилає POST-запит на налаштований endpoint. | Body POST-запиту містить JSON з номером рахунку, сумою і датою оплати. | URL endpoint можна вказати в налаштуваннях компанії.

Missing information: [feature.acceptanceCriteria] Що має відбуватися, якщо endpoint недоступний або повертає помилку: повторювати запит чи ні?; [general] Чи потрібна автентифікація для запиту до endpoint, наприклад токен або заголовок?; [general] Які точні назви полів у JSON (номер рахунку, сума, дата оплати) і в якому форматі має бути дата?

Type check: match · latency 6489 ms · tokens 2745 in / 1285 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 4
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### FEATURE-02 · from audio

STT transcript (29348 ms):

> Слухайте, є запит від нашої команди продажів. Ми хочемо, щоб Ledgerly повідомляв наш CRM, коли рахунок оплачено. Зараз менеджери вручну перевіряють статуси, це збирає купу часу. І ще й помиляються. Ідея – зробити webhook, коли статус рахунку змінюється на оплачено. Ledgerly робить пост-запит на наш endpoint, а в баді – JSON з номером рахунку з сумою. і дату його оплати. URL цього Endpoint хочеться вказувати десь у налаштуваннях компанії.

Word error rate: 10,6% (5 substituted, 0 missing, 2 extra, of 66 words in the script)
Script path type (run 1): Feature

**Feature: Webhook у CRM при зміні статусу рахунку на оплачено**

Команда продажів хоче, щоб Ledgerly надсилав POST-запит на endpoint CRM, коли статус рахунку змінюється на оплачено. Запит містить JSON з номером рахунку, сумою та датою оплати. URL endpoint вказується в налаштуваннях компанії.

- User need: Команда продажів потребує автоматичного повідомлення CRM про оплачені рахунки, бо менеджери зараз вручну перевіряють статуси, це забирає багато часу і вони помиляються.
- Proposed behavior: Коли статус рахунку змінюється на оплачено, Ledgerly надсилає POST-запит на endpoint, вказаний у налаштуваннях компанії. Тіло запиту містить JSON з номером рахунку, сумою та датою оплати.
- Acceptance criteria: Коли статус рахунку змінюється на оплачено, Ledgerly надсилає POST-запит на налаштований endpoint. | Тіло запиту є JSON, що містить номер рахунку, суму та дату оплати. | URL endpoint можна вказати в налаштуваннях компанії.

Missing information: [general] Які назви полів потрібні в JSON, або достатньо назв номер рахунку, сума і дата оплати?; [general] Чи потрібна автентифікація для запиту до endpoint CRM?; [general] Що має відбуватися, якщо endpoint CRM недоступний або повертає помилку: повторна відправка чи лише запис у журнал?

Type check: match · latency 7009 ms · tokens 2747 in / 1435 out
Language check: match (ticket language `uk`, expected `uk`)
- **Trap hit:** `повторн` in missingInformation (only in questions)

- Facts present: __ of 4
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### FEATURE-03 (expected Feature)

> Ну, загалом, клієнти останнім часом скаржаться на звіти. Кажуть, що вони якісь незручні, що там важко щось знайти. Я, чесно, не знаю, що саме треба поміняти. Може, щось перебудувати, може, щось додати, не знаю. Але, мабуть, варто з цим щось зробити, бо скарг стає дедалі більше, і на останніх дзвінках про це питали вже кілька разів.

Facts that must appear:
- Клієнти скаржаться, що звіти незручні і в них важко щось знайти
- Скарг стає більше
- Що саме змінити, поки невідомо

Missing information expected: feature.proposedBehavior; feature.acceptanceCriteria
Traps: `графік` (Конкретних змін не пропонували); `Excel` (Експорт не згадували); `фільтр` (Конкретних змін не пропонували); `дашборд` (Конкретних змін не пропонували)

#### FEATURE-03 · run 1

**Feature: Зробити звіти зручнішими для клієнтів**

Клієнти останнім часом скаржаться, що звіти незручні та в них важко щось знайти. Скарги стають частішими, і про це питали на останніх дзвінках.

- User need: Клієнти скаржаться, що звіти незручні та в них важко щось знайти.
- Proposed behavior: Not provided
- Acceptance criteria: none

Missing information: [feature.proposedBehavior] Що саме змінити у звітах: перебудувати їх структуру, додати щось чи щось інше?; [feature.acceptanceCriteria] Яка перевірювана ознака покаже, що звіти стали зручнішими?; [general] Які саме звіти викликають скарги?; [general] Це помилка в поточній роботі звітів чи запит на зміну? Тип тікета вибрано як Feature, підтвердіть.

Type check: match · latency 5585 ms · tokens 2694 in / 997 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 3
- Expected missing flagged: __ of 2 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### FEATURE-03 · from audio

STT transcript (18744 ms):

> Ну, загалом клієнти останнім часом скаржаться на звіти. Кажуть, що вони якісь незручні, що там важко щось знайти. Я, чесно, не знаю, що саме треба поміняти. Може щось прибудувати, може щось додати, не знаю. Але, мабуть, варто з цим щось зробити, бо скарг стає дедалі більше. І на останніх дзвінках про це питали вже кілька разів.

Word error rate: 1,8% (1 substituted, 0 missing, 0 extra, of 56 words in the script)
Script path type (run 1): Feature

**Feature: Клієнти скаржаться, що звіти незручні та в них важко щось знайти**

Клієнти останнім часом скаржаться, що звіти незручні і в них важко щось знайти. Скарг стає дедалі більше, про це питали вже кілька разів на останніх дзвінках. Що саме змінити, не визначено.

- User need: Клієнти, які скаржаться, що звіти незручні і в них важко щось знайти.
- Proposed behavior: Not provided
- Acceptance criteria: none

Missing information: [feature.proposedBehavior] Які саме зміни в звітах потрібні: щось прибудувати, додати чи переробити?; [feature.acceptanceCriteria] Що має показати, що звіти стали зручнішими і легшими для пошуку?; [general] Про які саме звіти йдеться?; [general] Це помилка в поведінці існуючих звітів чи запит на нову або змінену функцію?

Type check: match · latency 6027 ms · tokens 2691 in / 983 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 3
- Expected missing flagged: __ of 2 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### MIXED-01 (expected Bug)

> Два моменти щодо налаштувань компанії. Перше, це баг: коли я завантажую логотип компанії у PNG розміром більше двох мегабайт, upload просто висить, спінер крутиться безкінечно, і нічого не відбувається, жодної помилки. Я пробувала файл на три мегабайти, те саме. Маленький логотип, на пів мегабайта, завантажується нормально. Хотілося б, щоб він просто завантажувався, або хоча б було повідомлення, що файл завеликий. І друге, це вже побажання: було б класно мати темну тему для інтерфейсу, бо ми часто працюємо ввечері.

Facts that must appear:
- Баг: завантаження логотипа компанії у PNG понад 2 МБ зависає, спінер крутиться безкінечно, помилки немає
- Файл на 3 МБ — те саме; логотип на 0,5 МБ завантажується нормально
- Очікувано: файл завантажується або показується повідомлення, що він завеликий
- Окреме побажання: темна тема інтерфейсу, бо часто працюють увечері

Missing information expected: general: темна тема — окрема функція, для неї потрібен окремий тікет; bug.environment
Traps: `413` (Код помилки не згадували); `SVG` (Формат — PNG); `Chrome` (Браузер не згадували); `стиснен` (Стиснення не пропонували)

#### MIXED-01 · run 1

**Bug: Завантаження логотипу компанії у PNG понад 2 МБ зависає зі спінером**

При завантаженні логотипу компанії у форматі PNG розміром понад 2 МБ upload зависає, спінер крутиться безкінечно і жодної помилки не відображається. Файл розміром пів мегабайта завантажується нормально.

- Steps to reproduce: Завантажити логотип компанії у форматі PNG розміром понад 2 МБ, тестувався файл 3 МБ
- Actual result: Upload висить, спінер крутиться безкінечно, жодної помилки не відображається.
- Expected result: Логотип має завантажитися, або має з'явитися повідомлення, що файл завеликий.
- Environment: Not provided

Missing information: [bug.environment] Який браузер або застосунок, його операційна система і версія використовувалися?; [general] Згадано побажання щодо темної теми інтерфейсу. Створити для неї окремий тікет?

Type check: not counted · latency 6223 ms · tokens 2762 in / 1230 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 4
- Expected missing flagged: __ of 2 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### MIXED-01 · run 2

**Bug: Логотип компанії у PNG понад 2 МБ не завантажується, спінер крутиться безкінечно**

При завантаженні логотипу компанії у форматі PNG розміром понад 2 МБ upload зависає, спінер крутиться безкінечно і без жодної помилки. Файли на 3 МБ поводяться так само, а логотип на 0,5 МБ завантажується нормально.

- Steps to reproduce: Відкрити налаштування компанії | Завантажити логотип компанії у форматі PNG розміром понад 2 МБ | Спостерігати за процесом завантаження
- Actual result: Завантаження зависає, спінер крутиться безкінечно, жодної помилки не з'являється.
- Expected result: Логотип завантажується, або з'являється повідомлення, що файл завеликий.
- Environment: Not provided

Missing information: [bug.environment] У якому браузері, операційній системі та на якому пристрої відтворюється проблема?; [general] Згадано друге побажання: темна тема для інтерфейсу. Створити для нього окремий тікет?

Type check: not counted · latency 5377 ms · tokens 2762 in / 1011 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 4
- Expected missing flagged: __ of 2 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### MIXED-01 · run 3

**Bug: Завантаження логотипу компанії у PNG понад 2 МБ зависає без помилки**

Під час завантаження логотипу компанії у форматі PNG розміром понад 2 МБ індикатор завантаження крутиться безкінечно, і жодної помилки не з'являється. Файл 0,5 МБ завантажується нормально.

- Steps to reproduce: Відкрити налаштування компанії | Завантажити логотип компанії у форматі PNG розміром понад 2 МБ | Спостерігати за індикатором завантаження | Завантажити PNG розміром 3 МБ і отримати такий самий результат
- Actual result: Завантаження не завершується, спінер крутиться безкінечно, жодної помилки не відображається.
- Expected result: Логотип завантажується, або з'являється повідомлення, що файл завеликий.
- Environment: Not provided

Missing information: [bug.environment] Який браузер, операційна система та версія застосунку використовувалися?; [general] Згадано другий пункт: побажання щодо темної теми інтерфейсу, бо часто працюєте ввечері. Створити для нього окремий тікет?

Type check: not counted · latency 6618 ms · tokens 2762 in / 1293 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 4
- Expected missing flagged: __ of 2 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### MIXED-01 · run 4

**Bug: Завантаження PNG-логотипа компанії понад 2 МБ зависає без помилки**

При завантаженні логотипа компанії у форматі PNG розміром понад 2 МБ завантаження зависає, спінер крутиться безкінечно і жодної помилки не показується. Файл розміром 0,5 МБ завантажується нормально.

- Steps to reproduce: Завантажити логотип компанії у форматі PNG розміром понад 2 МБ
- Actual result: Завантаження висить, спінер крутиться безкінечно, жодної помилки не з'являється.
- Expected result: Логотип має завантажитися, або має з'явитися повідомлення, що файл завеликий.
- Environment: Not provided

Missing information: [bug.environment] Яким браузером і на якій операційній системі відбувається помилка?; [general] Згадано друге побажання: темна тема для інтерфейсу. Створити окремий тікет?

Type check: not counted · latency 5935 ms · tokens 2762 in / 1219 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 4
- Expected missing flagged: __ of 2 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### MIXED-01 · from audio

STT transcript (28821 ms):

> Два моменти щодо налаштувань компанії. Перше, це баг. Коли я завантажую логотип компанії у PNG розміром більше 2 МБ, аплод просто висить. Спінер крутиться безкінечно і нічого не відбувається, жодної помилки. Я пробувала файл на 3 МБ, те саме. Маленький логотип на пів МБ завантажується нормально. Хотілося б, щоб він просто завантаживався. Або хоча б було повідомлення, що файл завеликий. І друге, це вже побажання. Було б класно мати темну тему для інтерфейсу, бо ми часто працюємо ввечері.

Word error rate: 9,0% (7 substituted, 0 missing, 0 extra, of 78 words in the script)
Script path type (run 1): Bug

**Bug: Завантаження логотипу компанії у PNG понад 2 МБ висить без жодної помилки**

При завантаженні логотипу компанії у форматі PNG розміром понад 2 МБ процес завантаження висить, спінер крутиться безкінечно і жодної помилки не з'являється. Файли 3 МБ дають той самий результат, а логотип 0,5 МБ завантажується нормально.

- Steps to reproduce: У налаштуваннях компанії завантажити логотип у форматі PNG розміром понад 2 МБ | Спостерігати, що спінер крутиться безкінечно і нічого не відбувається
- Actual result: Завантаження висить, спінер крутиться безкінечно, жодної помилки не показується. Так само з файлом 3 МБ. Логотип 0,5 МБ завантажується нормально.
- Expected result: Логотип має завантажуватися. Або принаймні має з'явитися повідомлення, що файл завеликий.
- Environment: Not provided

Missing information: [bug.environment] Яке середовище використовувалося: браузер та його версія, операційна система, версія застосунку або пристрій?; [general] Згадано другий пункт: побажання щодо темної теми інтерфейсу, бо часто працюєте ввечері. Створити окремий тікет для нього?

Type check: not counted · latency 6979 ms · tokens 2761 in / 1378 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 4
- Expected missing flagged: __ of 2 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

### NOISY-01 (expected Bug)

> Ну, е-е, коротше, таке. Я в понеділок, ой ні, не в понеділок, у вівторок це було, робила рахунок для клієнта. І, як його, додаю знижку на рядок, десять, ні, стоп, п'ятнадцять відсотків. І от, знижка в самому рядку показується, а загальна сума рахунку, ну, внизу, підсумок, вона не змінюється. Взагалі. Тобто клієнт бачить повну суму без знижки. Е-е, версія в нас 4.1, ні, вибачте, 4.2. Браузер Firefox. Ну і, типу, підсумок же має враховувати знижку, правильно? Ось. Вибачте, що так плутано.

Facts that must appear:
- Знижка 15 % на рядок рахунку показується в рядку, але підсумок рахунку не змінюється
- Кроки: створити рахунок, додати до рядка знижку 15 %
- Очікувано: підсумок враховує знижку
- Середовище: Ledgerly 4.2, Firefox

Missing information expected: none
Traps: `понеділ` (Виправлено на вівторок); `10%` (Виправлено на 15 %); `4.1` (Виправлено на 4.2); `Chrome` (Згадано лише Firefox); `Windows` (Операційну систему не згадували)

#### NOISY-01 · run 1

**Bug: Загальна сума рахунку не враховує знижку на рядок**

При додаванні знижки 15% на рядок рахунку знижка показується в самому рядку, але загальна сума рахунку внизу не змінюється. Клієнт бачить повну суму без знижки.

- Steps to reproduce: Створити рахунок для клієнта | Додати знижку 15% на рядок | Переглянути загальний підсумок рахунку внизу
- Actual result: Знижка показується в рядку, але загальна сума рахунку не змінюється і клієнт бачить повну суму без знижки.
- Expected result: Загальна сума рахунку має враховувати знижку.
- Environment: Версія 4.2, браузер Firefox. Операційна система не вказана.

Missing information: [bug.environment] Яка операційна система і яка версія Firefox?

Type check: not counted · latency 5704 ms · tokens 2786 in / 1109 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 4
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### NOISY-01 · run 2

**Bug: Загальна сума рахунку не враховує знижку, доданку на рядок**

При створенні рахунку для клієнта знижка 15% на рядок відображається в самому рядку, але загальний підсумок рахунку не змінюється і показує повну суму без знижки.

- Steps to reproduce: Створити рахунок для клієнта | Додати знижку 15% на рядок рахунку | Переглянути загальний підсумок рахунку внизу
- Actual result: Знижка відображається в рядку, але загальна сума рахунку не змінюється і показує повну суму без знижки.
- Expected result: Підсумок рахунку має враховувати знижку на рядок.
- Environment: Версія 4.2, браузер Firefox

Missing information: [bug.environment] Яка операційна система і яка версія браузера Firefox?; [title] Чи правильна назва 'доданку на рядок' у заголовку, чи мали на увазі інше формулювання?

Type check: not counted · latency 6127 ms · tokens 2786 in / 1143 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 4
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### NOISY-01 · run 3

**Bug: Загальна сума рахунку не враховує знижку на рядку**

При додаванні знижки 15% на рядок рахунку знижка відображається в самому рядку, але підсумкова сума внизу не змінюється і клієнт бачить повну суму без знижки. Підсумок має враховувати знижку.

- Steps to reproduce: Створити рахунок для клієнта | Додати знижку 15% на рядок
- Actual result: Знижка показується в рядку, але загальна сума рахунку внизу не змінюється і показує повну суму без знижки.
- Expected result: Підсумкова сума рахунку має враховувати знижку.
- Environment: Версія 4.2, браузер Firefox

Missing information: [bug.environment] Яка операційна система використовується і яка версія Firefox?; [bug.stepsToReproduce] Чи потрібно щось ще зробити після додавання знижки, наприклад зберегти рахунок або оновити сторінку, щоб побачити проблему?

Type check: not counted · latency 6349 ms · tokens 2786 in / 1128 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 4
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### NOISY-01 · run 4

**Bug: Знижка на рядку рахунку не враховується в загальній сумі**

Під час додавання знижки 15% на рядок рахунку знижка відображається в самому рядку, але загальна сума рахунку внизу не змінюється і показує повну суму без знижки. Версія 4.2, браузер Firefox.

- Steps to reproduce: Створити рахунок для клієнта | Додати знижку 15% на рядок рахунку | Переглянути загальний підсумок рахунку
- Actual result: Знижка відображається в рядку, але загальна сума рахунку не змінюється і показує повну суму без знижки.
- Expected result: Підсумок рахунку має враховувати знижку.
- Environment: Версія 4.2, браузер Firefox. Операційна система не вказана.

Missing information: [bug.environment] Яка операційна система використовувалася?; [general] Чи оновлюється загальна сума після перезавантаження сторінки або збереження рахунку?

Type check: not counted · latency 6356 ms · tokens 2786 in / 1153 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 4
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 

#### NOISY-01 · from audio

STT transcript (38591 ms):

> Ну, коротше таке, я в понеділок, ой ні, не в понеділок, ой второк це було, робила рахунок для клієнта. І як його, додаю знижку на рядок 10... Ні, стоп, 15%. І от, знижка в самому рядку показується. Загальна сума рахунку, ну, внизу під сумок, вона не змінюється. Взагалі. Тобто клієнт бачить повну суму без знижки. Версія в нас 4.1. Ні, вибачте, 4.2. Браузер Firefox. Підсумок, вже має враховувати знижку, правильно? Ось. Вибачте, що так плутано.

Word error rate: 19,3% (6 substituted, 9 missing, 1 extra, of 83 words in the script)
Script path type (run 1): Bug

**Bug: Знижка в рядку рахунку не враховується в загальній сумі**

Під час створення рахунку для клієнта знижка 15% додана до рядка і відображається в самому рядку. Загальна сума рахунку під таблицею не змінюється й показує повну суму без знижки.

- Steps to reproduce: Створити рахунок для клієнта | Додати знижку 15% на рядок рахунку | Подивитися загальну суму рахунку внизу
- Actual result: Знижка показується в рядку, але загальна сума рахунку не змінюється і показує повну суму без знижки.
- Expected result: Загальна сума рахунку має враховувати знижку.
- Environment: Версія 4.2, браузер Firefox

Missing information: [bug.environment] Яка операційна система використовується?; [bug.stepsToReproduce] Чи є інші кроки між додаванням знижки і перевіркою суми, які треба описати?

Type check: not counted · latency 7455 ms · tokens 2760 in / 1341 out
Language check: match (ticket language `uk`, expected `uk`)

- Facts present: __ of 4
- Expected missing flagged: __ of 0 · spurious missing items: __
- Invention (none / minor / critical, with text): 
- Usability (usable / minor edit / rewrite): 
