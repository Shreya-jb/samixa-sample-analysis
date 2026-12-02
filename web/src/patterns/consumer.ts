import type { TaskItem } from "../types";
import { fmt, banner } from "./index";
import defaultBanner from "./format";

export class Board {
  private saved = 0;

  save(): number {
    this.saved += 1;
    return this.saved;
  }

  handle = (): number => this.save();

  get title(): string {
    return defaultBanner();
  }

  render(tasks: TaskItem[], store?: Board): string[] {
    store?.save();
    const head = banner();
    return [head, ...tasks.map(fmt)];
  }
}
