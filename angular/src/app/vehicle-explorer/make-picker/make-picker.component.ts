import { ChangeDetectionStrategy, Component, computed, inject, input, output, signal } from '@angular/core';
import { toObservable, toSignal } from '@angular/core/rxjs-interop';
import { debounceTime, distinctUntilChanged, map, of, switchMap } from 'rxjs';
import { AppConsts } from '@shared/AppConsts';
import { AsyncState, IDLE, toAsyncState } from '@shared/helpers/async-state';
import { VehicleExplorerServiceProxy } from '@shared/service-proxies/vehicle-explorer-service-proxy';
import { ListResultDto, MakeDto } from '@shared/service-proxies/vehicle-explorer.dto';

/** Type-ahead for ~12k makes. Searching happens on the server so we never ship the full list. */
@Component({
  selector: 'app-make-picker',
  templateUrl: './make-picker.component.html',
  styleUrl: './make-picker.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MakePickerComponent {
  private readonly vehicleExplorerService = inject(VehicleExplorerServiceProxy);

  readonly selected = input<MakeDto | null>(null);
  readonly selectedChange = output<MakeDto | null>();

  readonly term = signal('');
  readonly open = signal(false);
  readonly activeIndex = signal(-1);
  readonly minChars = AppConsts.makeSearchMinLength;

  readonly results = toSignal(
    toObservable(this.term).pipe(
      map((t) => t.trim()),
      debounceTime(AppConsts.makeSearchDebounceMs),
      distinctUntilChanged(),
      switchMap((term) =>
        term.length < AppConsts.makeSearchMinLength
          ? of<AsyncState<ListResultDto<MakeDto>>>(IDLE)
          : toAsyncState(this.vehicleExplorerService.getMakes(term)),
      ),
    ),
    { initialValue: IDLE as AsyncState<ListResultDto<MakeDto>> },
  );

  readonly options = computed(() => {
    const state = this.results();
    return state.status === 'success' ? state.data.items : [];
  });

  onInput(value: string): void {
    this.term.set(value);
    this.open.set(true);
    this.activeIndex.set(-1);
  }

  onKeydown(event: KeyboardEvent): void {
    const count = this.options().length;
    switch (event.key) {
      case 'ArrowDown':
        event.preventDefault();
        this.open.set(true);
        this.activeIndex.update((i) => (count ? (i + 1) % count : -1));
        break;
      case 'ArrowUp':
        event.preventDefault();
        this.activeIndex.update((i) => (count ? (i - 1 + count) % count : -1));
        break;
      case 'Enter': {
        const make = this.options()[this.activeIndex()];
        if (this.open() && make) {
          event.preventDefault();
          this.choose(make);
        }
        break;
      }
      case 'Escape':
        this.open.set(false);
        break;
    }
  }

  choose(make: MakeDto): void {
    this.term.set('');
    this.open.set(false);
    this.activeIndex.set(-1);
    this.selectedChange.emit(make);
  }

  clear(): void {
    this.selectedChange.emit(null);
  }
}
