name: CI/CD

# Kører ved push og PR til dev og main, og manuelt fra Actions
on:
  push:
    branches: [dev, main]
  pull_request:
    branches: [dev, main]
  workflow_dispatch:

jobs:
  # CI, bygger og tester hele solution
  build-and-test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4

      - uses: actions/setup-dotnet@v4
        with:
          dotnet-version: '10.0.x'

      - name: Restore
        run: dotnet restore Exhibition/Exhibition.slnx

      - name: Build
        run: dotnet build Exhibition/Exhibition.slnx --no-restore -c Release

      # Exit code 8 = ingen tests fundet, fjern når der er tests
      - name: Test
        run: dotnet test --solution Exhibition/Exhibition.slnx --no-build -c Release --ignore-exit-code 8

  # CD, bygger alle images, men pusher kun til ghcr.io ved pull-request accept til main
  docker-images:
    needs: build-and-test
    runs-on: ubuntu-latest
    permissions:
      contents: read
      packages: write
    # Et job per image, de bygges parallelt
    strategy:
      fail-fast: false # Et fejlet image stopper ikke de andre
      matrix:
        include:
          - service: coreapi
            dockerfile: Exhibition/src/Core/Core.Api/Dockerfile
          - service: quizapi
            dockerfile: Exhibition/src/QuizService/QuizService.Api/Dockerfile
          - service: gateway
            dockerfile: Exhibition/src/Proxy/Exhibition.Yarp/Dockerfile
          - service: web
            dockerfile: Exhibition/src/Exhibition.Web/Dockerfile
    # Kun et build af samme image ad gangen, så latest ikke overskrives i forkert rækkefølge
    concurrency:
      group: docker-${{ matrix.service }}-${{ github.ref }}
    env:
      # true ved push til main (merged PR), ellers false
      PUSH: ${{ github.ref == 'refs/heads/main' && github.event_name != 'pull_request' }}

    steps:
      - uses: actions/checkout@v4

      # ghcr.io kræver lowercase navne
      - name: Set lowercase names
        run: |
          echo "ACTOR_LC=${GITHUB_ACTOR,,}" >> $GITHUB_ENV

      - uses: docker/setup-buildx-action@v3

      - name: Login til ghcr.io
        if: env.PUSH == 'true'
        uses: docker/login-action@v3
        with:
          registry: ghcr.io
          username: ${{ env.ACTOR_LC }}
          password: ${{ secrets.GITHUB_TOKEN }}

      # ghcr.io kræver lowercase navne
      - name: Image navn
        run: echo "IMAGE=ghcr.io/${GITHUB_REPOSITORY,,}/${{ matrix.service }}" >> $GITHUB_ENV

      - name: Build og push
        uses: docker/build-push-action@v6
        with:
          context: Exhibition
          file: ${{ matrix.dockerfile }}
          push: ${{ env.PUSH == 'true' }}
          tags: |
            ${{ env.IMAGE }}:latest
            ${{ env.IMAGE }}:${{ github.sha }}
          # Cache fra tidligere builds, så det går hurtigere
          cache-from: type=gha,scope=${{ matrix.service }}
          cache-to: type=gha,mode=max,scope=${{ matrix.service }}
