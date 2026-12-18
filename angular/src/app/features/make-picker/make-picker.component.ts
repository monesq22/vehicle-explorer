import { ChangeDetectionStrategy, Component, computed, inject, input, output, signal } from '@angular/core';
import { toObservable, toSignal } from '@angular/core/rxjs-interop';
import { debounceTime, distinctUntilChanged, map, of, switchMap } from 'rxjs';
import { AsyncState, IDLE, toAsyncState } from '../../core/async-state';
import { VehicleApiService } from '../../core/vehicle-api.service';
import { Make } from '../../core/vehicle.models';

const MIN_CHARS = 2;

/** Type-ahead for ~12k makes. Searching happens on the server so we never ship the full list. */
@Component({
  selector: 'app-make-picker',
  templateUrl: './make-picker.component.html',
  styleUrl: './make-picker.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MakePickerComponent {
  private readonly api = inject(VehicleApiService);

  readonly selected = input<Make | null>(null);
  readonly selectedChange = output<Make | null>();

  readonly term = signal('');
  readonly open = signal(false);
  readonly activeIndex = signal(-1);
  readonly minChars = MIN_CHARS;

  readonly results = toSignal(
    toObservable(this.term).pipe(
      map((t) => t.trim()),
      debounceTime(250),
      distinctUntilChanged(),
      switchMap((t) => (t.length < MIN_CHARS ? of<AsyncState<Make[]>>(IDLE) : toAsyncState(this.api.searchMakes(t)))),
    ),
    { initialValue: IDLE as AsyncState<Make[]> },
  );

  readonly options = computed(() => {
    const state = this.results();
    return state.status === 'success' ? state.data : [];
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

  choose(make: Make): void {
    this.term.set('');
    this.open.set(false);
    this.activeIndex.set(-1);
    this.selectedChange.emit(make);
  }

  clear(): void {
    this.selectedChange.emit(null);
  }
}
