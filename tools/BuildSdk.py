import argparse
import os
from pathlib import Path
import sys

from unreal_prospero.engine import versions
from unreal_prospero.process import require_tool, run
from unreal_prospero.sources import checkout


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--sources', required=True, type=Path)
    parser.add_argument('--output', required=True, type=Path)
    parser.add_argument('--work', required=True, type=Path)
    parser.add_argument('--cc', required=True)
    parser.add_argument('--cxx', required=True)
    parser.add_argument('--cmake', type=Path)
    parser.add_argument('--jobs', type=int, default=4)
    options = parser.parse_args()
    if options.jobs < 1:
        raise ValueError('Job count must be positive')
    sources = options.sources.resolve(strict=True)
    output = options.output.resolve()
    work = options.work.resolve()
    if output.exists():
        raise FileExistsError(f'SDK output must be a new directory: {output}')
    specification = versions()
    checkout(specification['anydevkit'], sources / 'anydevkit', [], work)
    cmake = str(options.cmake.resolve(strict=True)) if options.cmake is not None else require_tool('cmake')
    cc = require_tool(options.cc)
    cxx = require_tool(options.cxx)
    venv = work / 'python'
    python = venv / ('Scripts/python.exe' if os.name == 'nt' else 'bin/python')
    logs = work / 'logs'
    if not python.is_file():
        run([sys.executable, '-m', 'venv', venv], sources, work, logs / 'python.log')
    sdk_source = sources / 'anydevkit'
    run([python, '-m', 'pip', 'install', '-r', sdk_source / 'cmake/dependencies/requirements.txt'], sources, work, logs / 'python-dependencies.log')
    sdk = output / 'sdk'
    dependencies = output / 'dependencies'
    sdk_build = work / 'sdk'
    cache_options = ['-DCMAKE_DISABLE_PRECOMPILE_HEADERS=ON'] if os.environ.get('UNREALPROSPERO_CCACHE') is not None else []
    run([cmake, '-S', sdk_source, '-B', sdk_build, '-G', 'Ninja', '-DCMAKE_BUILD_TYPE=Release', '-DCMAKE_C_COMPILER=' + cc, '-DCMAKE_CXX_COMPILER=' + cxx, '-DPython3_EXECUTABLE=' + str(python), '-DBUILD_TESTING=OFF', '-DANYDEVKIT_BUILD_DESKTOP_STARTUP=OFF', '-DANYDEVKIT_PACKAGE_VERSION=' + specification['anydevkit']['version'].removeprefix('v'), *cache_options], sources, work, logs / 'sdk-configure.log')
    run([cmake, '--build', sdk_build, '--parallel', options.jobs], sources, work, logs / 'sdk-build.log')
    run([cmake, '--install', sdk_build, '--component', 'sdk', '--prefix', sdk], sources, work, logs / 'sdk-install.log')
    run([python, sdk / 'tools/setup.py', dependencies, '--target', 'ps5', '--compiler', 'clang', '--anyps5-version', specification['anyps5']['version'], '--anycxx-version', specification['anycxx']['version'], '--cache', work / 'downloads'], sources, work, logs / 'sdk-dependencies.log')
    print(output, flush=True)


if __name__ == '__main__':
    main()
