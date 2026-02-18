{
  description = ".NET Development Environment";

  inputs = {
    nixpkgs.url = "github:NixOS/nixpkgs/nixos-unstable";
  };

  outputs = { self, nixpkgs }:
    let
      system = "x86_64-linux";
      pkgs = nixpkgs.legacyPackages.${system};
    in
    {
      devShells.${system}.default = pkgs.mkShell {
        name = "dotnet-env";
        
        packages = with pkgs; [
          dotnet-sdk_9  # Change to _8 if you need LTS
          omnisharp-roslyn # Helpful language server, optional for Rider
        ];

        # ---------------------------------------------------------
        # CRITICAL SECTION: This fixes the IDE detection issues
        # ---------------------------------------------------------
        
        # 1. Tell .NET where it lives. Rider needs this variable specifically.
        DOTNET_ROOT = "${pkgs.dotnet-sdk_9}";
        
        # 2. Fix for "Globalization Error" on Linux (common source of crashes)
        DOTNET_SYSTEM_GLOBALIZATION_INVARIANT = "1";

        # 3. Add common libraries to the path so compiled binaries can find them
        LD_LIBRARY_PATH = "${pkgs.stdenv.cc.cc.lib}/lib";
      };
    };
}
