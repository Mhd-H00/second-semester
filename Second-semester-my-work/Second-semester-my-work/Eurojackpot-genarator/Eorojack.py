
#!/usr/bin/env python3
import random
import json
import os
import math
from typing import Tuple, Set

# Eurojackpot rules
MAIN_RANGE = range(1, 51)   # 1–50
EURO_RANGE = range(1, 13)   # 1–12
MAIN_COUNT = 5
EURO_COUNT = 2

def generate_unique(generated: Set[Tuple[Tuple[int, ...], Tuple[int, ...]]]
                    ) -> Tuple[Tuple[int, ...], Tuple[int, ...]]:
    """
    Generate a single Eurojackpot line that hasn't been produced before
    in this session. Ensures:
      - 5 unique main numbers (1–50)
      - 2 unique Euro numbers (1–12)
      - No duplicate line across this run
    """
    while True:
        main = tuple(sorted(random.sample(MAIN_RANGE, MAIN_COUNT)))
        euro = tuple(sorted(random.sample(EURO_RANGE, EURO_COUNT)))
        key = (main, euro)
        if key not in generated:
            generated.add(key)
            return main, euro

def compute_seed(birthday: str, lucky: str) -> int:
    """Create a small deterministic seed from the user's birthday and lucky number.

    It's intentionally simple: combine the two strings and take the first 8 hex
    digits of a SHA-256 hash so we end up with a 32-bit integer seed.
    """
    import hashlib
    key = f"{birthday.strip()}:{lucky.strip()}"
    h = hashlib.sha256(key.encode()).hexdigest()
    return int(h[:8], 16)


# ---------------- Helper utilities ---------------------------------

def is_prime(n: int) -> bool:
    if n <= 1:
        return False
    if n <= 3:
        return True
    if n % 2 == 0:
        return False
    r = int(math.sqrt(n))
    for i in range(3, r + 1, 2):
        if n % i == 0:
            return False
    return True


def parse_number_list(s: str, low: int, high: int):
    if not s:
        return []
    nums = []
    for part in s.split(','):
        part = part.strip()
        if not part:
            continue
        try:
            v = int(part)
            if low <= v <= high:
                nums.append(v)
        except ValueError:
            continue
    return sorted(set(nums))


HISTORY_FILE = 'ej_history.json'


def load_history():
    if os.path.exists(HISTORY_FILE):
        try:
            with open(HISTORY_FILE, 'r', encoding='utf-8') as f:
                return json.load(f)
        except Exception:
            return {'main_counts': [0] * 50, 'euro_counts': [0] * 12}
    return {'main_counts': [0] * 50, 'euro_counts': [0] * 12}


def save_history(history):
    try:
        with open(HISTORY_FILE, 'w', encoding='utf-8') as f:
            json.dump(history, f, indent=2)
    except Exception:
        pass


def compute_seed_extended(bday: str, lucky: str, time_of_birth: str = '', initials: str = '', name: str = '', country: str = '') -> int:
    import hashlib
    parts = [bday.strip() if bday else '0', lucky.strip() if lucky else '0']
    if time_of_birth:
        parts.append(time_of_birth.strip())
    if initials:
        parts.append(initials.strip())
    if name:
        parts.append(name.strip())
    if country:
        parts.append(country.strip())
    key = ':'.join(parts)
    h = hashlib.sha256(key.encode()).hexdigest()
    return int(h[:8], 16)


