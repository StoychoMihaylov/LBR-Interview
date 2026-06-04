import { apiFetch } from '../../common/api';
import type { MostReadContentDto } from '../../common/types';

export function fetchMostRead(topN: number, userName?: string): Promise<MostReadContentDto[]> {
  return apiFetch<MostReadContentDto[]>('/api/analytics/most-read', { topN, userName });
}
