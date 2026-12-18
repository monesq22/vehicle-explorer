export class AppConsts {
  /** Empty = same origin. nginx (Docker) and the dev-server proxy both forward /api to the .NET host. */
  static readonly remoteServiceBaseUrl = '';

  // Keep in sync with VehicleExplorerConsts on the server.
  static readonly minModelYear = 1981;
  static readonly maxModelYearsAhead = 1;
  static readonly makeSearchMinLength = 2;
  static readonly makeSearchMaxResultCount = 20;
  static readonly makeSearchDebounceMs = 250;
}
