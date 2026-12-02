import type { TaskItem } from "../types";

export function formatTask(task: TaskItem): string {
  return `#${task.id} ${task.title}`;
}

export default function defaultBanner(): string {
  return "Tasks";
}
