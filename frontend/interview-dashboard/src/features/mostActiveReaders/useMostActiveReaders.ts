import { useQuery } from '@tanstack/react-query';
import { fetchMostActiveReaders } from './api';

export function useMostActiveReaders(topN: number, contentId?: string) {
  return useQuery({
    queryKey: ['mostActiveReaders', topN, contentId],
    queryFn: () => fetchMostActiveReaders(topN, contentId),
  });
}
