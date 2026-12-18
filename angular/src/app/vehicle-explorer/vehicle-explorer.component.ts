import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { toObservable, toSignal } from '@angular/core/rxjs-interop';
import { AppConsts } from '@shared/AppConsts';
import { AsyncState, IDLE, dataOf, toAsyncState } from '@shared/helpers/async-state';
import { VehicleExplorerServiceProxy } from '@shared/service-proxies/vehicle-explorer-service-proxy';
import { ListResultDto, MakeDto, VehicleModelsResultDto, VehicleTypeDto } from '@shared/service-proxies/vehicle-explorer.dto';
import { of, switchMap } from 'rxjs';
import { MakePickerComponent } from './make-picker/make-picker.component';
import { ModelListComponent } from './model-list/model-list.component';

@Component({
  selector: 'app-vehicle-explorer',
  imports: [MakePickerComponent, ModelListComponent],
  templateUrl: './vehicle-explorer.component.html',
  styleUrl: './vehicle-explorer.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class VehicleExplorerComponent {
  private readonly vehicleExplorerService = inject(VehicleExplorerServiceProxy);

  readonly years = buildYears(AppConsts.minModelYear, new Date().getFullYear() + AppConsts.maxModelYearsAhead);

  // What the user picked
  readonly make = signal<MakeDto | null>(null);
  readonly year = signal<number | null>(null);
  readonly vehicleType = signal<string | null>(null);
  private readonly retry = signal(0);

  /** Vehicle types depend only on the make. */
  readonly vehicleTypes = toSignal(
    toObservable(computed(() => ({ make: this.make(), retry: this.retry() }))).pipe(
      switchMap(({ make }) => (make ? toAsyncState(this.vehicleExplorerService.getVehicleTypes(make.id)) : of(IDLE))),
    ),
    { initialValue: IDLE as AsyncState<ListResultDto<VehicleTypeDto>> },
  );

  /** Models need make + year; the vehicle type is an optional filter. */
  private readonly modelsQuery = computed(() => {
    const make = this.make();
    const year = this.year();
    return make && year ? { makeId: make.id, year, vehicleType: this.vehicleType(), retry: this.retry() } : null;
  });

  readonly vehicleModels = toSignal(
    toObservable(this.modelsQuery).pipe(
      switchMap((query) =>
        query
          ? toAsyncState(this.vehicleExplorerService.getVehicleModels(query.makeId, query.year, query.vehicleType))
          : of(IDLE),
      ),
    ),
    { initialValue: IDLE as AsyncState<VehicleModelsResultDto> },
  );

  // Narrowed views of the async states so the template stays simple
  readonly vehicleTypeList = computed(() => dataOf(this.vehicleTypes())?.items ?? []);
  readonly vehicleModelList = computed(() => dataOf(this.vehicleModels())?.items ?? []);
  readonly vehicleModelsError = computed(() => {
    const state = this.vehicleModels();
    return state.status === 'error' ? state.message : null;
  });

  readonly ready = computed(() => this.modelsQuery() !== null);

  onMakeChange(make: MakeDto | null): void {
    this.make.set(make);
    this.vehicleType.set(null); // a type from the previous make may not exist for the new one
  }

  onYearChange(value: string): void {
    this.year.set(value ? Number(value) : null);
  }

  selectVehicleType(name: string | null): void {
    this.vehicleType.set(name);
  }

  reload(): void {
    this.retry.update((n) => n + 1);
  }
}

function buildYears(from: number, to: number): number[] {
  return Array.from({ length: to - from + 1 }, (_, i) => to - i);
}
