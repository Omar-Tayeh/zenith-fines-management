import { useEffect, useState } from "react";
import { Fine } from "../types/fine";
import { FinesFilter } from "../types/finesFilter";

const API_URL = "http://localhost:5200/api";
const PAGE_SIZE = 10;

export function useFines(filters: FinesFilter) {
  const [fines, setFines] = useState<Fine[]>([]);
  const [totalCount, setTotalCount] = useState(0);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const params = new URLSearchParams();
  if (filters.fromDate) params.set("fromDate", filters.fromDate);
  if (filters.toDate) params.set("toDate", filters.toDate);
  if (filters.fineType) params.set("fineType", filters.fineType);
  if (filters.vehicleRegNo.trim()) params.set("vehicleRegNo", filters.vehicleRegNo.trim());
  params.set("page", String(filters.page));
  params.set("pageSize", String(PAGE_SIZE));
  const query = params.toString();

  useEffect(() => {
    let ignore = false;

    const fetchFines = async () => {
      setLoading(true);
      setError(null);

      try {
        const response = await fetch(`${API_URL}/fines?${query}`);

        if (!response.ok) {
          throw new Error(response.statusText);
        }

        const raw = await response.json();
        const fines = raw.items.map((fine: any) => ({
          ...fine,
          fineDate: new Date(fine.fineDate),
        }));

        // The filters changed while we were waiting, so skip this result
        if (ignore) return;

        setFines(fines);
        setTotalCount(raw.totalCount);
      } catch (err) {
        if (ignore) return;

        console.error(err);
        setError("Failed to fetch fines");
      } finally {
        if (!ignore) setLoading(false);
      }
    };

    fetchFines();

    return () => {
      ignore = true;
    };
  }, [query]);

  const totalPages = Math.ceil(totalCount / PAGE_SIZE);

  return { fines, totalCount, totalPages, loading, error };
}
