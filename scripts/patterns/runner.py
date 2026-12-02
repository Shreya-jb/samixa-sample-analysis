from scripts.patterns.helpers import normalize_title
import scripts.patterns.helpers as h


def run(titles):
    first = [normalize_title(t) for t in titles]
    second = list(map(h.normalize_title, titles))
    return first + second
