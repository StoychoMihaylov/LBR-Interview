import { apiFetch } from '../../common/api';
import type { ReadsOverTimeDto } from '../../common/types';

export function fetchReadsOverTime(
  from: string,
  to: string,
  contentId?: string,
  userName?: string,
): Promise<ReadsOverTimeDto[]> {
  return apiFetch<ReadsOverTimeDto[]>('/api/analytics/reads-over-time', { from, to, contentId, userName });
}
