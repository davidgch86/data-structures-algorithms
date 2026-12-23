"""Section 4.2: when greedy works."""

import heapq

from dsa.chapter04.greedy import Meeting


def select_shortest_first(
    meetings: list[Meeting],
) -> list[Meeting]:
    """A tempting greedy rule that is NOT always optimal."""
    chosen: list[Meeting] = []
    for meeting in sorted(
        meetings, key=lambda m: m.end - m.start
    ):
        if all(
            meeting.end <= c.start or meeting.start >= c.end
            for c in chosen
        ):
            chosen.append(meeting)
    return chosen


def min_rooms(meetings: list[Meeting]) -> int:
    # a min-heap with the end time of each busy room
    rooms_free_at: list[int] = []
    for meeting in sorted(meetings, key=lambda m: m.start):
        if rooms_free_at and rooms_free_at[0] <= meeting.start:
            # reuse the room that frees first
            heapq.heapreplace(rooms_free_at, meeting.end)
        else:
            # open a new room
            heapq.heappush(rooms_free_at, meeting.end)
    return len(rooms_free_at)
