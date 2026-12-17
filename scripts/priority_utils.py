"""Priority helper copied from embed_probe.py."""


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
