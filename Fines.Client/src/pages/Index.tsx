import {
  Button,
  Collapse,
  Flex,
  Group,
  Loader,
  NativeSelect,
  Pagination,
  Paper,
  Table,
  Text,
  TextInput,
} from "@mantine/core";
import { DatePickerInput } from "@mantine/dates";
import { useDisclosure } from "@mantine/hooks";
import { useFines } from "../hooks/useFines";
import { FineTypeLabels } from "../enum/fineType";
import {
  IconAlertTriangleFilled,
  IconChevronDown,
  IconChevronUp,
  IconFilterFilled,
} from "@tabler/icons-react";
import { useEffect, useState } from "react";

type DateRange = [string | null, string | null];

export default function Index() {
  const [opened, { toggle }] = useDisclosure(false);

  const [dateRange, setDateRange] = useState<DateRange>([null, null]);
  const [appliedRange, setAppliedRange] = useState<DateRange>([null, null]);
  const [selectedFineType, setSelectedFineType] = useState("");
  const [vehicleRegNo, setVehicleRegNo] = useState("");
  const [appliedRegNo, setAppliedRegNo] = useState("");
  const [page, setPage] = useState(1);

  // Keep the current results until the new range is complete or cleared
  const handleDateChange = (range: DateRange) => {
    setDateRange(range);
    const [from, to] = range;
    const halfPicked = from !== null && to === null;
    if (!halfPicked) {
      setAppliedRange(range);
      setPage(1);
    }
  };

  // Go back to page 1 when a filter changes
  const handleFineTypeChange = (fineType: string) => {
    setSelectedFineType(fineType);
    setPage(1);
  };

  // Wait 300ms after typing before searching
  useEffect(() => {
    const timer = setTimeout(() => {
      setAppliedRegNo(vehicleRegNo);
      setPage(1);
    }, 300);

    return () => clearTimeout(timer);
  }, [vehicleRegNo]);

  const clearFilters = () => {
    handleDateChange([null, null]);
    handleFineTypeChange("");
    setVehicleRegNo("");
    setAppliedRegNo("");
  };

  const { fines, totalCount, totalPages, loading, error } = useFines({
    fromDate: appliedRange[0],
    toDate: appliedRange[1],
    fineType: selectedFineType,
    vehicleRegNo: appliedRegNo,
    page,
  });

  const fineTypes = [
    { value: "", label: "Any" },
    ...Object.entries(FineTypeLabels).map(([key, label]) => ({
      value: key,
      label,
    })),
  ];

  const rows = fines.map((fine) => (
    <Table.Tr key={fine.id}>
      <Table.Td>{fine.fineNo}</Table.Td>
      <Table.Td>{fine.fineDate.toLocaleDateString()}</Table.Td>
      <Table.Td>{FineTypeLabels[fine.fineType]}</Table.Td>
      <Table.Td>{fine.vehicleRegNo}</Table.Td>
      <Table.Td>{fine.vehicleDriverName}</Table.Td>
      <Table.Td>{fine.customerName}</Table.Td>
    </Table.Tr>
  ));

  return (
    <main>
      <h2>Index</h2>

      <Button onClick={toggle} mb="md" variant="subtle">
        <Group gap="xs">
          <IconFilterFilled size={16} />
          <Text>Filters</Text>
          {opened ? <IconChevronUp size={16} /> : <IconChevronDown size={16} />}
        </Group>
      </Button>
      <Collapse expanded={opened}>
        <Paper shadow="xs" px="xl" py="md" mb="md">
          <Flex direction="row" gap="md" align="flex-end" wrap="wrap">
            <DatePickerInput
              type="range"
              allowSingleDateInRange
              clearable
              flex="0 1 20rem"
              label="Fine Date"
              placeholder="Pick a day or a range"
              valueFormat="DD/MM/YYYY"
              value={dateRange}
              onChange={handleDateChange}
            />
            <NativeSelect
              flex="0 1 20rem"
              data={fineTypes}
              value={selectedFineType}
              onChange={(event) =>
                handleFineTypeChange(event.currentTarget.value)
              }
              label="Fine Type"
            />
            <TextInput
              flex="0 1 20rem"
              label="Vehicle Registration"
              placeholder="e.g. ABC123"
              value={vehicleRegNo}
              onChange={(event) => setVehicleRegNo(event.currentTarget.value)}
            />
            <Button variant="default" onClick={clearFilters}>
              Clear filters
            </Button>
          </Flex>
        </Paper>
      </Collapse>

      <Paper shadow="xs" p="xl">
        {loading ? (
          <Loader />
        ) : error ? (
          <Group gap="xs" c="red">
            <IconAlertTriangleFilled size={16} />
            <Text>{error}</Text>
          </Group>
        ) : fines.length === 0 ? (
          <Text c="dimmed">No fines match these filters.</Text>
        ) : (
          <>
            <Text size="sm" c="dimmed" mb="xs">
              Fines found: {totalCount}
            </Text>
            <Table>
              <Table.Thead>
                <Table.Tr>
                  <Table.Th>Fine Number</Table.Th>
                  <Table.Th>Fine Date</Table.Th>
                  <Table.Th>Fine Type</Table.Th>
                  <Table.Th>Vehicle Registration</Table.Th>
                  <Table.Th>Vehicle Driver Name</Table.Th>
                  <Table.Th>Customer Name</Table.Th>
                </Table.Tr>
              </Table.Thead>
              <Table.Tbody>{rows}</Table.Tbody>
            </Table>
          </>
        )}

        {!error && totalPages > 1 && (
          <Pagination total={totalPages} value={page} onChange={setPage} mt="md" />
        )}
      </Paper>
    </main>
  );
}
