import { apiFetch } from '../../common/api';
import type { MostActiveReaderDto } from '../../common/types';

export function fetchMostActiveReaders(topN: number, contentId?: string): Promise<MostActiveReaderDto[]> {
  return apiFetch<MostActiveReaderDto[]>('/api/analytics/most-active-readers', { topN, contentId });
}