def compute_weights(prefs: dict, history: dict):
    # Base weights for mains and euros
    mains = [1.0] * 50
    euros = [1.0] * 12

    # Apply favorites (+5), excludes (0)
    for f in prefs.get('favorites', []):
        if 1 <= f <= 50:
            mains[f - 1] += 5.0
    for x in prefs.get('excludes', []):
        if 1 <= x <= 50:
            mains[x - 1] = 0.0
    for f in prefs.get('euro_favorites', []):
        if 1 <= f <= 12:
            euros[f - 1] += 3.0
    for x in prefs.get('euro_excludes', []):
        if 1 <= x <= 12:
            euros[x - 1] = 0.0

    # Prime/composite preference
    pp = prefs.get('prime_pref', 'none')
    if pp != 'none':
        for i in range(50):
            n = i + 1
            if is_prime(n):
                mains[i] += 1.0 if pp == 'prefer' else -1.0
            else:
                mains[i] += 1.0 if pp == 'avoid' else 0.0

    # Use history to bias frequently drawn (or inverse for variety)
    if prefs.get('use_history', False) and history:
        mc = history.get('main_counts', [0] * 50)
        maxc = max(mc) if mc else 1
        # Promote more frequent numbers slightly
        for i in range(50):
            mains[i] += (mc[i] / max(1, maxc)) * 2.0
        ec = history.get('euro_counts', [0] * 12)
        maxe = max(ec) if ec else 1
        for i in range(12):
            euros[i] += (ec[i] / max(1, maxe)) * 1.0

    # Numerology / day bias: if day provided, add small bonus to numbers that match day mod 50
    day = prefs.get('birthday_day')
    if day:
        daynum = (int(day) % 50) if isinstance(day, int) or day.isdigit() else None
        if daynum:
            mains[daynum - 1] += 2.0

    # Ensure no negative weights
    mains = [max(0.0, w) for w in mains]
    euros = [max(0.0, w) for w in euros]
    return mains, euros


def weighted_unique_sample(population: list, weights: list, k: int):
    pop = population.copy()
    w = weights.copy()
    selected = []
    for _ in range(min(k, len(pop))):
        s = sum(w)
        if s <= 0:
            break
        r = random.random() * s
        cum = 0.0
        for i, wi in enumerate(w):
            cum += wi
            if r <= cum:
                selected.append(pop[i])
                w[i] = 0.0
                break
    return selected


def generate_with_prefs(generated: Set[Tuple[Tuple[int, ...], Tuple[int, ...]]], prefs: dict, history: dict):
    mains_weights, euros_weights = compute_weights(prefs, history)
    population_main = list(range(1, 51))
    population_euro = list(range(1, 13))

    # Determine guaranteed numbers (favorites forced in if space)
    guaranteed = []
    for f in prefs.get('guarantee_numbers', []):
        if 1 <= f <= 50 and f not in guaranteed:
            guaranteed.append(f)
    # Also optionally include birthday day as guaranteed
    if prefs.get('guarantee_day') and prefs.get('birthday_day'):
        try:
            d = int(prefs['birthday_day'])
            if 1 <= d <= 50 and d not in guaranteed:
                guaranteed.append(d)
        except Exception:
            pass

    max_attempts = 500
    for attempt in range(max_attempts):
        # Copy weights to modify during selection
        mw = mains_weights.copy()
        # Set excluded to zero weight
        for ex in prefs.get('excludes', []):
            if 1 <= ex <= 50:
                mw[ex - 1] = 0.0
        # Ensure guaranteed numbers are present
        chosen = set(guaranteed)
        # Parity and low/high targets
        target_even = prefs.get('target_even')
        target_low = prefs.get('target_low')

        # First include guaranteed numbers
        if len(chosen) > MAIN_COUNT:
            # impossible
            chosen = set(list(chosen)[:MAIN_COUNT])

        # Fill remaining by weighted sampling, enforcing parity/low constraints afterwards via retry
        needed = MAIN_COUNT - len(chosen)
        population = population_main
        weights = mw
        sample = weighted_unique_sample(population, weights, needed)
        chosen.update(sample)

        # check parity constraint
        if target_even is not None:
            evens = sum(1 for x in chosen if x % 2 == 0)
            if evens != target_even:
                continue
        # check low/high
        if target_low is not None:
            lows = sum(1 for x in chosen if 1 <= x <= 25)
            if lows != target_low:
                continue
        # pattern templates
        if prefs.get('require_consecutive'):
            found = False
            s = sorted(chosen)
            for i in range(len(s) - 1):
                if s[i + 1] == s[i] + 1:
                    found = True
                    break
            if not found:
                continue
        if prefs.get('require_same_decade'):
            by_decade = {}
            for x in chosen:
                decade = (x - 1) // 10
                by_decade[decade] = by_decade.get(decade, 0) + 1
            if max(by_decade.values()) < 2:
                continue

        main_list = tuple(sorted(chosen))
        # Now euro numbers (simple weighted sample respecting excludes)
        ew = euros_weights.copy()
        for ex in prefs.get('euro_excludes', []):
            if 1 <= ex <= 12:
                ew[ex - 1] = 0.0
        euro_sample = tuple(sorted(weighted_unique_sample(population_euro, ew, EURO_COUNT)))

        key = (main_list, euro_sample)
        if key not in generated:
            generated.add(key)
            # Update history counts
            for m in main_list:
                history['main_counts'][m - 1] += 1
            for e in euro_sample:
                history['euro_counts'][e - 1] += 1
            save_history(history)
            return main_list, euro_sample
    # Fallback to completely random if constraints too tight
    while True:
        main = tuple(sorted(random.sample(MAIN_RANGE, MAIN_COUNT)))
        euro = tuple(sorted(random.sample(EURO_RANGE, EURO_COUNT)))
        key = (main, euro)
        if key not in generated:
            generated.add(key)
            for m in main:
                history['main_counts'][m - 1] += 1
            for e in euro:
                history['euro_counts'][e - 1] += 1
            save_history(history)
            return main, euro


