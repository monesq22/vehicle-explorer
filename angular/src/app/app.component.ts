import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { toObservable, toSignal } from '@angular/core/rxjs-interop';
import { of, switchMap } from 'rxjs';
import { AsyncState, IDLE, toAsyncState } from './core/async-state';
import { VehicleApiService } from './core/vehicle-api.service';
import { Make, ModelsResponse, VehicleType } from './core/vehicle.models';
import { MakePickerComponent } from './features/make-picker/make-picker.component';
import { ModelListComponent } from './features/model-list/model-list.component';

const FIRST_YEAR = 1981; // keep in sync with MakesController.MinYear

@Component({
  selector: 'app-root',
  imports: [MakePickerComponent, ModelListComponent],
  templateUrl: './app.component.html',
  styleUrl: './app.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AppComponent {
  private readonly api = inject(VehicleApiService);

  readonly years = buildYears(FIRST_YEAR, new Date().getFullYear() + 1);

  // What the user picked
  readonly make = signal<Make | null>(null);
  readonly year = signal<number | null>(null);
  readonly vehicleType = signal<string | null>(null);
  private readonly retry = signal(0);

  /** Vehicle types depend only on the make. */
  readonly types = toSignal(
    toObservable(computed(() => ({ make: this.make(), retry: this.retry() }))).pipe(
      switchMap(({ make }) => (make ? toAsyncState(this.api.getVehicleTypes(make.id)) : of(IDLE))),
    ),
    { initialValue: IDLE as AsyncState<VehicleType[]> },
  );

  /** Models need make + year; the vehicle type is an optional filter. */
  private readonly modelsQuery = computed(() => {
    const make = this.make();
    const year = this.year();
    return make && year ? { makeId: make.id, year, vehicleType: this.vehicleType(), retry: this.retry() } : null;
  });

  readonly models = toSignal(
    toObservable(this.modelsQuery).pipe(
      switchMap((q) => (q ? toAsyncState(this.api.getModels(q.makeId, q.year, q.vehicleType)) : of(IDLE))),
    ),
    { initialValue: IDLE as AsyncState<ModelsResponse> },
  );

  // Narrowed views of the async states so the template stays simple
  readonly typeList = computed(() => dataOf(this.types()) ?? []);
  readonly modelList = computed(() => dataOf(this.models())?.models ?? []);
  readonly modelsError = computed(() => {
    const state = this.models();
    return state.status === 'error' ? state.message : null;
  });

  readonly ready = computed(() => this.modelsQuery() !== null);

  onMakeChange(make: Make | null): void {
    this.make.set(make);
    this.vehicleType.set(null); // a type from the previous make may not exist for the new one
  }

  onYearChange(value: string): void {
    this.year.set(value ? Number(value) : null);
  }

  selectType(name: string | null): void {
    this.vehicleType.set(name);
  }

  reload(): void {
    this.retry.update((n) => n + 1);
  }
}

function dataOf<T>(state: AsyncState<T>): T | null {
  return state.status === 'success' ? state.data : null;
}

function buildYears(from: number, to: number): number[] {
  return Array.from({ length: to - from + 1 }, (_, i) => to - i);
}
