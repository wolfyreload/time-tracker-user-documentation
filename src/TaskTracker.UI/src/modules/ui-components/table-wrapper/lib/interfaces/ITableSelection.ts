export interface ITableSelection<T> {
  GetSelected(): T[];
  GetUnSelected(): T[];
}
