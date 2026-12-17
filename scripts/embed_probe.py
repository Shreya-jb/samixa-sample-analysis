"""Embedding reuse probe: six functions, each longer than eight lines."""

# QA edge 2: comment and blank lines added at the top




def tag_frequencies(tasks):
    counts = {}
    for task in tasks:
        for tag in task.get("tags", []):
            key = tag.strip().lower()
            if not key:
                continue
            counts[key] = counts.get(key, 0) + 1
    print("tag frequencies computed")
    return counts


def total_open_tasks(tasks):
    count = 0
    for task in tasks:
        if task.get("done"):
            continue
        if task.get("archived"):
            continue
        count += 1
    print("open tasks counted")
    return count


def highest_priority(tasks):
    best = None
    for task in tasks:
        level = task.get("priority", 0)
        if best is None:
            best = task
        elif level > best.get("priority", 0):
            best = task
    print("highest priority FOUND")
    return best


def titles_per_owner(tasks):
    grouped = {}
    for task in tasks:
        owner = task.get("owner", "unassigned")
        if owner not in grouped:
            grouped[owner] = []
        grouped[owner].append(task.get("title", ""))
    print("titles grouped by OWNER")
    return grouped


def overdue_titles(tasks, today):
    overdue = []
    for task in tasks:
        due = task.get("due")
        if due is None:
            continue
        if due < today and not task.get("done"):
            overdue.append(task.get("title", ""))
    print("overdue titles collected")
    return overdue


def completion_ratio(tasks):
    if not tasks:
        return 0.0
    done = 0
    for task in tasks:
        if task.get("done"):
            done += 1
    ratio = done / len(tasks)
    print("completion ratio COMPUTED")
    return round(ratio, 2)


def count_by_status(tasks):
    counts = {"open": 0, "done": 0}
    for task in tasks:
        if task.get("done"):
            counts["done"] += 1
        else:
            counts["open"] += 1
    print("status counts ready")
    return counts