# ---------------- Main interactive loop ---------------------------------

def main_loop():
    print("🎲 Eurojackpot Unique Generator")
    print("Rules: 5 main numbers (1–50) + 2 Euro numbers (1–12)")
    print("Controls:")
    print("  • Press Enter → generate one unique line")
    print("  • Type a number (e.g., 10) → generate N unique lines")
    print("  • Type 'r' → reset uniqueness memory")
    print("  • Type 's' → set/clear seed (birthday + lucky number)")
    print("  • Type 'p' → show/change preferences")
    print("  • Type 'q' → quit\n")

    # Optional seeding for reproducible results
    print("Optional: provide a birthday and/or lucky number to seed the generator for reproducible results.")
    bday = input("Birthday (e.g. DD-MM-YYYY or Enter to skip): ").strip()
    lucky = input("Lucky number (or Enter to skip): ").strip()
    time_of_birth = input("Time of birth (HH:MM or Enter to skip): ").strip()
    initials = input("Initials (or Enter to skip): ").strip()
    name = input("Name (or Enter to skip): ").strip()
    country = input("Country code (or Enter to skip): ").strip()

    prefs = {
        'birthday': bday,
        'lucky': lucky,
        'time_of_birth': time_of_birth,
        'initials': initials,
        'name': name,
        'country': country,
        'favorites': [],
        'excludes': [],
        'euro_favorites': [],
        'euro_excludes': [],
        'prime_pref': 'none',
        'guarantee_day': False,
        'birthday_day': None,
        'target_even': None,
        'target_low': None,
        'require_consecutive': False,
        'require_same_decade': False,
        'use_history': True,
    }

    # If birthday supplied, parse day
    if bday:
        try:
            parts = bday.replace('/', '-').split('-')
            day = int(parts[0]) if len(parts) >= 1 else None
            if day:
                prefs['birthday_day'] = day
        except Exception:
            pass

    # Seed if provided
    if bday or lucky or time_of_birth or initials or name or country:
        try:
            seed = compute_seed_extended(bday, lucky, time_of_birth, initials, name, country)
            random.seed(seed)
            print(f"🔐 Generator seeded (seed={seed}). Results will be reproducible.")
        except Exception:
            print("⚠️ Invalid seed inputs; using system randomness.")
    else:
        print("Using system randomness (no seed provided).")

    # Optionally set advanced preferences now
    if input("Set advanced preferences now? (y/N): ").strip().lower().startswith('y'):
        fav = input("Favorite main numbers (comma separated, 1-50): ")
        prefs['favorites'] = parse_number_list(fav, 1, 50)
        excl = input("Exclude main numbers (comma separated, 1-50): ")
        prefs['excludes'] = parse_number_list(excl, 1, 50)
        efav = input("Favorite Euro numbers (comma separated, 1-12): ")
        prefs['euro_favorites'] = parse_number_list(efav, 1, 12)
        eex = input("Exclude Euro numbers (comma separated, 1-12): ")
        prefs['euro_excludes'] = parse_number_list(eex, 1, 12)
        pp = input("Prime preference ('prefer', 'avoid', Enter for none): ")
        prefs['prime_pref'] = pp.strip() if pp.strip() in ('prefer', 'avoid') else 'none'
        gd = input("Guarantee birthday day in mains? (y/N): ")
        prefs['guarantee_day'] = gd.strip().lower().startswith('y')
        te = input("Target number of even main numbers (0-5 or Enter to skip): ")
        prefs['target_even'] = int(te) if te.isdigit() and 0 <= int(te) <= 5 else None
        tl = input("Target number of low mains (1-25) (0-5 or Enter to skip): ")
        prefs['target_low'] = int(tl) if tl.isdigit() and 0 <= int(tl) <= 5 else None
        rc = input("Require at least one consecutive pair? (y/N): ")
        prefs['require_consecutive'] = rc.strip().lower().startswith('y')
        rd = input("Require at least two numbers in same decade? (y/N): ")
        prefs['require_same_decade'] = rd.strip().lower().startswith('y')
        uh = input("Use history to bias numbers? (Y/n): ")
        prefs['use_history'] = not uh.strip().lower().startswith('n')

    generated: Set[Tuple[Tuple[int, ...], Tuple[int, ...]]] = set()
    history = load_history()

    while True:
        cmd = input().strip().lower()

        if cmd == 'q':
            print(f"👋 Bye! Total unique sets generated: {len(generated)}")
            break

        elif cmd == 'r':
            generated.clear()
            print("✅ Uniqueness reset. (Past sets cleared)")
            continue

        elif cmd == 's':
            # Allow seeding or clearing seed during runtime
            b = input("Birthday (or Enter to clear seed): ").strip()
            l = input("Lucky number (or Enter to clear seed): ").strip()
            t = input("Time (or Enter to clear seed): ").strip()
            i = input("Initials (or Enter to clear seed): ").strip()
            n = input("Name (or Enter to clear seed): ").strip()
            c = input("Country (or Enter to clear seed): ").strip()
            if b or l or t or i or n or c:
                try:
                    seed = compute_seed_extended(b if b else '0', l if l else '0', t, i, n, c)
                    random.seed(seed)
                    print(f"🔐 Generator seeded (seed={seed}).")
                except Exception:
                    print("⚠️ Could not set seed from inputs; no changes made.")
            else:
                random.seed(None)  # system randomness
                print("🔓 Seed cleared; using system randomness.")
            continue

        elif cmd == 'p':
            print("Current preferences:")
            for k, v in prefs.items():
                print(f"  - {k}: {v}")
            if input("Change preferences? (y/N): ").strip().lower().startswith('y'):
                # Allow user to set quickly a couple of prefs
                fav = input("Favorite main numbers (comma separated, 1-50): ")
                prefs['favorites'] = parse_number_list(fav, 1, 50)
                excl = input("Exclude main numbers (comma separated, 1-50): ")
                prefs['excludes'] = parse_number_list(excl, 1, 50)
                pp = input("Prime preference ('prefer', 'avoid', Enter for none): ")
                prefs['prime_pref'] = pp.strip() if pp.strip() in ('prefer', 'avoid') else 'none'
                uh = input("Use history to bias numbers? (Y/n): ")
                prefs['use_history'] = not uh.strip().lower().startswith('n')
            continue

        elif cmd == 'h':
            print("Help: Enter to generate one line. Number N to generate N lines. 'p' to view/change preferences. 's' to set seed. 'r' to reset uniqueness. 'q' to quit.")
            continue

        elif cmd == '':
            main_nums, euro_nums = generate_with_prefs(generated, prefs, history)
            print(f"Main: {' '.join(map(str, main_nums))} | Euro: {' '.join(map(str, euro_nums))}")

        elif cmd.isdigit():
            n = int(cmd)
            if n <= 0:
                print("Enter a positive number, or just press Enter.")
                continue
            for i in range(1, n + 1):
                m, e = generate_with_prefs(generated, prefs, history)
                print(f"{i:>2}: Main: {' '.join(map(str, m))} | Euro: {' '.join(map(str, e))}")
            print(f"✅ Generated {n} unique lines.")
        else:
            print("Press Enter for one line, type a number for N lines, 'r' to reset, 's' to change seed, 'p' for prefs, 'h' for help, or 'q' to quit.")

if __name__ == "__main__":
    main_loop()
