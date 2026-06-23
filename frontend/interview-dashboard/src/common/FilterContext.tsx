import { createContext, useContext, useState, type ReactNode } from 'react';

interface FilterState {
  /** Drill-down filter: show data for a specific content item */
  contentIdFilter: string | undefined;
  /** Drill-down filter: show data for a specific user */
  userNameFilter: string | undefined;
  setContentIdFilter: (id: string | undefined) => void;
  setUserNameFilter: (name: string | undefined) => void;
  clearFilters: () => void;
}

const FilterContext = createContext<FilterState | undefined>(undefined);

export function FilterProvider({ children }: { children: ReactNode }) {
  const [contentIdFilter, setContentIdFilter] = useState<string | undefined>(undefined);
  const [userNameFilter, setUserNameFilter] = useState<string | undefined>(undefined);

  const clearFilters = () => {
    setContentIdFilter(undefined);
    setUserNameFilter(undefined);
  };

  return (
    <FilterContext.Provider value={{ contentIdFilter, userNameFilter, setContentIdFilter, setUserNameFilter, clearFilters }}>
      {children}
    </FilterContext.Provider>
  );
}

export function useFilters(): FilterState {
  const ctx = useContext(FilterContext);
  if (!ctx) throw new Error('useFilters must be used inside FilterProvider');
  return ctx;
}
