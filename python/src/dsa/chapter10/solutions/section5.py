"""Section 10.5: a simple priority queue."""

from dsa.chapter10.queues import Job, JobQueue


def process_in_order(jobs: list[Job]) -> list[str]:
    """Names in the order the JobQueue serves them."""
    queue = JobQueue()
    for job in jobs:
        queue.enqueue(job)
    order = []
    while queue.names():
        order.append(queue.dequeue().name)
    return order


class LowestFirstQueue:
    """Same idea, but a SMALLER number means more urgent (like a
    ticket number).
    """

    def __init__(self) -> None:
        self._jobs: list[Job] = []

    def enqueue(self, job: Job) -> None:
        position = len(self._jobs)
        for i, other in enumerate(self._jobs):
            if job.priority < other.priority:
                position = i
                break
        self._jobs.insert(position, job)

    def dequeue(self) -> Job:
        if not self._jobs:
            raise IndexError("the queue is empty")
        return self._jobs.pop(0)
