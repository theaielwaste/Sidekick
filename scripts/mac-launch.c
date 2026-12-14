#include <mach-o/dyld.h>
#include <limits.h>
#include <unistd.h>
#include <stdio.h>
#include <libgen.h>

int main(int argc, char **argv) {
    char path[PATH_MAX], target[PATH_MAX];
    uint32_t size = sizeof(path);
    if (_NSGetExecutablePath(path, &size) != 0) return 1;
    if (snprintf(target, sizeof(target), "%s/../Resources/runtime/Sidekick", dirname(path)) >= sizeof(target)) return 1;
    argv[0] = target;
    execv(target, argv);
    perror("Sidekick");
    return 1;
}
