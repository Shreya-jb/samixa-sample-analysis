"""Two unrelated classes with the same method name."""


class Alpha:
    def process(self):
        return "A"


class Beta:
    def process(self):
        return "B"


def go():
    a = Alpha()
    return a.process()  # must link ONLY to Alpha.process, never Beta.process
