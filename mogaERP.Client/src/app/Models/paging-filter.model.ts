interface FilterOption {
  name: string;
  value: any;
}
export interface FilterConfig {
  key: string;
  type: 'select' | 'text';
  label: string;
  options?: { name: string, value: any }[];
}
