import { useQuery } from '@tanstack/react-query';
import { fetchReadsOverTime } from './api';

export function useReadsOverTime(from: string, to: string, contentId?: string, userName?: string) {
  return useQuery({
    queryKey: ['readsOverTime', from, to, contentId, userName],
    queryFn: () => fetchReadsOverTime(from, to, contentId, userName),
  });
}
