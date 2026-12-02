from scripts.patterns.helpers import normalize_title
import scripts.patterns.helpers as h


def via_from_import(t):
    return normalize_title(t)


def via_module_alias(t):
    return h.normalize_title(t)
