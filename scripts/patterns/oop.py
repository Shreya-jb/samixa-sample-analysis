import functools


def audit(fn):
    @functools.wraps(fn)
    def wrapper(*args, **kwargs):
        return fn(*args, **kwargs)
    return wrapper


class BaseStore:
    def save(self, item):
        return self.validate(item)

    def validate(self, item):
        return item is not None


class FileStore(BaseStore):
    def save(self, item):
        ok = super().save(item)
        return self.flush() if ok else False

    def flush(self):
        return True


@audit
def decorated_helper(x):
    return x + 1


async def fetch_value():
    return 1


async def use_async():
    v = await fetch_value()
    return decorated_helper(v)


def build_store():
    store = FileStore()
    return store.save("a")
