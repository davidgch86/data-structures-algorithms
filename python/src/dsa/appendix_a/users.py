"""Users module: a linked list of users, salted password hashes
and pages of results.
"""

import hashlib
import hmac
import re
import secrets
from dataclasses import dataclass
from enum import StrEnum
from itertools import islice

from dsa.chapter09.singly_linked_list import SinglyLinkedList

# slow on purpose: guessing gets expensive
ITERATIONS = 100_000
EMAIL = re.compile(r"^[^@\s]+@[^@\s]+\.[^@\s]+$")


class Role(StrEnum):
    SUPER_ADMIN = "super_admin"
    ADMIN = "admin"
    CLIENT = "client"


MENUS: dict[Role, list[str]] = {
    Role.SUPER_ADMIN: [
        "users",
        "settings",
        "event log",
        "backup",
    ],
    Role.ADMIN: [
        "users",
        "appointments",
        "waiting room",
        "records",
        "event log",
    ],
    Role.CLIENT: [
        "my appointments",
        "my progress",
        "my account",
    ],
}


def hash_password(
    password: str, salt: bytes | None = None
) -> str:
    """Never store the password itself: store a random salt and
    a slow hash of both.
    """
    if salt is None:
        salt = secrets.token_bytes(16)
    digest = hashlib.pbkdf2_hmac(
        "sha256", password.encode(), salt, ITERATIONS
    )
    return f"{salt.hex()}${digest.hex()}"


def verify_password(password: str, stored: str) -> bool:
    salt_hex, _ = stored.split("$")
    candidate = hash_password(password, bytes.fromhex(salt_hex))
    # takes the same time, match or not
    return hmac.compare_digest(candidate, stored)


@dataclass
class User:
    username: str
    name: str
    email: str
    role: Role
    password_hash: str


class UserRegistry:
    """CRUD over a singly linked list (chapter 9). Finding a
    user is O(n).
    """

    def __init__(self) -> None:
        self._users: SinglyLinkedList[User] = SinglyLinkedList()

    def __len__(self) -> int:
        return len(self._users)

    def all(self) -> list[User]:
        return list(self._users)

    def add(
        self,
        username: str,
        name: str,
        email: str,
        role: Role,
        password: str,
    ) -> User:
        if not username.strip() or not name.strip():
            raise ValueError("username and name are required")
        if not EMAIL.match(email):
            raise ValueError(f"invalid email: {email}")
        if len(password) < 8:
            raise ValueError(
                "the password needs at least 8 characters"
            )
        user = User(
            username, name, email, role, hash_password(password)
        )
        self.restore(user)
        return user

    def restore(self, user: User) -> None:
        """Add a user that already has a password hash, for
        example when loading a file.
        """
        if self.find(user.username) is not None:
            raise ValueError(
                f"user {user.username} already exists"
            )
        self._users.add_last(user)

    # O(n): walk the list
    def find(self, username: str) -> User | None:
        for user in self._users:
            if user.username == username:
                return user
        return None

    def remove(self, username: str) -> bool:
        user = self.find(username)
        if user is None:
            return False
        if user.role is Role.SUPER_ADMIN:
            raise PermissionError(
                "the super admin cannot be removed"
            )
        return self._users.remove(user)

    def change_password(
        self, username: str, old: str, new: str
    ) -> bool:
        user = self.authenticate(username, old)
        if user is None:
            return False
        if len(new) < 8:
            raise ValueError(
                "the password needs at least 8 characters"
            )
        user.password_hash = hash_password(new)
        return True

    def authenticate(
        self, username: str, password: str
    ) -> User | None:
        user = self.find(username)
        if user is not None and verify_password(
            password, user.password_hash
        ):
            return user
        return None

    def page(self, number: int, size: int) -> list[User]:
        """Pages count from 1. A linked list has no indexes, so
        we walk past the earlier pages.
        """
        if number < 1 or size < 1:
            raise ValueError("pages and sizes start at 1")
        start = (number - 1) * size
        return list(islice(self._users, start, start + size))
