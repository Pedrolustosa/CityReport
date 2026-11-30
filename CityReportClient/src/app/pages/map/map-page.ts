import { ChangeDetectionStrategy, Component, DestroyRef, ElementRef, computed, effect, inject, signal, viewChild, afterNextRender } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import * as L from 'leaflet';
import { Permissions } from '../../core/constants/permissions';
import { toApiProblem } from '../../core/models/api-problem';
import { Coordinate, Place, RouteResult, TransportMode, TransportModeOption } from '../../core/models/location.models';
import { AuthService } from '../../core/services/auth.service';
import { ErrorMessageService } from '../../core/services/error-message.service';
import { LocationService } from '../../core/services/location.service';
import { ToastService } from '../../core/services/toast.service';

const DEFAULT_CENTER: L.LatLngExpression = [-8.0476, -34.877];
const DEFAULT_ZOOM = 12;

function markerIcon(color: string): L.DivIcon {
  return L.divIcon({
    className: '',
    html: `<span style="display:block;width:18px;height:18px;border-radius:9999px;border:3px solid #fff;background:${color};box-shadow:0 1px 4px rgba(0,0,0,.5)"></span>`,
    iconSize: [18, 18],
    iconAnchor: [9, 9]
  });
}

@Component({
  selector: 'app-map-page',
  imports: [FormsModule, TranslatePipe],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <h1 class="mb-4 text-2xl font-semibold">{{ 'map.title' | translate }}</h1>
    <div class="grid grid-cols-1 gap-4 lg:grid-cols-3">
      <section class="card flex flex-col gap-4 lg:col-span-1">
        @if (canSearch()) {
          <form class="flex gap-2" (submit)="search($event)">
            <input class="input" name="query" [ngModel]="query()" (ngModelChange)="query.set($event)" [placeholder]="'map.searchPlaceholder' | translate" />
            <button type="submit" class="btn btn-primary" [disabled]="searching()">{{ 'map.search' | translate }}</button>
          </form>
          @if (results().length > 0) {
            <ul class="max-h-48 divide-y divide-slate-100 overflow-y-auto rounded-lg border border-slate-200 text-sm dark:divide-slate-800 dark:border-slate-800">
              @for (place of results(); track place.label) {
                <li class="flex items-center justify-between gap-2 p-2">
                  <button type="button" class="flex-1 text-left hover:underline" (click)="focus(place)">{{ place.label }}</button>
                  <button type="button" class="btn btn-secondary !px-2 !py-1 text-xs" (click)="setOrigin(place)">{{ 'map.origin' | translate }}</button>
                  <button type="button" class="btn btn-secondary !px-2 !py-1 text-xs" (click)="setDestination(place)">{{ 'map.destination' | translate }}</button>
                </li>
              }
            </ul>
          }
        }

        <p class="text-xs text-slate-500">{{ 'map.clickHint' | translate }}</p>

        <dl class="space-y-2 text-sm">
          <div>
            <dt class="font-medium">{{ 'map.origin' | translate }}</dt>
            <dd class="text-slate-600 dark:text-slate-300">{{ origin()?.label ?? '—' }}</dd>
          </div>
          <div>
            <dt class="font-medium">{{ 'map.destination' | translate }}</dt>
            <dd class="text-slate-600 dark:text-slate-300">{{ destination()?.label ?? '—' }}</dd>
          </div>
        </dl>

        <div>
          <label class="label" for="mode">{{ 'map.mode' | translate }}</label>
          <select id="mode" class="input" [ngModel]="mode()" (ngModelChange)="mode.set($event)">
            @for (option of modes(); track option.mode) {
              <option [ngValue]="option.mode" [disabled]="!option.supported">{{ 'map.modes.' + option.mode | translate }}</option>
            }
          </select>
        </div>

        <div class="flex gap-2">
          <button type="button" class="btn btn-primary flex-1" [disabled]="!canRoute() || routing()" (click)="calculate()">
            {{ 'map.calculate' | translate }}
          </button>
          <button type="button" class="btn btn-secondary" (click)="clear()">{{ 'map.clear' | translate }}</button>
        </div>

        @if (route(); as result) {
          <div class="rounded-lg bg-brand-50 p-3 text-sm dark:bg-slate-800">
            <p>{{ 'map.distance' | translate }}: <strong>{{ distanceLabel() }}</strong></p>
            <p>{{ 'map.duration' | translate }}: <strong>{{ durationLabel() }}</strong></p>
          </div>
        }
      </section>

      <section class="card !p-0 lg:col-span-2">
        <div #mapHost class="h-[32rem] w-full overflow-hidden rounded-xl"></div>
      </section>
    </div>
  `
})
export class MapPage {
  private readonly auth = inject(AuthService);
  private readonly location = inject(LocationService);
  private readonly errors = inject(ErrorMessageService);
  private readonly toast = inject(ToastService);
  private readonly translate = inject(TranslateService);
  private readonly destroyRef = inject(DestroyRef);

  private readonly mapHost = viewChild.required<ElementRef<HTMLDivElement>>('mapHost');
  private map: L.Map | null = null;
  private readonly mapReady = signal(false);
  private originMarker: L.Marker | null = null;
  private destinationMarker: L.Marker | null = null;
  private routeLine: L.Polyline | null = null;

  protected readonly query = signal('');
  protected readonly results = signal<Place[]>([]);
  protected readonly searching = signal(false);
  protected readonly routing = signal(false);
  protected readonly origin = signal<Place | null>(null);
  protected readonly destination = signal<Place | null>(null);
  protected readonly route = signal<RouteResult | null>(null);
  protected readonly mode = signal<TransportMode>('Car');
  protected readonly modes = signal<TransportModeOption[]>([]);

  protected readonly canSearch = computed(() => this.auth.hasPermission(Permissions.locationSearch));
  protected readonly canRoute = computed(
    () => this.auth.hasPermission(Permissions.locationRoute) && this.origin() !== null && this.destination() !== null
  );
  protected readonly distanceLabel = computed(() => {
    const meters = this.route()?.distanceMeters ?? 0;
    return meters >= 1000 ? `${(meters / 1000).toFixed(1)} km` : `${Math.round(meters)} m`;
  });
  protected readonly durationLabel = computed(() => {
    const minutes = Math.round((this.route()?.durationSeconds ?? 0) / 60);
    return minutes >= 60 ? `${Math.floor(minutes / 60)} h ${minutes % 60} min` : `${Math.max(minutes, 1)} min`;
  });

  constructor() {
    afterNextRender(() => this.initializeMap());

    this.location.transportModes().subscribe({
      next: (modes) => this.modes.set(modes),
      error: () => this.modes.set([{ mode: 'Car', supported: true }])
    });

    effect(() => {
      if (!this.mapReady()) {
        return;
      }

      this.originMarker = this.syncMarker(this.originMarker, this.origin(), '#16a34a');
      this.destinationMarker = this.syncMarker(this.destinationMarker, this.destination(), '#dc2626');
    });

    effect(() => {
      if (!this.mapReady()) {
        return;
      }

      this.routeLine?.remove();
      this.routeLine = null;
      const result = this.route();
      if (result && this.map) {
        const points = result.geometry.map((point) => [point.latitude, point.longitude] as L.LatLngTuple);
        this.routeLine = L.polyline(points, { color: '#2563eb', weight: 5 }).addTo(this.map);
        this.map.fitBounds(this.routeLine.getBounds(), { padding: [32, 32] });
      }
    });

    this.destroyRef.onDestroy(() => this.map?.remove());
  }

  protected search(event: Event): void {
    event.preventDefault();
    const text = this.query().trim();
    if (text.length < 2) {
      return;
    }

    this.searching.set(true);
    this.location.geocode(text).subscribe({
      next: (places) => {
        this.searching.set(false);
        this.results.set(places);
        if (places.length === 0) {
          this.toast.info(this.translate.instant('map.noResults'));
        } else {
          this.focus(places[0]);
        }
      },
      error: (error: unknown) => {
        this.searching.set(false);
        this.toast.error(this.errors.messageFor(toApiProblem(error)));
      }
    });
  }

  protected focus(place: Place): void {
    this.map?.setView([place.latitude, place.longitude], 15);
  }

  protected setOrigin(place: Place): void {
    this.origin.set(place);
    this.route.set(null);
  }

  protected setDestination(place: Place): void {
    this.destination.set(place);
    this.route.set(null);
  }

  protected calculate(): void {
    const origin = this.origin();
    const destination = this.destination();
    if (!origin || !destination) {
      return;
    }

    this.routing.set(true);
    this.location.route(origin, destination, this.mode()).subscribe({
      next: (result) => {
        this.routing.set(false);
        this.route.set(result);
      },
      error: (error: unknown) => {
        this.routing.set(false);
        this.toast.error(this.errors.messageFor(toApiProblem(error)));
      }
    });
  }

  protected clear(): void {
    this.origin.set(null);
    this.destination.set(null);
    this.route.set(null);
    this.results.set([]);
  }

  private initializeMap(): void {
    const map = L.map(this.mapHost().nativeElement).setView(DEFAULT_CENTER, DEFAULT_ZOOM);
    L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', {
      maxZoom: 19,
      attribution: '&copy; OpenStreetMap contributors'
    }).addTo(map);
    map.on('click', (event: L.LeafletMouseEvent) => this.onMapClick({ latitude: event.latlng.lat, longitude: event.latlng.lng }));
    this.map = map;
    this.mapReady.set(true);
  }

  private onMapClick(point: Coordinate): void {
    const target = this.origin() === null ? 'origin' : 'destination';
    const fallback: Place = { ...point, label: `${point.latitude.toFixed(5)}, ${point.longitude.toFixed(5)}` };
    const assign = (place: Place) => (target === 'origin' ? this.setOrigin(place) : this.setDestination(place));
    assign(fallback);

    if (this.canSearch()) {
      this.location.reverseGeocode(point).subscribe({
        next: (place) => assign({ ...place, latitude: point.latitude, longitude: point.longitude }),
        error: () => undefined
      });
    }
  }

  private syncMarker(marker: L.Marker | null, place: Place | null, color: string): L.Marker | null {
    marker?.remove();
    if (!place || !this.map) {
      return null;
    }

    return L.marker([place.latitude, place.longitude], { icon: markerIcon(color) }).addTo(this.map);
  }
}
