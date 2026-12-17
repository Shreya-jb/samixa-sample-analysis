"""Ratio helpers moved out of embed_probe.py."""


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
