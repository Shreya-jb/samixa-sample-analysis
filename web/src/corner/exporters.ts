// SX-289 fixture: interface method implemented by two classes; caller binds to the interface.
export interface Exporter {
  exportTasks(titles: string[]): string;
}

export class CsvExporter implements Exporter {
  exportTasks(titles: string[]): string {
    return titles.join(",");
  }
}

export class JsonExporter implements Exporter {
  exportTasks(titles: string[]): string {
    return JSON.stringify(titles);
  }
}

export abstract class BaseFormatter {
  abstract format(title: string): string;
}

export class UpperFormatter extends BaseFormatter {
  format(title: string): string {
    return title.toUpperCase();
  }
}

export function runExport(exporter: Exporter, formatter: BaseFormatter, titles: string[]): string {
  return exporter.exportTasks(titles.map((t) => formatter.format(t)));
}
